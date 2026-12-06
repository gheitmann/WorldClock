using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;

namespace WorldClock
{
    internal sealed class ClockRenderContext
    {
        internal DateTime Time;
        internal DateTime UtcNow;
        internal string City;
        internal string TimeZoneDescription;
        internal ClockFaceType FaceType;
        internal bool Use24Hour;
        internal bool ShowSeconds;
        internal bool ShowDate;
        internal string DateText;
        internal Color Accent;
        internal CultureInfo Culture;
        internal bool German;
        internal bool IsMain;
    }

    internal static class ClockRenderer
    {
        private static readonly Color TextPrimary = Color.FromArgb(245, 246, 250);
        private static readonly Color TextSecondary = Color.FromArgb(175, 185, 200);
        private static readonly Color PanelTop = Color.FromArgb(215, 10, 14, 22);
        private static readonly Color PanelBottom = Color.FromArgb(185, 24, 32, 48);

        private static readonly int[] SegmentMasks =
        {
            0x3F, 0x06, 0x5B, 0x4F, 0x66, 0x6D, 0x7D, 0x07, 0x7F, 0x6F
        };

        private static readonly int[][] DicePips =
        {
            new int[0],
            new[] { 1, 1 },
            new[] { 0, 0, 2, 2 },
            new[] { 0, 0, 1, 1, 2, 2 },
            new[] { 0, 0, 2, 0, 0, 2, 2, 2 },
            new[] { 0, 0, 2, 0, 0, 2, 2, 2, 1, 1 },
            new[] { 0, 0, 0, 1, 0, 2, 2, 0, 2, 1, 2, 2 },
            new[] { 0, 0, 0, 1, 0, 2, 2, 0, 2, 1, 2, 2, 1, 1 },
            new[] { 0, 0, 0, 1, 0, 2, 1, 0, 1, 2, 2, 0, 2, 1, 2, 2 },
            new[] { 0, 0, 0, 1, 0, 2, 1, 0, 1, 1, 1, 2, 2, 0, 2, 1, 2, 2 }
        };

        internal static string FormatTime(DateTime time, bool use24Hour, bool showSeconds)
        {
            if (use24Hour)
            {
                return time.ToString(showSeconds ? "HH:mm:ss" : "HH:mm");
            }
            return time.ToString(showSeconds ? "h:mm:ss tt" : "h:mm tt");
        }

        internal static void Render(Graphics graphics, int width, int height, ClockRenderContext context)
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            graphics.Clear(Color.Transparent);

            if (width < 32 || height < 32)
            {
                return;
            }

            RectangleF bounds = new RectangleF(0, 0, width, height);
            DrawPanel(graphics, bounds, context.Accent, context.FaceType == ClockFaceType.Analog);

            switch (context.FaceType)
            {
                case ClockFaceType.Digital:
                    DrawDigital(graphics, width, height, context);
                    break;
                case ClockFaceType.Text:
                    DrawTextClock(graphics, width, height, context);
                    break;
                case ClockFaceType.Binary:
                    DrawBinary(graphics, width, height, context);
                    break;
                case ClockFaceType.Dice:
                    DrawDice(graphics, width, height, context);
                    break;
                case ClockFaceType.Enigma:
                    DrawEnigma(graphics, width, height, context);
                    break;
                case ClockFaceType.Tron:
                    DrawTron(graphics, width, height, context);
                    break;
                default:
                    DrawAnalog(graphics, width, height, context);
                    break;
            }
        }

        private static void DrawPanel(Graphics graphics, RectangleF bounds, Color accent, bool circular)
        {
            RectangleF panel = new RectangleF(1, 1, bounds.Width - 2, bounds.Height - 2);
            using (LinearGradientBrush brush = new LinearGradientBrush(panel, PanelTop, PanelBottom, 90f))
            {
                if (circular)
                {
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        path.AddEllipse(panel);
                        graphics.FillPath(brush, path);
                    }
                }
                else
                {
                    using (GraphicsPath path = RoundedRect(panel, Math.Min(panel.Width, panel.Height) * 0.06f))
                    {
                        graphics.FillPath(brush, path);
                    }
                }
            }

