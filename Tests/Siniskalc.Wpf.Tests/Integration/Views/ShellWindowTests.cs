using System.IO;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Moq;
using Siniskalc.Core.Runtime;
using Siniskalc.Wpf.Tests.ViewModels;
using Siniskalc.Wpf.ViewModels;
using Siniskalc.Wpf.Views;

namespace Siniskalc.Wpf.Tests.Integration.Views
{
    [TestFixture]
    [Category(TestKinds.Integration)]
    [Apartment(ApartmentState.STA)]
    internal sealed class ShellWindowTests
    {
        [Test]
        public void TheWindowShowsTheTitleOfTheEditorAndEveryIconOfItsToolbarAndMenuLoads()
        {
            var folder = Path.Combine(Path.GetTempPath(), "siniskalc-shell-window-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            var errors = new BindingErrorListener();
            PresentationTraceSources.Refresh();
            PresentationTraceSources.DataBindingSource.Listeners.Add(errors);
            PresentationTraceSources.DataBindingSource.Switch.Level = SourceLevels.Error;

            try
            {
                EnsureApplication();
                var settings = new SettingsStore(Path.Combine(folder, "settings.json"));
                var recent = new RecentFilesStore(settings);
                var shell = new ShellViewModel([new FakeGameModule("First Game", 0x11, "*.F1")], settings, "Editor");
                var window = new ShellWindow(
                    new RecentFilesMenuViewModel(recent, shell.Modules),
                    new ShellUrlLauncher(_ => { }),
                    new AboutInfo("Editor", "1.0", "A test.", "https://example.org", "https://example.org/releases", "MIT", []),
                    new HelpLinks("https://example.org/guide", "https://example.org/issues"),
                    SilentMessages(),
                    new SavegameFileCommands(recent, new Mock<IFileDialogs>().Object, SilentMessages())) { DataContext = shell };
                window.Show();

                try
                {
                    Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
                    window.UpdateLayout();

                    Assert.That(window.Title, Is.EqualTo("Editor - Save game editor"));

                    var images = Descendants<Image>(window).ToList();
                    Assert.That(images, Has.Count.EqualTo(6), "the toolbar icons");
                    foreach (var image in images)
                    {
                        Assert.That(image.Source, Is.InstanceOf<BitmapSource>());
                        Assert.That(((BitmapSource)image.Source).PixelWidth, Is.GreaterThan(0));
                    }

                    // The icons of the menus are not in the visual tree until a menu opens: they are in the items.
                    var menuIcons = Descendants<Menu>(window).Single().Items.OfType<MenuItem>().SelectMany(Subitems).Select(m => m.Icon).OfType<Image>().ToList();
                    Assert.That(menuIcons, Has.Count.EqualTo(10), "one for each item of the menus that has an icon");
                    foreach (var image in menuIcons)
                    {
                        Assert.That(((BitmapSource)image.Source).PixelWidth, Is.GreaterThan(0));
                    }
                }
                finally
                {
                    window.Close();
                }
            }
            finally
            {
                PresentationTraceSources.DataBindingSource.Listeners.Remove(errors);
                Directory.Delete(folder, recursive: true);
            }

            Assert.That(errors.Messages, Is.Empty, string.Join(Environment.NewLine, errors.Messages));
        }

        [Test]
        public void TheRecentMenuShowsABoldHeaderPerGameAndTheClearCommandsAreDisabledWhileEmpty()
        {
            var folder = Path.Combine(Path.GetTempPath(), "siniskalc-shell-recent-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);

            try
            {
                EnsureApplication();
                var settings = new SettingsStore(Path.Combine(folder, "settings.json"));
                var recent = new RecentFilesStore(settings);
                var shell = new ShellViewModel([new FakeGameModule("First Game", 0x11, "*.F1"), new FakeGameModule("Second Game", 0x22, "*.F2")], settings, "Editor");
                var window = new ShellWindow(
                    new RecentFilesMenuViewModel(recent, shell.Modules),
                    new ShellUrlLauncher(_ => { }),
                    new AboutInfo("Editor", "1.0", "A test.", "https://example.org", "https://example.org/releases", "MIT", []),
                    new HelpLinks("https://example.org/guide", "https://example.org/issues"),
                    SilentMessages(),
                    new SavegameFileCommands(recent, new Mock<IFileDialogs>().Object, SilentMessages())) { DataContext = shell };
                window.Show();

                try
                {
                    var recentMenu = Descendants<Menu>(window).Single().Items.OfType<MenuItem>().SelectMany(Subitems).Single(m => (m.Header as string) == "_Recent");
                    ((MenuItem)recentMenu.Parent).IsSubmenuOpen = true;
                    window.UpdateLayout();
                    recentMenu.IsSubmenuOpen = true;
                    window.UpdateLayout();
                    var lines = recentMenu.Items.Cast<object>().Select(i => (MenuItem)recentMenu.ItemContainerGenerator.ContainerFromItem(i)).ToList();

                    // Header, (empty), Clear list, separator: twice, then Clear all.
                    Assert.That(lines, Has.Count.EqualTo(9));
                    Assert.That(lines[0].Header, Is.EqualTo("First Game"));
                    Assert.That(lines[0].FontWeight, Is.EqualTo(FontWeights.Bold));
                    Assert.That(lines[0].IsEnabled, Is.False);
                    Assert.That(lines[1].Header, Is.EqualTo("(empty)"));
                    Assert.That(lines[2].IsEnabled, Is.False);
                    Assert.That(lines[4].Header, Is.EqualTo("Second Game"));
                    Assert.That(lines[8].IsEnabled, Is.False);

                    recent.Add(shell.Modules[1].Id, Path.Combine(folder, "a.F2"));
                    Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
                    window.UpdateLayout();
                    lines = recentMenu.Items.Cast<object>().Select(i => (MenuItem)recentMenu.ItemContainerGenerator.ContainerFromItem(i)).ToList();

                    Assert.That(lines.Last().IsEnabled, Is.True);
                    Assert.That(lines[1].Header, Is.EqualTo("(empty)"));
                    Assert.That(lines[6].IsEnabled, Is.True);
                }
                finally
                {
                    window.Close();
                }
            }
            finally
            {
                Directory.Delete(folder, recursive: true);
            }
        }

        private static void EnsureApplication()
        {
            if (Application.Current == null)
            {
                var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("pack://application:,,,/Siniskalc.Wpf;component/Styles/SiniskalcStyles.xaml") });
            }
        }

        private static IEnumerable<MenuItem> Subitems(MenuItem item) => item.Items.OfType<MenuItem>().SelectMany(Subitems).Prepend(item);

        private static IEnumerable<T> Descendants<T>(DependencyObject root)
            where T : DependencyObject
        {
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is T match)
                {
                    yield return match;
                }

                foreach (var nested in Descendants<T>(child))
                {
                    yield return nested;
                }
            }
        }

        private sealed class BindingErrorListener : TraceListener
        {
            public List<string> Messages { get; } = [];

            public override void Write(string? message)
            {
            }

            public override void WriteLine(string? message) => this.Messages.Add(message ?? string.Empty);
        }

        private static IMessageService SilentMessages()
        {
            var messages = new Mock<IMessageService>();
            messages.Setup(m => m.AskYesNoCancel(It.IsAny<string>(), It.IsAny<string>())).Returns(MessageAnswer.No);
            return messages.Object;
        }
    }
}
