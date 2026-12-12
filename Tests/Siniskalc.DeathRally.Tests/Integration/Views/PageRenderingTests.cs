namespace Siniskalc.DeathRally.Tests.Integration.Views
{
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Media;
    using System.Windows.Threading;
    using Siniskalc.Core.Runtime;
    using Siniskalc.DeathRally.ViewModels;
    using Siniskalc.Wpf.ViewModels;
    using Siniskalc.Wpf.Views;

    /// <summary>
    /// The pages are made of the shared templates of Siniskalc.Wpf (amount, choice and toggle rows). A template that did not apply leaves
    /// its row empty and raises no error, so these tests look at what is on the page, with the save <c>mimidi_deliverator_rank_4</c>.
    /// </summary>
    [TestFixture]
    [Category(TestKinds.Integration)]
    [Apartment(ApartmentState.STA)]
    internal sealed class PageRenderingTests
    {
        private string folder = string.Empty;

        [SetUp]
        public void CreateFolder()
        {
            this.folder = Path.Combine(Path.GetTempPath(), "siniskalc-deathrally-pages-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this.folder);
        }

        [TearDown]
        public void DeleteFolder() => Directory.Delete(this.folder, recursive: true);

        [Test]
        public void TheOverviewAndThePagesOfThePlayerAndOfARivalShowTheirCardsAndRows()
        {
            TestApplication.Ensure();

            var services = new TestApplicationServices(settingsPath: Path.Combine(this.folder, "settings.json"));
            var shell = services.CreateShell();
            shell.LoadGame(Saves.PathOf("mimidi_deliverator_rank_4"));
            var editor = (DeathRallyEditorViewModel)shell.Editor;
            var window = new ShellWindow(
                new RecentFilesMenuViewModel(services.RecentFiles, shell.Modules),
                new ShellUrlLauncher(_ => { }),
                services.About,
                services.Help,
                NoUserInteraction.Messages(),
                new SavegameFileCommands(services.RecentFiles, NoUserInteraction.FileDialogs(), NoUserInteraction.Messages())) { DataContext = shell };
            window.Show();

            try
            {
                VisualTree.Settle(window);
                Assert.That(
                    Texts(window),
                    Is.SupersetOf(new[] { "Death Rally", "Mimidi drives a Deliverator and is number 4 of 20.", "Savegame", "Slot name", "Difficulty", "Adversary's car", "Drive the Adversary's car next race", "Standings", "you" }),
                    "the overview did not render");
                Assert.That(VisualTree.Descendants<ComboBox>(VisualTree.Find<Page>(window)!).Single(c => c.IsVisible).SelectedItem, Is.EqualTo("Medium (I live to ride)"), "the overview does not show the difficulty");
                var difficulty = VisualTree.Descendants<ComboBox>(VisualTree.Find<Page>(window)!).Single(c => c.IsVisible);
                var widest = difficulty.Items.Cast<string>().Max(text => new FormattedText(
                    text,
                    System.Globalization.CultureInfo.CurrentCulture,
                    difficulty.FlowDirection,
                    new Typeface(difficulty.FontFamily, difficulty.FontStyle, difficulty.FontWeight, difficulty.FontStretch),
                    difficulty.FontSize,
                    Brushes.Black,
                    VisualTreeHelper.GetDpi(difficulty).PixelsPerDip).Width);
                Assert.That(difficulty.ActualWidth - 24 - 14, Is.GreaterThanOrEqualTo(widest), "the name of a difficulty is cut in its box");
                Assert.That(VisualTree.Descendants<Button>(VisualTree.Find<Page>(window)!).Count(b => b.IsVisible && b.Content is string), Is.EqualTo(20), "the standings do not list the twenty drivers");

                editor.ShowDriver(3);
                VisualTree.Settle(window);
                var page = VisualTree.Find<Page>(window)!;
                var player = Texts(window);
                Assert.That(
                    player,
                    Is.SupersetOf(new[] { "Car", "Colour", "Damage %", "Upgrades", "Engine", "Tires", "Armor", "0 of 4", "2 of 4", "Career", "Cash", "Points", "Wins", "Races", "Black market", "All", "Mines", "Spikes", "Rocket fuel", "Sabotage" }),
                    "the page of the player did not render");
                Assert.That(player.Count(t => t == "Car"), Is.EqualTo(2), "the heading of the card and the label of the field");
                Assert.That(VisualTree.Descendants<Border>(page).Count(b => b.IsVisible && b.Width == 20 && b.Height == 10), Is.EqualTo(12), "a Deliverator shows four steps for each of its three upgrades");
                Assert.That(VisualTree.Descendants<CheckBox>(page).Count(c => c.IsVisible), Is.EqualTo(4), "the black market has a tile for each of its four things");
                Assert.That(
                    VisualTree.Descendants<Button>(page).Where(b => b.IsVisible).Select(b => b.Content as string),
                    Is.SupersetOf(new[] { "Dwn", "Upg", "Max", "None", "\u2212", "+" }),
                    "the buttons of the car, the upgrades and the mines are missing");
                Assert.That(VisualTree.Descendants<System.Windows.Shapes.Ellipse>(page).Single(d => d.IsVisible).Fill.ToString(), Is.EqualTo("#FF752DBE"), "the dot of the header has the colour of the car");
                var strip = VisualTree.Descendants<ItemsControl>(page).Single(i => i.Name == "colourStrip");
                Assert.That(VisualTree.Descendants<Button>(strip).Count(), Is.EqualTo(256), "the paint strip does not show the colours of the game");
                Assert.That(
                    VisualTree.Descendants<TextBox>(VisualTree.Find<Page>(window)!).Where(t => t.IsVisible).Select(t => t.Text),
                    Does.Contain("Mimidi").And.Contain("9755"),
                    "the fields do not show the values of the player");
                Assert.That(VisualTree.Descendants<ComboBox>(page).Single(c => c.IsVisible).SelectedItem, Is.EqualTo("Deliverator"));

                Assert.That(VisualTree.Descendants<ListBox>(page).Single(l => l.Name == "tabs").Items.Cast<NavButton>().Select(t => t.Text), Is.EqualTo(new[] { "General", "Hex" }), "the tabs of the driver");
                var hex = VisualTree.Descendants<HexEditor>(page).Single();
                Assert.That(hex.IsVisible, Is.False, "the hex tab shows before it is picked");
                var reset = VisualTree.Descendants<Button>(page).Single(b => Equals(b.Content, "Reset"));
                Assert.That(reset.IsVisible, Is.False, "the header offers Reset for a driver that was not edited");
                var driver = (DriverViewModel)page.DataContext;
                driver.Mines.Value = driver.Mines.Value == 0 ? driver.Mines.Maximum : 0;
                VisualTree.Settle(window);
                var note = VisualTree.Descendants<TextBlock>(page).Single(t => t.IsVisible && t.Text.EndsWith("from save", StringComparison.Ordinal));
                Assert.That(System.Windows.Controls.Primitives.LayoutInformation.GetLayoutClip(note), Is.Null, "the note of the change of the mines is cut");
                Assert.That(reset.IsVisible, Is.True, "the header does not offer Reset for an edited driver");

                driver.SelectedTab = 1;
                VisualTree.Settle(window);
                Assert.That(hex.IsVisible, Is.True, "the hex tab does not show the bytes of the driver");
                Assert.That(VisualTree.Descendants<TextBlock>(page).Any(t => t.IsVisible && t.Text == "Career"), Is.False, "the cards show under the hex tab");
                Assert.That(VisualTree.Descendants<TextBlock>(hex).Select(t => t.Text), Does.Contain("Black market"), "the legend of the hex tab does not name the kind of region of the game");
                Assert.That(VisualTree.Descendants<TextBlock>(hex).Select(t => t.Text), Does.Contain("Cash"), "the hex tab does not name the fields of the record");
                driver.SelectedTab = 0;
                VisualTree.Settle(window);
                Assert.That(VisualTree.Descendants<TextBlock>(page).Count(t => t.IsVisible && t.Text == "edited"), Is.EqualTo(1), "the header does not mark the edited driver");

                editor.ShowDriver(0);
                VisualTree.Settle(window);
                var rival = Texts(window);
                Assert.That(
                    rival,
                    Is.SupersetOf(new[] { "Car", "Upgrades", "Career", "Points", "Of a rival the editor changes the car, the upgrades, the colour and the points." }),
                    "the page of a rival did not render");
                Assert.That(rival.Intersect(new[] { "Black market", "Cash", "Damage %", "Mines" }), Is.Empty, "a rival shows what only the player has");
            }
            finally
            {
                window.Close();
            }
        }

        private static List<string> Texts(Window window) =>
            VisualTree.Descendants<TextBlock>(VisualTree.Find<Page>(window)!).Where(t => t.IsVisible).Select(t => t.Text).ToList();
    }
}
