namespace Siniskalc.DeathRally.Data
{
    using System;
    using System.Text;

    /// <summary>
    /// Reads and writes the fixed-size text fields of a savegame: Latin-1 bytes ended by a zero (or filling the field), the rest zeros.
    /// </summary>
    internal static class NameField
    {
        /// <summary>Reads a text field.</summary>
        /// <param name="field">The bytes of the field.</param>
        /// <returns>The text up to the first zero.</returns>
        public static string Read(ReadOnlySpan<byte> field)
        {
            var end = field.IndexOf((byte)0);
            return Encoding.Latin1.GetString(end < 0 ? field : field[..end]);
        }

        /// <summary>Writes a text field: the text, then zeros to the end of the field.</summary>
        /// <param name="field">The bytes of the field.</param>
        /// <param name="text">The text; it must be shorter than the field.</param>
        public static void Write(Span<byte> field, string text)
        {
            field.Clear();
            Encoding.Latin1.GetBytes(text, field);
        }
    }
}
