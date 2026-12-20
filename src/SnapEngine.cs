using System;
using System.Collections.Generic;
using System.Windows;

namespace DesktopWidget
{
    public class SnapResult
    {
        public Rect TargetCard { get; set; }
        public List<double> VerticalGuides { get; set; }
        public List<double> HorizontalGuides { get; set; }
        public bool UsedFallback { get; set; }

        public SnapResult()
        {
            VerticalGuides = new List<double>();
            HorizontalGuides = new List<double>();
        }
    }

    public static class SnapEngine
    {
        public const double GridSize = 16.0;
        public const double WidgetGap = 12.0;
        public const double EdgeMargin = 16.0;
        public const double SnapThreshold = 20.0;
        public const double ShadowMargin = 12.0;

        public static SnapResult ComputeSnap(
            Rect rawCard,
            List<Rect> otherCards,
            Rect workArea,
            Rect lastValidCard)
        {
            SnapResult result = new SnapResult();
            double w = rawCard.Width;
            double h = rawCard.Height;

            double minX = workArea.Left + EdgeMargin;
            double maxX = Math.Max(minX, workArea.Right - EdgeMargin - w);
            double minY = workArea.Top + EdgeMargin;
            double maxY = Math.Max(minY, workArea.Bottom - EdgeMargin - h);

            // Track best X snap
            double bestXDist = SnapThreshold + 0.01;
            double snappedX = rawCard.Left;
            double? guideX = null;

            Action<double, double, double> trySnapX = (candidateX, currentX, lineX) =>
            {
                double dist = Math.Abs(candidateX - currentX);
                if (dist < bestXDist)
                {
                    bestXDist = dist;
                    snappedX = candidateX;
                    guideX = lineX;
                }
            };

            // Track best Y snap
            double bestYDist = SnapThreshold + 0.01;
            double snappedY = rawCard.Top;
            double? guideY = null;

            Action<double, double, double> trySnapY = (candidateY, currentY, lineY) =>
            {
                double dist = Math.Abs(candidateY - currentY);
                if (dist < bestYDist)
                {
                    bestYDist = dist;
                    snappedY = candidateY;
                    guideY = lineY;
                }
            };

            // 1. Screen safe-edge magnetic snapping
            trySnapX(minX, rawCard.Left, minX);
            trySnapX(maxX, rawCard.Left, workArea.Right - EdgeMargin);
            trySnapY(minY, rawCard.Top, minY);
            trySnapY(maxY, rawCard.Top, workArea.Bottom - EdgeMargin);

            // 2. Other-widget edge alignment & standard 12px gap snapping
            foreach (Rect o in otherCards)
            {
                // X alignments
                trySnapX(o.Left, rawCard.Left, o.Left);                                   // align left
                trySnapX(o.Right - w, rawCard.Left, o.Right);                             // align right
                trySnapX(o.Right + WidgetGap, rawCard.Left, o.Right + WidgetGap / 2.0);   // snap to right side with gap
                trySnapX(o.Left - WidgetGap - w, rawCard.Left, o.Left - WidgetGap / 2.0); // snap to left side with gap

                // Y alignments
                trySnapY(o.Top, rawCard.Top, o.Top);                                       // align top
                trySnapY(o.Bottom - h, rawCard.Top, o.Bottom);                             // align bottom
                trySnapY(o.Bottom + WidgetGap, rawCard.Top, o.Bottom + WidgetGap / 2.0);   // snap below with gap
                trySnapY(o.Top - WidgetGap - h, rawCard.Top, o.Top - WidgetGap / 2.0);     // snap above with gap
            }

            // 3. Fallback to virtual 16px grid on unsnapped axis
            if (!guideX.HasValue)
            {
                snappedX = minX + Math.Round((rawCard.Left - minX) / GridSize) * GridSize;
            }
            if (!guideY.HasValue)
            {
                snappedY = minY + Math.Round((rawCard.Top - minY) / GridSize) * GridSize;
            }

            snappedX = Clamp(snappedX, minX, maxX);
            snappedY = Clamp(snappedY, minY, maxY);

            Rect candidate = new Rect(snappedX, snappedY, w, h);

            // 4. Anti-overlap resolution
            if (HasOverlap(candidate, otherCards))
            {
                Rect resolved;
                if (TryFindNearestFreeSlot(candidate, rawCard, otherCards, minX, maxX, minY, maxY, out resolved))
                {
                    candidate = resolved;
                    guideX = null;
                    guideY = null;
                }
                else
                {
                    candidate = lastValidCard;
                    result.UsedFallback = true;
                    guideX = null;
                    guideY = null;
                }
            }

            // Add clean guide lines matching final target card
            if (guideX.HasValue) result.VerticalGuides.Add(guideX.Value);
            if (guideY.HasValue) result.HorizontalGuides.Add(guideY.Value);

            // Also highlight exact shared edges with other widgets
            foreach (Rect o in otherCards)
            {
                if (Math.Abs(candidate.Left - o.Left) < 0.5 && !result.VerticalGuides.Contains(o.Left))
                    result.VerticalGuides.Add(o.Left);
                if (Math.Abs(candidate.Right - o.Right) < 0.5 && !result.VerticalGuides.Contains(o.Right))
                    result.VerticalGuides.Add(o.Right);
                if (Math.Abs(candidate.Top - o.Top) < 0.5 && !result.HorizontalGuides.Contains(o.Top))
                    result.HorizontalGuides.Add(o.Top);
                if (Math.Abs(candidate.Bottom - o.Bottom) < 0.5 && !result.HorizontalGuides.Contains(o.Bottom))
                    result.HorizontalGuides.Add(o.Bottom);
            }

            result.TargetCard = candidate;
            return result;
        }

