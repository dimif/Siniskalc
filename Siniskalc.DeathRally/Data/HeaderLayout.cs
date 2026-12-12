namespace Siniskalc.DeathRally.Data
{
    /// <summary>
    /// Where the fields of the 19-byte header of a plain Death Rally savegame are.
    /// </summary>
    public static class HeaderLayout
    {
        /// <summary>The length of the header.</summary>
        public const int Length = 19;

        /// <summary>The offset of the seed of the cipher, which is the one byte that is not encrypted.</summary>
        public const int SeedOffset = 0;

        /// <summary>The offset of the index of the record of the player.</summary>
        public const int PlayerIndexOffset = 1;

        /// <summary>The offset of the byte that is always 1.</summary>
        public const int ConstantOffset = 2;

        /// <summary>The offset of the difficulty of the career: 0 easy, 1 medium, 2 hard.</summary>
        public const int DifficultyOffset = 3;

        /// <summary>The offset of the slot name that the game lists.</summary>
        public const int SlotNameOffset = 4;

        /// <summary>The length of the slot name field.</summary>
        public const int SlotNameLength = 15;
    }
}
