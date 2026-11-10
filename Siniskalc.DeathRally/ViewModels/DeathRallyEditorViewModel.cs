namespace Siniskalc.DeathRally.ViewModels
{
    using System;
    using System.Collections.Generic;
    using Siniskalc.Core.Data;
    using Siniskalc.Core.Runtime;
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.Runtime;
    using Siniskalc.Wpf.ViewModels;

    /// <summary>
    /// The editor of Death Rally: the open savegame, its history and what it shows. The application shell (<see cref="ShellViewModel"/>)
    /// works with it through <see cref="IGameEditor"/>.
    /// </summary>
    public sealed class DeathRallyEditorViewModel : EditorViewModelBase<Game>
    {
        private readonly DriverTextProvider text;
        private readonly IByteEditTargetFactory byteEditTargets;
        private readonly Dictionary<int, DriverViewModel> drivers = [];
        private OverviewViewModel? overview;
        private int pagesPlayer = -1;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeathRallyEditorViewModel"/> class.
        /// </summary>
        /// <param name="gameService">Opens, edits and saves a savegame.</param>
        /// <param name="saveRegions">Lists the regions of a savegame for the hex editor.</param>
        /// <param name="navigationBuilder">Fills the navigation tree.</param>
        /// <param name="text">The wording about a driver.</param>
        /// <param name="byteEditTargets">Makes the targets of the hex tabs.</param>
        public DeathRallyEditorViewModel(ISavegameService<Game> gameService, ISaveRegionProvider saveRegions, INavigationBuilder<Game> navigationBuilder, DriverTextProvider text, IByteEditTargetFactory byteEditTargets)
            : base(gameService, saveRegions, navigationBuilder)
        {
            this.text = text;
            this.byteEditTargets = byteEditTargets;
        }

        /// <summary>
        /// Gets what the editor shows about the loaded game, or <c>null</c> when none is loaded.
        /// </summary>
        public OverviewViewModel? Overview => this.overview;

        /// <summary>
        /// Gets a value indicating whether the game has catalogs: Death Rally has no artifacts and no creatures.
        /// </summary>
        public override bool HasCatalogs => false;

        /// <inheritdoc/>
        public override string NavigationSearchPlaceholder => "Search drivers, cars...";

        /// <inheritdoc/>
        public override string NavigationSearchHint => "Type part of a driver's name or of the name of a car";

        /// <inheritdoc/>
        protected override object? OverviewPage => this.overview;

        /// <summary>
        /// Shows the page of the driver at <paramref name="driverIndex"/> of the ranking.
        /// </summary>
        /// <param name="driverIndex">The position of the driver in the ranking, from 0.</param>
        public void ShowDriver(int driverIndex)
        {
            var game = this.Loaded();
            if (!this.drivers.TryGetValue(driverIndex, out var driver))
            {
                driver = new DriverViewModel(game, driverIndex, this.text, this.byteEditTargets);
                this.drivers[driverIndex] = driver;
            }

            this.SetCurrentPage(driver);
        }

        /// <inheritdoc/>
        public override AbstractFinderViewModel CreateArtifactCatalog() => throw new NotSupportedException("Death Rally has no artifacts.");

        /// <inheritdoc/>
        public override AbstractFinderViewModel CreateCreatureCatalog() => throw new NotSupportedException("Death Rally has no creatures.");

        /// <inheritdoc/>
        protected override object? PrepareGame(Game game) => new OverviewViewModel(game, this.text, this.ShowDriver);

        /// <summary>
        /// The pages of the drivers are built for the player they were made with (a rival and the player show different things), so when
        /// an edit, an undo or a redo moves the player to another record they are built again.
        /// </summary>
        protected override void OnHistoryChanged()
        {
            var game = this.Loaded();
            if (game.PlayerIndex == this.pagesPlayer)
            {
                return;
            }

            this.pagesPlayer = game.PlayerIndex;
            var shown = this.CurrentPage as DriverViewModel;
            this.CloseGame();
            if (shown != null)
            {
                this.ShowDriver(shown.DriverIndex);
            }
        }

        /// <inheritdoc/>
        protected override void CloseGame()
        {
            foreach (var page in this.drivers.Values)
            {
                page.Dispose();
            }

            this.drivers.Clear();
        }

        /// <inheritdoc/>
        protected override void OpenGame(Game game, object? prepared)
        {
            this.overview = (OverviewViewModel?)prepared;
            this.pagesPlayer = game.PlayerIndex;
            this.RaisePropertyChanged(nameof(this.Overview));
        }

        /// <inheritdoc/>
        protected override NavNodeViewModel? NodeOf(object page) => page switch
        {
            OverviewViewModel => this.Navigation.Overview,
            DriverViewModel driver => this.Navigation.HeroNode(driver.DriverIndex),
            _ => null,
        };

        /// <inheritdoc/>
        protected override void OnNodeSelected(NavNodeViewModel node)
        {
            switch (node.Kind)
            {
                case NavNodeKind.Overview:
                    this.ShowOverview();
                    break;
                case NavNodeKind.Hero:
                    this.ShowDriver(node.Index);
                    break;
            }
        }
    }
}