        public static SnapResult ComputeResizeSnap(
            double anchorLeft,
            double anchorTop,
            double rawWidth,
            double rawHeight,
            double minWidth,
            double minHeight,
            double maxWidth,
            double maxHeight,
            List<Rect> otherCards,
            Rect workArea,
            Rect lastValidCard)
        {
            SnapResult result = new SnapResult();

            double maxAllowedRight = workArea.Right - EdgeMargin;
            double maxAllowedBottom = workArea.Bottom - EdgeMargin;

            double maxW = Math.Min(maxWidth, Math.Max(minWidth, maxAllowedRight - anchorLeft));
            double maxH = Math.Min(maxHeight, Math.Max(minHeight, maxAllowedBottom - anchorTop));

            double rawRight = anchorLeft + rawWidth;
            double rawBottom = anchorTop + rawHeight;

            double bestRDist = SnapThreshold + 0.01;
            double snappedRight = rawRight;
            double? guideX = null;

            double bestBDist = SnapThreshold + 0.01;
            double snappedBottom = rawBottom;
            double? guideY = null;

            // Screen margin snap
            if (Math.Abs(maxAllowedRight - rawRight) < bestRDist)
            {
                bestRDist = Math.Abs(maxAllowedRight - rawRight);
                snappedRight = maxAllowedRight;
                guideX = maxAllowedRight;
            }
            if (Math.Abs(maxAllowedBottom - rawBottom) < bestBDist)
            {
                bestBDist = Math.Abs(maxAllowedBottom - rawBottom);
                snappedBottom = maxAllowedBottom;
                guideY = maxAllowedBottom;
            }

            // Align right/bottom edges with other widgets (flush or 12px gap)
            foreach (Rect o in otherCards)
            {
                double[] rCands = { o.Right, o.Left - WidgetGap };
                double[] rLines = { o.Right, o.Left - WidgetGap / 2.0 };
                for (int i = 0; i < rCands.Length; i++)
                {
                    double d = Math.Abs(rCands[i] - rawRight);
                    if (d < bestRDist)
                    {
                        bestRDist = d;
                        snappedRight = rCands[i];
                        guideX = rLines[i];
                    }
                }

                double[] bCands = { o.Bottom, o.Top - WidgetGap };
                double[] bLines = { o.Bottom, o.Top - WidgetGap / 2.0 };
                for (int i = 0; i < bCands.Length; i++)
                {
                    double d = Math.Abs(bCands[i] - rawBottom);
                    if (d < bestBDist)
                    {
                        bestBDist = d;
                        snappedBottom = bCands[i];
                        guideY = bLines[i];
                    }
                }
            }

            double finalW = snappedRight - anchorLeft;
            double finalH = snappedBottom - anchorTop;

            // Snap unsnapped dimension to multiples of GridSize (16px)
            if (!guideX.HasValue)
            {
                finalW = Math.Round(finalW / GridSize) * GridSize;
            }
            if (!guideY.HasValue)
            {
                finalH = Math.Round(finalH / GridSize) * GridSize;
            }

            finalW = Clamp(finalW, minWidth, maxW);
            finalH = Clamp(finalH, minHeight, maxH);

            Rect candidate = new Rect(anchorLeft, anchorTop, finalW, finalH);

            // Anti-overlap: clamp against blocking widget edges if possible, otherwise fall back
            if (HasOverlap(candidate, otherCards))
            {
                Rect clamped = ClampResizeAgainstOthers(candidate, otherCards, minWidth, minHeight);
                if (!HasOverlap(clamped, otherCards))
                {
                    candidate = clamped;
                }
                else
                {
                    candidate = lastValidCard;
                    result.UsedFallback = true;
                }
                guideX = null;
                guideY = null;
            }

            if (guideX.HasValue) result.VerticalGuides.Add(guideX.Value);
            if (guideY.HasValue) result.HorizontalGuides.Add(guideY.Value);

            result.TargetCard = candidate;
            return result;
        }

