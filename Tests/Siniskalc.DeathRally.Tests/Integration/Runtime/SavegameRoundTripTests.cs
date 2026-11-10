namespace Siniskalc.DeathRally.Tests.Integration.Runtime
{
    using Siniskalc.DeathRally.Data;

    [TestFixture]
    [Category(TestKinds.Integration)]
    internal sealed class SavegameRoundTripTests
    {
        private const string Save = "mimidi_deliverator_rank_4";

        private string folder = string.Empty;

        [SetUp]
        public void CreateFolder()
        {
            this.folder = Path.Combine(Path.GetTempPath(), "siniskalc-deathrally-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this.folder);
        }

        [TearDown]
        public void DeleteFolder() => Directory.Delete(this.folder, recursive: true);

        private static string SourcePath => Path.Combine(AppContext.BaseDirectory, "TestData", "DeathRally", "Careers", Save + ".SG0");

        [Test]
        public void LoadingAFileGivesTheDecryptedBytesAndThePlayerOfTheHeader()
        {
            var game = TestServices.Service().LoadGameFromFile(SourcePath);

            Assert.Multiple(() =>
            {
                Assert.That(game.Bytes, Is.EqualTo(Saves.ReadPlain(Save)));
                Assert.That(game.PlayerIndex, Is.EqualTo(3));
                Assert.That(game.VersionName, Is.Empty, "the full game needs no version beside its name");
            });
        }

        [Test]
        public void SavingAGameThatWasNotEditedWritesTheFileByteForByte()
        {
            var service = TestServices.Service();
            var target = Path.Combine(this.folder, "DR.SG1");

            service.SaveGame(service.LoadGameFromFile(SourcePath), target);

            Assert.That(File.ReadAllBytes(target), Is.EqualTo(Saves.ReadFile(Save)));
        }

        [Test]
        public void SavingEditedMinesChangesOnlyTheFourBytesOfTheMinesInTheFile()
        {
            var service = TestServices.Service();
            var game = service.LoadGameFromFile(SourcePath);
            var target = Path.Combine(this.folder, "DR.SG2");

            game.History.CreateDriverSession(game.PlayerIndex).Update(driver => driver with { Mines = 32 });
            service.SaveGame(game, target);

            var original = Saves.ReadFile(Save);
            var written = File.ReadAllBytes(target);
            var minesStart = DriverLayout.RecordStart(game.PlayerIndex) + DriverLayout.MinesOffset;
            var changedAt = Enumerable.Range(0, original.Length).Where(i => original[i] != written[i]).ToList();
            Assert.That(changedAt, Is.EqualTo(new[] { minesStart }), "the mines were 0 and are 32, so only the lowest byte of the field changes");
            Assert.That(DeathRallyCipher.Decrypt(written)[minesStart], Is.EqualTo(32));
        }

        [Test]
        public void ALoadedGameThatWasSavedAfterAnEditShowsTheEditWhenItIsLoadedAgain()
        {
            var service = TestServices.Service();
            var game = service.LoadGameFromFile(SourcePath);
            var target = Path.Combine(this.folder, "DR.SG3");

            game.History.CreateDriverSession(2).Update(driver => driver with { Car = 4, Points = 500 });
            game.History.CreateHeaderSession().Update(header => header with { SlotName = "Boss fight" });
            service.SaveGame(game, target);
            var reloaded = service.LoadGameFromFile(target);

            var driver = reloaded.History.Current.Drivers().GetModel(2);
            Assert.Multiple(() =>
            {
                Assert.That((driver.Car, driver.Points), Is.EqualTo((4, 500)));
                Assert.That(reloaded.History.Current.Header().GetModel(0).SlotName, Is.EqualTo("Boss fight"));
            });
        }

        [Test]
        public void TheEditsOfAGameAreListedAsPendingChangesUntilTheyAreSaved()
        {
            var game = TestServices.Service().LoadGameFromFile(SourcePath);

            game.History.CreateDriverSession(game.PlayerIndex).Update(driver => driver with { Cash = 99999 });

            Assert.That(game.History.GetPendingChanges().Select(change => change.Change.Description), Is.EqualTo(new[] { "Cash" }));
        }
    }
}
