namespace Siniskalc.DeathRally.Entities
{
    using System.Collections.Generic;
    using Siniskalc.Core.Entities;

    /// <summary>
    /// One of the twenty faces of the game. Each driver of a savegame has one, and no two drivers share one: the player plays the
    /// character no rival has.
    /// </summary>
    public sealed class Character : AbstractEnumeration
    {
        public static readonly Character SamSpeed = new("Sam Speed", 0);
        public static readonly Character JaneHonda = new("Jane Honda", 1);
        public static readonly Character DukeNukem = new("Duke Nukem", 2);
        public static readonly Character NastyNick = new("Nasty Nick", 3);
        public static readonly Character MotorMary = new("Motor Mary", 4);
        public static readonly Character MadMac = new("Mad Mac", 5);
        public static readonly Character MattMiler = new("Matt Miler", 6);
        public static readonly Character ClintWest = new("Clint West", 7);
        public static readonly Character LeeVice = new("Lee Vice", 8);
        public static readonly Character DarkRyder = new("Dark Ryder", 9);
        public static readonly Character GregPeck = new("Greg Peck", 10);
        public static readonly Character SuzyStock = new("Suzy Stock", 11);
        public static readonly Character IronJohn = new("Iron John", 12);
        public static readonly Character MoriSato = new("Mori Sato", 13);
        public static readonly Character CherStone = new("Cher Stone", 14);
        public static readonly Character DieselJoe = new("Diesel Joe", 15);
        public static readonly Character MicDair = new("Mic Dair", 16);
        public static readonly Character LizArden = new("Liz Arden", 17);
        public static readonly Character BogusBill = new("Bogus Bill", 18);
        public static readonly Character FarmerTed = new("Farmer Ted", 19);

        private Character(string name, byte code)
            : base(name, code)
        {
        }

        /// <summary>
        /// Gets every character, in the order of their numbers.
        /// </summary>
        public static IReadOnlyList<Character> All => GetAll<Character>();

        /// <summary>
        /// Finds the character with a number of the record of a driver.
        /// </summary>
        /// <param name="code">The number in the record.</param>
        /// <returns>The character, or <see langword="null"/> when the number is none of the twenty.</returns>
        public static Character? Find(int code) => code is >= 0 and <= byte.MaxValue ? FromCode<Character>((byte)code) : null;
    }
}
