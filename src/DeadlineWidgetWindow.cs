using System;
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
    public class DeadlineWidgetWindow : FloatingGlassWindow
    {
        public const double CardWidth = 272;
        public const double CardHeight = 208;

        private DeadlineItem _editingItem;
        private Border _formPanel;
        private TextBox _titleInput;
        private DatePicker _datePicker;
        private StackPanel _listPanel;
        private DateTime _lastToday;

        private static readonly SolidColorBrush ColorSafe = GlassTheme.Brush(50, 215, 75);    // #32D74B (> 7 days)
        private static readonly SolidColorBrush ColorWarn = GlassTheme.Brush(255, 159, 10);   // #FF9F0A (3-7 days)
        private static readonly SolidColorBrush ColorUrgent = GlassTheme.Brush(255, 69, 58);  // #FF453A (<= 2 days / Today)

        public DeadlineWidgetWindow(DataStore store, Func<ContextMenu> contextMenuFactory)
            : base(store, store.Data.Settings.DeadlinePos, CardWidth, CardHeight, 232, 176, 480, 480, new Thickness(15, 12, 15, 12), contextMenuFactory)
        {
            Title = "WidgeThink — Deadlines";
            _lastToday = DateTime.Today;
            BuildUI();
            RenderDeadlines();
        }

        public void CheckMidnightRollover()
        {
            if (DateTime.Today != _lastToday)
            {
                _lastToday = DateTime.Today;
                RenderDeadlines();
            }
        }

        public override void RefreshTheme()
        {
            base.RefreshTheme();
            BuildUI();
            RenderDeadlines();
        }

        private void BuildUI()
        {
            Grid root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Inline Add/Edit Form
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // List

            // Header (Draggable)
            Grid header = new Grid
            {
                Background = Brushes.Transparent,
                Cursor = Cursors.SizeAll,
                Margin = new Thickness(0, 0, 0, 8)
            };
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            AttachDragHandler(header);

            StackPanel titleRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            titleRow.Children.Add(new Ellipse
            {
                Width = 7,
                Height = 7,
                Fill = ColorUrgent,
                Margin = new Thickness(0, 0, 7, 0),
                VerticalAlignment = VerticalAlignment.Center
            });
            titleRow.Children.Add(GlassTheme.CreateWidgetLabel("Deadlines", GlassTheme.TextPrimary));
            Grid.SetColumn(titleRow, 0);
            header.Children.Add(titleRow);

            Button addBtn = GlassTheme.CreateAccentCircleButton("+", "Tambah deadline baru", ColorUrgent, GlassTheme.Brush(255, 102, 92), 20);
            addBtn.Cursor = Cursors.Arrow;
            addBtn.Click += (s, e) => OpenForm(null);
            Grid.SetColumn(addBtn, 1);
            header.Children.Add(addBtn);

            Grid.SetRow(header, 0);
            root.Children.Add(header);

            // Inline Add / Edit Form
            _formPanel = new Border
            {
                Visibility = Visibility.Collapsed,
                Background = GlassTheme.CardRowBg,
                BorderBrush = GlassTheme.BorderOuter,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(7, 6, 7, 6),
                Margin = new Thickness(0, 0, 0, 7)
            };
            StackPanel fStack = new StackPanel();
            _titleInput = GlassTheme.CreateInputBox("Nama deadline (mis. Kumpul Laporan)", 11);
            _titleInput.Padding = new Thickness(6, 3.5, 6, 3.5);
            _titleInput.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter) { CommitForm(); e.Handled = true; }
                else if (e.Key == Key.Escape) { _formPanel.Visibility = Visibility.Collapsed; _editingItem = null; e.Handled = true; }
            };
            fStack.Children.Add(_titleInput);

            Grid metaRow = new Grid { Margin = new Thickness(0, 5, 0, 0) };
            metaRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            metaRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _datePicker = new DatePicker
            {
                SelectedDate = DateTime.Today.AddDays(3),
                FontSize = 10.5,
                Background = GlassTheme.Brush(240, 244, 248, 235),
                Foreground = GlassTheme.Brush(28, 32, 36),
                BorderThickness = new Thickness(0),
                Height = 23
            };
            Grid.SetColumn(_datePicker, 0);
            metaRow.Children.Add(_datePicker);

            Button okBtn = new Button
            {
                Content = "OK",
                FontSize = 10,
                FontWeight = FontWeights.SemiBold,
                Foreground = Brushes.White,
                Background = ColorUrgent,
                BorderThickness = new Thickness(0),
                Padding = new Thickness(10, 3, 10, 3),
                Margin = new Thickness(5, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            okBtn.Click += (s, e) => CommitForm();
            Grid.SetColumn(okBtn, 1);
            metaRow.Children.Add(okBtn);
            fStack.Children.Add(metaRow);
            _formPanel.Child = fStack;

            Grid.SetRow(_formPanel, 1);
            root.Children.Add(_formPanel);

            // Scrollable Countdown List
            _listPanel = new StackPanel();
            ScrollViewer sv = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Content = _listPanel,
                Padding = new Thickness(0, 0, 2, 0)
            };
            sv.Resources.Add(typeof(ScrollBar), GlassTheme.CreateThinScrollBarStyle());
            Grid.SetRow(sv, 2);
            root.Children.Add(sv);

            GlassCard.Child = root;
        }

        private void OpenForm(DeadlineItem item)
        {
            _editingItem = item;
            if (item != null)
            {
                _titleInput.Text = item.Title ?? string.Empty;
                DateTime parsed;
                if (DateTime.TryParseExact(item.TargetDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                    _datePicker.SelectedDate = parsed;
                else
                    _datePicker.SelectedDate = DateTime.Today.AddDays(3);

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
                    _datePicker.SelectedDate = DateTime.Today.AddDays(3);
                    _titleInput.Focus();
                }
            }
        }

        private void CommitForm()
        {
            string title = (_titleInput.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(title)) return;
            DateTime target = _datePicker.SelectedDate ?? DateTime.Today;
            string dateStr = target.ToString("yyyy-MM-dd");

            if (_editingItem != null)
            {
                _editingItem.Title = title;
                _editingItem.TargetDate = dateStr;
            }
            else
            {
                Store.Data.Deadlines.Add(new DeadlineItem
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Title = title,
                    TargetDate = dateStr,
                    CreatedAt = DateTime.UtcNow.Ticks
                });
            }

            _editingItem = null;
            _formPanel.Visibility = Visibility.Collapsed;
            Store.Save();
            RenderDeadlines();
        }

        private void RenderDeadlines()
        {
            var items = Store.Data.Deadlines
                .OrderBy(d => d.TargetDate)
                .ThenBy(d => d.CreatedAt)
                .ToList();

            _listPanel.Children.Clear();
            if (items.Count == 0)
            {
                _listPanel.Children.Add(new TextBlock
                {
                    Text = "Belum ada deadline",
                    FontSize = 11.2,
                    Foreground = GlassTheme.TextDim,
                    Margin = new Thickness(2, 10, 0, 0)
                });
                return;
            }

            DateTime today = DateTime.Today;
            CultureInfo ci = CultureInfo.InvariantCulture;

            foreach (var d in items)
            {
                DeadlineItem captured = d;
                DateTime target;
                if (!DateTime.TryParseExact(d.TargetDate, "yyyy-MM-dd", ci, DateTimeStyles.None, out target))
                    target = today;

                int daysLeft = (int)(target.Date - today).TotalDays;
                string badgeText;
                SolidColorBrush color;

                if (daysLeft < 0)
                {
                    badgeText = "Lewat " + Math.Abs(daysLeft) + "h";
                    color = GlassTheme.Brush(200, 120, 115);
                }
                else if (daysLeft == 0)
                {
                    badgeText = "Hari Ini";
                    color = ColorUrgent;
                }
                else if (daysLeft == 1)
                {
                    badgeText = "Besok";
                    color = ColorUrgent;
                }
                else if (daysLeft <= 2)
                {
                    badgeText = "H-" + daysLeft;
                    color = ColorUrgent;
                }
                else if (daysLeft <= 7)
                {
                    badgeText = "H-" + daysLeft;
                    color = ColorWarn;
                }
                else
                {
                    badgeText = "H-" + daysLeft;
                    color = ColorSafe;
                }

                Border row = new Border
                {
                    CornerRadius = new CornerRadius(9),
                    Padding = new Thickness(8, 6, 6, 6),
                    Margin = new Thickness(0, 0, 0, 4.5),
                    Background = GlassTheme.CardRowBg,
                    BorderBrush = GlassTheme.CardRowBorder,
                    BorderThickness = new Thickness(1)
                };

                Grid g = new Grid();
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                StackPanel info = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 6, 0) };
                info.Children.Add(new TextBlock
                {
                    Text = captured.Title,
                    FontSize = 11.6,
                    FontWeight = FontWeights.Medium,
                    Foreground = GlassTheme.TextPrimary,
                    TextTrimming = TextTrimming.CharacterEllipsis
                });
                info.Children.Add(new TextBlock
                {
                    Text = target.ToString("ddd, dd MMM yyyy", ci),
                    FontSize = 9.5,
                    Foreground = GlassTheme.TextMuted,
                    Margin = new Thickness(0, 1, 0, 0)
                });
                Grid.SetColumn(info, 0);
                g.Children.Add(info);

                Border badge = new Border
                {
                    CornerRadius = new CornerRadius(7),
                    Padding = new Thickness(7, 2.5, 7, 2.5),
                    VerticalAlignment = VerticalAlignment.Center,
                    Background = GlassTheme.Brush(color.Color.R, color.Color.G, color.Color.B, 42),
                    BorderBrush = GlassTheme.Brush(color.Color.R, color.Color.G, color.Color.B, 110),
                    BorderThickness = new Thickness(1),
                    Child = new TextBlock
                    {
                        Text = badgeText,
                        FontSize = 10.2,
                        FontWeight = FontWeights.Bold,
                        Foreground = color
                    }
                };
                Grid.SetColumn(badge, 1);
                g.Children.Add(badge);

                StackPanel actions = new StackPanel { Orientation = Orientation.Horizontal, Opacity = 0.0, Margin = new Thickness(3, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
                Button editBtn = GlassTheme.CreateIconButton("✎", "Edit deadline", 10.5, 17);
                editBtn.Click += (s, e) => OpenForm(captured);
                Button delBtn = GlassTheme.CreateIconButton("×", "Hapus deadline", 12, 17);
                delBtn.Foreground = GlassTheme.AccentCoral;
                delBtn.Click += (s, e) =>
                {
                    Store.Data.Deadlines.Remove(captured);
                    Store.Save();
                    RenderDeadlines();
                };
                actions.Children.Add(editBtn);
                actions.Children.Add(delBtn);
                Grid.SetColumn(actions, 2);
                g.Children.Add(actions);

                row.MouseEnter += (s, e) => { row.Background = GlassTheme.CardRowHover; actions.Opacity = 0.95; };
                row.MouseLeave += (s, e) => { row.Background = GlassTheme.CardRowBg; actions.Opacity = 0.0; };
                row.MouseLeftButtonDown += (s, e) => { if (e.ClickCount == 2) OpenForm(captured); };

                row.Child = g;
                _listPanel.Children.Add(row);
            }
        }
    }
}
