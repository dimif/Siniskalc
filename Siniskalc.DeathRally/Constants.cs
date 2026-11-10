namespace Siniskalc.DeathRally
{
    /// <summary>
    /// The limits and sizes of Death Rally values. Steppers, guards and serializers all read them from here.
    /// </summary>
    public static class Constants
    {
        /// <summary>The size of a savegame of the full game in bytes.</summary>
        public const int SaveLength = 2179;

        /// <summary>The size of a savegame of the shareware release in bytes: the same header and 20 records, then 16 bytes of unknown use.</summary>
        public const int SharewareSaveLength = 2195;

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

            /// <summary>The greatest number of mines the editor allows: up to 32 seemed to work in a race.</summary>
            public const int MaxMines = 32;

            /// <summary>The value the game writes when the player owns the mines of the black market.</summary>
            public const int MinesOwned = 8;

            /// <summary>The greatest value of a colour index.</summary>
            public const int MaxColour = 255;

            /// <summary>The greatest number of points.</summary>
            public const int MaxPoints = 9999;

            /// <summary>The lowest engine, tire or armor upgrade: the car as it is sold.</summary>
            public const int MinUpgrade = 0;

            /// <summary>The highest engine, tire or armor upgrade any car takes (the Deliverator); <see cref="Entities.Car"/> has the limit of each car.</summary>
            public const int MaxUpgrade = 4;

            /// <summary>The lowest amount of money the editor writes (the cash, the last prize, the total income).</summary>
            public const int MinMoney = 0;

            /// <summary>The highest amount of money the editor writes: what the four bytes of the field hold.</summary>
            public const int MaxMoney = int.MaxValue;

            /// <summary>The step of the money fields.</summary>
            public const int MoneyStep = 1000;

            /// <summary>The highest number of wins or of races the editor writes.</summary>
            public const int MaxRaces = 9999;

            /// <summary>The value the game writes for spikes, rockets or sabotage that were bought.</summary>
            public const int ItemOwned = 1;
        }
    }
}
