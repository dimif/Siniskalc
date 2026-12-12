namespace Siniskalc.DeathRally.Tests.Integration.Runtime
{
    using Siniskalc.DeathRally.Data;

    /// <summary>
    /// Tests a savegame of the shareware release through every layer (load, edit, save, hex regions). The saves are those of
    /// <c>TestData/DeathRally/Careers</c> with the 16 trailing bytes and the cipher of the shareware release (see <see cref="SharewareSaves"/>).
    /// </summary>
    [TestFixture]
    [Category(TestKinds.Integration)]
    internal sealed class SharewareSaveTests
    {
        private const string Save = "mimidi_deliverator_rank_4";

        private string folder = string.Empty;

        private string source = string.Empty;

        [SetUp]
        public void CreateFolder()
        {
            this.folder = Path.Combine(Path.GetTempPath(), "siniskalc-deathrally-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this.folder);
            this.source = Path.Combine(this.folder, "DR.SW1");
            File.WriteAllBytes(this.source, SharewareSaves.ReadFile(Save));
        }

        [TearDown]
        public void DeleteFolder() => Directory.Delete(this.folder, recursive: true);

        [Test]
        public void LoadingASharewareFileGivesTheSameDriversAsTheFullSaveAndNamesTheShareware()
        {
            var game = TestServices.Service().LoadGameFromFile(this.source);
            var full = TestServices.Service().LoadGameFromFile(Saves.PathOf(Save));

            Assert.Multiple(() =>
            {
                Assert.That(game.Bytes, Is.EqualTo(SharewareSaves.ReadPlain(Save)));
                Assert.That(game.VersionName, Is.EqualTo("Shareware"));
                Assert.That(game.PlayerIndex, Is.EqualTo(3));
                Assert.That(game.History.Current.Drivers().GetModel(game.PlayerIndex), Is.EqualTo(full.History.Current.Drivers().GetModel(full.PlayerIndex)));
            });
        }

        [Test]
        public void SavingASharewareGameThatWasNotEditedWritesTheFileByteForByte()
        {
            var service = TestServices.Service();
            var target = Path.Combine(this.folder, "DR.SW2");

            service.SaveGame(service.LoadGameFromFile(this.source), target);

            Assert.That(File.ReadAllBytes(target), Is.EqualTo(File.ReadAllBytes(this.source)));
        }

        [Test]
        public void SavingEditedMinesInASharewareGameChangesOnlyTheFourBytesOfTheMinesAndKeepsTheTrailer()
        {
            var service = TestServices.Service();
            var game = service.LoadGameFromFile(this.source);
            var target = Path.Combine(this.folder, "DR.SW3");

            game.History.CreateDriverSession(game.PlayerIndex).Update(driver => driver with { Mines = 32 });
            service.SaveGame(game, target);

            var original = File.ReadAllBytes(this.source);
            var written = File.ReadAllBytes(target);
            var minesStart = DriverLayout.RecordStart(game.PlayerIndex) + DriverLayout.MinesOffset;
            var changedAt = Enumerable.Range(0, original.Length).Where(i => original[i] != written[i]).ToList();
            var plain = DeathRallyCipher.Decrypt(written);
            Assert.Multiple(() =>
            {
                Assert.That(written, Has.Length.EqualTo(Constants.SharewareSaveLength));
                Assert.That(changedAt, Is.EqualTo(new[] { minesStart }), "the mines were 0 and are 32, so only the lowest byte of the field changes");
                Assert.That(plain[minesStart], Is.EqualTo(32));
                Assert.That(plain[Constants.SaveLength..], Is.EqualTo(SharewareSaves.Trailer));
            });
        }

        [Test]
        public void TheHexViewOfASharewareSaveEndsWithTheSixteenBytesOfTheSharewareTrailer()
        {
            var game = TestServices.Service().LoadGameFromFile(this.source);

            var regions = new SaveRegionProvider().GetRegions(game.History.Current, game.Bytes);

            Assert.Multiple(() =>
            {
                Assert.That(regions, Has.Count.EqualTo(2 + Constants.DriverCount));
                Assert.That(regions[^1].Name, Is.EqualTo("Shareware trailer"));
                Assert.That((regions[^1].Start, regions[^1].End), Is.EqualTo((Constants.SaveLength, Constants.SharewareSaveLength)));
                Assert.That(regions.Zip(regions.Skip(1), (a, b) => b.Start - a.End), Is.All.EqualTo(0));
            });
        }
    }
}
