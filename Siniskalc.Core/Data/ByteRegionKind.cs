namespace Siniskalc.Core.Data
{
    /// <summary>
    /// What a region of bytes holds, which is what the hex views colour it by and list in their legend. The kinds that any savegame
    /// has are here; a game, or the library of a family of games, declares the kinds of its own records (creatures, spells, ...)
    /// beside its region tables.
    /// </summary>
    /// <param name="Label">What the legend calls the kind.</param>
    /// <param name="Order">The place of the kind in the legend; the lower comes first.</param>
    /// <param name="Hue">The hue the kind is painted in, in degrees from 0 to 360.</param>
    /// <param name="Saturation">How strong that colour is, from 0 (grey) to 1.</param>
    public sealed record ByteRegionKind(string Label, int Order, double Hue, double Saturation)
    {
        /// <summary>
        /// Who or what the record is: a name, a code, an owner.
        /// </summary>
        public static readonly ByteRegionKind Identity = new("Identity", 0, 210, 0.75);

        /// <summary>
        /// Where something is.
        /// </summary>
        public static readonly ByteRegionKind Position = new("Position", 10, 125, 0.65);

        /// <summary>
        /// The numbers that say how good something is.
        /// </summary>
        public static readonly ByteRegionKind Stats = new("Stats", 30, 28, 0.90);

        /// <summary>
        /// Money and the other things that are counted and spent.
        /// </summary>
        public static readonly ByteRegionKind Resources = new("Resources", 90, 80, 0.75);

        /// <summary>
        /// The header of the savefile.
        /// </summary>
        public static readonly ByteRegionKind Header = new("Header", 100, 330, 0.55);

        /// <summary>
        /// The state of the game as a whole.
        /// </summary>
        public static readonly ByteRegionKind Game = new("Game", 110, 150, 0.65);

        /// <summary>
        /// Bytes whose use is not known, or of no kind above.
        /// </summary>
        public static readonly ByteRegionKind Other = new("Other", 120, 215, 0.12);

        /// <summary>
        /// A region the user marked.
        /// </summary>
        public static readonly ByteRegionKind Custom = new("Custom", 130, 295, 0.55);

        /// <inheritdoc/>
        public override string ToString() => this.Label;
    }
}
