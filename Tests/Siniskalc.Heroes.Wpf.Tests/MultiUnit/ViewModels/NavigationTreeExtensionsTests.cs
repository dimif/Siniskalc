namespace Siniskalc.Heroes.Wpf.Tests.MultiUnit.ViewModels
{
    using System.Collections.Generic;
    using System.Linq;
    using Siniskalc.Core.Data;
    using Siniskalc.Heroes.Wpf.ViewModels;
    using Siniskalc.Wpf.ViewModels;

    /// <summary>
    /// Tests how the nodes of a Heroes of Might and Magic game are found in the navigation tree: by the record they stand for, and the
    /// tabs of a player and of the neutral page with the node they fall back on.
    /// </summary>
    [TestFixture]
    [Category(TestKinds.MultiUnit)]
    internal sealed class NavigationTreeExtensionsTests
    {
        private NavigationTree tree = null!;

        [SetUp]
        public void StartWithAnEmptyTree() => this.tree = new NavigationTree(_ => { }, new Dictionary<NavNodeKind, ChunkKind>());

        private NavNodeViewModel Node(string title, NavNodeKind kind, int index = -1, int tab = 0) =>
            new(title, string.Empty, "#000000", kind, index, tab, this.tree.OnSelected);

        [Test]
        public void HeroesAndCastlesAreFoundByTheIndexOfTheirRecord()
        {
            var hero = this.Node("Orrin", HeroesNavNodeKinds.Hero, 3);
            var castle = this.Node("Haret", HeroesNavNodeKinds.Castle, 5);
            this.tree.Register(hero);
            this.tree.Register(castle);

            Assert.That(this.tree.HeroNode(3), Is.SameAs(hero));
            Assert.That(this.tree.CastleNode(5), Is.SameAs(castle));
            Assert.That(this.tree.HeroNode(4), Is.Null);
            Assert.That(this.tree.CastleNode(3), Is.Null);
            Assert.That(this.tree.CastleNodes().Select(c => c.Key), Is.EqualTo(new[] { 5 }));
        }

        [Test]
        public void TheMapMinesAndDwellingsAreFoundToo()
        {
            var map = this.Node("Map", HeroesNavNodeKinds.Map);
            var mine = this.Node("Mine", HeroesNavNodeKinds.Mine, 2);
            var dwelling = this.Node("Dwelling", HeroesNavNodeKinds.Dwelling, 7);
            this.tree.Register(map);
            this.tree.Register(mine);
            this.tree.Register(dwelling);

            Assert.That((this.tree.MapNode(), this.tree.MineNode(2), this.tree.DwellingNode(7)), Is.EqualTo((map, mine, dwelling)));
            Assert.That((this.tree.MineNode(7), this.tree.DwellingNode(2)), Is.EqualTo(((NavNodeViewModel?)null, (NavNodeViewModel?)null)));
        }

        [Test]
        public void APlayerIsItsOwnFirstTabAndOtherTabsAreFoundByNumber()
        {
            var player = this.Node("Red", HeroesNavNodeKinds.Player, 1);
            var heroes = this.Node("Heroes", HeroesNavNodeKinds.PlayerTab, 1, 2);
            this.tree.Register(player);
            this.tree.Register(heroes);

            Assert.That(this.tree.PlayerNode(1), Is.SameAs(player));
            Assert.That(this.tree.PlayerTabNode(1, 0), Is.SameAs(player));
            Assert.That(this.tree.PlayerTabNode(1, 2), Is.SameAs(heroes));
            Assert.That(this.tree.PlayerNodes().Select(p => p.Key), Is.EqualTo(new[] { 1 }));
        }

        [Test]
        public void ATabThatHasNoNodeFallsBackToThePlayerAndAPlayerNotInTheTreeHasNone()
        {
            var player = this.Node("Red", HeroesNavNodeKinds.Player, 1);
            this.tree.Register(player);

            Assert.That(this.tree.PlayerTabNode(1, 9), Is.SameAs(player));
            Assert.That(this.tree.PlayerTabNode(4, 0), Is.Null);
            Assert.That(this.tree.PlayerNode(4), Is.Null);
        }

        [Test]
        public void TheNeutralNodeIsTheOneWithIndexMinusOneAndItsTabsFallBackToIt()
        {
            var neutral = this.Node("Neutral", HeroesNavNodeKinds.Neutral);
            var mines = this.Node("Mines", HeroesNavNodeKinds.NeutralTab, -1, 1);
            var ownedMines = this.Node("Red mines", HeroesNavNodeKinds.NeutralTab, 0, 1);
            this.tree.Register(neutral);
            this.tree.Register(mines);
            this.tree.Register(ownedMines);

            Assert.That(this.tree.NeutralNode(), Is.SameAs(neutral));
            Assert.That(this.tree.NeutralTabNode(1), Is.SameAs(mines));
            Assert.That(this.tree.NeutralTabNode(1, 0), Is.SameAs(ownedMines));
            Assert.That(this.tree.NeutralTabNode(5), Is.SameAs(neutral));
        }

        [Test]
        public void ATreeWithNoMapAndNothingNeutralHasNeitherNode()
        {
            this.tree.Register(this.Node("Red", HeroesNavNodeKinds.Player, 1));

            Assert.That((this.tree.MapNode(), this.tree.NeutralNode(), this.tree.NeutralTabNode(1)), Is.EqualTo(((NavNodeViewModel?)null, (NavNodeViewModel?)null, (NavNodeViewModel?)null)));
        }
    }
}
