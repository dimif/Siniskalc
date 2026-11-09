namespace Siniskalc.DeathRally
{
    /// <summary>
    /// The limits and sizes of Death Rally values. Steppers, guards and serializers all read them from here.
    /// </summary>
    public static class Constants
    {
        /// <summary>The size of a savegame in bytes.</summary>
        public const int SaveLength = 2179;

        /// <summary>The number of drivers in a savegame, the player included.</summary>
        public const int DriverCount = 20;

        /// <summary>The number of cars in the game (Vagabond, Dervish, Sentinel, Shrieker, Wraith, Deliverator).</summary>
        public const int CarCount = 6;

        /// <summary>
        /// The limits of the header.
        /// </summary>
        public static class Header
        {
            /// <summary>The longest slot name (the field has 15 bytes and the game ends the name with a zero).</summary>
            public const int MaxSlotNameLength = 14;
        }

        /// <summary>
        /// The limits of one driver.
        /// </summary>
        public static class Driver
        {
            /// <summary>The longest name a driver can have (the field has 12 bytes and the game ends the name with a zero).</summary>
            public const int MaxNameLength = 11;

            /// <summary>The least damage in percent.</summary>
            public const int MinDamage = 0;

            /// <summary>The greatest damage in percent.</summary>
            public const int MaxDamage = 100;

            /// <summary>The greatest number of mines that was tried in a race: 32 works, 99 crashes the game when a mine is dropped.</summary>
            public const int MaxMines = 32;

            /// <summary>The value the game writes when the player owns the mines of the black market.</summary>
            public const int MinesOwned = 8;

            /// <summary>The greatest value of a colour index.</summary>
            public const int MaxColour = 255;

            /// <summary>The greatest number of points.</summary>
            public const int MaxPoints = 9999;
        }
    }
}
