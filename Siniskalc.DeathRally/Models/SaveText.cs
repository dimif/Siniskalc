namespace Siniskalc.DeathRally.Models
{
    using System.Linq;

    /// <summary>
    /// What a text of a savegame may hold: the game shows the printable ASCII characters, and each field has a greatest length.
    /// </summary>
    public static class SaveText
    {
        /// <summary>
        /// Makes a text fit a field: the characters the game cannot show are left out and the rest is cut to the length of the field.
        /// </summary>
        /// <param name="value">The text as it was typed; <see langword="null"/> is the empty text.</param>
        /// <param name="maxLength">The greatest number of characters of the field.</param>
        /// <returns>The text the field can hold.</returns>
        public static string Clean(string? value, int maxLength) =>
            new((value ?? string.Empty).Where(c => c is >= ' ' and <= '~').Take(maxLength).ToArray());
    }
}
