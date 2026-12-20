using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using WpfPath = System.Windows.Shapes.Path;

namespace DesktopWidget
{
    public class PomodoroWidgetWindow : FloatingGlassWindow
    {
        public const double CardWidth = 248;
        public const double CardHeight = 160;

        private const double RingSize = 94;
        private const double RingStroke = 5.5;

        private DispatcherTimer _timer;
        private int _totalSeconds;
        private int _remainingSeconds;
        private bool _isRunning;

        private WpfPath _progressArc;
        private TextBlock _timeText;
        private TextBlock _modeText;
        private Button _playPauseBtn;
        private TextBlock _playPauseGlyph;
        private Button _soundBtn;
        private StackPanel _presetPanel;
        private Border _customPanel;
        private TextBox _customInput;

        private static readonly SolidColorBrush ColorFocus = GlassTheme.Brush(255, 69, 58);   // #FF453A
        private static readonly SolidColorBrush ColorShort = GlassTheme.Brush(50, 215, 75);   // #32D74B
        private static readonly SolidColorBrush ColorLong = GlassTheme.Brush(106, 176, 255);  // #6AB0FF
        private static readonly SolidColorBrush ColorCustom = GlassTheme.Brush(154, 128, 255);// #9A80FF

        public PomodoroWidgetWindow(DataStore store, Func<ContextMenu> contextMenuFactory)
            : base(store, store.Data.Settings.PomodoroPos, CardWidth, CardHeight, 224, 144, 400, 288, new Thickness(14, 12, 14, 12), contextMenuFactory)
        {
            Title = "WidgeThink — Pomodoro";

            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += OnTimerTick;

            BuildUI();
            LoadMode(Store.Data.Pomodoro.ActiveMode ?? "focus", false);
        }

        public override void RefreshTheme()
        {
            base.RefreshTheme();
            bool wasRunning = _isRunning;
            int savedRem = _remainingSeconds;
            int savedTot = _totalSeconds;
            BuildUI();
            _totalSeconds = savedTot;
            _remainingSeconds = savedRem;
            _isRunning = wasRunning;
            string mode = Store.Data.Pomodoro.ActiveMode ?? "focus";
            SolidColorBrush brush = GetModeBrush(mode);
            _progressArc.Stroke = brush;
            _playPauseBtn.Template = MakeCircleTemplate(brush);
            _modeText.Text = mode == "short" ? "BREAK" : mode == "long" ? "LONG" : mode == "custom" ? "CUSTOM" : "FOCUS";
            _playPauseGlyph.Text = _isRunning ? "❚❚" : "▶";
            _playPauseGlyph.Margin = _isRunning ? new Thickness(0) : new Thickness(2, 0, 0, 0);
            RenderPresets();
            UpdateDisplay();
        }

