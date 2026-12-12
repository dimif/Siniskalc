namespace Siniskalc.DeathRally.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Windows.Input;
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.Entities;
    using Siniskalc.DeathRally.Models;
    using Siniskalc.DeathRally.Runtime;
    using Siniskalc.Wpf.ViewModels;

    /// <summary>
    /// What a savegame is: the name the game shows for its slot, and the twenty drivers in the order of the ranking.
    /// </summary>
    public sealed class OverviewViewModel : PageViewModelBase, IRefreshableViewModel
    {
        private readonly Game game;
        private readonly IEditSession<SaveHeaderModel> header;
        private readonly DriverTextProvider text;
        private readonly Action<int> openDriver;

        /// <summary>
        /// Initializes a new instance of the <see cref="OverviewViewModel"/> class.
        /// </summary>
        /// <param name="game">The open savegame.</param>
        /// <param name="text">The wording about a driver.</param>
        /// <param name="openDriver">Shows the page of the driver at a position of the ranking.</param>
        public OverviewViewModel(Game game, DriverTextProvider text, Action<int> openDriver)
            : base("Overview")
        {
            this.game = game;
            this.header = game.History.CreateHeaderSession();
            this.text = text;
            this.openDriver = openDriver;
            this.Standings = this.ReadStandings();
            this.ArrangeAdversaryCommand = new DelegateCommand(_ => this.ArrangeAdversary());
            this.Difficulty = new ChoiceFieldViewModel(
                "Difficulty",
                Entities.Difficulty.All.Select(text.DifficultyName).ToList(),
                () => this.text.DifficultyName(this.header.Current.Difficulty),
                this.SetDifficulty,
                toolTip: text.DifficultyHint());
        }

        /// <summary>
        /// Gets the command that arranges the drivers so that the player drives the Adversary's car in the next race.
        /// </summary>
        public ICommand ArrangeAdversaryCommand { get; }

        /// <summary>
        /// Gets the text that explains what the Adversary button does.
        /// </summary>
        public string AdversaryExplanation => this.text.AdversaryExplanation();

        /// <summary>
        /// Gets what the last use of the Adversary button did, empty before it is used.
        /// </summary>
        public string AdversaryResult { get; private set; } = string.Empty;

        /// <summary>
        /// Gets the difficulty of the career, as a choice among the three of the game.
        /// </summary>
        public ChoiceFieldViewModel Difficulty { get; }

        /// <summary>
        /// Gets or sets the name the game shows for the slot of the savegame. Characters the game cannot hold are left out, and the name
        /// is cut to what fits.
        /// </summary>
        public string SlotName
        {
            get => this.header.Current.SlotName;
            set
            {
                var name = SaveText.Clean(value, Constants.Header.MaxSlotNameLength);
                this.header.Update(m => m with { SlotName = name });
                this.RaisePropertyChanged(nameof(this.SlotName));
            }
        }

        /// <summary>
        /// Gets the greatest length of the name of the slot.
        /// </summary>
        public int MaxSlotNameLength => Constants.Header.MaxSlotNameLength;

        /// <summary>
        /// Gets the line that says who the player is.
        /// </summary>
        public string Summary
        {
            get
            {
                var player = this.game.PlayerIndex;
                return this.text.Summary(this.game.History.Current.Drivers().GetModel(player), player + 1);
            }
        }

        /// <summary>
        /// Gets the drivers in the order of the ranking.
        /// </summary>
        public IReadOnlyList<StandingRowViewModel> Standings { get; private set; }

        /// <inheritdoc/>
        public void Refresh()
        {
            this.Standings = this.ReadStandings();
            this.Difficulty.Refresh();
            this.RaiseAllPropertiesChanged();
        }

        private void ArrangeAdversary()
        {
            this.AdversaryResult = this.text.AdversaryResult(this.game.History.ArrangeAdversaryRace());
            this.RaisePropertyChanged(nameof(this.AdversaryResult));
        }

        private void SetDifficulty(string name)
        {
            if (Entities.Difficulty.All.FirstOrDefault(d => this.text.DifficultyName(d) == name) is { } difficulty)
            {
                this.header.Update(m => m with { Difficulty = difficulty });
            }
        }

        private IReadOnlyList<StandingRowViewModel> ReadStandings()
        {
            var drivers = this.game.History.Current.Drivers();
            var player = this.game.PlayerIndex;
            return Enumerable.Range(0, Constants.DriverCount)
                .Select(index =>
                {
                    var driver = drivers.GetModel(index);
                    return new StandingRowViewModel(index + 1, driver.Name, this.text.CarName(driver.Car), driver.Points, index == player, CarPaint.HexOf(driver.Colour, index == player), new DelegateCommand(_ => this.openDriver(index)));
                })
                .ToList();
        }
    }
}
