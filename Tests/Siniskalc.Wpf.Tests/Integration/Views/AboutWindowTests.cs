using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Threading;
using Moq;
using Siniskalc.Core.Runtime;
using Siniskalc.Tests.Common;
using Siniskalc.Wpf.Tests.ViewModels;
using Siniskalc.Wpf.ViewModels;
using Siniskalc.Wpf.Views;

namespace Siniskalc.Wpf.Tests.Integration.Views
{
    /// <summary>
    /// The About window lists the games as links and shows what a game says about itself when its link is followed.
    /// </summary>
    [TestFixture]
    [Category(TestKinds.Integration)]
    [Apartment(ApartmentState.STA)]
    internal sealed class AboutWindowTests
    {
        [Test]
        public void TheWindowHasALinkForEachGameAndShowsTheGameWhoseLinkIsFollowed()
        {
            var first = new FakeGameModule("First Game", 0x11, "*.F1") { About = new GameAbout(["First is a trademark."]) };
            var second = new FakeGameModule("Second Game", 0x22, "*.F2") { About = new GameAbout([]) };
            var viewModel = new AboutViewModel(
                new AboutInfo("Editor", "1.0", "A test.", "https://example.org", "https://example.org/releases", "MIT", ["A notice of the application."]),
                new Mock<IUrlLauncher>().Object,
                [first, second]);
            var window = new AboutWindow(viewModel);
            window.Show();

            try
            {
                Settle(window);
                var links = VisualTree.Descendants<TextBlock>((ItemsControl)window.FindName("gameLinks")).SelectMany(t => t.Inlines.OfType<Hyperlink>()).ToList();
                var info = (Border)window.FindName("gameInfo");
                Assert.That(links.Select(l => ((Run)l.Inlines.FirstInline).Text), Is.EqualTo(new[] { "First Game", "Second Game" }));
                Assert.That(info.IsVisible, Is.False, "no game is shown before a link is followed");
                Assert.That(Texts(window), Does.Contain("A notice of the application.").And.Not.Contain("First is a trademark."));

                links[0].Command.Execute(null);
                Settle(window);

                Assert.That(info.IsVisible, Is.True);
                Assert.That(VisualTree.Descendants<TextBlock>(info).Select(t => t.Text), Is.EqualTo(new[] { "First Game", "First is a trademark." }));
            }
            finally
            {
                window.Close();
            }
        }

        private static List<string> Texts(Window window) => VisualTree.Descendants<TextBlock>(window).Where(t => t.IsVisible).Select(t => t.Text).ToList();

        private static void Settle(Window window)
        {
            Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
            window.UpdateLayout();
        }
    }
}
