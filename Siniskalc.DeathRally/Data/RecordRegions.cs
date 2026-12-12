namespace Siniskalc.DeathRally.Data
{
    using System.Collections.Generic;
    using Siniskalc.Core.Data;

    /// <summary>
    /// The known fields of a record of a Death Rally savegame, with offsets from the start of the record: what the hex views colour and name.
    /// </summary>
    public static class RecordRegions
    {
        private const int NumberLength = 4;

        // What the black market sells, a kind of region only this game has; it comes after the stats in the legend.
        private static readonly ByteRegionKind BlackMarket = new("Black market", 80, 25, 0.35);

        /// <summary>
        /// Gets the fields of the record of a driver. The bytes between them are of unknown use.
        /// </summary>
        public static IReadOnlyList<ByteRegion> Driver { get; } =
        [
            Field("Name", DriverLayout.NameOffset, DriverLayout.NameLength, ByteRegionKind.Identity, "Text, zero terminated"),
            Field("Damage", DriverLayout.DamageOffset, NumberLength, ByteRegionKind.Stats, "Percent"),
            Field("Engine", DriverLayout.EngineOffset, NumberLength, ByteRegionKind.Stats, "Upgrades bought"),
            Field("Tires", DriverLayout.TiresOffset, NumberLength, ByteRegionKind.Stats, "Upgrades bought"),
            Field("Armor", DriverLayout.ArmorOffset, NumberLength, ByteRegionKind.Stats, "Upgrades bought"),
            Field("Car", DriverLayout.CarOffset, NumberLength, ByteRegionKind.Identity, "0 Vagabond to 5 Deliverator"),
            Field("Colour", DriverLayout.ColourOffset, NumberLength, ByteRegionKind.Identity, "Number in the palette of the game"),
            Field("Cash", DriverLayout.CashOffset, NumberLength, ByteRegionKind.Resources, "Dollars"),
            Field("Character", DriverLayout.CharacterOffset, NumberLength, ByteRegionKind.Identity, "0 to 19, each once in a savegame"),
            Field("Points", DriverLayout.PointsOffset, NumberLength, ByteRegionKind.Stats, "Championship points"),
            Field("Wins", DriverLayout.WinsOffset, NumberLength, ByteRegionKind.Stats, "Races won"),
            Field("Races", DriverLayout.RacesOffset, NumberLength, ByteRegionKind.Stats, "Races run"),
            Field("Last prize", DriverLayout.LastPrizeOffset, NumberLength, ByteRegionKind.Resources, "Dollars"),
            Field("Total income", DriverLayout.TotalIncomeOffset, NumberLength, ByteRegionKind.Resources, "Dollars"),
            Field("Mines", DriverLayout.MinesOffset, NumberLength, BlackMarket, "8 when bought"),
            Field("Spikes", DriverLayout.SpikesOffset, NumberLength, BlackMarket, "1 when bought"),
            Field("Rocket fuel", DriverLayout.RocketsOffset, NumberLength, BlackMarket, "1 when bought"),
            Field("Sabotage", DriverLayout.SabotageOffset, NumberLength, BlackMarket, "1 when bought"),
        ];

        private static ByteRegion Field(string name, int start, int length, ByteRegionKind kind, string description) =>
            new(name, start, length, kind, null, description);
    }
}
