namespace Siniskalc.Core.Data
{
    using System;
    using System.Text;

    /// <summary>
    /// Reads and writes the text fields of a savefile that hold Latin-1 bytes ended by a zero (or filling the field), the rest zeros.
    /// </summary>
    public static class ZeroTerminatedText
    {
        /// <summary>
        /// Reads a text field.
        /// </summary>
        /// <param name="field">The bytes of the field.</param>
        /// <returns>The text up to the first zero, or the whole field when it has none.</returns>
        public static string Read(ReadOnlySpan<byte> field)
        {
            var end = field.IndexOf((byte)0);
            return Encoding.Latin1.GetString(end < 0 ? field : field[..end]);
        }

        /// <summary>
        /// Writes a text field: the text, then zeros to the end of the field.
        /// </summary>
        /// <param name="field">The bytes of the field.</param>
        /// <param name="text">The text; it must not be longer than the field.</param>
        /// <exception cref="ArgumentException">The text is longer than the field.</exception>
        public static void Write(Span<byte> field, string text)
        {
            field.Clear();
            Encoding.Latin1.GetBytes(text, field);
        }
    }
}
