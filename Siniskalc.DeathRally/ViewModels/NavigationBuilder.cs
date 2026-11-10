namespace Siniskalc.DeathRally.ViewModels
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.Entities;
    using Siniskalc.DeathRally.Runtime;
    using Siniskalc.Wpf.ViewModels;

    /// <summary>
    /// Fills the navigation tree with the savegame and its twenty drivers: the player first, then the rivals in the order of the ranking.
    /// A driver shows the colour of its car, its rank in front of its name, and its car beside it.
    /// </summary>
    public sealed class NavigationBuilder : INavigationBuilder<Game>
    {
        /// <summary>
        /// The colour of the dot of the savegame.
        /// </summary>
        public const string GameColor = "#9AA3B2";

        /// <summary>
        /// The key of the mark that holds the rank of a driver.
        /// </summary>
        public const string RankBadge = "rank";

        // A driver stands where a hero stands in the tree of another game: a record that is found by its number.
        private static readonly IReadOnlyDictionary<NavNodeKind, ChunkKind> Kinds = new Dictionary<NavNodeKind, ChunkKind>
        {
            [NavNodeKind.Hero] = DeathRallyChunkKinds.Driver,
        };

        private readonly DriverTextProvider text;

        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationBuilder"/> class.
        /// </summary>
        /// <param name="text">The wording about a driver.</param>
        public NavigationBuilder(DriverTextProvider text)
        {
            this.text = text;
        }

        /// <inheritdoc/>
        public IReadOnlyDictionary<NavNodeKind, ChunkKind> ChunkKinds => Kinds;

        /// <summary>
        /// Says everything the nodes show: who the player is, and the name, the car and the colour of each driver. A node cannot change what it
        /// shows, so the tree is built again when any of it changes.
        /// </summary>
        /// <param name="game">The savegame.</param>
        /// <returns>The key.</returns>
        public string StructureKey(Game game)
        {
            var drivers = game.History.Current.Drivers();
            return game.PlayerIndex + "|" + string.Join("|", Enumerable.Range(0, Constants.DriverCount).Select(i => drivers.GetModel(i)).Select(d => $"{d.Name}/{d.Car}/{d.Colour}"));
        }

        /// <inheritdoc/>
        public void Build(NavigationTree tree, Game game)
        {
            var overview = new NavNodeViewModel("Game", string.IsNullOrEmpty(game.Name) ? string.Empty : Path.GetFileName(game.Name), GameColor, NavNodeKind.Overview, onSelected: tree.OnSelected)
            {
                DefaultExpanded = true,
                IsExpanded = true,
            };
            tree.SetOverview(overview);

            var drivers = game.History.Current.Drivers();
            var player = game.PlayerIndex;
            foreach (var index in Enumerable.Range(0, Constants.DriverCount).OrderBy(i => i == player ? 0 : 1))
            {
                var driver = drivers.GetModel(index);
                var rank = index + 1;
                var node = new NavNodeViewModel(driver.Name, this.text.NavSubtitle(driver, index == player), CarPaint.HexOf(driver.Colour, index == player), NavNodeKind.Hero, index, onSelected: tree.OnSelected)
                {
                    // The tree is also searched by the car, which the title does not hold.
                    Keywords = this.text.CarName(driver.Car),
                    Badges = [new NavBadge(RankBadge, this.text.NavRank(rank), this.text.NavRankHint(rank))],
                };
                tree.Register(node);
                overview.Children.Add(node);
            }
        }

        /// <summary>
        /// Does nothing: a node of a driver has no badge or note.
        /// </summary>
        /// <param name="tree">The navigation tree.</param>
        /// <param name="game">The savegame.</param>
        public void RefreshMarks(NavigationTree tree, Game game)
        {
        }
    }
}
