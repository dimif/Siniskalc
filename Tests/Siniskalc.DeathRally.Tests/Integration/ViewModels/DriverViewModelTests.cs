namespace Siniskalc.DeathRally.Tests.Integration.ViewModels
{
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.Models;
    using Siniskalc.DeathRally.Runtime;
    using Siniskalc.DeathRally.ViewModels;

    /// <summary>
    /// Tests the page of a driver on the save <c>mimidi_deliverator_rank_4</c>, where the player Mimidi is fourth in a Deliverator with
    /// engine 0, tires 2 and armor 0, $9755 and 201 points.
    /// </summary>
    [TestFixture]
    [Category(TestKinds.Integration)]
    internal sealed class DriverViewModelTests
    {
        private const string Save = "mimidi_deliverator_rank_4";

        private Game game = null!;

        [SetUp]
        public void LoadTheSave() => this.game = TestServices.Service().LoadGameFromFile(Saves.PathOf(Save));

        [Test]
        public void ThePageOfThePlayerShowsWhoItIsItsCarAndItsCareer()
        {
            using var page = this.Player();

            Assert.Multiple(() =>
            {
                Assert.That((page.Name, page.IsPlayer, page.Role), Is.EqualTo(("Mimidi", true, "You · rank 4 of 20")));
                Assert.That(page.Car.Selected, Is.EqualTo("Deliverator"));
                Assert.That(page.Upgrades.Select(u => (u.Name, u.Value, u.Capacity)), Is.EqualTo(new[] { ("Engine", 0, 4), ("Tires", 2, 4), ("Armor", 0, 4) }));
                Assert.That(page.Upgrades[1].Pips, Is.EqualTo(new[] { true, true, false, false }));
                Assert.That(page.ColourHex, Is.EqualTo("#752DBE"), "192 on the paint strip of the game is purple");
                Assert.That(page.ColourChoices, Has.Count.EqualTo(256));
                Assert.That(page.Career.Select(c => c.Name), Is.EqualTo(new[] { "Cash", "Points", "Wins", "Races", "Last prize", "Total income" }));
                Assert.That(page.Career[0].Value, Is.EqualTo(9755));
                Assert.That(page.Career[1].Value, Is.EqualTo(201));
                Assert.That(page.RivalNote, Is.Empty);
                Assert.That(page.HasPendingChanges, Is.False);
            });
        }

        [Test]
        public void ThePageOfARivalOffersOnlyThePointsOfItsCareerAndSaysWhatIsChanged()
        {
            using var page = new DriverViewModel(this.game, 0, new DriverTextProvider(), new ByteEditTargetFactory());

            Assert.Multiple(() =>
            {
                Assert.That(page.IsPlayer, Is.False);
                Assert.That(page.Role, Is.EqualTo("Rival · rank 1 of 20"));
                Assert.That(page.Career.Select(c => c.Name), Is.EqualTo(new[] { "Points" }));
                Assert.That(page.RivalNote, Is.Not.Empty);
                Assert.That(page.ColourChoices, Has.Count.EqualTo(20), "a rival has one of the colours of the twenty characters");
                Assert.That(page.ColourHex, Is.EqualTo(page.ColourChoices[2].Hex), "Duke Nukem is character 2 and has its colour");
            });
        }

        [Test]
        public void ChangingTheCashChangesTheModelAndMarksThePageAsEdited()
        {
            using var page = this.Player();

            page.Career[0].Value = 500000;

            Assert.Multiple(() =>
            {
                Assert.That(this.PlayerModel().Cash, Is.EqualTo(500000));
                Assert.That(page.HasPendingChanges, Is.True);
                Assert.That(page.Career[0].IsChanged, Is.True);
            });
        }

        [Test]
        public void ChoosingASmallerCarLowersTheUpgradesTheRowsShow()
        {
            using var page = this.Player();
            page.Upgrades[1].MaxCommand.Execute(null);

            page.Car.Selected = "Vagabond";

            Assert.Multiple(() =>
            {
                Assert.That(this.PlayerModel().Car, Is.EqualTo(0));
                Assert.That(page.Upgrades.Select(u => u.Value), Is.EqualTo(new[] { 0, 2, 0 }));
                Assert.That(page.Upgrades.Select(u => u.Pips.Count), Is.EqualTo(new[] { 1, 2, 1 }), "a Vagabond takes one engine, two tires and one armor");
                Assert.That(page.Upgrades[1].ValueText, Is.EqualTo("2 of 2"));
            });
        }

        [Test]
        public void MaxTakesAnUpgradeAsFarAsTheCarTakesItAndNoneTakesItAway()
        {
            using var page = this.Player();
            page.Car.Selected = "Sentinel";
            var engine = page.Upgrades[0];

            engine.MaxCommand.Execute(null);
            var most = (this.PlayerModel().Engine, engine.IncreaseCommand.CanExecute(null));
            engine.NoneCommand.Execute(null);

            Assert.Multiple(() =>
            {
                Assert.That(most, Is.EqualTo((2, false)), "a Sentinel takes two engine upgrades");
                Assert.That(this.PlayerModel().Engine, Is.EqualTo(0));
                Assert.That(engine.DecreaseCommand.CanExecute(null), Is.False);
            });
        }

        [Test]
        public void TheButtonsBesideTheCarGoToTheNextCheaperAndTheNextDearerCar()
        {
            using var page = this.Player();

            var dearer = page.UpgradeCarCommand.CanExecute(null);
            page.DowngradeCarCommand.Execute(null);
            var wraith = page.Car.Selected;
            page.UpgradeCarCommand.Execute(null);

            Assert.Multiple(() =>
            {
                Assert.That(dearer, Is.False, "there is no car dearer than the Deliverator");
                Assert.That(wraith, Is.EqualTo("Wraith"));
                Assert.That(page.Car.Selected, Is.EqualTo("Deliverator"));
            });
        }

        [Test]
        public void TheCheapestCarHasNoCheaperOne()
        {
            using var page = this.Player();
            page.Car.Selected = "Vagabond";

            Assert.That((page.DowngradeCarCommand.CanExecute(null), page.UpgradeCarCommand.CanExecute(null)), Is.EqualTo((false, true)));
        }

        [Test]
        public void PickingAColourOfTheStripPaintsTheCarAndTheDot()
        {
            using var page = this.Player();
            var raised = new List<string?>();
            page.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

            page.ColourChoices[128].SelectCommand.Execute(null);

            Assert.Multiple(() =>
            {
                Assert.That(this.PlayerModel().Colour, Is.EqualTo(128));
                Assert.That(page.ColourHex, Is.EqualTo("#1CB2B2"), "128 is the sky blue of a new game");
                Assert.That(page.Colour.Value, Is.EqualTo(128));
                Assert.That(raised, Does.Contain(nameof(DriverViewModel.ColourHex)));
            });
        }

        [Test]
        public void TheWinsStopAtTheRacesAndFewerRacesLowerTheWins()
        {
            using var page = this.Player();
            var wins = page.Career.Single(c => c.Name == "Wins");
            var races = page.Career.Single(c => c.Name == "Races");
            races.Value = 10;

            wins.Value = 25;
            var capped = wins.Value;
            races.Value = 4;

            Assert.That((capped, wins.Value, this.PlayerModel().Wins, this.PlayerModel().Races), Is.EqualTo((10L, 4L, 4, 4)));
        }

        [Test]
        public void AllGivesEverythingOfTheBlackMarketAndKeepsMoreMinesThanItSells()
        {
            using var page = this.Player();
            page.Mines.Value = 20;

            page.AllItemsCommand.Execute(null);

            var player = this.PlayerModel();
            Assert.Multiple(() =>
            {
                Assert.That((player.Mines, player.Spikes, player.Rockets, player.Sabotage), Is.EqualTo((20, 1, 1, 1)));
                Assert.That(page.Items.Select(i => (i.Name, i.IsChecked)), Is.EqualTo(new[] { ("Mines", true), ("Spikes", true), ("Rocket fuel", true), ("Sabotage", true) }));
                Assert.That(page.AllItemsCommand.CanExecute(null), Is.False);
            });
        }

        [Test]
        public void TheTileOfTheMinesGivesTheEightTheBlackMarketSellsAndMaxGivesThirtyTwo()
        {
            using var page = this.Player();
            var mines = page.Items.Single(i => i.Name == "Mines");

            mines.IsChecked = true;
            var sold = this.PlayerModel().Mines;
            page.MaxMinesCommand.Execute(null);
            var most = this.PlayerModel().Mines;
            mines.IsChecked = false;

            Assert.That((sold, most, this.PlayerModel().Mines), Is.EqualTo((8, 32, 0)));
        }

        [Test]
        public void TickingAnItemOfTheBlackMarketWritesOneAndClearingItWritesZero()
        {
            using var page = this.Player();
            var sabotage = page.Items.Single(i => i.Name == "Sabotage");

            sabotage.IsChecked = true;
            var bought = this.PlayerModel().Sabotage;
            sabotage.IsChecked = false;

            Assert.That((bought, this.PlayerModel().Sabotage), Is.EqualTo((1, 0)));
        }

        [Test]
        public void ANameIsCutToElevenCharactersAndLosesWhatTheGameCannotShow()
        {
            using var page = this.Player();

            page.Name = "Dé-Liverator Driver";

            Assert.That(this.PlayerModel().Name, Is.EqualTo("D-Liverator"));
        }

        [Test]
        public void ResetPutsTheDriverBackToWhatTheSavegameHad()
        {
            using var page = this.Player();
            var original = this.PlayerModel();
            page.Mines.Value = 32;
            page.Colour.Value = 7;

            page.ResetCommand.Execute(null);

            Assert.Multiple(() =>
            {
                Assert.That(this.PlayerModel(), Is.EqualTo(original));
                Assert.That(page.HasPendingChanges, Is.False);
                Assert.That(page.ResetCommand.CanExecute(null), Is.False);
            });
        }

        [Test]
        public void UndoingAChangeShowsTheOldValueOnThePage()
        {
            using var page = this.Player();
            page.Career[1].Value = 999;

            this.game.History.Undo();

            Assert.That((page.Career[1].Value, page.HasPendingChanges), Is.EqualTo((201L, false)));
        }

        [Test]
        public void TheTargetOfTheHexTabHoldsThe108BytesOfThePlayersRecordWithItsNamedFields()
        {
            using var page = this.Player();
            using var target = page.CreateByteEditTarget();

            var start = DriverLayout.RecordStart(this.game.PlayerIndex);
            Assert.Multiple(() =>
            {
                Assert.That(target.Title, Is.EqualTo("Mimidi"));
                Assert.That(target.GetBytes(), Is.EqualTo(Saves.ReadPlain(Save)[start..(start + DriverLayout.RecordLength)]));
                Assert.That(target.Regions.Select(r => r.Name), Does.Contain("Cash").And.Contain("Mines").And.Contain("Colour"));
            });
        }

        [Test]
        public void AByteChangedOnTheHexTabShowsOnThePageAndCountsAsAnEdit()
        {
            using var page = this.Player();
            using var target = page.CreateByteEditTarget();

            var changed = target.Update(bytes =>
            {
                bytes[DriverLayout.MinesOffset] = 5;
                return bytes;
            });

            Assert.Multiple(() =>
            {
                Assert.That(changed, Is.True);
                Assert.That(page.Mines.Value, Is.EqualTo(5));
                Assert.That(page.HasPendingChanges, Is.True);
            });
        }

        private DriverViewModel Player() => new(this.game, this.game.PlayerIndex, new DriverTextProvider(), new ByteEditTargetFactory());

        private DriverModel PlayerModel() => this.game.History.Current.Drivers().GetModel(this.game.PlayerIndex);
    }
}
