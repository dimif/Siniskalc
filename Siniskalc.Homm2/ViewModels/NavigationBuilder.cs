namespace Siniskalc.Homm2.ViewModels
{
    using System.Collections.Generic;
    using System.Linq;
    using Siniskalc.Core.Data;
    using Siniskalc.Heroes.Models;
    using Siniskalc.Heroes.ViewModels;
    using Siniskalc.Heroes.Wpf.ViewModels;
    using Siniskalc.Homm2.Data;
    using Siniskalc.Homm2.Entities;
    using Siniskalc.Homm2.Models;
    using Siniskalc.Homm2.Runtime;
    using Siniskalc.Wpf.ViewModels;

    /// <summary>
    /// Fills the navigation tree with the game (what the savefile contains), which holds one node per player (and one for what nobody
    /// owns). A player's node is its resources page, and holds a "Heroes" group and a "Towns" group.
    /// </summary>
    public sealed class NavigationBuilder : OwnerNavigationBuilderBase<Game, PlayerColor>
    {
        /// <summary>
        /// The key of the badge of a town whose castle is built.
        /// </summary>
        public const string CastleBadge = "castle";

        /// <summary>
        /// The key of the badge of a castle a hero is in.
        /// </summary>
        public const string VisitorBadge = "visitor";

        private static readonly IReadOnlyDictionary<NavNodeKind, ChunkKind> Kinds = new Dictionary<NavNodeKind, ChunkKind>
        {
            [HeroesNavNodeKinds.Player] = Homm2ChunkKinds.Player,
            [HeroesNavNodeKinds.Hero] = Homm2ChunkKinds.Hero,
            [HeroesNavNodeKinds.Castle] = Homm2ChunkKinds.Castle,
            [HeroesNavNodeKinds.Mine] = Homm2ChunkKinds.Mines,
        };

        private readonly BanishingTextProvider banishingText;
        private readonly MapTextProvider mapText;

        /// <param name="banishingText">Gives the words for a player who owns no town.</param>
        /// <param name="mapText">Gives the words of the Map node.</param>
        public NavigationBuilder(BanishingTextProvider banishingText, MapTextProvider mapText)
            : base(Kinds)
        {
            this.banishingText = banishingText;
            this.mapText = mapText;
        }

        /// <summary>
        /// Shows the castle badges, visitors and player countdowns as they are in <paramref name="game"/> now, after an edit, undo or redo.
        /// </summary>
        /// <param name="tree">The navigation tree.</param>
        /// <param name="game">The game.</param>
        public override void RefreshMarks(NavigationTree tree, Game game)
        {
            var document = game.History.Current;
            var castles = document.Castles().GetModels();
            var heroes = document.Heroes().GetModels();
            foreach (var (index, node) in tree.CastleNodes())
            {
                if (index < castles.Count)
                {
                    MarkCastle(node, heroes, castles[index]);
                }
            }

            foreach (var (index, node) in tree.PlayerNodes())
            {
                node.Notes = NotesOf(this.banishingText.Nav(document.Players().GetModel(index)));
            }
        }

        /// <inheritdoc/>
        protected override void AddExtraNodes(NavigationTree tree, Game game, NavNodeViewModel overview)
        {
            var document = game.History.Current;
            var node = new NavNodeViewModel("Map", this.mapText.Summarize(document.Shrines().Count, document.Sphinxes().Count), PlayerPalette.NoPlayer, HeroesNavNodeKinds.Map, onSelected: tree.OnSelected);
            tree.Register(node);
            overview.Children.Add(node);
        }

        /// <inheritdoc/>
        protected override IReadOnlyList<PlayerColor> CastleOwners(Game game) => game.History.Current.Castles().GetOwners();

        /// <inheritdoc/>
        protected override IReadOnlyList<PlayerColor> CastleOwnersInUse(Game game) => game.History.Current.Castles().GetModels().Where(c => c.IsUsed).Select(c => c.Owner).ToList();

        /// <inheritdoc/>
        protected override IReadOnlyList<PlayerColor> HeroOwners(Game game) => game.History.Current.Heroes().GetOwners();

        /// <inheritdoc/>
        protected override IReadOnlyList<PlayerColor> MineOwners(Game game) => game.History.Current.Mines().GetModels().Select(m => m.Owner).ToList();

        /// <inheritdoc/>
        protected override IEnumerable<PlayerColor> PlayersInGame(Game game) => game.History.Current.Players().GetColors();

        /// <inheritdoc/>
        protected override NavNodeViewModel CreateGroup(NavigationTree tree, Game game, PlayerColor owner)
        {
            // A colour is a page of its own (the resources); what nobody owns only holds its heroes and towns.
            var document = game.History.Current;
            var allHeroes = document.Heroes().GetModels();
            var castles = document.Castles().GetModels().Where(c => c.IsUsed && c.Owner == owner).OrderBy(c => c.Name).ToList();
            var castleModels = castles.ToDictionary(c => c.Index);
            var player = owner.IsNeutral ? null : document.Players().GetModel(owner.Code);
            var node = OwnerNavGroup.Create(
                tree,
                OwnerNames<PlayerColor>.Of(owner),
                PlayerPalette.Of(owner),
                owner.IsNeutral ? -1 : owner.Code,
                !owner.IsNeutral,
                string.Empty,
                HeroEntriesOf(document.Heroes(), owner),
                castles.Select(c => new NavEntry(c.Index, c.Name, c.Faction.ToString())).ToList(),
                (castleNode, index) => MarkCastle(castleNode, allHeroes, castleModels[index]),
                MineGroupsOf(document.Mines().GetModels(), owner, hasLevels: false),
                neutralPage: owner.IsNeutral);
            if (player != null)
            {
                node.Notes = NotesOf(this.banishingText.Nav(player));
            }

            return node;
        }

        private static IReadOnlyList<string> NotesOf(string text) => text.Length > 0 ? [text] : [];

        // A town whose castle is built has the castle badge (HoMM2 has no capital, no Grail building that is known and no garrisoned
        // hero); the hero in the castle has a badge and a note.
        private static void MarkCastle(NavNodeViewModel node, IReadOnlyList<HeroModel> heroes, CastleModel castle)
        {
            var badges = new List<NavBadge>();
            if (castle.HasCastle)
            {
                badges.Add(new NavBadge(CastleBadge, "♜", "Castle", NavBadgeTone.Accent));
            }

            var visitor = VisitorName(heroes, castle);
            if (visitor.Length > 0)
            {
                badges.Add(new NavBadge(VisitorBadge, "⚑", $"Visiting: {visitor}", NavBadgeTone.Muted));
            }

            node.Badges = badges;
            node.Notes = NotesOf(visitor);
        }

        private static string VisitorName(IReadOnlyList<HeroModel> heroes, CastleModel castle) =>
            castle.VisitingHeroId is { } id && id >= 0 && id < heroes.Count ? heroes[id].Name : string.Empty;
    }
}
