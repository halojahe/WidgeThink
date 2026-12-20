using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace DesktopWidget
{
    public class NotesWidgetWindow : FloatingGlassWindow
    {
        public const double CardWidth = 288;
        public const double CardHeight = 204;

        private TextBox _editor;
        private TextBlock _statusText;
        private TextBlock _charCountText;
        private DispatcherTimer _saveTimer;

        public NotesWidgetWindow(DataStore store, Func<ContextMenu> contextMenuFactory)
            : base(store, store.Data.Settings.NotesPos, CardWidth, CardHeight, 224, 160, 560, 520, new Thickness(15, 13, 15, 11), contextMenuFactory)
        {
            Title = "WidgeThink — Quick Notes";
            _saveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
            _saveTimer.Tick += (s, e) =>
            {
                _saveTimer.Stop();
                SaveImmediate();
            };

            BuildUI();
        }

        public void SaveImmediate()
        {
            if (_editor == null) return;
            Store.Data.Notes = _editor.Text ?? string.Empty;
            Store.Save();
            if (_statusText != null)
            {
                _statusText.Text = "Saved " + DateTime.Now.ToString("HH:mm");
            }
        }

        public override void RefreshTheme()
        {
            if (_editor != null) Store.Data.Notes = _editor.Text ?? string.Empty;
            base.RefreshTheme();
            BuildUI();
        }

        private void BuildUI()
        {
            Grid root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Header
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Editor
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Footer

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
                Fill = GlassTheme.AccentBlue,
                Margin = new Thickness(0, 0, 7, 0),
                VerticalAlignment = VerticalAlignment.Center
            });
            titleRow.Children.Add(GlassTheme.CreateWidgetLabel("Quick Notes", GlassTheme.AccentBlue));
            Grid.SetColumn(titleRow, 0);
            header.Children.Add(titleRow);

            _statusText = new TextBlock
            {
                Text = "Auto-save",
                FontSize = 9.8,
                Foreground = GlassTheme.TextDim,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(_statusText, 1);
            header.Children.Add(_statusText);

            Grid.SetRow(header, 0);
            root.Children.Add(header);

            // Freeform Text Editor
            Border box = new Border
            {
                Background = GlassTheme.EditorBg,
                BorderBrush = GlassTheme.BorderInner,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(11),
                Padding = new Thickness(9, 7, 7, 7)
            };

            _editor = new TextBox
            {
                Text = Store.Data.Notes ?? string.Empty,
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = GlassTheme.TextPrimary,
                CaretBrush = GlassTheme.AccentBlue,
                SelectionBrush = GlassTheme.Brush(106, 176, 255, 110),
                FontSize = 12,
                FontFamily = GlassTheme.MainFont
            };
            _editor.Resources.Add(typeof(ScrollBar), GlassTheme.CreateThinScrollBarStyle());
            _editor.TextChanged += (s, e) =>
            {
                if (_statusText != null) _statusText.Text = "Saving...";
                UpdateCount();
                _saveTimer.Stop();
                _saveTimer.Start();
            };
            _editor.LostFocus += (s, e) => SaveImmediate();
            box.Child = _editor;
            Grid.SetRow(box, 1);
            root.Children.Add(box);

            // Subtle Footer
            _charCountText = new TextBlock
            {
                FontSize = 9.5,
                Foreground = GlassTheme.TextDim,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 5, 2, 0)
            };
            UpdateCount();
            Grid.SetRow(_charCountText, 2);
            root.Children.Add(_charCountText);

            GlassCard.Child = root;
        }

        private void UpdateCount()
        {
            if (_charCountText != null && _editor != null)
            {
                _charCountText.Text = _editor.Text.Length + " chars";
            }
        }
    }
}
