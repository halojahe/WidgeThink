using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Microsoft.Win32;
using Forms = System.Windows.Forms;

namespace DesktopWidget
{
    public class App : Application
    {
        private static Mutex _mutex;
        private DataStore _store;
        private CalendarWidgetWindow _calendarWin;
        private TodoWidgetWindow _todoWin;
        private NotesWidgetWindow _notesWin;
        private PomodoroWidgetWindow _pomodoroWin;
        private DeadlineWidgetWindow _deadlineWin;
        private SnapGuideOverlay _snapOverlay;
        private List<FloatingGlassWindow> _allWidgets;
        private Forms.NotifyIcon _trayIcon;
        private DispatcherTimer _midnightTimer;
        private bool _lastAppliedLight;

        [STAThread]
        public static void Main()
        {
            bool createdNew;
            _mutex = new Mutex(true, "WidgeThink_SingleInstance", out createdNew);
            if (!createdNew)
            {
                return;
            }

            try
            {
                App app = new App();
                app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
                app.RunWidgetSuite();
                app.Run();
            }
            finally
            {
                if (_mutex != null)
                {
                    _mutex.ReleaseMutex();
                    _mutex.Dispose();
                }
            }
        }

        private void RunWidgetSuite()
        {
            _store = new DataStore();
            _snapOverlay = new SnapGuideOverlay();

            // Apply saved theme palette before constructing widget visual trees
            _lastAppliedLight = ResolveIsLight(_store.Data.Settings.ThemeMode);
            GlassTheme.ApplyPalette(_lastAppliedLight);

            _calendarWin = new CalendarWidgetWindow(_store, BuildSharedContextMenu);
            _todoWin = new TodoWidgetWindow(_store, BuildSharedContextMenu);
            _notesWin = new NotesWidgetWindow(_store, BuildSharedContextMenu);
            _pomodoroWin = new PomodoroWidgetWindow(_store, BuildSharedContextMenu);
            _deadlineWin = new DeadlineWidgetWindow(_store, BuildSharedContextMenu);

            _allWidgets = new List<FloatingGlassWindow> { _calendarWin, _todoWin, _notesWin, _pomodoroWin, _deadlineWin };
            foreach (FloatingGlassWindow w in _allWidgets)
            {
                w.ConfigureSnap(GetOtherCardRects, _snapOverlay);
            }

            ApplyDefaultOrSavedPositions(false);

            if (_store.Data.Settings.CalendarPos.Visible) _calendarWin.Show();
            if (_store.Data.Settings.TodoPos.Visible) _todoWin.Show();
            if (_store.Data.Settings.NotesPos.Visible) _notesWin.Show();
            if (_store.Data.Settings.PomodoroPos.Visible) _pomodoroWin.Show();
            if (_store.Data.Settings.DeadlinePos.Visible) _deadlineWin.Show();

            // Listen to real-time Windows theme switches for "System" mode
            SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;

            InitTrayIcon();

            _midnightTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(60) };
            _midnightTimer.Tick += (s, e) =>
            {
                _calendarWin.CheckMidnightRollover();
                _deadlineWin.CheckMidnightRollover();
            };
            _midnightTimer.Start();
        }

        private static bool ResolveIsLight(string mode)
        {
            if (mode == "Light") return true;
            if (mode == "System") return Win32Interop.IsSystemLightTheme();
            return false;
        }

