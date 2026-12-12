namespace Siniskalc.Wpf.Views
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Windows.Data;
    using System.Windows.Media;
    using Siniskalc.Core.Data;

    /// <summary>
    /// Colours and converters used by the hex editor and the hex viewer. Each kind of field has a hue; two neighbouring fields of a kind
    /// alternate between a light and a deeper shade of it, far enough apart to tell at a glance and still light enough for dark text.
    /// </summary>
    internal static class HexPalette
    {
        /// <summary>
        /// Converts the key of a colour, the name of a region kind followed by its shade (such as <c>Stats1</c>), to its brush; a key that is no colour gives nothing.
        /// </summary>
        public static readonly IValueConverter KindToBrush = new KindToBrushConverter();

        /// <summary>
        /// Converts a text to itself, or to nothing when it is empty or not a text.
        /// </summary>
        public static readonly IValueConverter TextOrNull = new TextOrNullConverter();

        /// <summary>
        /// The colour of the text of a byte that was edited.
        /// </summary>
        public static readonly Brush ChangedForeground = Freeze(Color.FromRgb(0x9C, 0x2B, 0x00));

        /// <summary>
        /// The colour of the line that marks an edited byte.
        /// </summary>
        public static readonly Brush ChangedLine = Freeze(Color.FromRgb(0xE8, 0x59, 0x0C));

        /// <summary>
        /// The background of the selected bytes: a strong blue that none of the kinds uses, with white text (<see cref="SelectedForeground"/>).
        /// </summary>
        public static readonly Brush SelectedBackground = Freeze(Color.FromRgb(0x1F, 0x5F, 0xBF));

        /// <summary>
        /// The colour of the text of the selected byte.
        /// </summary>
        public static readonly Brush SelectedForeground = Freeze(Color.FromRgb(0xFF, 0xFF, 0xFF));

        // The brushes of the kinds met so far, by the key the hex table holds for a byte (see GetKey).
        private static readonly Dictionary<string, Brush> BrushesByKey = [];

        /// <summary>
        /// Returns the text that stands for a kind and a shade in the table of the hex view, which <see cref="KindToBrush"/> turns into
        /// the brush.
        /// </summary>
        /// <param name="kind">The kind of region.</param>
        /// <param name="shade">0 or 1; neighbouring regions alternate.</param>
        /// <returns>The key.</returns>
        public static string GetKey(ByteRegionKind kind, int shade)
        {
            var key = FormattableString.Invariant($"{kind.Label}|{kind.Hue}|{kind.Saturation}|{shade}");
            lock (BrushesByKey)
            {
                if (!BrushesByKey.ContainsKey(key))
                {
                    BrushesByKey[key] = Freeze(shade == 0
                        ? WithLuminance(kind.Hue, kind.Saturation, 0.55)
                        : WithLuminance(kind.Hue, Math.Min(1, kind.Saturation + 0.1), 0.30));
                }
            }

            return key;
        }

        /// <summary>
        /// Gets the brush for a region kind. <paramref name="shade"/> is 0 or 1; neighbouring regions alternate.
        /// </summary>
        /// <param name="kind">The kind of region.</param>
        /// <returns>The brush.</returns>
        /// <param name="shade">0 or 1; neighbouring regions alternate.</param>
        public static Brush GetBrush(ByteRegionKind kind, int shade)
        {
            var key = GetKey(kind, shade);
            lock (BrushesByKey)
            {
                return BrushesByKey[key];
            }
        }

        /// <summary>
        /// Returns the label the legend shows for a kind of region.
        /// </summary>
        /// <param name="kind">The kind of region.</param>
        /// <returns>The label.</returns>
        public static string GetLabel(ByteRegionKind kind) => kind.Label;

        // The two shades of a hue are chosen by how bright they look, not by their lightness: a blue of the same lightness as a yellow is much
        // darker. The light shade has a luminance of 0.55 and the deeper one 0.30, which keeps black text above a contrast of 7 on both.
        private static Color WithLuminance(double hue, double saturation, double luminance)
        {
            double low = 0, high = 1;
            for (var i = 0; i < 24; i++)
            {
                var middle = (low + high) / 2;
                if (LuminanceOf(FromHsl(hue, saturation, middle)) < luminance)
                {
                    low = middle;
                }
                else
                {
                    high = middle;
                }
            }

            return FromHsl(hue, saturation, (low + high) / 2);
        }

        private static double LuminanceOf(Color color)
        {
            static double Channel(byte value)
            {
                var c = value / 255.0;
                return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
            }

            return (0.2126 * Channel(color.R)) + (0.7152 * Channel(color.G)) + (0.0722 * Channel(color.B));
        }

        private static Color FromHsl(double hue, double saturation, double lightness)
        {
            var chroma = (1 - Math.Abs((2 * lightness) - 1)) * saturation;
            var x = chroma * (1 - Math.Abs(((hue / 60) % 2) - 1));
            var m = lightness - (chroma / 2);
            var (r, g, b) = (hue % 360) switch
            {
                < 60 => (chroma, x, 0.0),
                < 120 => (x, chroma, 0.0),
                < 180 => (0.0, chroma, x),
                < 240 => (0.0, x, chroma),
                < 300 => (x, 0.0, chroma),
                _ => (chroma, 0.0, x),
            };
            return Color.FromRgb((byte)Math.Round((r + m) * 255), (byte)Math.Round((g + m) * 255), (byte)Math.Round((b + m) * 255));
        }

        private static Brush Freeze(Color color)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }

        private sealed class KindToBrushConverter : IValueConverter
        {
            /// <inheritdoc/>
            public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                if (value is not string key)
                {
                    return null;
                }

                lock (BrushesByKey)
                {
                    return BrushesByKey.GetValueOrDefault(key);
                }
            }

            /// <inheritdoc/>
            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotSupportedException();
            }
        }

        private sealed class TextOrNullConverter : IValueConverter
        {
            /// <inheritdoc/>
            public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                return value is string text && text.Length > 0 ? text : null;
            }

            /// <inheritdoc/>
            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotSupportedException();
            }
        }
    }
}
