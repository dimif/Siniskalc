namespace Siniskalc.DeathRally.ViewModels
{
    using Siniskalc.DeathRally.Entities;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// The wording the pages build about a driver: who it is, what its car takes, and the notes under the fields. It is an instance, so
    /// that it can be replaced when the editor is translated.
    /// </summary>
    public sealed class DriverTextProvider
    {
        /// <summary>
        /// Says the name of a car, also for a number the editor does not know.
        /// </summary>
        /// <param name="code">The number of the car in the record.</param>
        /// <returns>The name the shop gives the car, or the number.</returns>
        public string CarName(int code) => Car.Find(code)?.Name ?? $"Car {code}";

        /// <summary>
        /// Says whether a driver is the player or a rival, and where it stands.
        /// </summary>
        /// <param name="isPlayer">Whether the driver is the player.</param>
        /// <param name="rank">The rank of the driver, from 1.</param>
        /// <returns>The line under the name of the driver.</returns>
        public string Role(bool isPlayer, int rank) => $"{(isPlayer ? "You" : "Rival")} · rank {rank} of {Constants.DriverCount}";

        /// <summary>
        /// Says which of the twenty characters a driver is.
        /// </summary>
        /// <param name="driver">The driver.</param>
        /// <returns>The line about the character.</returns>
        public string CharacterOf(DriverModel driver) => Character.Find(driver.Character) is { } character
            ? $"Plays as {character.Name}"
            : $"Plays as character {driver.Character}";

        /// <summary>
        /// Says what stands beside a driver in the tree: the car.
        /// </summary>
        /// <param name="driver">The driver.</param>
        /// <param name="isPlayer">Whether the driver is the player.</param>
        /// <returns>The text beside the name.</returns>
        public string NavSubtitle(DriverModel driver, bool isPlayer) => isPlayer ? $"you · {this.CarName(driver.Car)}" : this.CarName(driver.Car);

        /// <summary>
        /// Says the rank of a driver as it stands in front of its name in the tree. A rank of one digit is as wide as one of two, so
        /// the names stand in a column.
        /// </summary>
        /// <param name="rank">The rank of the driver, from 1.</param>
        /// <returns>The rank.</returns>
        public string NavRank(int rank) => rank.ToString(System.Globalization.CultureInfo.InvariantCulture).PadLeft(2, ' ');

        /// <summary>
        /// Says what the rank in the tree means.
        /// </summary>
        /// <param name="rank">The rank of the driver, from 1.</param>
        /// <returns>The tool tip of the rank.</returns>
        public string NavRankHint(int rank) => $"Rank {rank} of {Constants.DriverCount}";

        /// <summary>
        /// Says how far a car is upgraded and how far it can be.
        /// </summary>
        /// <param name="value">The upgrade of the driver.</param>
        /// <param name="capacity">The highest upgrade the car takes.</param>
        /// <returns>The text beside the marks of the upgrade.</returns>
        public string UpgradeLevel(int value, int capacity) => $"{value} of {capacity}";

        /// <summary>
        /// Says what a colour of the paint is, for the pointer over it.
        /// </summary>
        /// <param name="index">The number of the colour in the savegame.</param>
        /// <returns>The tool tip of the colour.</returns>
        public string ColourHint(int index) => $"Colour {index}";

        /// <summary>
        /// Says how many drivers a savegame has and who the player is, for the overview.
        /// </summary>
        /// <param name="player">The player.</param>
        /// <param name="rank">The rank of the player, from 1.</param>
        /// <returns>The line under the heading of the overview.</returns>
        public string Summary(DriverModel player, int rank) => $"{player.Name} drives a {this.CarName(player.Car)} and is number {rank} of {Constants.DriverCount}.";

        /// <summary>
        /// Names a difficulty the way the editor lists it: the plain word, and the words the game shows for it.
        /// </summary>
        /// <param name="difficulty">The difficulty.</param>
        /// <returns>The name in the list of the difficulties.</returns>
        public string DifficultyName(Difficulty difficulty) => $"{difficulty.Name} ({difficulty.Title})";

        /// <summary>
        /// Says what the difficulty of a savegame is.
        /// </summary>
        /// <returns>The hint of the difficulty.</returns>
        public string DifficultyHint() => "The difficulty picked when the career started";

        /// <summary>
        /// Says what holds the wins back.
        /// </summary>
        /// <returns>The note under the wins.</returns>
        public string WinsNote() => "No more than the races.";

        /// <summary>
        /// Says what is known about the number of mines.
        /// </summary>
        /// <returns>The note under the mines.</returns>
        public string MinesNote() => $"The black market sells {Constants.Driver.MinesOwned}; up to {Constants.Driver.MaxMines} seemed to work in a race.";

        /// <summary>
        /// Says what the page of a rival holds.
        /// </summary>
        /// <returns>The note on the page of a rival.</returns>
        public string RivalNote() => "Of a rival the editor changes the car, the upgrades, the colour and the points.";
    }
}
