using Siniskalc.Homm3.Tests.Data;

namespace Siniskalc.Homm3.Tests.Integration.ViewModels
{
    using Siniskalc.Heroes.Wpf.ViewModels;
    using Siniskalc.Homm3.Data;
    using Siniskalc.Homm3.ViewModels;
    using Siniskalc.Wpf.ViewModels;
    using Siniskalc.Homm3.Tests.ViewModels;

    /// <summary>
    /// The mines and dwellings in the navigation tree of a HoMM3 game (<c>TestData/Hota/Mines</c>).
    /// </summary>
    [TestFixture]
    [Category(TestKinds.Integration)]
    internal sealed class NavigationBuilderTests
    {
        private static readonly string SavePath = Path.Combine("TestData", "Hota", "Mines", "mines_08_red_abandoned_mine_sulfur.GM2");

        private Homm3EditorViewModel main = null!;

        [SetUp]
        public void LoadGame()
        {
            this.main = TestServices.CreateHomm3Editor();
            this.main.LoadGameFromBytes(TestServices.SavefileCodec.Read(SavePath), SavePath);
        }

        [Test]
        public void TheMinesOfAnOwnerAreGroupedByResourceBelowItsMinesNode()
        {
            var mines = this.main.PlayerNodes().Single(n => n.Title == "Red").Children.Single(c => c.Title == "Mines");

            Assert.That(mines.Kind, Is.EqualTo(HeroesNavNodeKinds.PlayerTab));
            Assert.That(mines.Tab, Is.EqualTo(OwnerTabs.Mines));
            Assert.That(mines.Children, Is.Not.Empty.And.All.Matches<NavNodeViewModel>(g => g.Kind == HeroesNavNodeKinds.OwnerSubGroup));
            Assert.That(mines.Children.Select(g => g.Title), Is.Ordered.Using<string>((a, b) => ResourceOrder(a).CompareTo(ResourceOrder(b))));
            Assert.That(mines.Children.SelectMany(g => g.Children), Has.All.Matches<NavNodeViewModel>(m => m.Kind == HeroesNavNodeKinds.Mine && m.Title.StartsWith("At ", StringComparison.Ordinal)));
            Assert.That(mines.Subtitle, Is.EqualTo(mines.Children.SelectMany(g => g.Children).Count().ToString()));
        }

        [Test]
        public void EveryMineIsOnceInTheTreeUnderItsOwner()
        {
            var game = this.main.PlayerNodes();
            var leaves = game.Descendants().Where(n => n.Kind == HeroesNavNodeKinds.Mine).Select(n => n.Index).ToList();

            Assert.That(leaves, Has.Count.EqualTo(19));
            Assert.That(leaves.Distinct().Count(), Is.EqualTo(19));
            Assert.That(game.Single(n => n.Title == "Neutral").Descendants().Count(n => n.Kind == HeroesNavNodeKinds.Mine), Is.EqualTo(11));
        }

        [Test]
        public void TheDwellingsOfAnOwnerAreGroupedByFactionWithNeutralLastAndUnknownAtTheEnd()
        {
            var neutral = this.main.PlayerNodes().Single(n => n.Title == "Neutral");
            var dwellings = neutral.Children.SingleOrDefault(c => c.Title == "Dwellings");
            Assert.That(dwellings, Is.Not.Null, "the save has neutral dwellings");

            var titles = dwellings!.Children.Select(g => g.Title).ToList();
            Assert.That(titles, Is.Unique);
            Assert.That(dwellings.Children.SelectMany(g => g.Children), Has.All.Matches<NavNodeViewModel>(d => d.Kind == HeroesNavNodeKinds.Dwelling));
            Assert.That(titles.IndexOf("Neutral"), Is.EqualTo(titles.Contains("Unknown") ? titles.Count - 2 : titles.Count - 1).Or.EqualTo(-1));
        }

        [Test]
        public void ADwellingNodeSaysWhereTheDwellingIsAndItsCreatureIsTheSubtitle()
        {
            var dwelling = this.main.PlayerNodes().Single(n => n.Title == "Neutral").Descendants().First(n => n.Kind == HeroesNavNodeKinds.Dwelling);

            Assert.That(dwelling.Title, Does.Match(@"^At \d+, \d+, (Surface|Underground)$"));
            Assert.That(dwelling.Subtitle, Is.Not.Empty);
        }

