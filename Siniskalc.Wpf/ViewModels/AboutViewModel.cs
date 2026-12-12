namespace Siniskalc.Wpf.ViewModels
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Windows.Input;
    using Siniskalc.Core.Runtime;

    /// <summary>
    /// Feeds the About window: what <see cref="AboutInfo"/> says about the application, and the commands that open its web pages.
    /// </summary>
    public sealed class AboutViewModel : AbstractViewModelBase
    {
        private readonly AboutInfo info;
        private readonly IUrlLauncher launcher;
        private GameAboutViewModel? selectedGame;

        /// <summary>
        /// Initializes a new instance of the <see cref="AboutViewModel"/> class.
        /// </summary>
        /// <param name="info">What the window says about the application.</param>
        /// <param name="launcher">Opens the project and releases pages in the browser.</param>
        /// <param name="modules">The games of the application; each says what the window shows about it.</param>
        public AboutViewModel(AboutInfo info, IUrlLauncher launcher, IReadOnlyList<IGameModule<object>> modules)
        {
            this.Games = modules.Select(this.GameOf).ToList();
            this.info = info;
            this.launcher = launcher;
            this.OpenRepositoryCommand = new DelegateCommand(_ => this.launcher.TryOpen(this.info.RepositoryUrl));
            this.OpenReleasesCommand = new DelegateCommand(_ => this.launcher.TryOpen(this.info.ReleasesUrl));
        }

        /// <summary>
        /// Gets the name of the application.
        /// </summary>
        public string Name => this.info.Name;

        /// <summary>
        /// Gets the version of the application as the About window shows it, such as "Version 1.2.0".
        /// </summary>
        public string VersionText => $"Version {this.info.Version}";

        /// <summary>
        /// Gets the sentence that says what the application is for.
        /// </summary>
        public string Description => this.info.Description;

        /// <summary>
        /// Gets the address of the project on the web.
        /// </summary>
        public string RepositoryUrl => this.info.RepositoryUrl;

        /// <summary>
        /// Gets the copyright and license line.
        /// </summary>
        public string License => this.info.License;

        /// <summary>
        /// Gets the notices the window lists below the license, such as trademarks and third-party credits.
        /// </summary>
        public IReadOnlyList<string> Notices => this.info.Notices;

        /// <summary>
        /// Gets the games of the application, each a link to what it says about itself.
        /// </summary>
        public IReadOnlyList<GameAboutViewModel> Games { get; }

        /// <summary>
        /// Gets the game whose link was followed, or <see langword="null"/> while the window shows no game.
        /// </summary>
        public GameAboutViewModel? SelectedGame
        {
            get => this.selectedGame;
            private set
            {
                this.selectedGame = value;
                this.RaisePropertyChanged(nameof(this.SelectedGame));
            }
        }

        /// <summary>
        /// Gets the command that opens the project page in the browser.
        /// </summary>
        public ICommand OpenRepositoryCommand { get; }

        /// <summary>
        /// Gets the command that opens the page of the releases in the browser.
        /// </summary>
        public ICommand OpenReleasesCommand { get; }

        // Following the link of the game that is shown hides it again.
        private GameAboutViewModel GameOf(IGameModule<object> module)
        {
            GameAboutViewModel? game = null;
            game = new GameAboutViewModel(module.Name, module.About, new DelegateCommand(_ => this.SelectedGame = ReferenceEquals(this.SelectedGame, game) ? null : game));
            return game;
        }
    }
}