        private void BuildUI()
        {
            Grid root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Ring + Controls
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Custom input (collapsible)

            // Header (Draggable)
            Grid header = new Grid
            {
                Background = Brushes.Transparent,
                Cursor = Cursors.SizeAll,
                Margin = new Thickness(0, 0, 0, 6)
            };
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            AttachDragHandler(header);

            StackPanel titleRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            titleRow.Children.Add(new Ellipse
            {
                Width = 7,
                Height = 7,
                Fill = ColorFocus,
                Margin = new Thickness(0, 0, 7, 0),
                VerticalAlignment = VerticalAlignment.Center
            });
            titleRow.Children.Add(GlassTheme.CreateWidgetLabel("Pomodoro", ColorFocus));
            Grid.SetColumn(titleRow, 0);
            header.Children.Add(titleRow);

            _soundBtn = GlassTheme.CreateIconButton(Store.Data.Pomodoro.SoundEnabled ? "♪" : "✕", "Bunyi notifikasi", 11.5, 19);
            _soundBtn.Cursor = Cursors.Arrow;
            _soundBtn.Foreground = Store.Data.Pomodoro.SoundEnabled ? GlassTheme.TextSecondary : GlassTheme.TextDim;
            _soundBtn.Click += (s, e) =>
            {
                Store.Data.Pomodoro.SoundEnabled = !Store.Data.Pomodoro.SoundEnabled;
                _soundBtn.Content = new TextBlock
                {
                    Text = Store.Data.Pomodoro.SoundEnabled ? "♪" : "✕",
                    FontSize = 11.5,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                _soundBtn.Foreground = Store.Data.Pomodoro.SoundEnabled ? GlassTheme.TextSecondary : GlassTheme.TextDim;
                Store.Save();
            };
            Grid.SetColumn(_soundBtn, 1);
            header.Children.Add(_soundBtn);

            Grid.SetRow(header, 0);
            root.Children.Add(header);

            // Middle: Ring left + Presets/Controls right
            Grid body = new Grid { VerticalAlignment = VerticalAlignment.Center };
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(RingSize + 8) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Circular Progress Ring (Apple Watch style)
            Grid ringHost = new Grid
            {
                Width = RingSize,
                Height = RingSize,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };

            Ellipse track = new Ellipse
            {
                Width = RingSize - RingStroke,
                Height = RingSize - RingStroke,
                Stroke = GlassTheme.RingTrack,
                StrokeThickness = RingStroke,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            ringHost.Children.Add(track);

            _progressArc = new WpfPath
            {
                Stroke = ColorFocus,
                StrokeThickness = RingStroke,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top
            };
            ringHost.Children.Add(_progressArc);

            StackPanel centerLabel = new StackPanel
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            _timeText = new TextBlock
            {
                Text = "25:00",
                FontSize = 21,
                FontWeight = FontWeights.SemiBold,
                Foreground = GlassTheme.TextPrimary,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            _modeText = new TextBlock
            {
                Text = "FOCUS",
                FontSize = 8.5,
                FontWeight = FontWeights.Bold,
                Foreground = GlassTheme.TextMuted,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 1, 0, 0)
            };
            centerLabel.Children.Add(_timeText);
            centerLabel.Children.Add(_modeText);
            ringHost.Children.Add(centerLabel);

            Grid.SetColumn(ringHost, 0);
            body.Children.Add(ringHost);

            // Right Controls Column
            StackPanel controls = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(8, 0, 0, 0)
            };

            _presetPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 0, 0, 10)
            };
            controls.Children.Add(_presetPanel);

            StackPanel btnRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };

            _playPauseGlyph = new TextBlock
            {
                Text = "▶",
                FontSize = 12,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(2, 0, 0, 0)
            };
            _playPauseBtn = new Button
            {
                Width = 36,
                Height = 36,
                Cursor = Cursors.Hand,
                ToolTip = "Mulai / Jeda",
                Content = _playPauseGlyph,
                Template = MakeCircleTemplate(ColorFocus)
            };
            _playPauseBtn.Click += (s, e) => TogglePlayPause();
            btnRow.Children.Add(_playPauseBtn);

            Button resetBtn = GlassTheme.CreateIconButton("↺", "Reset timer", 15, 30);
            resetBtn.Margin = new Thickness(8, 0, 0, 0);
            resetBtn.Foreground = GlassTheme.TextSecondary;
            resetBtn.Click += (s, e) => ResetTimer();
            btnRow.Children.Add(resetBtn);

            Button customBtn = GlassTheme.CreateIconButton("⋯", "Atur menit custom", 13, 26);
            customBtn.Margin = new Thickness(4, 0, 0, 0);
            customBtn.Foreground = GlassTheme.TextMuted;
            customBtn.Click += (s, e) =>
            {
                bool show = _customPanel.Visibility != Visibility.Visible;
                _customPanel.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
                if (show)
                {
                    _customInput.Text = Store.Data.Pomodoro.CustomMinutes.ToString();
                    _customInput.Focus();
                    _customInput.SelectAll();
                }
            };
            btnRow.Children.Add(customBtn);

            controls.Children.Add(btnRow);
            Grid.SetColumn(controls, 1);
            body.Children.Add(controls);

            Grid.SetRow(body, 1);
            root.Children.Add(body);

