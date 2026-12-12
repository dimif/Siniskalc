namespace Siniskalc.DeathRally.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Siniskalc.Core;

    /// <summary>
    /// How to make the game give the player the car of the Adversary (the end-game boss) in the next race. Found by trying saves in the game
    /// (see the README of the project): when the player has more points than every other driver among the first records of the savegame,
    /// the game gives the Adversary's name and car to the driver who starts first, and the grid is the records in reverse order. So the
    /// player is put in the last record, with more points than the records before it, and a driver with still more points goes before the
    /// player, so that the menus do not see the player as the champion and start the face-off against the Adversary.
    /// </summary>
    public static class AdversaryRace
    {
        /// <summary>
        /// Works out the new order of the records and the points that give the player the Adversary's car.
        /// </summary>
        /// <param name="drivers">The drivers in the order of the records.</param>
        /// <param name="playerIndex">The position of the player's record.</param>
        /// <returns>The arrangement, or <see langword="null"/> when the points of the drivers leave no room for it (the greatest points the game holds are too close).</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="playerIndex"/> is not a record of <paramref name="drivers"/>.</exception>
        public static AdversaryArrangement? Plan(IReadOnlyList<DriverModel> drivers, int playerIndex)
        {
            RangeGuard.ThrowIfNotIndex(playerIndex, drivers.Count, nameof(playerIndex));
            var others = Enumerable.Range(0, drivers.Count).Where(index => index != playerIndex).ToList();
            var guard = others[^1];
            var best = others.Take(others.Count - 1).Max(index => drivers[index].Points);
            var current = drivers[playerIndex].Points;

            // The player keeps the points they have when those already do the job and leave room for the driver before them.
            var playerPoints = current > best && current < Constants.Driver.MaxPoints ? current : best + 1;
            if (playerPoints >= Constants.Driver.MaxPoints)
            {
                return null;
            }

            return new AdversaryArrangement([.. others, playerIndex], playerPoints, Math.Max(drivers[guard].Points, playerPoints + 1));
        }
    }
}
