using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace DesktopWidget
{
    public class TodoWidgetWindow : FloatingGlassWindow
    {
        public const double CardWidth = 288;
        public const double CardHeight = 256;

        private string _filter = "all"; // "all", "active", "done"
        private string _newUrgency = "Medium";
        public Action TodosChanged;
        private TextBlock _countBadge;
        private TextBox _quickInput;
        private StackPanel _urgencyPickerPanel;
        private StackPanel _filterPanel;
        private StackPanel _todoList;

        // Drag-to-reorder state
        private readonly List<TodoRowRef> _rowRefs = new List<TodoRowRef>();
        private TodoRowRef _dragRow;
        private Point _dragStartYPoint;
        private int _dragOriginalIndex;
        private int _dragTargetIndex;
        private double _dragItemHeight;
        private bool _isReordering;

        private class TodoRowRef
        {
            public TodoItem Item;
            public Border Root;
            public TranslateTransform Transform;
            public double SlotHeight;
        }

        private static readonly SolidColorBrush UrgencyHigh = GlassTheme.Brush(255, 69, 58);   // #FF453A
        private static readonly SolidColorBrush UrgencyMed = GlassTheme.Brush(255, 159, 10);   // #FF9F0A
        private static readonly SolidColorBrush UrgencyLow = GlassTheme.Brush(50, 215, 75);    // #32D74B

        public TodoWidgetWindow(DataStore store, Func<ContextMenu> contextMenuFactory)
            : base(store, store.Data.Settings.TodoPos, CardWidth, CardHeight, 240, 192, 520, 620, new Thickness(15, 13, 15, 13), contextMenuFactory)
        {
            Title = "WidgeThink — To-Do List";
            BuildUI();
            RenderUrgencyPicker();
            RenderFilters();
            RenderTodos();
        }

        public override void RefreshTheme()
        {
            base.RefreshTheme();
            BuildUI();
            RenderUrgencyPicker();
            RenderFilters();
            RenderTodos();
        }

        private void BuildUI()
        {
            Grid root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Quick add
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Urgency + Filter row
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // List

            // Header (Draggable)
            Grid header = new Grid
            {
                Background = Brushes.Transparent,
                Cursor = Cursors.SizeAll,
                Margin = new Thickness(0, 0, 0, 9)
            };
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            AttachDragHandler(header);

            StackPanel titleRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            titleRow.Children.Add(new Ellipse
            {
                Width = 7,
                Height = 7,
                Fill = GlassTheme.AccentAmber,
                Margin = new Thickness(0, 0, 7, 0),
                VerticalAlignment = VerticalAlignment.Center
            });
            titleRow.Children.Add(GlassTheme.CreateWidgetLabel("To-Do List", GlassTheme.AccentAmber));
            Grid.SetColumn(titleRow, 0);
            header.Children.Add(titleRow);

            Border badge = new Border
            {
                Background = GlassTheme.Brush(GlassTheme.AccentAmber.Color.R, GlassTheme.AccentAmber.Color.G, GlassTheme.AccentAmber.Color.B, 36),
                BorderBrush = GlassTheme.Brush(GlassTheme.AccentAmber.Color.R, GlassTheme.AccentAmber.Color.G, GlassTheme.AccentAmber.Color.B, 90),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(7, 1.5, 7, 1.5)
            };
            _countBadge = new TextBlock
            {
                FontSize = 10,
                FontWeight = FontWeights.SemiBold,
                Foreground = GlassTheme.AccentAmber
            };
            badge.Child = _countBadge;
            Grid.SetColumn(badge, 1);
            header.Children.Add(badge);

            Grid.SetRow(header, 0);
            root.Children.Add(header);

            // Quick Add Row (input + compact urgency dots + "+" button)
            Grid addRow = new Grid { Margin = new Thickness(0, 0, 0, 7) };
            addRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            addRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _quickInput = GlassTheme.CreateInputBox("Tambah tugas baru lalu tekan Enter...", 11.4);
            _quickInput.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    AddTodo();
                    e.Handled = true;
                }
            };
            Grid.SetColumn(_quickInput, 0);
            addRow.Children.Add(_quickInput);

            Button addBtn = GlassTheme.CreateAccentCircleButton("+", "Tambah tugas", GlassTheme.AccentViolet, GlassTheme.AccentVioletHover, 24);
            addBtn.Margin = new Thickness(6, 0, 0, 0);
            addBtn.Click += (s, e) => AddTodo();
            Grid.SetColumn(addBtn, 1);
            addRow.Children.Add(addBtn);

            Grid.SetRow(addRow, 1);
            root.Children.Add(addRow);

            // Filter Pills (left) + New Task Urgency Dots (right)
            Grid bar = new Grid { Margin = new Thickness(0, 0, 0, 7) };
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _filterPanel = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(_filterPanel, 0);
            bar.Children.Add(_filterPanel);

            _urgencyPickerPanel = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(_urgencyPickerPanel, 1);
            bar.Children.Add(_urgencyPickerPanel);

            Grid.SetRow(bar, 2);
            root.Children.Add(bar);

            // Scrollable Task List
            _todoList = new StackPanel();
            ScrollViewer sv = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Content = _todoList,
                Padding = new Thickness(0, 0, 2, 0)
            };
            sv.Resources.Add(typeof(ScrollBar), GlassTheme.CreateThinScrollBarStyle());
            Grid.SetRow(sv, 3);
            root.Children.Add(sv);

            GlassCard.Child = root;
        }

        private void RenderUrgencyPicker()
        {
            _urgencyPickerPanel.Children.Clear();
            string[] levels = { "High", "Medium", "Low" };
            foreach (string lv in levels)
            {
                string level = lv;
                bool active = (_newUrgency == level);
                SolidColorBrush color = GetUrgencyBrush(level);

                Border wrap = new Border
                {
                    Width = 17,
                    Height = 17,
                    CornerRadius = new CornerRadius(8.5),
                    Margin = new Thickness(2, 0, 0, 0),
                    Background = active ? GlassTheme.PillActiveBg : Brushes.Transparent,
                    BorderBrush = active ? color : Brushes.Transparent,
                    BorderThickness = new Thickness(1),
                    Cursor = Cursors.Hand,
                    ToolTip = GetUrgencyTooltip(level) + " (pilihan tugas baru)",
                    Child = new Ellipse
                    {
                        Width = 7.5,
                        Height = 7.5,
                        Fill = color,
                        Opacity = active ? 1.0 : 0.45,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    }
                };
                wrap.MouseLeftButtonDown += (s, e) =>
                {
                    _newUrgency = level;
                    RenderUrgencyPicker();
                    e.Handled = true;
                };
                _urgencyPickerPanel.Children.Add(wrap);
            }
        }

        private void AddTodo()
        {
            string title = (_quickInput.Text ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(title)) return;

            int minOrder = Store.Data.Todos.Count > 0 ? Store.Data.Todos.Min(t => t.Order) - 1 : 1;
            Store.Data.Todos.Add(new TodoItem
            {
                Id = Guid.NewGuid().ToString("N"),
                Title = title,
                Done = false,
                Urgency = _newUrgency,
                Order = minOrder,
                CreatedAt = DateTime.UtcNow.Ticks
            });
            NormalizeOrder();
            Store.Save();
            _quickInput.Text = string.Empty;
            RenderTodos();
        }

        private void NormalizeOrder()
        {
            var sorted = Store.Data.Todos
                .OrderBy(t => t.Order)
                .ThenBy(t => t.CreatedAt)
                .ToList();
            for (int i = 0; i < sorted.Count; i++)
            {
                sorted[i].Order = i + 1;
            }
        }

        private void RenderFilters()
        {
            _filterPanel.Children.Clear();
            AddFilterPill("Semua", "all");
            AddFilterPill("Aktif", "active");
            AddFilterPill("Selesai", "done");
        }

        private void AddFilterPill(string label, string key)
        {
            bool active = (_filter == key);
            Border pill = new Border
            {
                CornerRadius = new CornerRadius(7),
                Padding = new Thickness(7, 2.2, 7, 2.2),
                Margin = new Thickness(0, 0, 4, 0),
                Cursor = Cursors.Hand,
                Background = active ? GlassTheme.PillActiveBg : GlassTheme.PillBg,
                BorderBrush = active ? GlassTheme.PillActiveBorder : Brushes.Transparent,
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
                _filter = key;
                RenderFilters();
                RenderTodos();
            };
            _filterPanel.Children.Add(pill);
        }

        private void RenderTodos()
        {
            int total = Store.Data.Todos.Count;
            int done = Store.Data.Todos.Count(t => t.Done);
            int pending = total - done;
            _countBadge.Text = pending + "/" + total;

            IEnumerable<TodoItem> query = Store.Data.Todos;
            if (_filter == "active") query = query.Where(t => !t.Done);
            else if (_filter == "done") query = query.Where(t => t.Done);

            var items = query
                .OrderBy(t => t.Order)
                .ThenBy(t => t.CreatedAt)
                .ToList();

            _todoList.Children.Clear();
            _rowRefs.Clear();

            if (items.Count == 0)
            {
                _todoList.Children.Add(new TextBlock
                {
                    Text = _filter == "done" ? "Belum ada tugas selesai" : "Tidak ada tugas",
                    FontSize = 11.2,
                    Foreground = GlassTheme.TextDim,
                    Margin = new Thickness(2, 10, 0, 0)
                });
                return;
            }

            foreach (var item in items)
            {
                TodoRowRef rowRef = CreateTodoRow(item);
                _rowRefs.Add(rowRef);
                _todoList.Children.Add(rowRef.Root);
            }

            if (TodosChanged != null) TodosChanged();
        }

        private TodoRowRef CreateTodoRow(TodoItem item)
        {
            TranslateTransform tf = new TranslateTransform(0, 0);
            Border row = new Border
            {
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(4, 5, 4, 5),
                Margin = new Thickness(0, 0, 0, 3),
                Background = Brushes.Transparent,
                RenderTransform = tf
            };

            TodoRowRef rowRef = new TodoRowRef
            {
                Item = item,
                Root = row,
                Transform = tf
            };

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Drag handle
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Checkbox
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) }); // Title
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Urgency dot
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); // Delete

            // Subtle drag-to-reorder handle (appears on hover)
            TextBlock handle = new TextBlock
            {
                Text = "⋮",
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = GlassTheme.TextMuted,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(1, -1, 4, 0),
                Cursor = Cursors.SizeNS,
                Opacity = 0.0,
                ToolTip = "Tarik atas/bawah untuk atur urutan"
            };
            AttachReorderHandlers(handle, rowRef);
            Grid.SetColumn(handle, 0);
            g.Children.Add(handle);

            // Clean macOS-style rounded square checkbox
            Border check = new Border
            {
                Width = 15,
                Height = 15,
                CornerRadius = new CornerRadius(4.5),
                BorderThickness = new Thickness(1.4),
                BorderBrush = item.Done ? GlassTheme.AccentGreen : GlassTheme.CheckBorder,
                Background = item.Done ? GlassTheme.AccentGreen : Brushes.Transparent,
                Margin = new Thickness(0, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Cursor = Cursors.Hand
            };
            if (item.Done)
            {
                check.Child = new TextBlock
                {
                    Text = "✓",
                    FontSize = 9.5,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, -1, 0, 0)
                };
            }
            check.MouseLeftButtonDown += (s, e) =>
            {
                item.Done = !item.Done;
                Store.Save();
                RenderTodos();
                e.Handled = true;
            };
            Grid.SetColumn(check, 1);
            g.Children.Add(check);

            TextBlock title = new TextBlock
            {
                Text = item.Title,
                FontSize = 11.8,
                Foreground = item.Done ? GlassTheme.TextDim : GlassTheme.TextPrimary,
                TextWrapping = TextWrapping.Wrap,
                VerticalAlignment = VerticalAlignment.Center
            };
            if (item.Done) title.TextDecorations = TextDecorations.Strikethrough;
            Grid.SetColumn(title, 2);
            g.Children.Add(title);

            // Urgency dot indicator (click to cycle High -> Medium -> Low)
            Border dotBtn = new Border
            {
                Width = 16,
                Height = 16,
                CornerRadius = new CornerRadius(8),
                Background = Brushes.Transparent,
                Margin = new Thickness(4, 0, 1, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Cursor = Cursors.Hand,
                ToolTip = GetUrgencyTooltip(item.Urgency) + "\n(Klik untuk ubah prioritas)",
                Child = new Ellipse
                {
                    Width = 8,
                    Height = 8,
                    Fill = GetUrgencyBrush(item.Urgency),
                    Opacity = item.Done ? 0.35 : 0.95,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                }
            };
            dotBtn.MouseLeftButtonDown += (s, e) =>
            {
                item.Urgency = NextUrgency(item.Urgency);
                Store.Save();
                RenderTodos();
                e.Handled = true;
            };
            Grid.SetColumn(dotBtn, 3);
            g.Children.Add(dotBtn);

            Button del = GlassTheme.CreateIconButton("×", "Hapus tugas", 13, 18);
            del.Opacity = 0.0;
            del.Foreground = GlassTheme.AccentCoral;
            del.Click += (s, e) =>
            {
                Store.Data.Todos.Remove(item);
                NormalizeOrder();
                Store.Save();
                RenderTodos();
            };
            Grid.SetColumn(del, 4);
            g.Children.Add(del);

            row.MouseEnter += (s, e) =>
            {
                if (!_isReordering)
                {
                    row.Background = GlassTheme.SurfaceSoft;
                    handle.Opacity = 0.75;
                    del.Opacity = 0.9;
                }
            };
            row.MouseLeave += (s, e) =>
            {
                if (!_isReordering)
                {
                    row.Background = Brushes.Transparent;
                    handle.Opacity = 0.0;
                    del.Opacity = 0.0;
                }
            };
            row.MouseLeftButtonDown += (s, e) =>
            {
                if (e.ClickCount == 2)
                {
                    item.Done = !item.Done;
                    Store.Save();
                    RenderTodos();
                }
            };

            row.Child = g;
            return rowRef;
        }

        private void AttachReorderHandlers(UIElement handle, TodoRowRef rowRef)
        {
            handle.MouseLeftButtonDown += (s, e) =>
            {
                if (e.ButtonState != MouseButtonState.Pressed || _rowRefs.Count < 2) return;

                _isReordering = true;
                _dragRow = rowRef;
                _dragOriginalIndex = _rowRefs.IndexOf(rowRef);
                _dragTargetIndex = _dragOriginalIndex;
                _dragStartYPoint = e.GetPosition(_todoList);
                _dragItemHeight = Math.Max(26, rowRef.Root.ActualHeight + rowRef.Root.Margin.Bottom);

                foreach (var r in _rowRefs)
                {
                    r.SlotHeight = Math.Max(26, r.Root.ActualHeight + r.Root.Margin.Bottom);
                }

                Panel.SetZIndex(rowRef.Root, 99);
                rowRef.Root.Background = GlassTheme.PillActiveBg;
                rowRef.Root.Opacity = 0.9;

                handle.CaptureMouse();
                e.Handled = true;
            };

            handle.MouseMove += (s, e) =>
            {
                if (!_isReordering || _dragRow == null) return;

                Point cur = e.GetPosition(_todoList);
                double dy = cur.Y - _dragStartYPoint.Y;
                _dragRow.Transform.Y = dy;

                int offset = (int)Math.Round(dy / _dragItemHeight);
                int newIdx = Math.Max(0, Math.Min(_rowRefs.Count - 1, _dragOriginalIndex + offset));

                if (newIdx != _dragTargetIndex)
                {
                    _dragTargetIndex = newIdx;
                    UpdateSiblingShifts();
                }
            };

            MouseButtonEventHandler endDrag = (s, e) =>
            {
                if (!_isReordering || _dragRow == null) return;

                // Capture state and clear flag BEFORE ReleaseMouseCapture(),
                // because ReleaseMouseCapture() fires LostMouseCapture synchronously.
                TodoRowRef activeRow = _dragRow;
                int fromIdx = _dragOriginalIndex;
                int toIdx = _dragTargetIndex;
                _isReordering = false;
                _dragRow = null;

                if (handle.IsMouseCaptured) handle.ReleaseMouseCapture();

                try
                {
                    if (activeRow != null && activeRow.Root != null)
                    {
                        Panel.SetZIndex(activeRow.Root, 0);
                        activeRow.Root.Opacity = 1.0;
                    }

                    if (toIdx != fromIdx)
                    {
                        ApplyReorderedOrder(fromIdx, toIdx);
                    }
                }
                catch { }

                // Defer re-render until after the active mouse event finishes
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    try { RenderTodos(); } catch { }
                }));

                e.Handled = true;
            };

            handle.MouseLeftButtonUp += endDrag;
            handle.LostMouseCapture += (s, e) =>
            {
                if (!_isReordering) return;
                _isReordering = false;
                _dragRow = null;
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    try { RenderTodos(); } catch { }
                }));
            };
        }

        private void UpdateSiblingShifts()
        {
            for (int i = 0; i < _rowRefs.Count; i++)
            {
                if (i == _dragOriginalIndex) continue;
                double shiftY = 0;

                if (_dragTargetIndex > _dragOriginalIndex)
                {
                    if (i > _dragOriginalIndex && i <= _dragTargetIndex)
                        shiftY = -_dragItemHeight;
                }
                else if (_dragTargetIndex < _dragOriginalIndex)
                {
                    if (i >= _dragTargetIndex && i < _dragOriginalIndex)
                        shiftY = _dragItemHeight;
                }

                DoubleAnimation anim = new DoubleAnimation(shiftY, new Duration(TimeSpan.FromMilliseconds(120)))
                {
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                _rowRefs[i].Transform.BeginAnimation(TranslateTransform.YProperty, anim);
            }
        }

        private void ApplyReorderedOrder(int fromIndex, int toIndex)
        {
            try
            {
                // Reorder visible subset then rewrite Order across all todos cleanly
                List<TodoItem> visible = _rowRefs.Where(r => r != null && r.Item != null).Select(r => r.Item).ToList();
                if (visible.Count < 2) return;
                if (fromIndex < 0 || fromIndex >= visible.Count) return;

                int clampedTo = Math.Max(0, Math.Min(toIndex, visible.Count - 1));
                if (fromIndex == clampedTo) return;

                TodoItem moved = visible[fromIndex];
                visible.RemoveAt(fromIndex);

                int insertIndex = Math.Max(0, Math.Min(clampedTo, visible.Count));
                visible.Insert(insertIndex, moved);

                var visibleIds = new HashSet<string>(visible.Select(x => x.Id));
                List<TodoItem> master = Store.Data.Todos
                    .OrderBy(t => t.Order)
                    .ThenBy(t => t.CreatedAt)
                    .ToList();

                int vi = 0;
                for (int i = 0; i < master.Count; i++)
                {
                    if (visibleIds.Contains(master[i].Id) && vi < visible.Count)
                    {
                        master[i] = visible[vi++];
                    }
                }
                for (int i = 0; i < master.Count; i++)
                {
                    master[i].Order = i + 1;
                }
                Store.Save();
            }
            catch { }
        }

        private static string NextUrgency(string current)
        {
            if (current == "High") return "Medium";
            if (current == "Medium") return "Low";
            return "High";
        }

        private static SolidColorBrush GetUrgencyBrush(string urgency)
        {
            switch (urgency)
            {
                case "High": return UrgencyHigh;
                case "Low": return UrgencyLow;
                default: return UrgencyMed;
            }
        }

        private static string GetUrgencyTooltip(string urgency)
        {
            switch (urgency)
            {
                case "High": return "Urgency Level: High — Harus segera dikerjakan";
                case "Low": return "Urgency Level: Low — Bisa dikerjakan saat ada waktu luang";
                default: return "Urgency Level: Medium — Perlu dijadwalkan, belum mendesak";
            }
        }
    }
}
