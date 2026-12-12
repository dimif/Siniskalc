namespace Siniskalc.DeathRally.Data
{
    using Siniskalc.Core.Models;

    /// <summary>
    /// The areas a change to a driver is listed under.
    /// </summary>
    public static class DeathRallyChangeAreas
    {
        /// <summary>The name and the character.</summary>
        public static readonly ChangeArea General = new("General");

        /// <summary>The car, its colour and its damage.</summary>
        public static readonly ChangeArea Car = new("Car");

        /// <summary>Engine, tires and armor.</summary>
        public static readonly ChangeArea Upgrades = new("Upgrades");

        /// <summary>The mines, spikes, rockets and sabotage.</summary>
        public static readonly ChangeArea BlackMarket = new("Black market");

        /// <summary>Cash, points, wins, races and income.</summary>
        public static readonly ChangeArea Career = new("Career");
    }
}