        [Test]
        public void PickingANeutralDwellingShowsTheDwellingsTabWithThatDwellingPicked()
        {
            var dwellings = this.main.PlayerNodes().Single(n => n.Title == "Neutral").Descendants().Where(n => n.Kind == HeroesNavNodeKinds.Dwelling).ToList();
            var second = dwellings.Last();

            second.IsSelected = true;

            var page = this.main.CurrentPageOf<NeutralViewModel>();
            Assert.That(page.SelectedTab, Is.EqualTo(NeutralTabs.Dwellings));
            Assert.That(page.MapObjects.SelectedDwelling?.Index, Is.EqualTo(second.Index));
        }

        [Test]
        public void PickingAMineSelectsOnlyThatMineAndNotTheMinesNodeOfItsOwner()
        {
            var red = this.main.PlayerNodes().Single(n => n.Title == "Red");
            var mine = red.Descendants().First(n => n.Kind == HeroesNavNodeKinds.Mine);

            mine.IsSelected = true;

            Assert.That(this.main.NavigationNodes.Descendants().Where(n => n.IsSelected), Is.EqualTo(new[] { mine }));
            Assert.That(this.main.CurrentPageOf<PlayerViewModel>().SelectedTab, Is.EqualTo(OwnerTabs.Mines));
        }

        [Test]
        public void PickingAMineOfBlueInTheSaveWhoseBlueStructHasAZeroFlagShowsItOnBluesPlayerPage()
        {
            var main = LoadFlaggedByBlue();
            var mine = main.PlayerNodes().Single(n => n.Title == "Blue").Descendants().First(n => n.Kind == HeroesNavNodeKinds.Mine);

            mine.IsSelected = true;

            var page = main.CurrentPageOf<PlayerViewModel>();
            Assert.That(page.Name, Is.EqualTo("Blue"));
            Assert.That(page.SelectedTab, Is.EqualTo(OwnerTabs.Mines));
            Assert.That(page.MapObjects.Mines.SelectedMine?.Index, Is.EqualTo(mine.Index));
            Assert.That(main.NavigationNodes.Descendants().Where(n => n.IsSelected), Is.EqualTo(new[] { mine }));
        }

        [Test]
        public void TheNodesOfRedAndBlueOfTheSaveWithAZeroFlagOpenTheirPlayerPagesAndNotTheNeutralOne()
        {
            var main = LoadFlaggedByBlue();

            foreach (var name in new[] { "Red", "Blue" })
            {
                main.PlayerNodes().Single(n => n.Title == name).IsSelected = true;

                Assert.That(main.CurrentPageOf<PlayerViewModel>().Name, Is.EqualTo(name));
            }

            Assert.That(main.CurrentPageOf<PlayerViewModel>().MapObjects.Mines.Rows.Select(m => m.OwnerSort), Is.All.EqualTo("Blue"));
        }

        private static Homm3EditorViewModel LoadFlaggedByBlue()
        {
            var path = Path.Combine("TestData", "Hota", "Mines", "mines_20_flagged_by_colours_with_no_player.GM2");
            var main = TestServices.CreateHomm3Editor();
            main.LoadGameFromBytes(TestServices.SavefileCodec.Read(path), path);
            return main;
        }

        [Test]
        public void TheNeutralNodeOpensThePageOfWhatNobodyOwns()
        {
            var neutral = this.main.PlayerNodes().Single(n => n.Title == "Neutral");
            Assert.That(neutral.Kind, Is.EqualTo(HeroesNavNodeKinds.Neutral));

            neutral.IsSelected = true;

            var page = this.main.CurrentPageOf<NeutralViewModel>();
            Assert.That(page.SelectedTab, Is.EqualTo(NeutralTabs.Heroes));
            Assert.That(page.MapObjects.Mines.Rows, Has.Count.EqualTo(11));
            Assert.That(page.Summary, Does.Contain("11 mines"));
        }

        [Test]
        public void PickingANeutralMineShowsTheMinesTabOfThePageWithThatMinePicked()
        {
            var mine = this.main.PlayerNodes().Single(n => n.Title == "Neutral").Descendants().First(n => n.Kind == HeroesNavNodeKinds.Mine);

            mine.IsSelected = true;

            var page = this.main.CurrentPageOf<NeutralViewModel>();
            Assert.That(page.SelectedTab, Is.EqualTo(NeutralTabs.Mines));
            Assert.That(page.MapObjects.Mines.SelectedMine?.Index, Is.EqualTo(mine.Index));
        }

