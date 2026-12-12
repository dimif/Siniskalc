namespace Siniskalc.Heroes.Data
{
    using Siniskalc.Core.Data;

    /// <summary>
    /// The kinds of region of the records of a Heroes of Might and Magic game, beside those any savegame has
    /// (<see cref="ByteRegionKind.Identity"/>, <see cref="ByteRegionKind.Stats"/>, ...).
    /// </summary>
    public static class HeroesByteRegionKinds
    {
        /// <summary>Movement points and what moves a hero.</summary>
        public static readonly ByteRegionKind Movement = new("Movement", 20, 175, 0.70);

        /// <summary>Creatures: an army, a garrison, the stock of a dwelling.</summary>
        public static readonly ByteRegionKind Creatures = new("Creatures", 40, 0, 0.85);

        /// <summary>Skills.</summary>
        public static readonly ByteRegionKind Skills = new("Skills", 50, 275, 0.70);

        /// <summary>Spells.</summary>
        public static readonly ByteRegionKind Spells = new("Spells", 60, 240, 0.70);

        /// <summary>Artifacts.</summary>
        public static readonly ByteRegionKind Artifacts = new("Artifacts", 70, 50, 0.90);

        /// <summary>War machines.</summary>
        public static readonly ByteRegionKind WarMachines = new("War machines", 80, 25, 0.35);
    }
}
