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
        /// <summary>
        /// Gets what the user is told when a savegame gets a name the game does not list.
        /// </summary>
        /// <param name="fileName">The name that was picked, without a folder.</param>
        /// <param name="firstSlot">The name of the first savegame of the full game.</param>
        /// <param name="lastSlot">The name of the last savegame of the full game.</param>
        /// <param name="firstSharewareSlot">The name of the first savegame of the shareware release.</param>
        /// <param name="lastSharewareSlot">The name of the last savegame of the shareware release.</param>
        /// <returns>The sentence.</returns>
        public string SavegameNameProblem(string fileName, string firstSlot, string lastSlot, string firstSharewareSlot, string lastSharewareSlot) =>
            $"Death Rally only reads the savegames {firstSlot} to {lastSlot} (the shareware release {firstSharewareSlot} to {lastSharewareSlot}). \"{fileName}\" would not show in the game.";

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

        /// <summary>
        /// Says what the Adversary button does, and what to expect of it.
        /// </summary>
        /// <returns>The text under the button.</returns>
        public string AdversaryExplanation() =>
            "In the next race you drive the car of the Adversary, the end-game boss, painted in your colour and with its weapons, and the game "
            + "calls you ADVERSARY. The game gives that car to whoever starts first, and the grid is the drivers in reverse order, so the button "
            + "moves your record to the end of the list. It also gives you more points than the drivers before you, but fewer than the driver "
            + "just before you, so the game does not see you as the champion and does not start the one-on-one against the Adversary. "
            + "It lasts one race: after it the game sorts the drivers by their points again. The order of the drivers and your points change; "
            + "Undo puts them back. Found by trying saves in the game, not read from a description of the game.";

        /// <summary>
        /// Says that the Adversary setup is done, or that it could not be.
        /// </summary>
        /// <param name="changed">Whether the savegame was changed.</param>
        /// <returns>The line under the explanation.</returns>
        public string AdversaryResult(bool changed) => changed
            ? "Done: you are the last driver of the list, and the next race gives you the Adversary's car."
            : "Nothing changed: the savegame is already set up, or the points of the drivers are too close to the greatest the game holds.";
    }
}
