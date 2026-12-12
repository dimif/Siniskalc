using Moq;
using Siniskalc.Core.Runtime;
using Siniskalc.Wpf.ViewModels;

namespace Siniskalc.Wpf.Tests.ViewModels
{
    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class RecentFilesMenuViewModelTests
    {
        private static readonly RecentMenuItemKind[] EmptyGroup = [RecentMenuItemKind.Header, RecentMenuItemKind.Empty, RecentMenuItemKind.Clear, RecentMenuItemKind.Separator];

        private readonly Dictionary<string, List<string>> entries = [];
        private Mock<IRecentFilesStore> store = null!;
        private FakeGameModule[] games = null!;
        private RecentFilesMenuViewModel menu = null!;

        [SetUp]
        public void CreateMenu()
        {
            this.entries.Clear();
            this.games = [new FakeGameModule("HoMM3", 0x11, "*.a"), new FakeGameModule("HoMM2", 0x22, "*.b")];
            this.store = new Mock<IRecentFilesStore>();
            this.store.Setup(s => s.GetEntries(It.IsAny<string>())).Returns((string id) => this.entries.GetValueOrDefault(id) ?? []);
            this.menu = new RecentFilesMenuViewModel(this.store.Object, this.games);
        }

        [TearDown]
        public void DisposeMenu() => this.menu.Dispose();

        [Test]
        public void EveryGameHasAGroupWithAHeaderAndAnEmptyNoteWhenItHasNoFiles()
        {
            Assert.That(this.menu.Items.Select(i => i.Kind), Is.EqualTo(EmptyGroup.Concat(EmptyGroup).Append(RecentMenuItemKind.ClearAll)));
            Assert.That(this.menu.Items.Where(i => i.IsHeader).Select(i => i.Header), Is.EqualTo(new[] { "HoMM3", "HoMM2" }));
            Assert.That(this.menu.Items.Where(i => i.Kind == RecentMenuItemKind.Empty).Select(i => i.Header), Is.EqualTo(new[] { "(empty)", "(empty)" }));
        }

        [Test]
        public void TheClearCommandsAreDisabledWhileEveryListIsEmpty()
        {
            Assert.That(this.menu.Items.Where(i => i.Kind is RecentMenuItemKind.Clear or RecentMenuItemKind.ClearAll).Select(i => i.IsEnabled), Is.All.False);
            Assert.That(this.menu.Items.Where(i => i.IsHeader || i.Kind == RecentMenuItemKind.Empty).Select(i => i.IsEnabled), Is.All.False);
        }

        [Test]
        public void TheNewestFileIsFirstUnderItsGameAndTheOtherGameStaysEmpty()
        {
            this.Change(this.games[0], @"C:\saves\new.GM1", @"C:\saves\old.GM1");

            Assert.That(
                this.menu.Items.Take(5).Select(i => i.Kind),
                Is.EqualTo(new[] { RecentMenuItemKind.Header, RecentMenuItemKind.File, RecentMenuItemKind.File, RecentMenuItemKind.Clear, RecentMenuItemKind.Separator }));
            Assert.That(this.menu.Items[1].Header, Is.EqualTo(@"_1 C:\saves\new.GM1"));
            Assert.That(this.menu.Items[1].ToolTip, Is.EqualTo(@"C:\saves\new.GM1"));
            Assert.That(this.menu.Items[2].Header, Is.EqualTo(@"_2 C:\saves\old.GM1"));
            Assert.That(this.menu.Items.Skip(5).Take(4).Select(i => i.Kind), Is.EqualTo(EmptyGroup));
            Assert.That(this.menu.Items[3].IsEnabled, Is.True);
            Assert.That(this.menu.Items.Last().IsEnabled, Is.True);
        }

        [Test]
        public void UnderscoresOfAPathAreDoubledSoTheyAreNotTakenForAccessKeys()
        {
            this.Change(this.games[0], @"C:\my_saves\a_b.GM1");

            Assert.That(this.menu.Items[1].Header, Is.EqualTo(@"_1 C:\my__saves\a__b.GM1"));
        }

        [Test]
        public void PickingAFileAsksToOpenIt()
        {
            this.Change(this.games[1], @"C:\saves\a.GM2", @"C:\saves\b.GM2");
            var opened = new List<string>();
            this.menu.OpenRequested += opened.Add;

            this.menu.Items.Where(i => i.Kind == RecentMenuItemKind.File).ElementAt(1).Command!.Execute(null);

            Assert.That(opened, Is.EqualTo(new[] { @"C:\saves\b.GM2" }));
        }

        [Test]
        public void TheClearCommandOfAGameClearsOnlyThatGame()
        {
            this.Change(this.games[0], @"C:\saves\a.GM1");
            this.Change(this.games[1], @"C:\saves\a.GM2");

            this.menu.Items.Where(i => i.Kind == RecentMenuItemKind.Clear).ElementAt(1).Command!.Execute(null);

            this.store.Verify(s => s.Clear(this.games[1].Id), Times.Once);
            this.store.Verify(s => s.Clear(this.games[0].Id), Times.Never);
            this.store.Verify(s => s.ClearAll(), Times.Never);
        }

        [Test]
        public void TheClearAllCommandClearsEveryList()
        {
            this.Change(this.games[0], @"C:\saves\a.GM1");

            this.menu.Items.Last().Command!.Execute(null);

            this.store.Verify(s => s.ClearAll(), Times.Once);
        }

        [Test]
        public void AGameRegisteredLaterGetsItsOwnGroupAfterTheOthers()
        {
            var third = new FakeGameModule("Death Rally", 0x33, "*.c");
            using var three = new RecentFilesMenuViewModel(this.store.Object, [.. this.games, third]);
            this.entries[third.Id] = [@"C:\saves\a.drs"];
            this.store.Raise(s => s.Changed += null, EventArgs.Empty);

            Assert.That(three.Items.Where(i => i.IsHeader).Select(i => i.Header), Is.EqualTo(new[] { "HoMM3", "HoMM2", "Death Rally" }));
            Assert.That(three.Items.Count(i => i.Kind == RecentMenuItemKind.Clear), Is.EqualTo(3));
            Assert.That(three.Items.Single(i => i.Kind == RecentMenuItemKind.File).Header, Is.EqualTo(@"_1 C:\saves\a.drs"));
        }

        [Test]
        public void TheMenuIsBuiltAgainWhenTheStoreChangesAndNoLongerAfterTheMenuIsDisposed()
        {
            this.Change(this.games[0], @"C:\saves\a.GM1");
            Assert.That(this.menu.Items.Count(i => i.Kind == RecentMenuItemKind.File), Is.EqualTo(1));

            this.menu.Dispose();
            this.Change(this.games[0], @"C:\saves\b.GM1", @"C:\saves\c.GM1");

            Assert.That(this.menu.Items.Count(i => i.Kind == RecentMenuItemKind.File), Is.EqualTo(1));
        }

        private void Change(FakeGameModule game, params string[] paths)
        {
            this.entries[game.Id] = [.. paths];
            this.store.Raise(s => s.Changed += null, EventArgs.Empty);
        }
    }
}