        [Test]
        public void AMineGivenToAPlayerLeavesTheNeutralListAndJoinsThePlayers()
        {
            this.main.PlayerNodes().Single(n => n.Title == "Neutral").IsSelected = true;
            var page = this.main.CurrentPageOf<NeutralViewModel>();
            var row = page.MapObjects.Mines.Rows[0];

            row.OwnerField.Selected = "Blue";

            Assert.That(page.MapObjects.Mines.Rows, Has.Count.EqualTo(10));
            Assert.That(page.MapObjects.Mines.Rows.Select(m => m.Index), Does.Not.Contain(row.Index));
        }

        [Test]
        public void ChangingTheOwnerOfAMineChangesTheStructureKey()
        {
            var builder = new NavigationBuilder(new BanishingTextProvider(), TestServices.BankText);
            var game = SavedGames.Get(SavePath);
            var before = builder.StructureKey(game);

            game.History.CreateMineSession(0).Update(m => m with { Owner = m.Owner == Siniskalc.Homm3.Entities.PlayerColor.Blue ? Siniskalc.Homm3.Entities.PlayerColor.Red : Siniskalc.Homm3.Entities.PlayerColor.Blue });

            Assert.That(builder.StructureKey(game), Is.Not.EqualTo(before));
        }

        [Test]
        public void TheMapGroupsMerchantsAndCreatureBankTypesWithTheirIndividualLocations()
        {
            var main = LoadUtopias("dragon_utopias_01_first_cleared.GM2");
            var map = main.NavigationNodes.Descendants().Single(n => n.Kind == HeroesNavNodeKinds.Map);
            Assert.That(map.Children.Select(n => n.Title), Is.EqualTo(new[] { "Merchants", "Creature banks" }));
            var banks = map.Children.Single(n => n.Title == "Creature banks");
            Assert.That(banks.Children.Select(n => n.Title), Is.EqualTo(new[] { "Dragon Utopias" }));
            var utopias = banks.Children.Single(n => n.Tab == MapSections.DragonUtopias);
            Assert.That(utopias.Title, Is.EqualTo("Dragon Utopias"));
            Assert.That(utopias.Children, Has.Count.EqualTo(8));
            Assert.That(utopias.Children.Select(n => n.Index), Is.EquivalentTo(Enumerable.Range(0, 8)));
            Assert.That(utopias.Children.Select(n => n.Title), Has.All.Matches<string>(t => t.StartsWith("At ", StringComparison.Ordinal)));

            utopias.IsSelected = true;
            var page = main.CurrentPageOf<MapViewModel>();
            Assert.That(page.SelectedTab, Is.EqualTo(MapSections.DragonUtopias));
            Assert.That(page.SelectedBank, Is.Null);
            Assert.That(page.BankSummary, Is.EqualTo("8 Dragon Utopias: 7 uncleared, 1 defeated"));
            var location = utopias.Children.Last();
            location.IsSelected = true;
            Assert.That(page.SelectedBank?.Index, Is.EqualTo(location.Index));
            Assert.That(page.SelectedTab, Is.EqualTo(MapSections.DragonUtopias));
            utopias.IsSelected = false;
            utopias.IsSelected = true;
            Assert.That(page.SelectedBank, Is.Null);
            banks.IsSelected = true;
            Assert.That(page.SelectedTab, Is.EqualTo(MapSections.CreatureBanks));
            map.Children.Single(n => n.Title == "Merchants").IsSelected = true;
            Assert.That(page.SelectedTab, Is.EqualTo(MapSections.Merchants));
            Assert.That(page.Merchants, Is.Not.Empty);
        }

        [Test]
        public void TheMixedBankMapGroupsAllSixTypesAndPreservesLocationSelectionAndEditedMarksAcrossUndo()
        {
            var path = Path.Combine("TestData", "Hota", "CreatureBanks", "creature_banks_00_baseline.GM2");
            var editor = TestServices.CreateHomm3Editor();
            editor.LoadGameFromBytes(TestServices.SavefileCodec.Read(path), path);
            var map = editor.NavigationNodes.Descendants().Single(n => n.Kind == HeroesNavNodeKinds.Map);
            var banks = map.Children.Single(n => n.Tab == MapSections.CreatureBanks);
            Assert.That(banks.Children.Select(n => n.Title), Is.EqualTo(new[] { "Dragon Utopias", "Cyclops Stockpiles", "Dwarven Treasuries", "Imp Caches", "Medusa Stores", "Naga Banks" }));
            Assert.That(banks.Children.SelectMany(n => n.Children).Select(n => n.Index), Is.EquivalentTo(Enumerable.Range(0, 28)));
            foreach (var group in banks.Children)
            {
                group.IsSelected = true;
                var page = editor.CurrentPageOf<MapViewModel>();
                Assert.That(page.BankGroupName, Is.EqualTo(group.Title));
                Assert.That(page.SelectedBank, Is.Null);
                var location = group.Children.Last();
                location.IsSelected = true;
                Assert.That(page.SelectedBank!.Index, Is.EqualTo(location.Index));
                page.SelectedBank.SelectedDefeat = 1;
                Assert.That(location.HasChanges && group.HasChanges && banks.HasChanges && map.HasChanges, Is.True);
                Assert.That(location.IsSelected, Is.True);
                editor.Undo();
                Assert.That(page.SelectedBank.Index, Is.EqualTo(location.Index));
                Assert.That(page.SelectedBank.IsCleared, Is.False);
                Assert.That(location.HasChanges || group.HasChanges || banks.HasChanges || map.HasChanges, Is.False);
                Assert.That(location.IsSelected, Is.True);
            }
        }

