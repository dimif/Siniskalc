namespace Siniskalc.DeathRally.Tests
{
    using Siniskalc.DeathRally.Data;

    /// <summary>
    /// Reads the savegames of <c>TestData/DeathRally</c> that the build copied next to the tests.
    /// </summary>
    internal static class Saves
    {
        /// <summary>The names of the savegames, without folder and extension.</summary>
        public static readonly string[] Names =
        [
            "fresh_dimi_vagabond",
            "quicksave_scoti_dervish",
            "mimidi_shrieker_rank_8",
            "mimidi_deliverator_rank_4",
            "new_career_easy",
            "new_career_medium",
            "new_career_hard",
        ];

        /// <summary>Returns the bytes of a savegame as they are in the file.</summary>
        /// <param name="name">The name of the save, without folder and extension.</param>
        /// <returns>The encrypted bytes.</returns>
        public static byte[] ReadFile(string name) => File.ReadAllBytes(PathOf(name));

        /// <summary>Returns the path of a savegame next to the tests.</summary>
        /// <param name="name">The name of the save, without folder and extension.</param>
        /// <returns>The path.</returns>
        public static string PathOf(string name) => Path.Combine(AppContext.BaseDirectory, "TestData", "DeathRally", "Careers", name + ".SG0");

        /// <summary>Returns the plain bytes of a savegame.</summary>
        /// <param name="name">The name of the save, without folder and extension.</param>
        /// <returns>The decrypted bytes.</returns>
        public static byte[] ReadPlain(string name) => DeathRallyCipher.Decrypt(ReadFile(name));

        /// <summary>Returns the record of the driver at <paramref name="index"/> of a savegame as a chunk.</summary>
        /// <param name="name">The name of the save, without folder and extension.</param>
        /// <param name="index">The position of the driver in rank order.</param>
        /// <returns>The chunk.</returns>
        public static DriverChunk Driver(string name, int index)
        {
            var plain = ReadPlain(name);
            var start = DriverLayout.RecordStart(index);
            return new DriverChunk("driver", plain[start..(start + DriverLayout.RecordLength)], start);
        }
    }
}
