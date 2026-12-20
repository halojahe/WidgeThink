using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace DesktopWidget
{
    public class GlassTheme
    {
        public static bool IsLight = false;

        public static SolidColorBrush TextPrimary = Brush(246, 248, 250);
        public static SolidColorBrush TextSecondary = Brush(205, 212, 218);
        public static SolidColorBrush TextMuted = Brush(146, 155, 163);
        public static SolidColorBrush TextDim = Brush(255, 255, 255, 86);

        public static SolidColorBrush BorderOuter = Brush(255, 255, 255, 38); // ~rgba(255,255,255,0.15)
        public static SolidColorBrush BorderInner = Brush(255, 255, 255, 18);
        public static SolidColorBrush Divider = Brush(255, 255, 255, 24);
        public static SolidColorBrush SurfaceSoft = Brush(255, 255, 255, 16);
        public static SolidColorBrush SurfaceHover = Brush(255, 255, 255, 30);
        public static SolidColorBrush InputBg = Brush(10, 12, 15, 96);

        public static SolidColorBrush CardRowBg = Brush(255, 255, 255, 13);
        public static SolidColorBrush CardRowBorder = Brush(255, 255, 255, 16);
        public static SolidColorBrush CardRowHover = Brush(255, 255, 255, 22);
        public static SolidColorBrush EditorBg = Brush(8, 10, 14, 62);
        public static SolidColorBrush PillBg = Brush(255, 255, 255, 10);
        public static SolidColorBrush PillActiveBg = Brush(255, 255, 255, 34);
        public static SolidColorBrush PillActiveBorder = Brush(255, 255, 255, 58);
        public static SolidColorBrush RingTrack = Brush(255, 255, 255, 28);
        public static SolidColorBrush CheckBorder = Brush(255, 255, 255, 110);
        public static SolidColorBrush ResizeStroke = Brush(255, 255, 255, 160);
        public static SolidColorBrush CalendarOtherMonth = Brush(255, 255, 255, 62);
        public static SolidColorBrush SelectedRing = Brush(255, 255, 255, 110);

        public static SolidColorBrush AccentCoral = Brush(236, 92, 88);
        public static SolidColorBrush AccentAmber = Brush(245, 198, 76);
        public static SolidColorBrush AccentBlue = Brush(106, 176, 255);
        public static SolidColorBrush AccentGreen = Brush(98, 210, 148);
        public static SolidColorBrush AccentViolet = Brush(138, 112, 255);
        public static SolidColorBrush AccentVioletHover = Brush(158, 134, 255);

        public static readonly FontFamily MainFont = new FontFamily("Segoe UI");

        public static void ApplyPalette(bool isLight)
        {
            IsLight = isLight;
            if (isLight)
            {
                // macOS Sonoma Light Glassmorphism tokens
                TextPrimary = Brush(24, 26, 30);
                TextSecondary = Brush(58, 64, 72);
                TextMuted = Brush(96, 104, 114);
                TextDim = Brush(0, 0, 0, 112);

                BorderOuter = Brush(0, 0, 0, 26); // ~rgba(0,0,0,0.10)
                BorderInner = Brush(0, 0, 0, 18);
                Divider = Brush(0, 0, 0, 22);
                SurfaceSoft = Brush(0, 0, 0, 14);
                SurfaceHover = Brush(0, 0, 0, 24);
                InputBg = Brush(255, 255, 255, 165);

                CardRowBg = Brush(255, 255, 255, 92);
                CardRowBorder = Brush(0, 0, 0, 18);
                CardRowHover = Brush(255, 255, 255, 140);
                EditorBg = Brush(255, 255, 255, 110);
                PillBg = Brush(0, 0, 0, 12);
                PillActiveBg = Brush(255, 255, 255, 175);
                PillActiveBorder = Brush(0, 0, 0, 38);
                RingTrack = Brush(0, 0, 0, 26);
                CheckBorder = Brush(0, 0, 0, 95);
                ResizeStroke = Brush(0, 0, 0, 115);
                CalendarOtherMonth = Brush(0, 0, 0, 72);
                SelectedRing = Brush(0, 0, 0, 90);

                AccentCoral = Brush(218, 56, 52);
                AccentAmber = Brush(198, 126, 0);
                AccentBlue = Brush(0, 114, 228);
                AccentGreen = Brush(24, 156, 72);
                AccentViolet = Brush(104, 72, 232);
                AccentVioletHover = Brush(124, 94, 246);
            }
            else
            {
                // macOS Sonoma Dark Glassmorphism tokens
                TextPrimary = Brush(246, 248, 250);
                TextSecondary = Brush(205, 212, 218);
                TextMuted = Brush(146, 155, 163);
                TextDim = Brush(255, 255, 255, 86);

                BorderOuter = Brush(255, 255, 255, 38);
                BorderInner = Brush(255, 255, 255, 18);
                Divider = Brush(255, 255, 255, 24);
                SurfaceSoft = Brush(255, 255, 255, 16);
                SurfaceHover = Brush(255, 255, 255, 30);
                InputBg = Brush(10, 12, 15, 96);

                CardRowBg = Brush(255, 255, 255, 13);
                CardRowBorder = Brush(255, 255, 255, 16);
                CardRowHover = Brush(255, 255, 255, 22);
                EditorBg = Brush(8, 10, 14, 62);
                PillBg = Brush(255, 255, 255, 10);
                PillActiveBg = Brush(255, 255, 255, 34);
                PillActiveBorder = Brush(255, 255, 255, 58);
                RingTrack = Brush(255, 255, 255, 28);
                CheckBorder = Brush(255, 255, 255, 110);
                ResizeStroke = Brush(255, 255, 255, 160);
                CalendarOtherMonth = Brush(255, 255, 255, 62);
                SelectedRing = Brush(255, 255, 255, 110);

                AccentCoral = Brush(236, 92, 88);
                AccentAmber = Brush(245, 198, 76);
                AccentBlue = Brush(106, 176, 255);
                AccentGreen = Brush(98, 210, 148);
                AccentViolet = Brush(138, 112, 255);
                AccentVioletHover = Brush(158, 134, 255);
            }
        }

        public static SolidColorBrush Brush(byte r, byte g, byte b, byte a = 255)
        {
            var bsh = new SolidColorBrush(Color.FromArgb(a, r, g, b));
            bsh.Freeze();
            return bsh;
        }

        public static LinearGradientBrush CreateGlassBackground(double opacity)
        {
            var grad = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1)
            };

            if (IsLight)
            {
                // Milky white frosted glass: rgba(255, 255, 255, 0.55) feel
                double lightAlpha = Math.Max(0.42, Math.Min(0.86, opacity - 0.10));
                byte aTop = (byte)Math.Round(Math.Min(0.92, lightAlpha + 0.08) * 255);
                byte aMid = (byte)Math.Round(lightAlpha * 255);
                byte aBot = (byte)Math.Round(Math.Max(0.36, lightAlpha - 0.06) * 255);

                grad.GradientStops.Add(new GradientStop(Color.FromArgb(aTop, 255, 255, 255), 0.0));
                grad.GradientStops.Add(new GradientStop(Color.FromArgb(aMid, 246, 248, 251), 0.55));
                grad.GradientStops.Add(new GradientStop(Color.FromArgb(aBot, 238, 242, 247), 1.0));
            }
            else
            {
                double clamped = Math.Max(0.35, Math.Min(0.90, opacity));
                byte aTop = (byte)Math.Round(clamped * 255);
                byte aMid = (byte)Math.Round(Math.Max(0.28, clamped - 0.06) * 255);
                byte aBot = (byte)Math.Round(Math.Max(0.25, clamped - 0.08) * 255);

                grad.GradientStops.Add(new GradientStop(Color.FromArgb(aTop, 30, 34, 38), 0.0));
                grad.GradientStops.Add(new GradientStop(Color.FromArgb(aMid, 22, 26, 30), 0.55));
                grad.GradientStops.Add(new GradientStop(Color.FromArgb(aBot, 18, 22, 25), 1.0));
            }

            grad.Freeze();
            return grad;
        }

        public static Border CreateGlassCard(double opacity, Thickness padding, out Border cardBorder)
        {
            // Outer container leaves 12px margin for soft floating shadow
            cardBorder = new Border
            {
                Background = CreateGlassBackground(opacity),
                BorderBrush = BorderOuter,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(20),
                Padding = padding,
                Margin = new Thickness(12),
                Effect = new DropShadowEffect
                {
                    Color = Colors.Black,
                    Direction = 270,
                    ShadowDepth = 6,
                    BlurRadius = 18,
                    Opacity = 0.45
                }
            };

            return cardBorder;
        }

        public static TextBlock CreateWidgetLabel(string text, SolidColorBrush color)
        {
            // Apple Sonoma wide-tracked uppercase micro-header feel
            string spaced = string.Join("\u2009", text.ToUpperInvariant().ToCharArray());
            return new TextBlock
            {
                Text = spaced,
                FontSize = 10.2,
                FontWeight = FontWeights.SemiBold,
                Foreground = color,
                VerticalAlignment = VerticalAlignment.Center
            };
        }

        public static Button CreateIconButton(string glyph, string tooltip, double fontSize = 14, double size = 22)
        {
            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.BackgroundProperty, Brushes.Transparent);
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(size / 2));

            FrameworkElementFactory cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;

            Trigger over = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            over.Setters.Add(new Setter(Border.BackgroundProperty, SurfaceHover, "bd"));
            tpl.Triggers.Add(over);

            return new Button
            {
                Width = size,
                Height = size,
                ToolTip = tooltip,
                Cursor = Cursors.Hand,
                Foreground = TextSecondary,
                Content = new TextBlock
                {
                    Text = glyph,
                    FontSize = fontSize,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, -1.5, 0, 0)
                },
                Template = tpl
            };
        }

        public static Button CreateAccentCircleButton(string glyph, string tooltip, Brush bg, Brush hoverBg, double size = 22)
        {
            ControlTemplate tpl = new ControlTemplate(typeof(Button));
            FrameworkElementFactory bd = new FrameworkElementFactory(typeof(Border));
            bd.Name = "bd";
            bd.SetValue(Border.BackgroundProperty, bg);
            bd.SetValue(Border.CornerRadiusProperty, new CornerRadius(size / 2));

            FrameworkElementFactory cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(FrameworkElement.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
            bd.AppendChild(cp);
            tpl.VisualTree = bd;

            Trigger over = new Trigger { Property = UIElement.IsMouseOverProperty, Value = true };
            over.Setters.Add(new Setter(Border.BackgroundProperty, hoverBg, "bd"));
            tpl.Triggers.Add(over);

            return new Button
            {
                Width = size,
                Height = size,
                ToolTip = tooltip,
                Cursor = Cursors.Hand,
                Content = new TextBlock
                {
                    Text = glyph,
                    FontSize = 14.5,
                    FontWeight = FontWeights.Medium,
                    Foreground = Brushes.White,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, -2, 0, 0)
                },
                Template = tpl
            };
        }

        public static TextBox CreateInputBox(string tooltip, double fontSize = 11.5)
        {
            return new TextBox
            {
                Background = InputBg,
                BorderBrush = BorderOuter,
                BorderThickness = new Thickness(1),
                Foreground = TextPrimary,
                CaretBrush = AccentBlue,
                SelectionBrush = Brush(106, 176, 255, 110),
                FontSize = fontSize,
                Padding = new Thickness(8, 4.5, 8, 4.5),
                FontFamily = MainFont,
                ToolTip = tooltip
            };
        }

        public static Style CreateThinScrollBarStyle()
        {
            Style style = new Style(typeof(ScrollBar));
            style.Setters.Add(new Setter(FrameworkElement.WidthProperty, 3.5));
            style.Setters.Add(new Setter(FrameworkElement.MinWidthProperty, 3.5));
            style.Setters.Add(new Setter(Control.BackgroundProperty, Brushes.Transparent));
            style.Setters.Add(new Setter(UIElement.OpacityProperty, 0.35));
            return style;
        }
    }

    public abstract class FloatingGlassWindow : Window
    {
        protected readonly DataStore Store;
        protected readonly WindowPosition PosState;
        protected readonly Action BuildSharedContextMenuCallback;
        protected Border GlassCard;
        public double CardWidthPx;
        public double CardHeightPx;
        public readonly double DefaultCardWidth;
        public readonly double DefaultCardHeight;
        public readonly double MinCardWidth;
        public readonly double MinCardHeight;
        public readonly double MaxCardWidth;
        public readonly double MaxCardHeight;

        private readonly Func<ContextMenu> _contextMenuFactory;
        private Func<FloatingGlassWindow, List<Rect>> _otherCardsProvider;
        private SnapGuideOverlay _guideOverlay;
        private Border _resizeGrip;
        private Path _resizeArc;

        private bool _isDragging;
        private Point _dragStartScreen;
        private double _dragStartLeft;
        private double _dragStartTop;
        private Rect _lastValidCard;
        private SnapResult _lastSnapResult;

        private bool _isResizing;
        private Point _resizeStartScreen;
        private double _resizeStartW;
        private double _resizeStartH;
        private Rect _resizeLastValidCard;
        private SnapResult _resizeLastSnap;

        protected FloatingGlassWindow(
            DataStore store,
            WindowPosition posState,
            double cardWidth,
            double cardHeight,
            double minCardWidth,
            double minCardHeight,
            double maxCardWidth,
            double maxCardHeight,
            Thickness cardPadding,
            Func<ContextMenu> contextMenuFactory)
        {
            Store = store;
            PosState = posState;
            DefaultCardWidth = cardWidth;
            DefaultCardHeight = cardHeight;
            MinCardWidth = minCardWidth;
            MinCardHeight = minCardHeight;
            MaxCardWidth = maxCardWidth;
            MaxCardHeight = maxCardHeight;

            // Restore persisted size if valid
            if (posState.Width.HasValue && posState.Width.Value >= minCardWidth && posState.Width.Value <= maxCardWidth)
                CardWidthPx = posState.Width.Value;
            else
                CardWidthPx = cardWidth;

            if (posState.Height.HasValue && posState.Height.Value >= minCardHeight && posState.Height.Value <= maxCardHeight)
                CardHeightPx = posState.Height.Value;
            else
                CardHeightPx = cardHeight;

            _contextMenuFactory = contextMenuFactory;

            // +24px for 12px drop-shadow breathing margin on each side
            Width = CardWidthPx + SnapEngine.ShadowMargin * 2;
            Height = CardHeightPx + SnapEngine.ShadowMargin * 2;
            ResizeMode = ResizeMode.NoResize;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            ShowInTaskbar = false;
            Background = Brushes.Transparent;
            FontFamily = GlassTheme.MainFont;
            UseLayoutRounding = true;
            SnapsToDevicePixels = true;
            TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);

            GlassTheme.CreateGlassCard(store.Data.Settings.GlassOpacity, cardPadding, out GlassCard);

            Grid host = new Grid();
            host.Children.Add(GlassCard);

            _resizeGrip = BuildResizeGrip();
            host.Children.Add(_resizeGrip);

            Content = host;

            MouseEnter += (s, e) =>
            {
                if (!Store.Data.Settings.Locked && _resizeGrip != null)
                {
                    AnimateOpacity(_resizeGrip, 0.78, 120);
                }
            };
            MouseLeave += (s, e) =>
            {
                if (!_isResizing && _resizeGrip != null)
                {
                    AnimateOpacity(_resizeGrip, 0.0, 180);
                }
            };

            SourceInitialized += (s, e) =>
            {
                Win32Interop.PrepareToolWindow(this);
                ApplyZOrder();
            };

            MouseRightButtonUp += (s, e) =>
            {
                if (!_isDragging && !_isResizing && _contextMenuFactory != null && (e.OriginalSource == GlassCard || e.OriginalSource is FrameworkElement))
                {
                    ContextMenu cm = _contextMenuFactory();
                    cm.IsOpen = true;
                }
            };
        }

        private Border BuildResizeGrip()
        {
            // Subtle bottom-right macOS corner arc indicator (hidden until hover)
            _resizeArc = new Path
            {
                Data = Geometry.Parse("M 0,10 A 10,10 0 0 0 10,0"),
                Stroke = GlassTheme.ResizeStroke,
                StrokeThickness = 1.6,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 5, 5),
                IsHitTestVisible = false
            };

            Border grip = new Border
            {
                Width = 22,
                Height = 22,
                Background = Brushes.Transparent,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, SnapEngine.ShadowMargin + 1, SnapEngine.ShadowMargin + 1),
                Cursor = Cursors.SizeNWSE,
                Opacity = 0.0,
                ToolTip = "Tarik untuk ubah ukuran (snap grid 16px)",
                Child = _resizeArc
            };

            grip.MouseLeftButtonDown += (s, e) =>
            {
                if (e.ButtonState != MouseButtonState.Pressed || Store.Data.Settings.Locked)
                    return;

                BeginAnimation(WidthProperty, null);
                BeginAnimation(HeightProperty, null);

                _isResizing = true;
                _resizeStartScreen = grip.PointToScreen(e.GetPosition(grip));
                _resizeStartW = CardWidthPx;
                _resizeStartH = CardHeightPx;
                _resizeLastValidCard = GetCardRect();
                _resizeLastSnap = null;

                grip.CaptureMouse();
                e.Handled = true;
            };

            grip.MouseMove += (s, e) =>
            {
                if (!_isResizing) return;

                Point curScreen = grip.PointToScreen(e.GetPosition(grip));
                PresentationSource src = PresentationSource.FromVisual(this);
                double dpiX = (src != null && src.CompositionTarget != null) ? src.CompositionTarget.TransformFromDevice.M11 : 1.0;
                double dpiY = (src != null && src.CompositionTarget != null) ? src.CompositionTarget.TransformFromDevice.M22 : 1.0;

                double rawW = Math.Max(MinCardWidth, Math.Min(MaxCardWidth, _resizeStartW + (curScreen.X - _resizeStartScreen.X) * dpiX));
                double rawH = Math.Max(MinCardHeight, Math.Min(MaxCardHeight, _resizeStartH + (curScreen.Y - _resizeStartScreen.Y) * dpiY));

                CardWidthPx = rawW;
                CardHeightPx = rawH;
                Width = rawW + SnapEngine.ShadowMargin * 2;
                Height = rawH + SnapEngine.ShadowMargin * 2;

                if (_otherCardsProvider != null)
                {
                    List<Rect> others = _otherCardsProvider(this);
                    _resizeLastSnap = SnapEngine.ComputeResizeSnap(
                        Left + SnapEngine.ShadowMargin,
                        Top + SnapEngine.ShadowMargin,
                        rawW, rawH,
                        MinCardWidth, MinCardHeight,
                        MaxCardWidth, MaxCardHeight,
                        others,
                        SystemParameters.WorkArea,
                        _resizeLastValidCard);

                    if (_guideOverlay != null)
                    {
                        _guideOverlay.ShowGuides(_resizeLastSnap);
                    }
                }
            };

            MouseButtonEventHandler finishResize = (s, e) =>
            {
                if (!_isResizing) return;
                _isResizing = false;
                if (grip.IsMouseCaptured) grip.ReleaseMouseCapture();
                if (_guideOverlay != null) _guideOverlay.HideGuides();

                if (_resizeLastSnap != null)
                {
                    double targetW = _resizeLastSnap.TargetCard.Width;
                    double targetH = _resizeLastSnap.TargetCard.Height;
                    CardWidthPx = targetW;
                    CardHeightPx = targetH;
                    PosState.Width = targetW;
                    PosState.Height = targetH;
                    Store.Save();
                    AnimateToSnappedSize(targetW, targetH);
                }
                else
                {
                    PosState.Width = CardWidthPx;
                    PosState.Height = CardHeightPx;
                    Store.Save();
                }

                if (!IsMouseOver) AnimateOpacity(_resizeGrip, 0.0, 160);
                e.Handled = true;
            };

            grip.MouseLeftButtonUp += finishResize;
            grip.LostMouseCapture += (s, e) =>
            {
                if (!_isResizing) return;
                _isResizing = false;
                if (_guideOverlay != null) _guideOverlay.HideGuides();
            };

            return grip;
        }

        private void AnimateToSnappedSize(double targetCardW, double targetCardH)
        {
            double winW = targetCardW + SnapEngine.ShadowMargin * 2;
            double winH = targetCardH + SnapEngine.ShadowMargin * 2;
            CubicEase ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            Duration dur = new Duration(TimeSpan.FromMilliseconds(125));

            DoubleAnimation animW = new DoubleAnimation(Width, winW, dur) { EasingFunction = ease };
            DoubleAnimation animH = new DoubleAnimation(Height, winH, dur) { EasingFunction = ease };

            animW.Completed += (s, e) =>
            {
                BeginAnimation(WidthProperty, null);
                BeginAnimation(HeightProperty, null);
                Width = winW;
                Height = winH;
                CardWidthPx = targetCardW;
                CardHeightPx = targetCardH;
            };

            BeginAnimation(WidthProperty, animW);
            BeginAnimation(HeightProperty, animH);
        }

        public void ResetSizeToDefault(bool save)
        {
            BeginAnimation(WidthProperty, null);
            BeginAnimation(HeightProperty, null);
            CardWidthPx = DefaultCardWidth;
            CardHeightPx = DefaultCardHeight;
            Width = DefaultCardWidth + SnapEngine.ShadowMargin * 2;
            Height = DefaultCardHeight + SnapEngine.ShadowMargin * 2;
            PosState.Width = DefaultCardWidth;
            PosState.Height = DefaultCardHeight;
            if (save) Store.Save();
        }

        private static void AnimateOpacity(UIElement el, double to, int ms)
        {
            DoubleAnimation anim = new DoubleAnimation(to, new Duration(TimeSpan.FromMilliseconds(ms)));
            el.BeginAnimation(UIElement.OpacityProperty, anim);
        }

        public void ConfigureSnap(Func<FloatingGlassWindow, List<Rect>> otherCardsProvider, SnapGuideOverlay guideOverlay)
        {
            _otherCardsProvider = otherCardsProvider;
            _guideOverlay = guideOverlay;
        }

        public Rect GetCardRect()
        {
            return new Rect(
                Left + SnapEngine.ShadowMargin,
                Top + SnapEngine.ShadowMargin,
                CardWidthPx,
                CardHeightPx);
        }

        public void ApplyOpacity(double opacity)
        {
            if (GlassCard != null)
            {
                GlassCard.Background = GlassTheme.CreateGlassBackground(opacity);
            }
        }

        public virtual void RefreshTheme()
        {
            if (GlassCard != null)
            {
                GlassCard.Background = GlassTheme.CreateGlassBackground(Store.Data.Settings.GlassOpacity);
                GlassCard.BorderBrush = GlassTheme.BorderOuter;
                DropShadowEffect eff = GlassCard.Effect as DropShadowEffect;
                if (eff != null)
                {
                    eff.Opacity = GlassTheme.IsLight ? 0.20 : 0.45;
                }
            }
            if (_resizeArc != null)
            {
                _resizeArc.Stroke = GlassTheme.ResizeStroke;
            }
        }

        public void ApplyZOrder()
        {
            Win32Interop.SetZOrder(this, Store.Data.Settings.AlwaysOnTop, Store.Data.Settings.DesktopLayer);
        }

        public void SetPosition(double left, double top, bool save)
        {
            BeginAnimation(LeftProperty, null);
            BeginAnimation(TopProperty, null);
            Left = left;
            Top = top;
            PosState.Left = left;
            PosState.Top = top;
            if (save) Store.Save();
        }

        private void AnimateToSnappedPosition(double targetLeft, double targetTop)
        {
            CubicEase ease = new CubicEase { EasingMode = EasingMode.EaseOut };
            Duration dur = new Duration(TimeSpan.FromMilliseconds(145));

            DoubleAnimation animX = new DoubleAnimation(Left, targetLeft, dur) { EasingFunction = ease };
            DoubleAnimation animY = new DoubleAnimation(Top, targetTop, dur) { EasingFunction = ease };

            animX.Completed += (s, e) =>
            {
                BeginAnimation(LeftProperty, null);
                BeginAnimation(TopProperty, null);
                Left = targetLeft;
                Top = targetTop;
                PosState.Left = targetLeft;
                PosState.Top = targetTop;
                Store.Save();
                ApplyZOrder();
            };

            BeginAnimation(LeftProperty, animX);
            BeginAnimation(TopProperty, animY);
        }

        public void ApplySavedOrDefaultPosition(double defaultLeft, double defaultTop)
        {
            Rect work = SystemParameters.WorkArea;
            if (PosState.Left.HasValue && PosState.Top.HasValue &&
                PosState.Left.Value >= work.Left - 80 && PosState.Left.Value <= work.Right - 40 &&
                PosState.Top.Value >= work.Top - 30 && PosState.Top.Value <= work.Bottom - 40)
            {
                Left = PosState.Left.Value;
                Top = PosState.Top.Value;
            }
            else
            {
                Left = defaultLeft;
                Top = defaultTop;
            }
        }

        protected void AttachDragHandler(UIElement dragElement)
        {
            dragElement.MouseLeftButtonDown += (s, e) =>
            {
                if (e.ButtonState != MouseButtonState.Pressed || Store.Data.Settings.Locked)
                    return;

                BeginAnimation(LeftProperty, null);
                BeginAnimation(TopProperty, null);

                _isDragging = true;
                _dragStartScreen = dragElement.PointToScreen(e.GetPosition(dragElement));
                _dragStartLeft = Left;
                _dragStartTop = Top;
                _lastValidCard = GetCardRect();
                _lastSnapResult = null;

                // Subtle lift effect while dragging
                if (GlassCard != null) GlassCard.Opacity = 0.92;

                dragElement.CaptureMouse();
                e.Handled = true;
            };

            dragElement.MouseMove += (s, e) =>
            {
                if (!_isDragging) return;

                Point curScreen = dragElement.PointToScreen(e.GetPosition(dragElement));
                // Convert physical screen delta to WPF DIP delta
                PresentationSource src = PresentationSource.FromVisual(this);
                double dpiX = (src != null && src.CompositionTarget != null) ? src.CompositionTarget.TransformFromDevice.M11 : 1.0;
                double dpiY = (src != null && src.CompositionTarget != null) ? src.CompositionTarget.TransformFromDevice.M22 : 1.0;

                double dx = (curScreen.X - _dragStartScreen.X) * dpiX;
                double dy = (curScreen.Y - _dragStartScreen.Y) * dpiY;

                Left = _dragStartLeft + dx;
                Top = _dragStartTop + dy;

                if (_otherCardsProvider != null)
                {
                    List<Rect> others = _otherCardsProvider(this);
                    _lastSnapResult = SnapEngine.ComputeSnap(GetCardRect(), others, SystemParameters.WorkArea, _lastValidCard);
                    if (_guideOverlay != null)
                    {
                        _guideOverlay.ShowGuides(_lastSnapResult);
                    }
                }
            };

            MouseButtonEventHandler finishDrag = (s, e) =>
            {
                if (!_isDragging) return;
                _isDragging = false;
                if (dragElement.IsMouseCaptured) dragElement.ReleaseMouseCapture();
                if (GlassCard != null) GlassCard.Opacity = 1.0;
                if (_guideOverlay != null) _guideOverlay.HideGuides();

                if (_lastSnapResult != null)
                {
                    double targetLeft = _lastSnapResult.TargetCard.Left - SnapEngine.ShadowMargin;
                    double targetTop = _lastSnapResult.TargetCard.Top - SnapEngine.ShadowMargin;
                    PosState.Left = targetLeft;
                    PosState.Top = targetTop;
                    Store.Save();
                    AnimateToSnappedPosition(targetLeft, targetTop);
                }
                else
                {
                    PosState.Left = Left;
                    PosState.Top = Top;
                    Store.Save();
                    ApplyZOrder();
                }

                e.Handled = true;
            };

            dragElement.MouseLeftButtonUp += finishDrag;
            dragElement.LostMouseCapture += (s, e) =>
            {
                if (!_isDragging) return;
                _isDragging = false;
                if (GlassCard != null) GlassCard.Opacity = 1.0;
                if (_guideOverlay != null) _guideOverlay.HideGuides();
            };
        }
    }
}
