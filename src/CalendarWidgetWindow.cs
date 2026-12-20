using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace DesktopWidget
{
    public class CalendarWidgetWindow : FloatingGlassWindow
    {
        public const double CardWidth = 348;
        public const double CardHeight = 256;

        private DateTime _viewMonth;
        private DateTime _selectedDate;
        private DateTime _lastToday;
        private EventItem _editingEvent;

        private TextBlock _monthText;
        private TextBlock _yearText;
        private UniformGrid _calendarGrid;
        private TextBlock _agendaDateText;
        private StackPanel _agendaList;
        private Border _formPanel;
        private TextBox _timeInput;
        private TextBox _titleInput;
        private Button _saveBtn;

        public CalendarWidgetWindow(DataStore store, Func<ContextMenu> contextMenuFactory)
            : base(store, store.Data.Settings.CalendarPos, CardWidth, CardHeight, 312, 224, 580, 440, new Thickness(14, 13, 14, 12), contextMenuFactory)
        {
            Title = "WidgeThink — Calendar";
            _lastToday = DateTime.Today;
            _selectedDate = DateTime.Today;
            _viewMonth = new DateTime(_selectedDate.Year, _selectedDate.Month, 1);

            BuildUI();
            RenderCalendar();
            RenderAgenda();
        }

        public void CheckMidnightRollover()
        {
            if (DateTime.Today != _lastToday)
            {
                DateTime old = _lastToday;
                _lastToday = DateTime.Today;
                if (_selectedDate == old)
                {
                    _selectedDate = _lastToday;
                    _viewMonth = new DateTime(_selectedDate.Year, _selectedDate.Month, 1);
                }
                RenderCalendar();
                RenderAgenda();
            }
        }

        public void JumpToToday()
        {
            _selectedDate = DateTime.Today;
            _viewMonth = new DateTime(_selectedDate.Year, _selectedDate.Month, 1);
            RenderCalendar();
            RenderAgenda();
        }

        public override void RefreshTheme()
        {
            base.RefreshTheme();
            BuildUI();
            RenderCalendar();
            RenderAgenda();
        }

        private void BuildUI()
        {
            Grid root = new Grid();
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(168) }); // Calendar left
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1) });   // Divider
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Agenda right

            // LEFT: Monthly Calendar
            Grid left = new Grid { Margin = new Thickness(0, 0, 10, 0) };
            left.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            left.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            left.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // Header (Draggable)
            Grid calHeader = new Grid
            {
                Background = Brushes.Transparent,
                Margin = new Thickness(2, 0, 0, 8),
                Cursor = Cursors.SizeAll
            };
            calHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            calHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            AttachDragHandler(calHeader);
            calHeader.MouseLeftButtonDown += (s, e) => { if (e.ClickCount == 2) JumpToToday(); };

            StackPanel monthRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            _monthText = new TextBlock
            {
                FontSize = 11.2,
                FontWeight = FontWeights.Bold,
                Foreground = GlassTheme.AccentCoral,
                Margin = new Thickness(0, 0, 5, 0)
            };
            _yearText = new TextBlock
            {
                FontSize = 10.8,
                FontWeight = FontWeights.Medium,
                Foreground = GlassTheme.TextMuted
            };
            monthRow.Children.Add(_monthText);
            monthRow.Children.Add(_yearText);
            Grid.SetColumn(monthRow, 0);
            calHeader.Children.Add(monthRow);

            StackPanel nav = new StackPanel { Orientation = Orientation.Horizontal, Cursor = Cursors.Arrow };
            Button prev = GlassTheme.CreateIconButton("‹", "Bulan sebelumnya", 14, 19);
            prev.Click += (s, e) => { _viewMonth = _viewMonth.AddMonths(-1); RenderCalendar(); };
            Button next = GlassTheme.CreateIconButton("›", "Bulan berikutnya", 14, 19);
            next.Click += (s, e) => { _viewMonth = _viewMonth.AddMonths(1); RenderCalendar(); };
            nav.Children.Add(prev);
            nav.Children.Add(next);
            Grid.SetColumn(nav, 1);
            calHeader.Children.Add(nav);
            Grid.SetRow(calHeader, 0);
            left.Children.Add(calHeader);

            // Day labels
            UniformGrid dayNames = new UniformGrid { Columns = 7, Margin = new Thickness(0, 0, 0, 4) };
            string[] labels = { "S", "M", "T", "W", "T", "F", "S" };
            for (int i = 0; i < labels.Length; i++)
            {
                dayNames.Children.Add(new TextBlock
                {
                    Text = labels[i],
                    FontSize = 9.5,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = (i == 0 || i == 6) ? GlassTheme.TextDim : GlassTheme.TextMuted,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
            }
            Grid.SetRow(dayNames, 1);
            left.Children.Add(dayNames);

            _calendarGrid = new UniformGrid { Columns = 7, Rows = 6 };
            Grid.SetRow(_calendarGrid, 2);
            left.Children.Add(_calendarGrid);

            Grid.SetColumn(left, 0);
            root.Children.Add(left);

            // Divider
            Border div = new Border
            {
                Background = GlassTheme.Divider,
                Margin = new Thickness(0, 2, 0, 2)
            };
            Grid.SetColumn(div, 1);
            root.Children.Add(div);

            // RIGHT: Selected Date Agenda / Events
            Grid right = new Grid { Margin = new Thickness(11, 0, 0, 0) };
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // Draggable Agenda header
            Grid agendaHeader = new Grid
            {
                Background = Brushes.Transparent,
                Cursor = Cursors.SizeAll,
                Margin = new Thickness(0, 0, 0, 2)
            };
            agendaHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            agendaHeader.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            AttachDragHandler(agendaHeader);

            TextBlock agendaLabel = GlassTheme.CreateWidgetLabel("Agenda", GlassTheme.TextMuted);
            agendaLabel.FontSize = 9.5;
            Grid.SetColumn(agendaLabel, 0);
            agendaHeader.Children.Add(agendaLabel);

            Button addBtn = GlassTheme.CreateAccentCircleButton("+", "Tambah event/reminder", GlassTheme.AccentCoral, GlassTheme.Brush(248, 114, 110), 19);
            addBtn.Cursor = Cursors.Arrow;
            addBtn.Click += (s, e) => OpenForm(null);
            Grid.SetColumn(addBtn, 1);
            agendaHeader.Children.Add(addBtn);
            Grid.SetRow(agendaHeader, 0);
            right.Children.Add(agendaHeader);

            _agendaDateText = new TextBlock
            {
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Foreground = GlassTheme.TextPrimary,
                Margin = new Thickness(0, 1, 0, 7),
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            Grid.SetRow(_agendaDateText, 1);
            right.Children.Add(_agendaDateText);

            // Inline Add / Edit Event Form
            _formPanel = new Border
            {
                Background = GlassTheme.CardRowBg,
                BorderBrush = GlassTheme.BorderOuter,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(6, 5, 6, 5),
                Margin = new Thickness(0, 0, 0, 6),
                Visibility = Visibility.Collapsed
            };
            StackPanel formStack = new StackPanel();
            _titleInput = GlassTheme.CreateInputBox("Judul event / reminder", 10.8);
            _titleInput.Padding = new Thickness(6, 3, 6, 3);
            _titleInput.KeyDown += OnFormKeyDown;
            formStack.Children.Add(_titleInput);

            Grid formMeta = new Grid { Margin = new Thickness(0, 4, 0, 0) };
            formMeta.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            formMeta.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _timeInput = GlassTheme.CreateInputBox("Jam (mis. 09:00)", 10.5);
            _timeInput.Padding = new Thickness(6, 2.5, 6, 2.5);
            _timeInput.KeyDown += OnFormKeyDown;
            Grid.SetColumn(_timeInput, 0);
            formMeta.Children.Add(_timeInput);

            _saveBtn = new Button
            {
                Content = "OK",
                FontSize = 10,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                Background = GlassTheme.AccentCoral,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(8, 2.5, 8, 2.5),
                Margin = new Thickness(4, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            _saveBtn.Click += (s, e) => CommitForm();
            Grid.SetColumn(_saveBtn, 1);
            formMeta.Children.Add(_saveBtn);
            formStack.Children.Add(formMeta);
            _formPanel.Child = formStack;
            Grid.SetRow(_formPanel, 2);
            right.Children.Add(_formPanel);

            // Agenda Scroll List
            _agendaList = new StackPanel();
            ScrollViewer sv = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Content = _agendaList
            };
            sv.Resources.Add(typeof(ScrollBar), GlassTheme.CreateThinScrollBarStyle());
            Grid.SetRow(sv, 3);
            right.Children.Add(sv);

            Grid.SetColumn(right, 2);
            root.Children.Add(right);

            GlassCard.Child = root;
        }

        private void OnFormKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                CommitForm();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                _formPanel.Visibility = Visibility.Collapsed;
                _editingEvent = null;
                e.Handled = true;
            }
        }

        private void OpenForm(EventItem editItem)
        {
            _editingEvent = editItem;
            if (editItem != null)
            {
                _titleInput.Text = editItem.Title ?? string.Empty;
                _timeInput.Text = editItem.Time ?? string.Empty;
                _formPanel.Visibility = Visibility.Visible;
                _titleInput.Focus();
                _titleInput.SelectAll();
            }
            else
            {
                bool show = (_formPanel.Visibility != Visibility.Visible);
                _formPanel.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
                if (show)
                {
                    _titleInput.Text = string.Empty;
                    _timeInput.Text = string.Empty;
                    _titleInput.Focus();
                }
            }
        }

        private void CommitForm()
        {
            string title = (_titleInput.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(title)) return;
            string time = (_timeInput.Text ?? string.Empty).Trim();

            if (_editingEvent != null)
            {
                _editingEvent.Title = title;
                _editingEvent.Time = time;
            }
            else
            {
                Store.Data.Events.Add(new EventItem
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Date = _selectedDate.ToString("yyyy-MM-dd"),
                    Time = time,
                    Title = title,
                    CreatedAt = DateTime.UtcNow.Ticks
                });
            }

            _editingEvent = null;
            _formPanel.Visibility = Visibility.Collapsed;
            Store.Save();
            RenderCalendar();
            RenderAgenda();
        }

        private void RenderCalendar()
        {
            CultureInfo ci = CultureInfo.InvariantCulture;
            _monthText.Text = _viewMonth.ToString("MMMM", ci).ToUpperInvariant();
            _yearText.Text = _viewMonth.ToString("yyyy", ci);

            _calendarGrid.Children.Clear();

            var eventDates = new HashSet<string>(Store.Data.Events.Select(ev => ev.Date));
            DateTime first = new DateTime(_viewMonth.Year, _viewMonth.Month, 1);
            DateTime start = first.AddDays(-(int)first.DayOfWeek);
            DateTime today = DateTime.Today;

            for (int i = 0; i < 42; i++)
            {
                DateTime day = start.AddDays(i);
                bool inMonth = (day.Month == _viewMonth.Month && day.Year == _viewMonth.Year);
                bool isToday = (day.Date == today);
                bool isSelected = (day.Date == _selectedDate.Date);
                bool hasEvent = eventDates.Contains(day.ToString("yyyy-MM-dd"));

                Grid cell = new Grid
                {
                    Background = Brushes.Transparent,
                    Cursor = Cursors.Hand
                };

                Border pill = new Border
                {
                    Width = 21,
                    Height = 21,
                    CornerRadius = new CornerRadius(10.5),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Background = isToday ? GlassTheme.AccentCoral
                               : isSelected ? GlassTheme.SurfaceHover
                               : Brushes.Transparent,
                    BorderBrush = (isSelected && !isToday) ? GlassTheme.SelectedRing : Brushes.Transparent,
                    BorderThickness = new Thickness(isSelected && !isToday ? 1 : 0)
                };

                pill.Child = new TextBlock
                {
                    Text = day.Day.ToString(),
                    FontSize = 10.3,
                    FontWeight = (isToday || isSelected) ? FontWeights.SemiBold : FontWeights.Normal,
                    Foreground = isToday ? Brushes.White
                               : isSelected ? GlassTheme.TextPrimary
                               : inMonth ? GlassTheme.TextPrimary
                               : GlassTheme.CalendarOtherMonth,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
                cell.Children.Add(pill);

                if (hasEvent)
                {
                    cell.Children.Add(new Ellipse
                    {
                        Width = 3.2,
                        Height = 3.2,
                        Fill = isToday ? Brushes.White : GlassTheme.AccentAmber,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Bottom,
                        Margin = new Thickness(0, 0, 0, 0.5)
                    });
                }

                DateTime captured = day;
                cell.MouseEnter += (s, e) => { if (!isToday && !isSelected) pill.Background = GlassTheme.SurfaceSoft; };
                cell.MouseLeave += (s, e) => { if (!isToday && !isSelected) pill.Background = Brushes.Transparent; };
                cell.MouseLeftButtonDown += (s, e) =>
                {
                    _selectedDate = captured.Date;
                    if (captured.Month != _viewMonth.Month || captured.Year != _viewMonth.Year)
                    {
                        _viewMonth = new DateTime(captured.Year, captured.Month, 1);
                    }
                    _formPanel.Visibility = Visibility.Collapsed;
                    _editingEvent = null;
                    RenderCalendar();
                    RenderAgenda();
                };

                _calendarGrid.Children.Add(cell);
            }
        }

        private void RenderAgenda()
        {
            string key = _selectedDate.ToString("yyyy-MM-dd");
            CultureInfo ci = CultureInfo.InvariantCulture;
            _agendaDateText.Text = _selectedDate.ToString("dddd, MMM d", ci);

            var events = Store.Data.Events
                .Where(ev => ev.Date == key)
                .OrderBy(ev => string.IsNullOrEmpty(ev.Time) ? "99:99" : ev.Time)
                .ThenBy(ev => ev.CreatedAt)
                .ToList();

            _agendaList.Children.Clear();
            if (events.Count == 0)
            {
                _agendaList.Children.Add(new TextBlock
                {
                    Text = "No events scheduled",
                    FontSize = 10.8,
                    Foreground = GlassTheme.TextDim,
                    Margin = new Thickness(0, 4, 0, 0)
                });
                return;
            }

            foreach (var ev in events)
            {
                EventItem captured = ev;
                Border row = new Border
                {
                    CornerRadius = new CornerRadius(7),
                    Padding = new Thickness(6, 5, 4, 5),
                    Margin = new Thickness(0, 0, 0, 4),
                    Background = GlassTheme.CardRowBg,
                    BorderBrush = GlassTheme.CardRowBorder,
                    BorderThickness = new Thickness(1)
                };

                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(3) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                Border bar = new Border
                {
                    Background = GlassTheme.AccentCoral,
                    CornerRadius = new CornerRadius(1.5),
                    Margin = new Thickness(0, 1, 0, 1)
                };
                Grid.SetColumn(bar, 0);
                g.Children.Add(bar);

                StackPanel info = new StackPanel { Margin = new Thickness(7, 0, 2, 0), VerticalAlignment = VerticalAlignment.Center };
                if (!string.IsNullOrWhiteSpace(captured.Time))
                {
                    info.Children.Add(new TextBlock
                    {
                        Text = captured.Time,
                        FontSize = 9.5,
                        FontWeight = FontWeights.SemiBold,
                        Foreground = GlassTheme.AccentCoral
                    });
                }
                info.Children.Add(new TextBlock
                {
                    Text = captured.Title,
                    FontSize = 11.2,
                    Foreground = GlassTheme.TextPrimary,
                    TextWrapping = TextWrapping.Wrap
                });
                Grid.SetColumn(info, 1);
                g.Children.Add(info);

                StackPanel actions = new StackPanel { Orientation = Orientation.Horizontal, Opacity = 0.0, VerticalAlignment = VerticalAlignment.Top };
                Button editBtn = GlassTheme.CreateIconButton("✎", "Edit event", 10.5, 17);
                editBtn.Click += (s, e) => OpenForm(captured);
                Button delBtn = GlassTheme.CreateIconButton("×", "Hapus event", 12, 17);
                delBtn.Foreground = GlassTheme.AccentCoral;
                delBtn.Click += (s, e) =>
                {
                    Store.Data.Events.Remove(captured);
                    Store.Save();
                    RenderCalendar();
                    RenderAgenda();
                };
                actions.Children.Add(editBtn);
                actions.Children.Add(delBtn);
                Grid.SetColumn(actions, 2);
                g.Children.Add(actions);

                row.MouseEnter += (s, e) => { row.Background = GlassTheme.CardRowHover; actions.Opacity = 0.95; };
                row.MouseLeave += (s, e) => { row.Background = GlassTheme.CardRowBg; actions.Opacity = 0.0; };
                row.MouseLeftButtonDown += (s, e) => { if (e.ClickCount == 2) OpenForm(captured); };

                row.Child = g;
                _agendaList.Children.Add(row);
            }
        }
    }
}
