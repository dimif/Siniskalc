namespace Siniskalc.DeathRally.Data
{
    /// <summary>
    /// Where the fields of a plain Death Rally savegame are. Offsets of a field are relative to the start of its driver record.
    /// </summary>
    public static class DriverLayout
    {
        /// <summary>The length of the header: seed, the index of the record of the player, a constant 1, one unknown byte and the 15-byte slot name.</summary>
        public const int HeaderLength = 19;

        /// <summary>The offset of the byte that holds the index of the record of the player.</summary>
        public const int PlayerIndexOffset = 1;

        /// <summary>The length of one driver record.</summary>
        public const int RecordLength = 108;

        /// <summary>The length of the name field.</summary>
        public const int NameLength = 12;

        /// <summary>The offset of the name.</summary>
        public const int NameOffset = 0;

        /// <summary>The offset of the damage in percent.</summary>
        public const int DamageOffset = 12;

        /// <summary>The offset of the engine upgrades.</summary>
        public const int EngineOffset = 16;

        /// <summary>The offset of the tire upgrades.</summary>
        public const int TiresOffset = 20;

        /// <summary>The offset of the armor upgrades.</summary>
        public const int ArmorOffset = 24;

        /// <summary>The offset of the car.</summary>
        public const int CarOffset = 28;

        /// <summary>The offset of the colour index.</summary>
        public const int ColourOffset = 44;

        /// <summary>The offset of the cash.</summary>
        public const int CashOffset = 48;

        /// <summary>The offset of the character.</summary>
        public const int CharacterOffset = 64;

        /// <summary>The offset of the points.</summary>
        public const int PointsOffset = 68;

        /// <summary>The offset of the races won.</summary>
        public const int WinsOffset = 76;

        /// <summary>The offset of the races run.</summary>
        public const int RacesOffset = 80;

        /// <summary>The offset of the prize of the last race.</summary>
        public const int LastPrizeOffset = 84;

        /// <summary>The offset of the total income.</summary>
        public const int TotalIncomeOffset = 88;

        /// <summary>The offset of the mines.</summary>
        public const int MinesOffset = 92;

        /// <summary>The offset of the spikes.</summary>
        public const int SpikesOffset = 96;

        /// <summary>The offset of the rockets.</summary>
        public const int RocketsOffset = 100;

        /// <summary>The offset of the sabotage.</summary>
        public const int SabotageOffset = 104;

        /// <summary>Returns the offset of the record of the driver at <paramref name="index"/> in the plain savegame.</summary>
        /// <param name="index">The position of the driver, 0 to 19, in rank order.</param>
        /// <returns>The offset of the first byte of the record.</returns>
        public static int RecordStart(int index) => HeaderLength + (index * RecordLength);
    }
}
