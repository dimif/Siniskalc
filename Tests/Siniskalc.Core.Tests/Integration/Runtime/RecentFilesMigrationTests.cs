namespace Siniskalc.Core.Tests.Integration.Runtime
{
    using Siniskalc.Core.Runtime;
    using Siniskalc.Core.Tests.Runtime;

    [TestFixture]
    [Category(TestKinds.Integration)]
    internal sealed class RecentFilesMigrationTests
    {
        private readonly MarkerGameModule first = new("first", "First", 0x11);
        private readonly MarkerGameModule second = new("second", "Second", 0x22);
        private string folder = string.Empty;
        private string settingsPath = string.Empty;

        [SetUp]
        public void CreateFolder()
        {
            this.folder = Path.Combine(Path.GetTempPath(), "siniskalc-migration-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this.folder);
            this.settingsPath = Path.Combine(this.folder, "settings.json");
        }

        [TearDown]
        public void DeleteFolder() => Directory.Delete(this.folder, recursive: true);

        [Test]
        public void EachOldPathGoesToTheGameThatRecognisesItAndKeepsItsOrder()
        {
            var a = this.Save("a.sav", 0x11);
            var b = this.Save("b.sav", 0x22);
            var c = this.Save("c.sav", 0x11);

            var recent = this.Migrate(a, b, c);

            Assert.That(recent.GetEntries("first"), Is.EqualTo(new[] { a, c }));
            Assert.That(recent.GetEntries("second"), Is.EqualTo(new[] { b }));
        }

        [Test]
        public void AnExistingFileNoGameRecognisesGoesToTheFirstGame()
        {
            var unknown = this.Save("unknown.sav", 0x99);

            var recent = this.Migrate(unknown);

            Assert.That(recent.GetEntries("first"), Is.EqualTo(new[] { unknown }));
            Assert.That(recent.GetEntries("second"), Is.Empty);
        }

        [Test]
        public void AFileThatCannotBeReadIsKeptInTheListOfTheFirstGame()
        {
            var kept = this.Save("kept.sav", 0x22);
            var gone = Path.Combine(this.folder, "gone.sav");

            var recent = this.Migrate(gone, kept);

            Assert.That(recent.GetEntries("first"), Is.EqualTo(new[] { gone }));
            Assert.That(recent.GetEntries("second"), Is.EqualTo(new[] { kept }));
        }

        [Test]
        public void TheOldListIsEmptiedSoTheMigrationRunsOnlyOnce()
        {
            var a = this.Save("a.sav", 0x11);
            this.Migrate(a);

            var again = new SettingsStore(this.settingsPath);

            Assert.That(again.Settings.RecentFiles, Is.Empty);
            Assert.That(again.Settings.RecentFilesByGame["first"], Is.EqualTo(new[] { a }));
        }

        [Test]
        public void ThereIsNothingToDoWithoutAnOldList()
        {
            var store = new SettingsStore(this.settingsPath);
            var recent = new RecentFilesStore(store);
            var changes = 0;
            recent.Changed += (_, _) => changes++;

            new RecentFilesMigration(store, recent, [this.first, this.second]).Run();

            Assert.That(changes, Is.Zero);
            Assert.That(File.Exists(this.settingsPath), Is.False);
        }

        private string Save(string name, byte marker)
        {
            var path = Path.Combine(this.folder, name);
            File.WriteAllBytes(path, [marker, 0, 0]);
            return path;
        }

        private RecentFilesStore Migrate(params string[] oldList)
        {
            var settings = new UserSettings { RecentFiles = [.. oldList] };
            settings.Save(this.settingsPath);
            var store = new SettingsStore(this.settingsPath);
            var recent = new RecentFilesStore(store);
            new RecentFilesMigration(store, recent, [this.first, this.second]).Run();
            return recent;
        }
    }
}