        private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (_store == null || _store.Data.Settings.ThemeMode != "System") return;
            Dispatcher.BeginInvoke(new Action(() =>
            {
                bool shouldBeLight = Win32Interop.IsSystemLightTheme();
                if (shouldBeLight != _lastAppliedLight)
                {
                    ApplyTheme("System", false);
                }
            }));
        }

        private void ApplyTheme(string mode, bool save)
        {
            if (mode != "Dark" && mode != "Light" && mode != "System") mode = "Dark";
            _store.Data.Settings.ThemeMode = mode;
            if (save) _store.Save();

            bool isLight = ResolveIsLight(mode);
            _lastAppliedLight = isLight;
            GlassTheme.ApplyPalette(isLight);

            foreach (FloatingGlassWindow w in _allWidgets)
            {
                w.RefreshTheme();
            }
        }

        private List<Rect> GetOtherCardRects(FloatingGlassWindow current)
        {
            List<Rect> rects = new List<Rect>();
            foreach (FloatingGlassWindow w in _allWidgets)
            {
                if (w != current && w.IsVisible)
                {
                    rects.Add(w.GetCardRect());
                }
            }
            return rects;
        }

        private void ApplyDefaultOrSavedPositions(bool forceReset)
        {
            Rect work = SystemParameters.WorkArea;
            const double cardGap = SnapEngine.WidgetGap;
            const double margin = SnapEngine.EdgeMargin;
            const double shadowMargin = SnapEngine.ShadowMargin;

            // Right column: Quick Notes -> To-Do List -> Calendar
            double notesLeft = work.Right - margin - _notesWin.CardWidthPx - shadowMargin;
            double notesTop = work.Top + margin - shadowMargin;

            double todoLeft = work.Right - margin - _todoWin.CardWidthPx - shadowMargin;
            double todoTop = notesTop + _notesWin.CardHeightPx + cardGap;

            double calLeft = work.Right - margin - _calendarWin.CardWidthPx - shadowMargin;
            double calTop = todoTop + _todoWin.CardHeightPx + cardGap;

            // Companion left column: Deadlines -> Pomodoro
            double rightColMinLeft = Math.Min(notesLeft, Math.Min(todoLeft, calLeft));
            double deadlineLeft = rightColMinLeft - cardGap - _deadlineWin.CardWidthPx;
            double deadlineTop = notesTop;

            double pomoLeft = rightColMinLeft - cardGap - _pomodoroWin.CardWidthPx;
            double pomoTop = deadlineTop + _deadlineWin.CardHeightPx + cardGap;

            // Keep all 5 widgets cleanly inside WorkArea on smaller screens
            if (calTop + _calendarWin.CardHeightPx + shadowMargin > work.Bottom - margin)
            {
                calLeft = rightColMinLeft - cardGap - _calendarWin.CardWidthPx;
                calTop = notesTop;
                deadlineLeft = calLeft;
                deadlineTop = calTop + _calendarWin.CardHeightPx + cardGap;
                pomoLeft = calLeft;
                pomoTop = deadlineTop + _deadlineWin.CardHeightPx + cardGap;
            }

            if (forceReset)
            {
                _notesWin.SetPosition(notesLeft, notesTop, false);
                _todoWin.SetPosition(todoLeft, todoTop, false);
                _calendarWin.SetPosition(calLeft, calTop, false);
                _deadlineWin.SetPosition(deadlineLeft, deadlineTop, false);
                _pomodoroWin.SetPosition(pomoLeft, pomoTop, false);
                _store.Save();
            }
            else
            {
                _notesWin.ApplySavedOrDefaultPosition(notesLeft, notesTop);
                _todoWin.ApplySavedOrDefaultPosition(todoLeft, todoTop);
                _calendarWin.ApplySavedOrDefaultPosition(calLeft, calTop);
                _deadlineWin.ApplySavedOrDefaultPosition(deadlineLeft, deadlineTop);
                _pomodoroWin.ApplySavedOrDefaultPosition(pomoLeft, pomoTop);
            }
        }

        private ContextMenu BuildSharedContextMenu()
        {
            ContextMenu cm = new ContextMenu();

            MenuItem widgetsMenu = new MenuItem { Header = "Widgets" };
            widgetsMenu.Items.Add(MakeMenuItem("To-Do List", _todoWin.IsVisible, () => ToggleWidget(_todoWin, _store.Data.Settings.TodoPos)));
            widgetsMenu.Items.Add(MakeMenuItem("Calendar", _calendarWin.IsVisible, () => ToggleWidget(_calendarWin, _store.Data.Settings.CalendarPos)));
            widgetsMenu.Items.Add(MakeMenuItem("Pomodoro", _pomodoroWin.IsVisible, () => ToggleWidget(_pomodoroWin, _store.Data.Settings.PomodoroPos)));
            widgetsMenu.Items.Add(MakeMenuItem("Quick Notes", _notesWin.IsVisible, () => ToggleWidget(_notesWin, _store.Data.Settings.NotesPos)));
            widgetsMenu.Items.Add(MakeMenuItem("Deadlines", _deadlineWin.IsVisible, () => ToggleWidget(_deadlineWin, _store.Data.Settings.DeadlinePos)));
            cm.Items.Add(widgetsMenu);

            string curTheme = _store.Data.Settings.ThemeMode ?? "Dark";
            MenuItem themeMenu = new MenuItem { Header = "Theme" };
            themeMenu.Items.Add(MakeMenuItem("Light", curTheme == "Light", () => ApplyTheme("Light", true)));
            themeMenu.Items.Add(MakeMenuItem("Dark", curTheme == "Dark", () => ApplyTheme("Dark", true)));
            themeMenu.Items.Add(MakeMenuItem("System", curTheme == "System", () => ApplyTheme("System", true)));
            cm.Items.Add(themeMenu);

            cm.Items.Add(new Separator());
            cm.Items.Add(MakeMenuItem("Reset Positions", false, () =>
            {
                ShowAllWidgets();
                ApplyDefaultOrSavedPositions(true);
            }));
            cm.Items.Add(MakeMenuItem("Reset Ukuran Default", false, () =>
            {
                foreach (FloatingGlassWindow w in _allWidgets) w.ResetSizeToDefault(false);
                ApplyDefaultOrSavedPositions(true);
            }));
            cm.Items.Add(MakeMenuItem("Ke Hari Ini (Kalender)", false, () => _calendarWin.JumpToToday()));
            cm.Items.Add(new Separator());

            bool startup = Win32Interop.IsStartupEnabled();
            cm.Items.Add(MakeMenuItem("Jalankan saat Windows Startup", startup, () => Win32Interop.SetStartupEnabled(!startup)));
            cm.Items.Add(MakeMenuItem("Kunci Posisi Widget", _store.Data.Settings.Locked, () =>
            {
                _store.Data.Settings.Locked = !_store.Data.Settings.Locked;
                _store.Save();
            }));

            cm.Items.Add(MakeMenuItem("Always on Top", _store.Data.Settings.AlwaysOnTop, () =>
            {
                _store.Data.Settings.AlwaysOnTop = !_store.Data.Settings.AlwaysOnTop;
                if (_store.Data.Settings.AlwaysOnTop) _store.Data.Settings.DesktopLayer = false;
                ApplyZOrderAll();
                _store.Save();
            }));

            cm.Items.Add(MakeMenuItem("Desktop Mode (di belakang jendela)", _store.Data.Settings.DesktopLayer, () =>
            {
                _store.Data.Settings.DesktopLayer = !_store.Data.Settings.DesktopLayer;
                if (_store.Data.Settings.DesktopLayer) _store.Data.Settings.AlwaysOnTop = false;
                ApplyZOrderAll();
                _store.Save();
            }));

            MenuItem opacityMenu = new MenuItem { Header = "Transparansi Glass" };
            opacityMenu.Items.Add(MakeMenuItem("Lebih Bening (50%)", Math.Abs(_store.Data.Settings.GlassOpacity - 0.50) < 0.05, () => SetOpacityAll(0.50)));
            opacityMenu.Items.Add(MakeMenuItem("Sonoma Standar (65%)", Math.Abs(_store.Data.Settings.GlassOpacity - 0.65) < 0.05, () => SetOpacityAll(0.65)));
            opacityMenu.Items.Add(MakeMenuItem("Lebih Pekat (78%)", Math.Abs(_store.Data.Settings.GlassOpacity - 0.78) < 0.05, () => SetOpacityAll(0.78)));
            cm.Items.Add(opacityMenu);

            cm.Items.Add(new Separator());
            cm.Items.Add(MakeMenuItem("Buka Folder Data", false, OpenDataFolder));
            cm.Items.Add(MakeMenuItem("Quit / Exit", false, ExitAll));
            return cm;
        }

        private void ToggleWidget(FloatingGlassWindow win, WindowPosition pos)
        {
            if (win.IsVisible)
            {
                win.Hide();
                pos.Visible = false;
            }
            else
            {
                win.Show();
                win.ApplyZOrder();
                pos.Visible = true;
            }
            _store.Save();
        }

        private void ShowAllWidgets()
        {
            _store.Data.Settings.CalendarPos.Visible = true;
            _store.Data.Settings.TodoPos.Visible = true;
            _store.Data.Settings.NotesPos.Visible = true;
            _store.Data.Settings.PomodoroPos.Visible = true;
            _store.Data.Settings.DeadlinePos.Visible = true;
            foreach (FloatingGlassWindow w in _allWidgets)
            {
                if (!w.IsVisible) w.Show();
            }
            ApplyZOrderAll();
            _store.Save();
        }

        private void ToggleAllVisibility()
        {
            bool anyVisible = false;
            foreach (FloatingGlassWindow w in _allWidgets)
            {
                if (w.IsVisible) { anyVisible = true; break; }
            }
            if (anyVisible)
            {
                foreach (FloatingGlassWindow w in _allWidgets) w.Hide();
            }
            else
            {
                ShowAllWidgets();
            }
        }

        private void SetOpacityAll(double opacity)
        {
            _store.Data.Settings.GlassOpacity = opacity;
            foreach (FloatingGlassWindow w in _allWidgets) w.ApplyOpacity(opacity);
            _store.Save();
        }

        private void ApplyZOrderAll()
        {
            foreach (FloatingGlassWindow w in _allWidgets) w.ApplyZOrder();
        }

        private void InitTrayIcon()
        {
            _trayIcon = new Forms.NotifyIcon
            {
                Text = "WidgeThink (5 Widgets)",
                Icon = CreateTrayIcon(),
                Visible = true
            };

            Forms.ContextMenuStrip menu = new Forms.ContextMenuStrip();

            // Submenu: Widgets (independent checklist toggle)
            Forms.ToolStripMenuItem widgetsRoot = new Forms.ToolStripMenuItem("Widgets");
            Forms.ToolStripMenuItem wTodo = MakeTrayToggle("To-Do List", () => ToggleWidget(_todoWin, _store.Data.Settings.TodoPos));
            Forms.ToolStripMenuItem wCal = MakeTrayToggle("Calendar", () => ToggleWidget(_calendarWin, _store.Data.Settings.CalendarPos));
            Forms.ToolStripMenuItem wPomo = MakeTrayToggle("Pomodoro", () => ToggleWidget(_pomodoroWin, _store.Data.Settings.PomodoroPos));
            Forms.ToolStripMenuItem wNotes = MakeTrayToggle("Quick Notes", () => ToggleWidget(_notesWin, _store.Data.Settings.NotesPos));
            Forms.ToolStripMenuItem wDeadline = MakeTrayToggle("Deadlines", () => ToggleWidget(_deadlineWin, _store.Data.Settings.DeadlinePos));
            widgetsRoot.DropDownItems.AddRange(new Forms.ToolStripItem[] { wTodo, wCal, wPomo, wNotes, wDeadline });
            menu.Items.Add(widgetsRoot);

            // Submenu: Theme (Light / Dark / System)
            Forms.ToolStripMenuItem themeRoot = new Forms.ToolStripMenuItem("Theme");
            Forms.ToolStripMenuItem tLight = MakeTrayToggle("Light", () => ApplyTheme("Light", true));
            Forms.ToolStripMenuItem tDark = MakeTrayToggle("Dark", () => ApplyTheme("Dark", true));
            Forms.ToolStripMenuItem tSystem = MakeTrayToggle("System", () => ApplyTheme("System", true));
            themeRoot.DropDownItems.AddRange(new Forms.ToolStripItem[] { tLight, tDark, tSystem });
            menu.Items.Add(themeRoot);

            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add("Show / Hide All", null, (s, e) => ToggleAllVisibility());
            menu.Items.Add("Reset Positions", null, (s, e) => { ShowAllWidgets(); ApplyDefaultOrSavedPositions(true); });
            menu.Items.Add("Reset Sizes", null, (s, e) =>
            {
                foreach (FloatingGlassWindow w in _allWidgets) w.ResetSizeToDefault(false);
                ApplyDefaultOrSavedPositions(true);
            });
            menu.Items.Add(new Forms.ToolStripSeparator());

            Forms.ToolStripMenuItem startupItem = MakeTrayToggle("Run on Windows Startup", () =>
            {
                Win32Interop.SetStartupEnabled(!Win32Interop.IsStartupEnabled());
            });
            menu.Items.Add(startupItem);
            menu.Items.Add("Open Data Folder", null, (s, e) => OpenDataFolder());
            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add("Quit / Exit", null, (s, e) => ExitAll());

            // Refresh checkmarks every time tray menu opens so state is always accurate
            menu.Opening += (s, e) =>
            {
                wTodo.Checked = _todoWin.IsVisible;
                wCal.Checked = _calendarWin.IsVisible;
                wPomo.Checked = _pomodoroWin.IsVisible;
                wNotes.Checked = _notesWin.IsVisible;
                wDeadline.Checked = _deadlineWin.IsVisible;

                string curTheme = _store.Data.Settings.ThemeMode ?? "Dark";
                tLight.Checked = (curTheme == "Light");
                tDark.Checked = (curTheme == "Dark");
                tSystem.Checked = (curTheme == "System");

                startupItem.Checked = Win32Interop.IsStartupEnabled();
            };

            _trayIcon.ContextMenuStrip = menu;
            _trayIcon.MouseClick += (s, e) =>
            {
                if (e.Button == Forms.MouseButtons.Left) ToggleAllVisibility();
            };
        }

        private static Forms.ToolStripMenuItem MakeTrayToggle(string text, Action onClick)
        {
            Forms.ToolStripMenuItem item = new Forms.ToolStripMenuItem(text);
            item.Click += (s, e) => onClick();
            return item;
        }

        private static System.Drawing.Icon CreateTrayIcon()
        {
            try
            {
                string icoPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "widgethink.ico");
                if (System.IO.File.Exists(icoPath))
                {
                    return new System.Drawing.Icon(icoPath, 16, 16);
                }

                string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                System.Drawing.Icon extracted = System.Drawing.Icon.ExtractAssociatedIcon(exePath);
                if (extracted != null) return extracted;
            }
            catch { }

            using (Bitmap bmp = new Bitmap(16, 16))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (SolidBrush bg = new SolidBrush(Color.FromArgb(240, 24, 28, 32)))
                {
                    g.FillEllipse(bg, 1, 1, 14, 14);
                }
                using (Pen border = new Pen(Color.FromArgb(190, 245, 198, 76), 1.4f))
                {
                    g.DrawEllipse(border, 1, 1, 14, 14);
                }
                using (SolidBrush dot = new SolidBrush(Color.FromArgb(255, 236, 92, 88)))
                {
                    g.FillEllipse(dot, 5, 5, 6, 6);
                }
                IntPtr hIcon = bmp.GetHicon();
                return (System.Drawing.Icon)System.Drawing.Icon.FromHandle(hIcon).Clone();
            }
        }

        private static MenuItem MakeMenuItem(string header, bool isChecked, Action onClick)
        {
            MenuItem mi = new MenuItem { Header = header, IsChecked = isChecked };
            mi.Click += (s, e) => onClick();
            return mi;
        }

        private void OpenDataFolder()
        {
            try { Process.Start("explorer.exe", _store.DataDirectory); } catch { }
        }

        private void ExitAll()
        {
            try
            {
                SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
                _notesWin.SaveImmediate();
                _store.Save();
            }
            catch { }

            if (_snapOverlay != null)
            {
                _snapOverlay.Close();
                _snapOverlay = null;
            }
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
                _trayIcon = null;
            }
            Shutdown();
        }
    }
}
