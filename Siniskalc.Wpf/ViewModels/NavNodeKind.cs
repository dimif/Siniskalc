namespace Siniskalc.Wpf.ViewModels
{
    /// <summary>
    /// What a node of the navigation tree is. The kinds that every game has are here; a game, or the library of a family of games,
    /// declares the kinds of its own tree (a player, a castle, ...) beside its navigation builder.
    /// </summary>
    /// <param name="Name">The name of the kind, which tells it from the others.</param>
    public sealed record NavNodeKind(string Name)
    {
        /// <summary>
        /// A node that only holds other nodes and opens no page of its own.
        /// </summary>
        public static readonly NavNodeKind Group = new("Group");

        /// <summary>
        /// The node of the page that shows the whole savegame, the top of the tree.
        /// </summary>
        public static readonly NavNodeKind Overview = new("Overview");

        /// <summary>
        /// A record of the savegame that is found by its number, in a game whose tree needs no kinds of its own.
        /// </summary>
        public static readonly NavNodeKind Record = new("Record");

        /// <inheritdoc/>
        public override string ToString() => this.Name;
    }
}