        [Test]
        public void AMapWithoutMerchantsHasNoMerchantsNode()
        {
            var main = LoadUtopias("dragon_utopias_03_tier_3_before.GM2");
            var map = main.NavigationNodes.Descendants().Single(n => n.Kind == HeroesNavNodeKinds.Map);
            Assert.That(map.Children.Select(n => n.Title), Is.EqualTo(new[] { "Creature banks" }));
            Assert.That(map.Subtitle, Is.EqualTo("28 banks"));
        }

        [Test]
        public void TheMapNodeSummarisesItsMerchantsAndCreatureBanks()
        {
            var main = LoadUtopias("dragon_utopias_01_first_cleared.GM2");
            var map = main.NavigationNodes.Descendants().Single(n => n.Kind == HeroesNavNodeKinds.Map);
            Assert.That(map.Subtitle, Does.Match(@"^\d+ merchants?, \d+ banks$"));
        }

        [Test]
        public void AMapWithUtopiasButNoMerchantsStillHasTheMapAndCreatureBankNodes()
        {
            var main = LoadUtopias("dragon_utopias_03_tier_3_before.GM2");
            var map = main.NavigationNodes.Descendants().Single(n => n.Kind == HeroesNavNodeKinds.Map);
            map.IsSelected = true;
            var page = main.CurrentPageOf<MapViewModel>();
            Assert.That(page.Merchants, Is.Empty);
            Assert.That(page.SelectedTab, Is.EqualTo(MapSections.Overview));
            Assert.That(map.Children.Single(n => n.Title == "Creature banks").Children.Single(n => n.Tab == MapSections.DragonUtopias).Children, Has.Count.EqualTo(8));
        }

        [Test]
        public void ResettingAUtopiaMarksItsLocationAndAncestorsAndUndoKeepsTheLocationSelected()
        {
            var main = LoadUtopias("dragon_utopias_01_first_cleared.GM2");
            var map = main.NavigationNodes.Descendants().Single(n => n.Kind == HeroesNavNodeKinds.Map);
            var group = map.Children.Single(n => n.Title == "Creature banks").Children.Single(n => n.Tab == MapSections.DragonUtopias);
            var location = group.Children[0];
            location.IsSelected = true;
            var page = main.CurrentPageOf<MapViewModel>();
            page.SelectedBank!.RestoreCommand.Execute(null);
            Assert.That(location.HasChanges && group.HasChanges && map.HasChanges, Is.True);
            Assert.That(page.BankSummary, Is.EqualTo("8 Dragon Utopias: 8 uncleared, 0 defeated"));
            main.Undo();
            Assert.That(page.SelectedBank?.Index, Is.EqualTo(location.Index));
            Assert.That(page.SelectedBank!.IsCleared, Is.True);
            Assert.That(location.HasChanges || group.HasChanges || map.HasChanges, Is.False);
            page.Merchants[0].Slots[0].ClearCommand.Execute(null);
            Assert.That(map.Children.Single(n => n.Title == "Merchants").HasChanges && map.HasChanges, Is.True);
            Assert.That(group.HasChanges, Is.False);
            main.Undo();
            Assert.That(map.HasChanges, Is.False);
        }

        private static Homm3EditorViewModel LoadUtopias(string filename)
        {
            var path = Path.Combine("TestData", "Hota", "DragonUtopias", filename);
            var main = TestServices.CreateHomm3Editor();
            main.LoadGameFromBytes(TestServices.SavefileCodec.Read(path), path);
            return main;
        }

        private static int ResourceOrder(string resource) => (int)Enum.Parse<Siniskalc.Heroes.Entities.Resource>(resource);
    }
}
