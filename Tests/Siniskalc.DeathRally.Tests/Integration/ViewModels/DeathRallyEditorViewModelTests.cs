namespace Siniskalc.DeathRally.Tests.Integration.ViewModels
{
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.ViewModels;

    /// <summary>
    /// Tests the editor through the module factory, on the save <c>mimidi_deliverator_rank_4</c> (the player is the fourth driver).
    /// </summary>
    [TestFixture]
    [Category(TestKinds.Integration)]
    internal sealed class DeathRallyEditorViewModelTests
    {
        private const string Save = "mimidi_deliverator_rank_4";

        private string folder = string.Empty;
        private DeathRallyEditorViewModel editor = null!;

        [SetUp]
        public void LoadTheSave()
        {
            this.folder = Path.Combine(Path.GetTempPath(), "siniskalc-deathrally-editor-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this.folder);
            this.editor = new TestApplicationServices(Path.Combine(this.folder, "settings.json")).CreateEditor();
            this.editor.LoadGame(Saves.PathOf(Save));
        }

        [TearDown]
        public void DeleteFolder() => Directory.Delete(this.folder, recursive: true);

        [Test]
        public void ALoadedGameOpensOnTheOverviewWithTheStandingsOfTheTwentyDrivers()
        {
            var overview = (OverviewViewModel)this.editor.CurrentPage!;

            Assert.Multiple(() =>
            {
                Assert.That(overview, Is.SameAs(this.editor.Overview));
                Assert.That(overview.Summary, Is.EqualTo("Mimidi drives a Deliverator and is number 4 of 20."));
                Assert.That(overview.Standings.Select(s => s.Rank), Is.EqualTo(Enumerable.Range(1, 20)));
                Assert.That(overview.Standings.Single(s => s.IsPlayer).Name, Is.EqualTo("Mimidi"));
                Assert.That(overview.Standings[3].Points, Is.EqualTo(201));
            });
        }

        [Test]
        public void TheTreeListsThePlayerFirstAndThenTheRivalsInTheOrderOfTheStandings()
        {
            var drivers = this.editor.NavigationNodes.Single().Children;

            Assert.Multiple(() =>
            {
                Assert.That(drivers, Has.Count.EqualTo(20));
                Assert.That((drivers[0].Title, drivers[0].Subtitle), Is.EqualTo(("Mimidi", "you · Deliverator")));
                Assert.That(drivers.Skip(1).Select(d => d.Index), Is.EqualTo(Enumerable.Range(0, 20).Where(i => i != 3)));
            });
        }

        [Test]
        public void ADriverOfTheTreeHasItsRankInFrontOfItsNameAndTheColourOfItsCar()
        {
            var drivers = this.editor.NavigationNodes.Single().Children;

            Assert.Multiple(() =>
            {
                Assert.That(drivers[0].Badges.Single().Glyph.Trim('\u2007'), Is.EqualTo("4"));
                Assert.That(drivers[0].Badges.Single().Tooltip, Is.EqualTo("Rank 4 of 20"));
                Assert.That(drivers.Skip(1).Select(d => d.Badges.Single().Glyph.Trim('\u2007')), Is.EqualTo(Enumerable.Range(1, 20).Where(r => r != 4).Select(r => r.ToString())));
                Assert.That(drivers.Select(d => d.Badges.Single().Glyph.Length), Is.All.EqualTo(2), "the ranks are as wide as each other, so the names stand in a column");
                Assert.That(drivers[0].ColorHex, Is.EqualTo("#752DBE"), "the player painted the car purple (192 on the strip)");
                Assert.That(drivers[1].ColorHex, Is.EqualTo("#C20C0C"), "Duke Nukem drives the red of character 2");
                Assert.That(drivers.Select(d => d.ColorHex).Distinct().Count(), Is.EqualTo(20));
            });
        }

        [Test]
        public void RepaintingTheCarOfTheCurrentDriverRecoloursItsDotInTheTree()
        {
            this.editor.ShowDriver(3);

            ((DriverViewModel)this.editor.CurrentPage!).ColourChoices[128].SelectCommand.Execute(null);

            Assert.That(this.editor.NavigationNodes.Single().Children[0].ColorHex, Is.EqualTo("#1CB2B2"));
        }

        [Test]
        public void TheAdversaryButtonMovesThePlayerToTheLastPlaceInTheStandingsAndInTheTree()
        {
            var overview = this.editor.Overview!;

            overview.ArrangeAdversaryCommand.Execute(null);

            Assert.Multiple(() =>
            {
                Assert.That(overview.Standings[19].IsPlayer, Is.True);
                Assert.That(overview.Standings[19].Name, Is.EqualTo("Mimidi"));
                Assert.That(overview.Summary, Is.EqualTo("Mimidi drives a Deliverator and is number 20 of 20."));
                Assert.That(overview.AdversaryResult, Does.StartWith("Done"));
                Assert.That(this.editor.NavigationNodes.Single().Children[0].Index, Is.EqualTo(19), "the tree lists the player first, now record 19");
            });
        }

        [Test]
        public void ThePageOfTheDriverThatTheButtonMovedIsBuiltAgainForItsNewPlace()
        {
            this.editor.ShowDriver(3);
            var before = (DriverViewModel)this.editor.CurrentPage!;

            this.editor.Overview!.ArrangeAdversaryCommand.Execute(null);

            Assert.Multiple(() =>
            {
                Assert.That(before.IsPlayer, Is.True, "the page that was showing record 3 was the player's, and the driver of record 4 moved up to it");
                var shown = (DriverViewModel)this.editor.CurrentPage!;
                Assert.That(shown, Is.Not.SameAs(before));
                Assert.That((shown.DriverIndex, shown.IsPlayer, shown.Name), Is.EqualTo((3, false, "MATT MILER")));
            });
        }

        [Test]
        public void TheAdversaryButtonSaysWhenThereWasNothingToChange()
        {
            var overview = this.editor.Overview!;
            overview.ArrangeAdversaryCommand.Execute(null);

            overview.ArrangeAdversaryCommand.Execute(null);

            Assert.That(overview.AdversaryResult, Does.StartWith("Nothing changed"));
        }

        [Test]
        public void TheTreeIsSearchedByTheNameOfADriverAndByItsCar()
        {
            this.editor.NavigationFilter = "wraith";
            var byCar = this.Visible();
            this.editor.NavigationFilter = "duke";
            var byName = this.Visible();

            Assert.Multiple(() =>
            {
                Assert.That(byCar, Is.EquivalentTo(new[] { "MATT MILER", "MAD MAC", "CLINT WEST", "MOTOR MARY" }), "the four drivers of a Wraith");
                Assert.That(byName, Is.EqualTo(new[] { "DUKE NUKEM" }));
                Assert.That(this.editor.NavigationSearchPlaceholder, Is.EqualTo("Search drivers, cars..."));
                Assert.That(this.editor.NavigationSearchHint, Does.Contain("car"));
            });
        }

        [Test]
        public void ADriverOfTheStandingsOpensItsPageAndTheSamePageTheNextTime()
        {
            this.editor.Overview!.Standings[0].OpenCommand.Execute(null);
            var first = this.editor.CurrentPage;
            this.editor.ShowOverview();
            this.editor.ShowDriver(0);

            Assert.Multiple(() =>
            {
                Assert.That(first, Is.InstanceOf<DriverViewModel>());
                Assert.That(((DriverViewModel)first!).DriverIndex, Is.EqualTo(0));
                Assert.That(this.editor.CurrentPage, Is.SameAs(first));
            });
        }

        [Test]
        public void SelectingADriverInTheTreeShowsItsPage()
        {
            var node = this.editor.NavigationNodes.Single().Children[5];

            node.IsSelected = true;

            Assert.That(((DriverViewModel)this.editor.CurrentPage!).DriverIndex, Is.EqualTo(node.Index));
        }

        [Test]
        public void AnEditedCashIsAPendingChangeAndChangesOnlyTheFourBytesOfTheCashInThePlainBytesToSave()
        {
            this.editor.ShowDriver(3);
            ((DriverViewModel)this.editor.CurrentPage!).Career[0].Value = 123456;

            var saved = this.editor.GetBytesToSave();

            var expected = Saves.ReadPlain(Save);
            BitConverter.GetBytes(123456).CopyTo(expected, DriverLayout.RecordStart(3) + DriverLayout.CashOffset);
            Assert.Multiple(() =>
            {
                Assert.That(this.editor.HasPendingChanges, Is.True);
                Assert.That(saved, Is.EqualTo(expected));
            });
        }

        [Test]
        public void RenamingADriverRenamesItsNodeInTheTreeAndItsRowInTheStandings()
        {
            this.editor.ShowDriver(3);

            ((DriverViewModel)this.editor.CurrentPage!).Name = "Max";
            this.editor.ShowOverview();

            Assert.Multiple(() =>
            {
                Assert.That(this.editor.NavigationNodes.Single().Children[0].Title, Is.EqualTo("Max"));
                Assert.That(this.editor.Overview!.Standings[3].Name, Is.EqualTo("Max"));
            });
        }

        [Test]
        public void TheOverviewShowsTheMediumDifficultyOfTheSaveAmongTheThreeOfTheGame()
        {
            var difficulty = this.editor.Overview!.Difficulty;

            Assert.Multiple(() =>
            {
                Assert.That(difficulty.Selected, Is.EqualTo("Medium (I live to ride)"));
                Assert.That(difficulty.Choices, Is.EqualTo(new[] { "Easy (Speed makes me dizzy)", "Medium (I live to ride)", "Hard (Petrol in my veins)" }));
            });
        }

        [Test]
        public void ANewDifficultyChangesOnlyItsByteInTheHeaderOfThePlainBytesToSave()
        {
            var before = this.editor.GetBytesToSave();

            this.editor.Overview!.Difficulty.Selected = "Hard (Petrol in my veins)";

            var expected = before.ToArray();
            expected[HeaderLayout.DifficultyOffset] = 2;
            Assert.That(this.editor.GetBytesToSave(), Is.EqualTo(expected));
        }

        [Test]
        public void TheHexDumpIsTitledWithTheFileNameAloneAsTheGameHasNoVersions()
        {
            Assert.That(this.editor.CreateSaveHexDump().Title, Is.EqualTo(Save + ".SG0"));
        }

        [Test]
        public void TheSlotNameIsWrittenInTheHeaderOfThePlainBytesToSave()
        {
            this.editor.Overview!.SlotName = "EDITED";

            var saved = this.editor.GetBytesToSave();

            Assert.That(saved.AsSpan(HeaderLayout.SlotNameOffset, 7).ToArray(), Is.EqualTo("EDITED\0"u8.ToArray()));
        }

        [Test]
        public void TheHexDumpIsTitledWithTheFileAloneAndHasTheHeaderAndARegionPerDriver()
        {
            var dump = this.editor.CreateSaveHexDump();

            Assert.Multiple(() =>
            {
                Assert.That(dump.Title, Is.EqualTo(Save + ".SG0"));
                Assert.That(dump.Regions, Has.Count.EqualTo(21));
                Assert.That(dump.Regions.Select(r => r.Name), Does.Contain("Header").And.Contain("4. Mimidi"));
            });
        }

        [Test]
        public void TheStandingsShowTheColourOfEachCar()
        {
            var standings = this.editor.Overview!.Standings;

            Assert.That((standings[0].ColourHex, standings[3].ColourHex), Is.EqualTo(("#C20C0C", "#752DBE")));
        }

        [Test]
        public void TheGameHasNoCatalogsOfArtifactsAndCreatures()
        {
            Assert.Multiple(() =>
            {
                Assert.That(this.editor.HasCatalogs, Is.False);
                Assert.That(() => this.editor.CreateArtifactCatalog(), Throws.TypeOf<NotSupportedException>());
                Assert.That(() => this.editor.CreateCreatureCatalog(), Throws.TypeOf<NotSupportedException>());
            });
        }

        private List<string> Visible() => this.editor.NavigationNodes.Single().Children.Where(d => d.IsVisible).Select(d => d.Title).ToList();
    }
}
