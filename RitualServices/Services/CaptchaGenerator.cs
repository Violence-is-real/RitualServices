using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace RitualServices.Services
{
    public class CaptchaGenerator
    {
        private const string Chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        public string Text { get; private set; } = "";

        public BitmapSource Generate(int length = 5, int width = 180, int height = 60)
        {
            var rnd = new Random();
            Text = new string(Enumerable.Range(0, length)
                .Select(_ => Chars[rnd.Next(Chars.Length)]).ToArray());

            var visual = new DrawingVisual();
            using (var dc = visual.RenderOpen())
            {
                dc.DrawRectangle(Brushes.White, null, new Rect(0, 0, width, height));

                // Шумовые линии
                for (int i = 0; i < 6; i++)
                {
                    var pen = new Pen(new SolidColorBrush(Color.FromRgb(
                        (byte)rnd.Next(100, 200),
                        (byte)rnd.Next(100, 200),
                        (byte)rnd.Next(100, 200))), 1.2);
                    dc.DrawLine(pen,
                        new Point(rnd.Next(width), rnd.Next(height)),
                        new Point(rnd.Next(width), rnd.Next(height)));
                }

                // Сами символы
                var typeface = new Typeface(new FontFamily("Open Sans"),
                    FontStyles.Normal, FontWeights.Bold, FontStretches.Normal);

                for (int i = 0; i < Text.Length; i++)
                {
                    var ft = new FormattedText(
                        Text[i].ToString(),
                        CultureInfo.InvariantCulture,
                        FlowDirection.LeftToRight,
                        typeface,
                        28 + rnd.Next(-3, 4),
                        new SolidColorBrush(Color.FromRgb(
                            (byte)rnd.Next(20, 100),
                            (byte)rnd.Next(20, 100),
                            (byte)rnd.Next(20, 100))),
                        96);

                    dc.PushTransform(new RotateTransform(rnd.Next(-25, 25),
                        i * (width / (double)length) + 25, height / 2));
                    dc.DrawText(ft, new Point(i * (width / (double)length) + 12, 10));
                    dc.Pop();
                }
            }

            var bmp = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            bmp.Render(visual);
            bmp.Freeze();
            return bmp;
        }

        public bool Validate(string input)
        {
            return string.Equals(input != null ? input.Trim() : null, Text,
                StringComparison.OrdinalIgnoreCase);
        }
    }
}