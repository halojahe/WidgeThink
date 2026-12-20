using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;

namespace DesktopWidget
{
    public class SnapGuideOverlay : Window
    {
        private readonly Canvas _canvas;
        private readonly Border _ghostSlot;

        public SnapGuideOverlay()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            Topmost = true;
            IsHitTestVisible = false;
            ResizeMode = ResizeMode.NoResize;
            ShowActivated = false;

            _canvas = new Canvas
            {
                Background = Brushes.Transparent,
                IsHitTestVisible = false
            };

            _ghostSlot = new Border
            {
                CornerRadius = new CornerRadius(20),
                Background = GlassTheme.Brush(180, 215, 255, 26),
                BorderBrush = GlassTheme.Brush(210, 232, 255, 130),
                BorderThickness = new Thickness(1.2),
                Visibility = Visibility.Collapsed,
                IsHitTestVisible = false
            };

            _canvas.Children.Add(_ghostSlot);
            Content = _canvas;

            SourceInitialized += (s, e) =>
            {
                Win32Interop.MakeClickThroughOverlay(this);
            };
        }

        public void ShowGuides(SnapResult result)
        {
            Rect work = SystemParameters.WorkArea;
            if (!IsVisible)
            {
                Left = work.Left;
                Top = work.Top;
                Width = work.Width;
                Height = work.Height;
                Show();
            }

            // Remove previous guide lines (keep _ghostSlot at index 0)
            while (_canvas.Children.Count > 1)
            {
                _canvas.Children.RemoveAt(1);
            }

            // Ghost slot rectangle showing snapped landing zone
            Rect target = result.TargetCard;
            _ghostSlot.Width = target.Width;
            _ghostSlot.Height = target.Height;
            Canvas.SetLeft(_ghostSlot, target.Left - Left);
            Canvas.SetTop(_ghostSlot, target.Top - Top);
            _ghostSlot.BorderBrush = result.UsedFallback
                ? GlassTheme.Brush(245, 130, 120, 150)
                : GlassTheme.Brush(200, 228, 255, 135);
            _ghostSlot.Visibility = Visibility.Visible;

            // Hairline vertical alignment guides
            SolidColorBrush guideBrush = GlassTheme.Brush(170, 215, 255, 115);
            DoubleCollection dashes = new DoubleCollection { 4, 4 };
            foreach (double gx in result.VerticalGuides)
            {
                Line line = new Line
                {
                    X1 = gx - Left,
                    Y1 = 0,
                    X2 = gx - Left,
                    Y2 = Height,
                    Stroke = guideBrush,
                    StrokeThickness = 1,
                    StrokeDashArray = dashes,
                    IsHitTestVisible = false
                };
                _canvas.Children.Add(line);
            }

            // Hairline horizontal alignment guides
            foreach (double gy in result.HorizontalGuides)
            {
                Line line = new Line
                {
                    X1 = 0,
                    Y1 = gy - Top,
                    X2 = Width,
                    Y2 = gy - Top,
                    Stroke = guideBrush,
                    StrokeThickness = 1,
                    StrokeDashArray = dashes,
                    IsHitTestVisible = false
                };
                _canvas.Children.Add(line);
            }
        }

        public void HideGuides()
        {
            _ghostSlot.Visibility = Visibility.Collapsed;
            while (_canvas.Children.Count > 1)
            {
                _canvas.Children.RemoveAt(1);
            }
            if (IsVisible)
            {
                Hide();
            }
        }
    }
}
