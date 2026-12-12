namespace Siniskalc.Core.Tests.Integration.Runtime
{
    using Siniskalc.Core;
    using Siniskalc.Core.Runtime;

    [TestFixture]
    [Category(TestKinds.Integration)]
    internal sealed class RecentFilesStoreTests
    {
        private const string Homm3 = "homm3";
        private const string Homm2 = "homm2";

        private string folder = string.Empty;

        [SetUp]
        public void CreateFolder()
        {
            this.folder = Path.Combine(Path.GetTempPath(), "siniskalc-recent-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this.folder);
        }

        [TearDown]
        public void DeleteFolder() => Directory.Delete(this.folder, recursive: true);

        [Test]
        public void TheListsTellWhenTheyChange()
        {
            var store = this.CreateStore();
            var changes = 0;
            store.Changed += (_, _) => changes++;

            store.Add(Homm3, @"C:\saves\a.GM1");
            store.Remove(@"C:\saves\other.GM1");
            store.Remove(@"C:\saves\a.GM1");
            store.Clear(Homm3);
            store.ClearAll();

            Assert.That(changes, Is.EqualTo(2));
        }

        [Test]
        public void StartsEmptyWhenThereIsNoSettingsFileYet()
        {
            var store = this.CreateStore();

            Assert.That(store.GetEntries(Homm3), Is.Empty);
        }

        [Test]
        public void TheMostRecentFileIsFirstAndAddingAFileAgainMovesItToTheTopWhateverTheCaseOfThePath()
        {
            var store = this.CreateStore();

            store.Add(Homm3, @"C:\saves\a.GM1");
            store.Add(Homm3, @"C:\saves\b.GM1");
            store.Add(Homm3, @"c:\SAVES\A.gm1");

            Assert.That(store.GetEntries(Homm3), Is.EqualTo(new[] { @"c:\SAVES\A.gm1", @"C:\saves\b.GM1" }));
        }

        [Test]
        public void EachGameKeepsOnlyTheLimitOfFiles()
        {
            var store = this.CreateStore();

            for (var i = 0; i < CoreConstants.RecentFiles.MaxEntriesPerGame + 3; i++)
            {
                store.Add(Homm3, $@"C:\saves\{i}.GM1");
                store.Add(Homm2, $@"C:\saves\{i}.GM2");
            }

            Assert.That(store.GetEntries(Homm3), Has.Count.EqualTo(CoreConstants.RecentFiles.MaxEntriesPerGame));
            Assert.That(store.GetEntries(Homm2), Has.Count.EqualTo(CoreConstants.RecentFiles.MaxEntriesPerGame));
            Assert.That(store.GetEntries(Homm3)[0], Is.EqualTo($@"C:\saves\{CoreConstants.RecentFiles.MaxEntriesPerGame + 2}.GM1"));
        }

        [Test]
        public void AFileOpenedByAnotherGameLeavesTheListOfTheFirst()
        {
            var store = this.CreateStore();
            store.Add(Homm3, @"C:\saves\a.GM1");

            store.Add(Homm2, @"C:\saves\a.GM1");

            Assert.That(store.GetEntries(Homm3), Is.Empty);
            Assert.That(store.GetEntries(Homm2), Is.EqualTo(new[] { @"C:\saves\a.GM1" }));
        }

        [Test]
        public void ClearingOneGameLeavesTheOthersAndClearingAllEmptiesEveryList()
        {
            var store = this.CreateStore();
            store.Add(Homm3, @"C:\saves\a.GM1");
            store.Add(Homm2, @"C:\saves\b.GM1");

            store.Clear(Homm3);

            Assert.That(store.GetEntries(Homm3), Is.Empty);
            Assert.That(store.GetEntries(Homm2), Is.EqualTo(new[] { @"C:\saves\b.GM1" }));

            store.ClearAll();

            Assert.That(store.GetEntries(Homm2), Is.Empty);
        }

        [Test]
        public void TheListsAreKeptInTheSettingsFile()
        {
            var path = Path.Combine(this.folder, "settings.json");
            new RecentFilesStore(new SettingsStore(path)).Add(Homm2, @"C:\saves\a.GM1");

            var again = new RecentFilesStore(new SettingsStore(path));

            Assert.That(again.GetEntries(Homm2), Is.EqualTo(new[] { @"C:\saves\a.GM1" }));
            Assert.That(again.GetEntries(Homm3), Is.Empty);
        }

        [Test]
        public void ListsLongerThanTheLimitInTheSettingsFileAreCutWhenLoaded()
        {
            var path = Path.Combine(this.folder, "settings.json");
            var settings = new UserSettings();
            settings.RecentFilesByGame[Homm3] = Enumerable.Range(0, 15).Select(i => $@"C:\saves\{i}.GM1").Append(" ").ToList();
            settings.Save(path);

            var store = new RecentFilesStore(new SettingsStore(path));

            Assert.That(store.GetEntries(Homm3), Has.Count.EqualTo(CoreConstants.RecentFiles.MaxEntriesPerGame));
        }

        private RecentFilesStore CreateStore() => new(new SettingsStore(Path.Combine(this.folder, "settings.json")));
    }
}
