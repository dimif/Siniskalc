namespace Siniskalc.DeathRally.Entities
{
    using System.Collections.Generic;
    using Siniskalc.Core.Entities;

    /// <summary>
    /// How hard a career is. The player picks it when the career starts, and the savegame keeps it in its header.
    /// </summary>
    public sealed class Difficulty : AbstractEnumeration
    {
        /// <summary>The easy career, which the game calls "Speed makes me dizzy".</summary>
        public static readonly Difficulty Easy = new("Easy", 0, "Speed makes me dizzy");

        /// <summary>The medium career, which the game calls "I live to ride".</summary>
        public static readonly Difficulty Medium = new("Medium", 1, "I live to ride");

        /// <summary>The hard career, which the game calls "Petrol in my veins".</summary>
        public static readonly Difficulty Hard = new("Hard", 2, "Petrol in my veins");

        private Difficulty(string name, byte code, string title)
            : base(name, code)
        {
            this.Title = title;
        }

        /// <summary>
        /// Gets every difficulty, from the easiest.
        /// </summary>
        public static IReadOnlyList<Difficulty> All => GetAll<Difficulty>();

        /// <summary>
        /// Gets the words the game shows for the difficulty where the player picks it.
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// Finds the difficulty with a number of the header of a savegame.
        /// </summary>
        /// <param name="code">The number in the header.</param>
        /// <returns>The difficulty, or <see langword="null"/> when the number is none of the three.</returns>
        public static Difficulty? Find(int code) => code is >= 0 and <= byte.MaxValue ? FromCode<Difficulty>((byte)code) : null;
    }
}