            using (Pen border = new Pen(Color.FromArgb(190, accent), Math.Max(1.5f, panel.Width * 0.004f)))
            {
                if (circular)
                {
                    graphics.DrawEllipse(border, panel);
                }
                else
                {
                    using (GraphicsPath path = RoundedRect(panel, Math.Min(panel.Width, panel.Height) * 0.06f))
                    {
                        graphics.DrawPath(border, path);
                    }
                }
            }
        }

        private static GraphicsPath RoundedRect(RectangleF rect, float radius)
        {
            float diameter = Math.Max(1f, radius * 2f);
            GraphicsPath path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void FillRounded(Graphics graphics, Brush brush, RectangleF rect, float radius)
        {
            if (rect.Width <= 0 || rect.Height <= 0)
            {
                return;
            }
            using (GraphicsPath path = RoundedRect(rect, radius))
            {
                graphics.FillPath(brush, path);
            }
        }

        private static void DrawCentered(Graphics graphics, string text, Font font, Brush brush,
            float x, float y, float width, float height)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                format.Trimming = StringTrimming.EllipsisCharacter;
                format.FormatFlags = StringFormatFlags.NoWrap;
                graphics.DrawString(text, font, brush, new RectangleF(x, y, width, height), format);
            }
        }

        private static void DrawLabelPair(Graphics graphics, int width, int height, ClockRenderContext context,
            Color accent)
        {
            if (height < 120)
            {
                return;
            }

            using (Font cityFont = new Font("Segoe UI", Math.Max(9f, height * 0.032f), FontStyle.Bold, GraphicsUnit.Pixel))
            using (Font dateFont = new Font("Segoe UI", Math.Max(8f, height * 0.026f), FontStyle.Regular, GraphicsUnit.Pixel))
            using (SolidBrush cityBrush = new SolidBrush(Color.FromArgb(235, accent)))
            using (SolidBrush dateBrush = new SolidBrush(TextSecondary))
            {
                DrawCentered(graphics, context.City, cityFont, cityBrush, width * 0.05f, height * 0.025f,
                    width * 0.90f, height * 0.09f);
                if (context.ShowDate)
                {
                    DrawCentered(graphics, context.DateText, dateFont, dateBrush, width * 0.05f, height * 0.885f,
                        width * 0.90f, height * 0.08f);
                }
            }
        }

        private static void DrawAnalog(Graphics graphics, int width, int height, ClockRenderContext context)
        {
            float centerX = width / 2f;
            float centerY = height * 0.485f;
            float radius = Math.Min(width, height) * 0.395f;
            Color accent = context.Accent;

            using (SolidBrush dialBrush = new SolidBrush(Color.FromArgb(120, 4, 7, 12)))
            {
                graphics.FillEllipse(dialBrush, centerX - radius, centerY - radius, radius * 2f, radius * 2f);
            }
            using (Pen ring = new Pen(Color.FromArgb(120, accent), Math.Max(1f, radius * 0.012f)))
            {
                graphics.DrawEllipse(ring, centerX - radius, centerY - radius, radius * 2f, radius * 2f);
                graphics.DrawEllipse(ring, centerX - radius * 0.92f, centerY - radius * 0.92f,
                    radius * 1.84f, radius * 1.84f);
            }

            using (SolidBrush majorBrush = new SolidBrush(Color.FromArgb(235, TextPrimary)))
            using (SolidBrush minorBrush = new SolidBrush(Color.FromArgb(120, TextSecondary)))
            {
                for (int i = 0; i < 60; i++)
                {
                    double angle = (i * 6.0 - 90.0) * Math.PI / 180.0;
                    bool major = i % 5 == 0;
                    float outer = radius * 0.90f;
                    float inner = radius * (major ? 0.78f : 0.84f);
                    float thickness = major ? Math.Max(2f, radius * 0.018f) : Math.Max(1f, radius * 0.008f);
                    using (Pen tick = new Pen(major ? majorBrush : minorBrush, thickness))
                    {
                        tick.StartCap = LineCap.Round;
                        tick.EndCap = LineCap.Round;
                        graphics.DrawLine(tick,
                            centerX + (float)Math.Cos(angle) * inner,
                            centerY + (float)Math.Sin(angle) * inner,
                            centerX + (float)Math.Cos(angle) * outer,
                            centerY + (float)Math.Sin(angle) * outer);
                    }
                }
            }

            float numeralSize = Math.Max(9f, radius * 0.155f);
            using (Font numeralFont = new Font("Segoe UI", numeralSize, FontStyle.Regular, GraphicsUnit.Pixel))
            using (SolidBrush numeralBrush = new SolidBrush(Color.FromArgb(225, TextPrimary)))
            {
                for (int hour = 1; hour <= 12; hour++)
                {
                    double angle = (hour * 30.0 - 90.0) * Math.PI / 180.0;
                    float x = centerX + (float)Math.Cos(angle) * radius * 0.66f;
                    float y = centerY + (float)Math.Sin(angle) * radius * 0.66f;
                    string text = hour.ToString(CultureInfo.InvariantCulture);
                    SizeF size = graphics.MeasureString(text, numeralFont);
                    graphics.DrawString(text, numeralFont, numeralBrush, x - size.Width / 2f, y - size.Height / 2f);
                }
            }

            DateTime time = context.Time;
            float hourAngle = ((time.Hour % 12) + time.Minute / 60f + time.Second / 3600f) * 30f - 90f;
            float minuteAngle = (time.Minute + time.Second / 60f) * 6f - 90f;
            float secondAngle = time.Second * 6f - 90f;

            DrawHand(graphics, centerX, centerY, radius * 0.48f, radius * 0.045f, hourAngle,
                Color.FromArgb(240, TextPrimary));
            DrawHand(graphics, centerX, centerY, radius * 0.70f, radius * 0.030f, minuteAngle,
                Color.FromArgb(240, TextPrimary));
            if (context.ShowSeconds)
            {
                DrawHand(graphics, centerX, centerY, radius * 0.82f, radius * 0.012f, secondAngle,
                    Color.FromArgb(240, accent));
            }

            using (SolidBrush cap = new SolidBrush(Color.FromArgb(255, accent)))
            {
                graphics.FillEllipse(cap, centerX - radius * 0.035f, centerY - radius * 0.035f,
                    radius * 0.07f, radius * 0.07f);
            }
            using (SolidBrush capInner = new SolidBrush(Color.FromArgb(255, 12, 16, 24)))
            {
                graphics.FillEllipse(capInner, centerX - radius * 0.015f, centerY - radius * 0.015f,
                    radius * 0.03f, radius * 0.03f);
            }

            DrawLabelPair(graphics, width, height, context, accent);
        }

        private static void DrawHand(Graphics graphics, float centerX, float centerY, float length,
            float thickness, float angleDegrees, Color color)
        {
            double angle = angleDegrees * Math.PI / 180.0;
            using (Pen pen = new Pen(color, Math.Max(1.5f, thickness)))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                graphics.DrawLine(pen, centerX, centerY,
                    centerX + (float)Math.Cos(angle) * length,
                    centerY + (float)Math.Sin(angle) * length);
            }
        }

        private static void DrawDigital(Graphics graphics, int width, int height, ClockRenderContext context)
        {
            DateTime time = context.Time;
            int hour = context.Use24Hour ? time.Hour : (time.Hour % 12 == 0 ? 12 : time.Hour % 12);
            string digits = string.Format("{0:00}{1:00}", hour, time.Minute);
            if (context.ShowSeconds)
            {
                digits += string.Format("{0:00}", time.Second);
            }

            int digitCount = digits.Length;
            int colonCount = context.ShowSeconds ? 2 : 1;
            int itemCount = digitCount + colonCount;
            float available = width * 0.86f;
            float unit = available / (digitCount + colonCount * 0.36f + (itemCount - 1) * 0.13f);
            float cellHeight = Math.Min(height * 0.40f, unit / 0.56f);
            float cellWidth = cellHeight * 0.56f;
            float colonWidth = cellWidth * 0.36f;
            float gap = cellWidth * 0.13f;
            float totalWidth = digitCount * cellWidth + colonCount * colonWidth + (itemCount - 1) * gap;
            float x = (width - totalWidth) / 2f;
            float y = height * 0.255f;
            float thickness = cellWidth * 0.16f;
            bool colonOn = !context.ShowSeconds || time.Second % 2 == 0;

            using (SolidBrush glowBrush = new SolidBrush(Color.FromArgb(38, context.Accent)))
            using (SolidBrush digitBrush = new SolidBrush(Color.FromArgb(245, TextPrimary)))
            using (SolidBrush accentBrush = new SolidBrush(Color.FromArgb(235, context.Accent)))
            {
                for (int i = 0; i < digitCount; i++)
                {
                    if (i == 2 || (i == 4 && context.ShowSeconds))
                    {
                        DrawColon(graphics, x, y + cellHeight * 0.22f, colonWidth, cellHeight, thickness,
                            colonOn, accentBrush);
                        x += colonWidth + gap;
                    }

                    int digit = digits[i] - '0';
                    RectangleF cell = new RectangleF(x, y, cellWidth, cellHeight);
                    DrawSevenSegment(graphics, cell, digit, thickness, glowBrush, digitBrush);
                    x += cellWidth + gap;
                }
            }

            if (!context.Use24Hour)
            {
                using (Font periodFont = new Font("Segoe UI", Math.Max(8f, height * 0.045f), FontStyle.Bold, GraphicsUnit.Pixel))
                using (SolidBrush periodBrush = new SolidBrush(Color.FromArgb(220, context.Accent)))
                {
                    string period = time.Hour < 12 ? "AM" : "PM";
                    graphics.DrawString(period, periodFont, periodBrush,
                        width * 0.86f, y + cellHeight * 0.62f);
                }
            }

            if (context.ShowDate)
            {
                using (Font dateFont = new Font("Segoe UI", Math.Max(8f, height * 0.038f), FontStyle.Regular, GraphicsUnit.Pixel))
                using (SolidBrush dateBrush = new SolidBrush(TextSecondary))
                {
                    DrawCentered(graphics, context.DateText, dateFont, dateBrush,
                        width * 0.05f, height * 0.74f, width * 0.90f, height * 0.10f);
                }
            }

            using (Font cityFont = new Font("Segoe UI", Math.Max(8f, height * 0.032f), FontStyle.Bold, GraphicsUnit.Pixel))
            using (SolidBrush cityBrush = new SolidBrush(Color.FromArgb(220, context.Accent)))
            {
                DrawCentered(graphics, context.City, cityFont, cityBrush,
                    width * 0.05f, height * 0.04f, width * 0.90f, height * 0.08f);
            }
        }

        private static void DrawColon(Graphics graphics, float x, float y, float width, float height,
            float thickness, bool on, Brush brush)
        {
            float size = Math.Max(3f, thickness * 0.95f);
            using (SolidBrush dim = new SolidBrush(Color.FromArgb(50, TextSecondary)))
            {
                Brush active = on ? brush : dim;
                graphics.FillEllipse(active, x + (width - size) / 2f, y + height * 0.12f, size, size);
                graphics.FillEllipse(active, x + (width - size) / 2f, y + height * 0.58f, size, size);
            }
        }

        private static RectangleF[] SegmentRects(RectangleF cell, float thickness)
        {
            float t = thickness;
            float half = cell.Height / 2f;
            RectangleF[] rects = new RectangleF[7];
            rects[0] = new RectangleF(cell.X + t, cell.Y, cell.Width - 2f * t, t);
            rects[1] = new RectangleF(cell.Right - t, cell.Y + t, t, half - 1.5f * t);
            rects[2] = new RectangleF(cell.Right - t, cell.Y + half + t * 0.5f, t, half - 1.5f * t);
            rects[3] = new RectangleF(cell.X + t, cell.Bottom - t, cell.Width - 2f * t, t);
            rects[4] = new RectangleF(cell.X, cell.Y + half + t * 0.5f, t, half - 1.5f * t);
            rects[5] = new RectangleF(cell.X, cell.Y + t, t, half - 1.5f * t);
            rects[6] = new RectangleF(cell.X + t, cell.Y + half - t * 0.5f, cell.Width - 2f * t, t);
            return rects;
        }

        private static void DrawSevenSegment(Graphics graphics, RectangleF cell, int digit, float thickness,
            Brush glowBrush, Brush digitBrush)
        {
            int mask = SegmentMasks[digit];
            RectangleF[] segments = SegmentRects(cell, thickness);
            float radius = thickness * 0.30f;
            for (int i = 0; i < 7; i++)
            {
                if ((mask & (1 << i)) == 0)
                {
                    continue;
                }
                RectangleF glowRect = segments[i];
                glowRect.Inflate(thickness * 0.30f, thickness * 0.30f);
                FillRounded(graphics, glowBrush, glowRect, radius);
                FillRounded(graphics, digitBrush, segments[i], radius);
            }
        }

        private static void DrawTextClock(Graphics graphics, int width, int height, ClockRenderContext context)
        {
            string phrase;
            string period;
            BuildTextClock(context, out phrase, out period);

            float size = height * 0.155f;
            float minSize = Math.Max(8f, height * 0.045f);
            string[] words = phrase.Split(' ');
            Font font = null;
            string[] lines = null;
            while (size >= minSize)
            {
                Font candidate = new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Pixel);
                string[] candidateLines = WrapWords(graphics, words, candidate, width * 0.86f);
                float totalHeight = candidateLines.Length * size * 1.12f;
                bool fits = totalHeight <= height * 0.46f;
                if (fits)
                {
                    foreach (string line in candidateLines)
                    {
                        if (graphics.MeasureString(line, candidate).Width > width * 0.88f)
                        {
                            fits = false;
                            break;
                        }
                    }
                }
                if (fits)
                {
                    font = candidate;
                    lines = candidateLines;
                    break;
                }
                candidate.Dispose();
                size -= Math.Max(1f, height * 0.004f);
            }
            if (font == null)
            {
                font = new Font("Segoe UI", minSize, FontStyle.Bold, GraphicsUnit.Pixel);
                lines = WrapWords(graphics, words, font, width * 0.88f);
            }

            using (font)
            using (SolidBrush phraseBrush = new SolidBrush(Color.FromArgb(245, TextPrimary)))
            using (Font periodFont = new Font("Segoe UI", Math.Max(8f, height * 0.038f), FontStyle.Regular, GraphicsUnit.Pixel))
            using (SolidBrush periodBrush = new SolidBrush(Color.FromArgb(220, context.Accent)))
            using (Font dateFont = new Font("Segoe UI", Math.Max(8f, height * 0.032f), FontStyle.Regular, GraphicsUnit.Pixel))
            using (SolidBrush dateBrush = new SolidBrush(TextSecondary))
            {
                float lineHeight = font.Size * 1.12f;
                float total = lines.Length * lineHeight;
                float y = height * 0.50f - total / 2f;
                foreach (string line in lines)
                {
                    DrawCentered(graphics, line, font, phraseBrush, width * 0.04f, y, width * 0.92f, lineHeight);
                    y += lineHeight;
                }

                DrawCentered(graphics, period, periodFont, periodBrush, width * 0.05f,
                    height * 0.72f, width * 0.90f, height * 0.07f);
                if (context.ShowDate)
                {
                    DrawCentered(graphics, context.DateText, dateFont, dateBrush, width * 0.05f,
                        height * 0.80f, width * 0.90f, height * 0.07f);
                }
                using (Font cityFont = new Font("Segoe UI", Math.Max(8f, height * 0.030f), FontStyle.Bold, GraphicsUnit.Pixel))
                using (SolidBrush cityBrush = new SolidBrush(Color.FromArgb(210, context.Accent)))
                {
                    DrawCentered(graphics, context.City, cityFont, cityBrush, width * 0.05f,
                        height * 0.05f, width * 0.90f, height * 0.07f);
                }
            }
        }

        private static string[] WrapWords(Graphics graphics, string[] words, Font font, float maxWidth)
        {
            System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string>();
            string current = string.Empty;
            foreach (string word in words)
            {
                string candidate = current.Length == 0 ? word : current + " " + word;
                if (current.Length > 0 && graphics.MeasureString(candidate, font).Width > maxWidth)
                {
                    lines.Add(current);
                    current = word;
                }
                else
                {
                    current = candidate;
                }
            }
            if (current.Length > 0)
            {
                lines.Add(current);
            }
            if (lines.Count == 0)
            {
                lines.Add(string.Empty);
            }
            return lines.ToArray();
        }

        private static void BuildTextClock(ClockRenderContext context, out string phrase, out string period)
        {
            DateTime time = context.Time;
            int minute = ((time.Minute + 2) / 5) * 5;
            int hour = time.Hour;
            if (minute >= 60)
            {
                minute = 0;
                hour = (hour + 1) % 24;
            }

            int hour12 = hour % 12;
            if (hour12 == 0)
            {
                hour12 = 12;
            }
            int nextHour = hour12 == 12 ? 1 : hour12 + 1;

            if (context.German)
            {
                string[] hours =
                {
                    "ZW\u00D6LF", "EINS", "ZWEI", "DREI", "VIER", "F\u00DCNF", "SECHS",
                    "SIEBEN", "ACHT", "NEUN", "ZEHN", "ELF"
                };
                string hourName = hours[hour12 % 12];
                string nextName = hours[nextHour % 12];
                switch (minute)
                {
                    case 0: phrase = hourName + " UHR"; break;
                    case 5: phrase = "F\u00DCNF NACH " + hourName; break;
                    case 10: phrase = "ZEHN NACH " + hourName; break;
                    case 15: phrase = "VIERTEL NACH " + hourName; break;
                    case 20: phrase = "ZWANZIG NACH " + hourName; break;
                    case 25: phrase = "F\u00DCNF VOR HALB " + nextName; break;
                    case 30: phrase = "HALB " + nextName; break;
                    case 35: phrase = "F\u00DCNF NACH HALB " + nextName; break;
                    case 40: phrase = "ZWANZIG VOR " + nextName; break;
                    case 45: phrase = "VIERTEL VOR " + nextName; break;
                    case 50: phrase = "ZEHN VOR " + nextName; break;
                    default: phrase = "F\u00DCNF VOR " + nextName; break;
                }
                if (hour < 11) period = "MORGENS";
                else if (hour < 18) period = "NACHMITTAGS";
                else if (hour < 22) period = "ABENDS";
                else period = "NACHT";
            }
            else
            {
                string hourName = NumberWord(hour12);
                string nextName = NumberWord(nextHour);
                switch (minute)
                {
                    case 0: phrase = hourName + " O'CLOCK"; break;
                    case 5: phrase = "FIVE PAST " + hourName; break;
                    case 10: phrase = "TEN PAST " + hourName; break;
                    case 15: phrase = "QUARTER PAST " + hourName; break;
                    case 20: phrase = "TWENTY PAST " + hourName; break;
                    case 25: phrase = "TWENTY-FIVE PAST " + hourName; break;
                    case 30: phrase = "HALF PAST " + hourName; break;
                    case 35: phrase = "TWENTY-FIVE TO " + nextName; break;
                    case 40: phrase = "TWENTY TO " + nextName; break;
                    case 45: phrase = "QUARTER TO " + nextName; break;
                    case 50: phrase = "TEN TO " + nextName; break;
                    default: phrase = "FIVE TO " + nextName; break;
                }
                if (hour < 12) period = "IN THE MORNING";
                else if (hour < 18) period = "IN THE AFTERNOON";
                else if (hour < 22) period = "IN THE EVENING";
                else period = "AT NIGHT";
            }
        }

        private static string NumberWord(int number)
        {
            string[] words =
            {
                "TWELVE", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX",
                "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE"
            };
            if (number < 0 || number >= words.Length)
            {
                return number.ToString(CultureInfo.InvariantCulture);
            }
            return words[number];
        }

        private static void DrawBinary(Graphics graphics, int width, int height, ClockRenderContext context)
        {
            DateTime time = context.Time;
            int hour = context.Use24Hour ? time.Hour : (time.Hour % 12 == 0 ? 12 : time.Hour % 12);
            int[] digits;
            if (context.ShowSeconds)
            {
                digits = new[]
                {
                    hour / 10, hour % 10, time.Minute / 10, time.Minute % 10,
                    time.Second / 10, time.Second % 10
                };
            }
            else
            {
                digits = new[] { hour / 10, hour % 10, time.Minute / 10, time.Minute % 10 };
            }

            int columns = digits.Length;
            float columnWidth = Math.Min(width * 0.11f, (width * 0.84f) / columns);
            float gap = columnWidth * 0.22f;
            float total = columns * columnWidth + (columns - 1) * gap;
            float startX = (width - total) / 2f;
            float top = height * 0.22f;
            float rowGap = height * 0.095f;
            float radius = Math.Min(columnWidth * 0.30f, rowGap * 0.38f);

            using (SolidBrush onBrush = new SolidBrush(Color.FromArgb(240, context.Accent)))
            using (SolidBrush offBrush = new SolidBrush(Color.FromArgb(45, TextSecondary)))
            using (Pen offPen = new Pen(Color.FromArgb(90, TextSecondary), 1f))
            {
                for (int c = 0; c < columns; c++)
                {
                    float x = startX + c * (columnWidth + gap) + columnWidth / 2f;
                    for (int row = 0; row < 4; row++)
                    {
                        int bit = 1 << (3 - row);
                        bool on = (digits[c] & bit) != 0;
                        float y = top + row * rowGap + radius;
                        if (on)
                        {
                            graphics.FillEllipse(onBrush, x - radius, y - radius, radius * 2f, radius * 2f);
                        }
                        else
                        {
                            graphics.DrawEllipse(offPen, x - radius, y - radius, radius * 2f, radius * 2f);
                        }
                    }

                    using (Font digitFont = new Font("Segoe UI", Math.Max(8f, height * 0.038f), FontStyle.Bold, GraphicsUnit.Pixel))
                    using (SolidBrush digitBrush = new SolidBrush(Color.FromArgb(230, TextPrimary)))
                    {
                        DrawCentered(graphics, digits[c].ToString(CultureInfo.InvariantCulture), digitFont, digitBrush,
                            x - columnWidth / 2f, top + 4 * rowGap + radius, columnWidth, height * 0.08f);
                    }
                }

                using (Font labelFont = new Font("Segoe UI", Math.Max(8f, height * 0.034f), FontStyle.Bold, GraphicsUnit.Pixel))
                using (SolidBrush labelBrush = new SolidBrush(Color.FromArgb(220, context.Accent)))
                {
                    int groups = context.ShowSeconds ? 3 : 2;
                    for (int g = 0; g < groups; g++)
                    {
                        float groupX = startX + g * 2 * (columnWidth + gap);
                        float groupWidth = 2 * columnWidth + gap;
                        string label = g == 0 ? "H" : (g == 1 ? "M" : "S");
                        DrawCentered(graphics, label, labelFont, labelBrush, groupX,
                            top + 4 * rowGap + radius + height * 0.07f, groupWidth, height * 0.07f);
                    }
                }
            }

            using (Font cityFont = new Font("Segoe UI", Math.Max(8f, height * 0.032f), FontStyle.Bold, GraphicsUnit.Pixel))
            using (SolidBrush cityBrush = new SolidBrush(Color.FromArgb(220, context.Accent)))
            using (Font dateFont = new Font("Segoe UI", Math.Max(8f, height * 0.030f), FontStyle.Regular, GraphicsUnit.Pixel))
            using (SolidBrush dateBrush = new SolidBrush(TextSecondary))
            {
                DrawCentered(graphics, context.City, cityFont, cityBrush, width * 0.05f,
                    height * 0.04f, width * 0.90f, height * 0.07f);
                if (context.ShowDate)
                {
                    DrawCentered(graphics, context.DateText, dateFont, dateBrush, width * 0.05f,
                        height * 0.86f, width * 0.90f, height * 0.07f);
                }
            }
        }

        private static void DrawDice(Graphics graphics, int width, int height, ClockRenderContext context)
        {
            DateTime time = context.Time;
            int hour = context.Use24Hour ? time.Hour : (time.Hour % 12 == 0 ? 12 : time.Hour % 12);
            int[] digits;
            if (context.ShowSeconds)
            {
                digits = new[]
                {
                    hour / 10, hour % 10, time.Minute / 10, time.Minute % 10,
                    time.Second / 10, time.Second % 10
                };
            }
            else
            {
                digits = new[] { hour / 10, hour % 10, time.Minute / 10, time.Minute % 10 };
            }

            int columns = digits.Length;
            float die = Math.Min(width * 0.115f, height * 0.30f);
            float gap = die * 0.18f;
            float colon = die * 0.40f;
            float total = columns * die + (columns - 1) * gap + (columns / 2 - 1) * colon;
            float x = (width - total) / 2f;
            float y = height * 0.26f;

            using (SolidBrush dieBrush = new SolidBrush(Color.FromArgb(35, TextPrimary)))
            using (Pen diePen = new Pen(Color.FromArgb(210, context.Accent), Math.Max(1.5f, die * 0.035f)))
            using (SolidBrush pipBrush = new SolidBrush(Color.FromArgb(245, TextPrimary)))
            {
                for (int c = 0; c < columns; c++)
                {
                    if (c > 0 && c % 2 == 0)
                    {
                        float cx = x + colon / 2f;
                        float pip = die * 0.09f;
                        graphics.FillEllipse(pipBrush, cx - pip / 2f, y + die * 0.28f, pip, pip);
                        graphics.FillEllipse(pipBrush, cx - pip / 2f, y + die * 0.60f, pip, pip);
                        x += colon;
                    }

                    RectangleF dieRect = new RectangleF(x, y, die, die);
                    using (GraphicsPath path = RoundedRect(dieRect, die * 0.16f))
                    {
                        graphics.FillPath(dieBrush, path);
                        graphics.DrawPath(diePen, path);
                    }

                    int[] pips = DicePips[digits[c]];
                    float margin = die * 0.22f;
                    float step = (die - 2f * margin) / 2f;
                    for (int p = 0; p < pips.Length; p += 2)
                    {
                        float px = x + margin + pips[p] * step;
                        float py = y + margin + pips[p + 1] * step;
                        float pr = die * 0.065f;
                        graphics.FillEllipse(pipBrush, px - pr, py - pr, pr * 2f, pr * 2f);
                    }

                    using (Font digitFont = new Font("Segoe UI", Math.Max(8f, die * 0.16f), FontStyle.Bold, GraphicsUnit.Pixel))
                    using (SolidBrush digitBrush = new SolidBrush(Color.FromArgb(210, context.Accent)))
                    {
                        DrawCentered(graphics, digits[c].ToString(CultureInfo.InvariantCulture), digitFont, digitBrush,
                            x, y + die + die * 0.05f, die, die * 0.22f);
                    }

                    x += die + gap;
                }
            }

            using (Font cityFont = new Font("Segoe UI", Math.Max(8f, height * 0.032f), FontStyle.Bold, GraphicsUnit.Pixel))
            using (SolidBrush cityBrush = new SolidBrush(Color.FromArgb(220, context.Accent)))
            using (Font dateFont = new Font("Segoe UI", Math.Max(8f, height * 0.030f), FontStyle.Regular, GraphicsUnit.Pixel))
            using (SolidBrush dateBrush = new SolidBrush(TextSecondary))
            {
                DrawCentered(graphics, context.City, cityFont, cityBrush, width * 0.05f,
                    height * 0.04f, width * 0.90f, height * 0.07f);
                if (context.ShowDate)
                {
                    DrawCentered(graphics, context.DateText, dateFont, dateBrush, width * 0.05f,
                        height * 0.84f, width * 0.90f, height * 0.07f);
                }
            }
        }

        private static void DrawEnigma(Graphics graphics, int width, int height, ClockRenderContext context)
        {
            Color brass = Color.FromArgb(235, 205, 150);
            Color darkBrass = Color.FromArgb(150, 120, 70);
            float centerX = width / 2f;
            float centerY = height * 0.51f;
            float radius = Math.Min(width, height) * 0.41f;

            using (SolidBrush core = new SolidBrush(Color.FromArgb(90, 6, 8, 12)))
            {
                graphics.FillEllipse(core, centerX - radius, centerY - radius, radius * 2f, radius * 2f);
            }

            DrawRotorRing(graphics, centerX, centerY, radius, 26, -90f + context.Time.Hour * 15f + context.Time.Minute * 0.25f,
                brass, true);
            DrawRotorRing(graphics, centerX, centerY, radius * 0.78f, 60,
                -90f + context.Time.Minute * 6f + context.Time.Second * 0.1f, darkBrass, false);
            DrawRotorRing(graphics, centerX, centerY, radius * 0.56f, 60,
                -90f + context.Time.Second * 6f, brass, false);

            using (Pen ringPen = new Pen(Color.FromArgb(220, brass), Math.Max(1.5f, radius * 0.012f)))
            {
                graphics.DrawEllipse(ringPen, centerX - radius, centerY - radius, radius * 2f, radius * 2f);
                graphics.DrawEllipse(ringPen, centerX - radius * 0.78f, centerY - radius * 0.78f,
                    radius * 1.56f, radius * 1.56f);
                graphics.DrawEllipse(ringPen, centerX - radius * 0.56f, centerY - radius * 0.56f,
                    radius * 1.12f, radius * 1.12f);
            }

            using (SolidBrush window = new SolidBrush(Color.FromArgb(230, 6, 9, 14)))
            using (Pen windowPen = new Pen(Color.FromArgb(235, brass), Math.Max(1.5f, radius * 0.014f)))
            {
                RectangleF rect = new RectangleF(centerX - radius * 0.44f, centerY - radius * 0.18f,
                    radius * 0.88f, radius * 0.36f);
                using (GraphicsPath path = RoundedRect(rect, radius * 0.05f))
                {
                    graphics.FillPath(window, path);
                    graphics.DrawPath(windowPen, path);
                }
            }

            using (Font timeFont = new Font("Consolas", Math.Max(10f, radius * 0.150f), FontStyle.Bold, GraphicsUnit.Pixel))
            using (SolidBrush timeBrush = new SolidBrush(Color.FromArgb(250, 255, 235, 180)))
            {
                string text = FormatTime(context.Time, context.Use24Hour, context.ShowSeconds);
                DrawCentered(graphics, text, timeFont, timeBrush,
                    centerX - radius * 0.46f, centerY - radius * 0.18f, radius * 0.92f, radius * 0.36f);
            }

            using (Font titleFont = new Font("Segoe UI", Math.Max(8f, height * 0.032f), FontStyle.Bold, GraphicsUnit.Pixel))
            using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(230, brass)))
            using (Font cityFont = new Font("Segoe UI", Math.Max(8f, height * 0.030f), FontStyle.Regular, GraphicsUnit.Pixel))
            using (SolidBrush cityBrush = new SolidBrush(Color.FromArgb(210, TextSecondary)))
            {
                DrawCentered(graphics, "E N I G M A", titleFont, titleBrush, width * 0.05f,
                    height * 0.025f, width * 0.90f, height * 0.07f);
                DrawCentered(graphics, context.City, cityFont, cityBrush, width * 0.05f,
                    height * 0.080f, width * 0.90f, height * 0.07f);
            }
        }

        private static void DrawRotorRing(Graphics graphics, float centerX, float centerY, float radius,
            int count, float offsetDegrees, Color color, bool letters)
        {
            GraphicsState state = graphics.Save();
            graphics.TranslateTransform(centerX, centerY);
            graphics.RotateTransform(offsetDegrees);
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(210, color)))
            using (Pen tick = new Pen(Color.FromArgb(140, color), Math.Max(1f, radius * 0.006f)))
            using (Font font = new Font("Consolas", Math.Max(6f, radius * 0.055f), FontStyle.Bold, GraphicsUnit.Pixel))
            {
                for (int i = 0; i < count; i++)
                {
                    float angle = i * (360f / count);
                    double radians = angle * Math.PI / 180.0;
                    float outer = radius;
                    float inner = radius * (i % 5 == 0 ? 0.90f : 0.94f);
                    graphics.DrawLine(tick,
                        (float)Math.Cos(radians) * inner, (float)Math.Sin(radians) * inner,
                        (float)Math.Cos(radians) * outer, (float)Math.Sin(radians) * outer);

                    if (letters)
                    {
                        string label = ((char)('A' + i % 26)).ToString();
                        float x = (float)Math.Cos(radians) * radius * 0.82f;
                        float y = (float)Math.Sin(radians) * radius * 0.82f;
                        SizeF size = graphics.MeasureString(label, font);
                        graphics.DrawString(label, font, brush, x - size.Width / 2f, y - size.Height / 2f);
                    }
                    else if (i % 5 == 0)
                    {
                        string label = (i / 5).ToString(CultureInfo.InvariantCulture);
                        float x = (float)Math.Cos(radians) * radius * 0.82f;
                        float y = (float)Math.Sin(radians) * radius * 0.82f;
                        SizeF size = graphics.MeasureString(label, font);
                        graphics.DrawString(label, font, brush, x - size.Width / 2f, y - size.Height / 2f);
                    }
                }
            }
            graphics.Restore(state);
        }

        private static void DrawTron(Graphics graphics, int width, int height, ClockRenderContext context)
        {
            Color neon = context.Accent;
            float horizon = height * 0.58f;

            using (Pen gridPen = new Pen(Color.FromArgb(70, neon), Math.Max(1f, height * 0.002f)))
            {
                for (int i = 1; i <= 6; i++)
                {
                    float y = horizon + (height - horizon) * i / 6f;
                    graphics.DrawLine(gridPen, 0, y, width, y);
                }
                for (int i = -6; i <= 6; i++)
                {
                    float bottomX = width / 2f + i * width * 0.14f;
                    graphics.DrawLine(gridPen, width / 2f, horizon, bottomX, height);
                }
            }

            using (Pen horizonPen = new Pen(Color.FromArgb(180, neon), Math.Max(1.5f, height * 0.004f)))
            {
                graphics.DrawLine(horizonPen, 0, horizon, width, horizon);
            }

            using (Pen arcPen = new Pen(Color.FromArgb(120, neon), Math.Max(1.5f, height * 0.006f)))
            {
                arcPen.StartCap = LineCap.Round;
                arcPen.EndCap = LineCap.Round;
                graphics.DrawArc(arcPen, width * 0.08f, height * 0.10f, width * 0.84f, height * 0.80f, 200f, 140f);
            }

            string text = FormatTime(context.Time, context.Use24Hour, context.ShowSeconds);
            float fontSize = Math.Min(height * 0.30f, width * 0.12f);
            using (Font font = new Font("Consolas", Math.Max(12f, fontSize), FontStyle.Bold, GraphicsUnit.Pixel))
            using (GraphicsPath path = new GraphicsPath())
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                path.AddString(text, font.FontFamily, (int)font.Style, font.Size,
                    new RectangleF(width * 0.05f, height * 0.18f, width * 0.90f, height * 0.36f), format);

                for (int i = 5; i >= 1; i--)
                {
                    using (Pen glow = new Pen(Color.FromArgb(18 + i * 6, neon), i * 4f))
                    {
                        glow.LineJoin = LineJoin.Round;
                        graphics.DrawPath(glow, path);
                    }
                }
                using (SolidBrush core = new SolidBrush(Color.FromArgb(255, 235, 250, 255)))
                {
                    graphics.FillPath(core, path);
                }
            }

            using (Font dateFont = new Font("Consolas", Math.Max(8f, height * 0.035f), FontStyle.Regular, GraphicsUnit.Pixel))
            using (SolidBrush dateBrush = new SolidBrush(Color.FromArgb(225, neon)))
            using (Font cityFont = new Font("Consolas", Math.Max(8f, height * 0.034f), FontStyle.Bold, GraphicsUnit.Pixel))
            using (SolidBrush cityBrush = new SolidBrush(Color.FromArgb(235, 230, 250, 255)))
            {
                if (context.ShowDate)
                {
                    DrawCentered(graphics, context.DateText, dateFont, dateBrush, width * 0.05f,
                        height * 0.74f, width * 0.90f, height * 0.08f);
                }
                DrawCentered(graphics, context.City.ToUpperInvariant(), cityFont, cityBrush, width * 0.05f,
                    height * 0.05f, width * 0.90f, height * 0.08f);
            }
        }
    }
}
