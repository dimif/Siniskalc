namespace Siniskalc.DeathRally.ViewModels
{
    using System.Windows.Input;

    /// <summary>
    /// One line of the standings of the overview: a driver, its car and its points, and the way to its page.
    /// </summary>
    public sealed class StandingRowViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StandingRowViewModel"/> class.
        /// </summary>
        /// <param name="rank">The rank of the driver, from 1.</param>
        /// <param name="name">The name of the driver.</param>
        /// <param name="carName">The name of its car.</param>
        /// <param name="points">Its points.</param>
        /// <param name="isPlayer">Whether the driver is the player.</param>
        /// <param name="colourHex">The colour of its car, as <c>#RRGGBB</c>.</param>
        /// <param name="openCommand">Shows the page of the driver.</param>
        public StandingRowViewModel(int rank, string name, string carName, int points, bool isPlayer, string colourHex, ICommand openCommand)
        {
            this.ColourHex = colourHex;
            this.Rank = rank;
            this.Name = name;
            this.CarName = carName;
            this.Points = points;
            this.IsPlayer = isPlayer;
            this.OpenCommand = openCommand;
        }

        /// <summary>
        /// Gets the colour of the car of the driver, as <c>#RRGGBB</c>.
        /// </summary>
        public string ColourHex { get; }

        /// <summary>
        /// Gets the rank of the driver, from 1.
        /// </summary>
        public int Rank { get; }

        /// <summary>
        /// Gets the name of the driver.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the name of the car of the driver.
        /// </summary>
        public string CarName { get; }

        /// <summary>
        /// Gets the points of the driver.
        /// </summary>
        public int Points { get; }

        /// <summary>
        /// Gets a value indicating whether the driver is the player.
        /// </summary>
        public bool IsPlayer { get; }

        /// <summary>
        /// Gets the command that shows the page of the driver.
        /// </summary>
        public ICommand OpenCommand { get; }
    }
}