        private static Rect ClampResizeAgainstOthers(Rect candidate, List<Rect> otherCards, double minW, double minH)
        {
            double w = candidate.Width;
            double h = candidate.Height;

            foreach (Rect o in otherCards)
            {
                bool verticalOverlap = candidate.Bottom + (WidgetGap - 0.5) > o.Top && candidate.Top < o.Bottom + (WidgetGap - 0.5);
                bool horizontalOverlap = candidate.Right + (WidgetGap - 0.5) > o.Left && candidate.Left < o.Right + (WidgetGap - 0.5);

                if (verticalOverlap && horizontalOverlap)
                {
                    double maxWStop = o.Left - WidgetGap - candidate.Left;
                    double maxHStop = o.Top - WidgetGap - candidate.Top;

                    // Pick whichever axis stops closer to candidate's edge (keeps more size!)
                    double wLoss = (maxWStop >= minW) ? (w - maxWStop) : double.MaxValue;
                    double hLoss = (maxHStop >= minH) ? (h - maxHStop) : double.MaxValue;

                    if (wLoss < hLoss && maxWStop >= minW)
                    {
                        w = Math.Floor(maxWStop / GridSize) * GridSize;
                        w = Math.Max(minW, w);
                    }
                    else if (maxHStop >= minH)
                    {
                        h = Math.Floor(maxHStop / GridSize) * GridSize;
                        h = Math.Max(minH, h);
                    }
                }
            }

            return new Rect(candidate.Left, candidate.Top, w, h);
        }

        public static bool HasOverlap(Rect card, List<Rect> otherCards)
        {
            // Keep at least WidgetGap - 0.5px breathing room so cards never jam or overlap
            const double minGap = WidgetGap - 0.5;
            foreach (Rect o in otherCards)
            {
                bool separated =
                    card.Right + minGap <= o.Left ||
                    o.Right + minGap <= card.Left ||
                    card.Bottom + minGap <= o.Top ||
                    o.Bottom + minGap <= card.Top;

                if (!separated)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool TryFindNearestFreeSlot(
            Rect preferred,
            Rect rawCard,
            List<Rect> otherCards,
            double minX,
            double maxX,
            double minY,
            double maxY,
            out Rect bestSlot)
        {
            Rect localBest = preferred;
            double bestDistSq = double.MaxValue;
            bool found = false;

            double w = preferred.Width;
            double h = preferred.Height;
            double refX = rawCard.Left;
            double refY = rawCard.Top;

            Action<double, double> testCandidate = (cx, cy) =>
            {
                if (cx < minX - 0.5 || cx > maxX + 0.5 || cy < minY - 0.5 || cy > maxY + 0.5)
                    return;

                Rect test = new Rect(Clamp(cx, minX, maxX), Clamp(cy, minY, maxY), w, h);
                if (!HasOverlap(test, otherCards))
                {
                    double dx = test.Left - refX;
                    double dy = test.Top - refY;
                    double dSq = dx * dx + dy * dy;
                    if (dSq < bestDistSq)
                    {
                        bestDistSq = dSq;
                        localBest = test;
                        found = true;
                    }
                }
            };

            // Pass 1: exact gap-adjacent anchor slots around every other widget (feels super magnetic like macOS!)
            foreach (Rect o in otherCards)
            {
                double[] xs =
                {
                    o.Left,
                    o.Right - w,
                    o.Right + WidgetGap,
                    o.Left - WidgetGap - w,
                    Clamp(refX, minX, maxX)
                };
                double[] ys =
                {
                    o.Top,
                    o.Bottom - h,
                    o.Bottom + WidgetGap,
                    o.Top - WidgetGap - h,
                    Clamp(refY, minY, maxY)
                };

                foreach (double x in xs)
                {
                    foreach (double y in ys)
                    {
                        testCandidate(x, y);
                    }
                }
            }

            // Pass 2: spiral ring search on 16px grid around preferred position
            for (int radius = 1; radius <= 18; radius++)
            {
                for (int ix = -radius; ix <= radius; ix++)
                {
                    for (int iy = -radius; iy <= radius; iy++)
                    {
                        if (Math.Abs(ix) != radius && Math.Abs(iy) != radius) continue;
                        double cx = preferred.Left + ix * GridSize;
                        double cy = preferred.Top + iy * GridSize;
                        testCandidate(cx, cy);
                    }
                }
                if (found) break;
            }

            bestSlot = localBest;
            return found;
        }

        private static double Clamp(double val, double min, double max)
        {
            if (val < min) return min;
            if (val > max) return max;
            return val;
        }
    }
}
