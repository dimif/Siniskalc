namespace Siniskalc.DeathRally.Tests
{
    using Siniskalc.DeathRally.Data;

    /// <summary>
    /// Makes savegames of the shareware release from the saves of <c>TestData/DeathRally</c>: the same bytes with the 16 bytes that only the
    /// shareware release writes after the records (what the <c>DR.SW1</c> that comes with the shareware release holds), under its cipher.
    /// They are synthetic: no savegame written by the shareware release is part of the test data.
    /// </summary>
    internal static class SharewareSaves
    {
        /// <summary>The 16 bytes after the records of <c>DR.SW1</c>: twelve 0xFF, then the number 1.</summary>
        public static readonly byte[] Trailer = [.. Enumerable.Repeat((byte)0xFF, 12), 1, 0, 0, 0];

        /// <summary>Returns the plain bytes of a save as the shareware release would write them.</summary>
        /// <param name="name">The name of the save, without folder and extension.</param>
        /// <returns>The plain bytes, 16 more than the save has.</returns>
        public static byte[] ReadPlain(string name) => [.. Saves.ReadPlain(name), .. Trailer];

        /// <summary>Returns the bytes of the file the shareware release would write for a save.</summary>
        /// <param name="name">The name of the save, without folder and extension.</param>
        /// <returns>The encrypted bytes.</returns>
        public static byte[] ReadFile(string name) => DeathRallyCipher.Encrypt(ReadPlain(name));
    }
}
