using Moq;
using Siniskalc.Core.Runtime;
using Siniskalc.Wpf.ViewModels;

namespace Siniskalc.Wpf.Tests.ViewModels
{
    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class AboutViewModelTests
    {
        private static readonly AboutInfo Info = new(
            "Sample",
            "2.3.4",
            "Edits samples.",
            "https://example.com/repo",
            "https://example.com/repo/releases",
            "MIT",
            ["A notice."]);

        [Test]
        public void TheNameVersionAndNoticesComeFromTheInfo()
        {
            var viewModel = new AboutViewModel(Info, new Mock<IUrlLauncher>().Object, []);

            Assert.That(viewModel.Name, Is.EqualTo("Sample"));
            Assert.That(viewModel.VersionText, Is.EqualTo("Version 2.3.4"));
            Assert.That(viewModel.Notices, Is.EqualTo(new[] { "A notice." }));
        }

        [Test]
        public void EachGameIsALinkWithTheNoticesOfItsModule()
        {
            var viewModel = new AboutViewModel(Info, new Mock<IUrlLauncher>().Object, [Game("First", "A notice of the first."), Game("Second")]);

            Assert.That(viewModel.Games.Select(g => g.Name), Is.EqualTo(new[] { "First", "Second" }));
            Assert.That(viewModel.Games[0].Notices, Is.EqualTo(new[] { "A notice of the first." }));
            Assert.That(viewModel.SelectedGame, Is.Null, "no game is shown until its link is followed");
        }

        [Test]
        public void FollowingTheLinkOfAGameShowsItAndFollowingItAgainHidesIt()
        {
            var viewModel = new AboutViewModel(Info, new Mock<IUrlLauncher>().Object, [Game("First", "Edits the first."), Game("Second", "Edits the second.")]);
            var raised = new List<string?>();
            viewModel.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

            viewModel.Games[1].ShowCommand.Execute(null);
            var shown = viewModel.SelectedGame;
            viewModel.Games[0].ShowCommand.Execute(null);
            var next = viewModel.SelectedGame;
            viewModel.Games[0].ShowCommand.Execute(null);

            Assert.That(shown, Is.SameAs(viewModel.Games[1]));
            Assert.That(next, Is.SameAs(viewModel.Games[0]));
            Assert.That(viewModel.SelectedGame, Is.Null);
            Assert.That(raised, Is.EqualTo(Enumerable.Repeat(nameof(AboutViewModel.SelectedGame), 3)));
        }

        [Test]
        public void TheLinksOpenTheRepositoryAndTheReleasesThroughTheLauncher()
        {
            var launcher = new Mock<IUrlLauncher>();
            launcher.Setup(l => l.TryOpen(It.IsAny<string>())).Returns(true);
            var viewModel = new AboutViewModel(Info, launcher.Object, []);

            viewModel.OpenRepositoryCommand.Execute(null);
            viewModel.OpenReleasesCommand.Execute(null);

            launcher.Verify(l => l.TryOpen("https://example.com/repo"), Times.Once);
            launcher.Verify(l => l.TryOpen("https://example.com/repo/releases"), Times.Once);
        }

        private static IGameModule<object> Game(string name, params string[] notices)
        {
            var module = new Mock<IGameModule<object>>();
            module.SetupGet(m => m.Name).Returns(name);
            module.SetupGet(m => m.About).Returns(new GameAbout(notices));
            return module.Object;
        }
    }
}