            // Collapsible Custom Duration Panel
            _customPanel = new Border
            {
                Visibility = Visibility.Collapsed,
                Margin = new Thickness(0, 4, 0, 2),
                Background = GlassTheme.CardRowBg,
                BorderBrush = GlassTheme.BorderOuter,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(6, 3.5, 6, 3.5)
            };
            Grid cg = new Grid();
            cg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            cg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            cg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            cg.Children.Add(new TextBlock
            {
                Text = "Menit:",
                FontSize = 10,
                Foreground = GlassTheme.TextMuted,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 5, 0)
            });

            _customInput = GlassTheme.CreateInputBox("Masukkan menit (1–120)", 10.5);
            _customInput.Padding = new Thickness(5, 2, 5, 2);
            _customInput.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter) { ApplyCustomMinutes(); e.Handled = true; }
                else if (e.Key == Key.Escape) { _customPanel.Visibility = Visibility.Collapsed; e.Handled = true; }
            };
            Grid.SetColumn(_customInput, 1);
            cg.Children.Add(_customInput);

            Button applyBtn = new Button
            {
                Content = "Set",
                FontSize = 9.8,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                Background = ColorCustom,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(8, 2, 8, 2),
                Margin = new Thickness(5, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            applyBtn.Click += (s, e) => ApplyCustomMinutes();
            Grid.SetColumn(applyBtn, 2);
            cg.Children.Add(applyBtn);
            _customPanel.Child = cg;

            Grid.SetRow(_customPanel, 2);
            root.Children.Add(_customPanel);

            GlassCard.Child = root;
        }

        private void RenderPresets()
        {
            _presetPanel.Children.Clear();
            AddPresetPill("25m", "focus");
            AddPresetPill("5m", "short");
            AddPresetPill("15m", "long");
        }

        private void AddPresetPill(string label, string mode)
        {
            bool active = (Store.Data.Pomodoro.ActiveMode == mode);
            SolidColorBrush c = GetModeBrush(mode);

            Border pill = new Border
            {
                CornerRadius = new CornerRadius(7),
                Padding = new Thickness(6.5, 2.5, 6.5, 2.5),
                Margin = new Thickness(0, 0, 4, 0),
                Cursor = Cursors.Hand,
                Background = active ? GlassTheme.PillActiveBg : GlassTheme.PillBg,
                BorderBrush = active ? c : Brushes.Transparent,
                BorderThickness = new Thickness(1),
                Child = new TextBlock
                {
                    Text = label,
                    FontSize = 9.8,
                    FontWeight = active ? FontWeights.SemiBold : FontWeights.Normal,
                    Foreground = active ? GlassTheme.TextPrimary : GlassTheme.TextMuted
                }
            };
            pill.MouseLeftButtonDown += (s, e) =>
            {
                LoadMode(mode, true);
                e.Handled = true;
            };
            _presetPanel.Children.Add(pill);
        }

        private void ApplyCustomMinutes()
        {
            int mins;
            if (int.TryParse(_customInput.Text.Trim(), out mins) && mins >= 1 && mins <= 120)
            {
                Store.Data.Pomodoro.CustomMinutes = mins;
                _customPanel.Visibility = Visibility.Collapsed;
                LoadMode("custom", true);
            }
        }

        private void LoadMode(string mode, bool save)
        {
            _timer.Stop();
            _isRunning = false;
            Store.Data.Pomodoro.ActiveMode = mode;

            int mins = Store.Data.Pomodoro.FocusMinutes;
            if (mode == "short") mins = Store.Data.Pomodoro.ShortBreakMinutes;
            else if (mode == "long") mins = Store.Data.Pomodoro.LongBreakMinutes;
            else if (mode == "custom") mins = Store.Data.Pomodoro.CustomMinutes;

            _totalSeconds = Math.Max(60, mins * 60);
            _remainingSeconds = _totalSeconds;

            SolidColorBrush brush = GetModeBrush(mode);
            _progressArc.Stroke = brush;
            _playPauseBtn.Template = MakeCircleTemplate(brush);
            _modeText.Text = mode == "short" ? "BREAK" : mode == "long" ? "LONG" : mode == "custom" ? "CUSTOM" : "FOCUS";
            _playPauseGlyph.Text = "▶";
            _playPauseGlyph.Margin = new Thickness(2, 0, 0, 0);

            RenderPresets();
            UpdateDisplay();
            if (save) Store.Save();
        }

        private void TogglePlayPause()
        {
            if (_isRunning)
            {
                _timer.Stop();
                _isRunning = false;
                _playPauseGlyph.Text = "▶";
                _playPauseGlyph.Margin = new Thickness(2, 0, 0, 0);
            }
            else
            {
                if (_remainingSeconds <= 0) _remainingSeconds = _totalSeconds;
                _timer.Start();
                _isRunning = true;
                _playPauseGlyph.Text = "❚❚";
                _playPauseGlyph.Margin = new Thickness(0, 0, 0, 0);
            }
        }

        private void ResetTimer()
        {
            _timer.Stop();
            _isRunning = false;
            _remainingSeconds = _totalSeconds;
            _playPauseGlyph.Text = "▶";
            _playPauseGlyph.Margin = new Thickness(2, 0, 0, 0);
            UpdateDisplay();
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            if (_remainingSeconds > 0)
            {
                _remainingSeconds--;
                UpdateDisplay();
            }

            if (_remainingSeconds <= 0)
            {
                _timer.Stop();
                _isRunning = false;
                _playPauseGlyph.Text = "▶";
                _playPauseGlyph.Margin = new Thickness(2, 0, 0, 0);
                if (Store.Data.Pomodoro.SoundEnabled)
                {
                    PlayGentleChime();
                }
            }
        }

        private void UpdateDisplay()
        {
            int mm = _remainingSeconds / 60;
            int ss = _remainingSeconds % 60;
            _timeText.Text = string.Format("{0:00}:{1:00}", mm, ss);

            double progress = _totalSeconds > 0 ? (double)_remainingSeconds / _totalSeconds : 0.0;
            UpdateProgressArc(progress);
        }

        private void UpdateProgressArc(double fraction)
        {
            fraction = Math.Max(0.0, Math.Min(1.0, fraction));
            if (fraction <= 0.001)
            {
                _progressArc.Data = Geometry.Empty;
                return;
            }
            if (fraction >= 0.999) fraction = 0.999;

            double r = (RingSize - RingStroke) / 2.0;
            double cx = RingSize / 2.0;
            double cy = RingSize / 2.0;

            double startAngle = -Math.PI / 2.0;
            double endAngle = startAngle + fraction * 2.0 * Math.PI;

            Point startPt = new Point(cx + r * Math.Cos(startAngle), cy + r * Math.Sin(startAngle));
            Point endPt = new Point(cx + r * Math.Cos(endAngle), cy + r * Math.Sin(endAngle));

            ArcSegment arc = new ArcSegment
            {
                Point = endPt,
                Size = new Size(r, r),
                IsLargeArc = fraction > 0.5,
                SweepDirection = SweepDirection.Clockwise
            };

            PathFigure fig = new PathFigure { StartPoint = startPt, IsClosed = false };
            fig.Segments.Add(arc);

            PathGeometry geom = new PathGeometry();
            geom.Figures.Add(fig);
            _progressArc.Data = geom;
        }

        private static SolidColorBrush GetModeBrush(string mode)
        {
            if (mode == "short") return ColorShort;
            if (mode == "long") return ColorLong;
            if (mode == "custom") return ColorCustom;
            return ColorFocus;
        }

        private static ControlTemplate MakeCircleTemplate(Brush fill)
        {
            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory bd = new FrameworkElementFactory(typeof(Border));
            bd.SetValue(Border.BackgroundProperty, fill);
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(18));

            FrameworkElementFactory cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;
            return tpl;
        }

        private static void PlayGentleChime()
        {
            // Synthesize a soft double harmonic chime in-memory (no external MP3 required)
            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    const int sampleRate = 22050;
                    const double duration = 0.72;
                    int numSamples = (int)(sampleRate * duration);
                    byte[] wav = new byte[44 + numSamples * 2];

                    using (MemoryStream ms = new MemoryStream(wav))
                    using (BinaryWriter bw = new BinaryWriter(ms))
                    {
                        // Standard RIFF/WAVE header (16-bit mono PCM)
                        bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                        bw.Write(36 + numSamples * 2);
                        bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
                        bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
                        bw.Write(16);
                        bw.Write((short)1);
                        bw.Write((short)1);
                        bw.Write(sampleRate);
                        bw.Write(sampleRate * 2);
                        bw.Write((short)2);
                        bw.Write((short)16);
                        bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                        bw.Write(numSamples * 2);

                        for (int i = 0; i < numSamples; i++)
                        {
                            double t = (double)i / sampleRate;
                            double s1 = Math.Sin(2.0 * Math.PI * 587.33 * t) * Math.Exp(-6.0 * t); // D5 soft bell
                            double s2 = (t > 0.22) ? Math.Sin(2.0 * Math.PI * 880.0 * (t - 0.22)) * Math.Exp(-5.5 * (t - 0.22)) : 0.0; // A5 echo
                            double sample = (s1 * 0.22 + s2 * 0.18);
                            short pcm = (short)Math.Max(-32767, Math.Min(32767, sample * 32767));
                            bw.Write(pcm);
                        }
                    }

                    using (MemoryStream playStream = new MemoryStream(wav))
                    using (SoundPlayer player = new SoundPlayer(playStream))
                    {
                        player.PlaySync();
                    }
                }
                catch { }
            });
        }
    }
}
