namespace Siniskalc.DeathRally.Models
{
    using System;
    using Siniskalc.Core;
    using Siniskalc.DeathRally.Entities;

    /// <summary>
    /// What the editor knows of one driver of a savegame. The car and the character are kept as the numbers of the savegame, so a number
    /// the editor does not know is written back as it was; <see cref="Entities.Car"/> and <see cref="Entities.Character"/> say what a number means.
    /// </summary>
    /// <param name="Name">The name of the driver.</param>
    /// <param name="Damage">The damage of the car in percent.</param>
    /// <param name="Engine">The engine upgrades.</param>
    /// <param name="Tires">The tire upgrades.</param>
    /// <param name="Armor">The armor upgrades.</param>
    /// <param name="Car">The car, 0 (Vagabond) to 5 (Deliverator).</param>
    /// <param name="Colour">The palette index of the car.</param>
    /// <param name="Cash">The cash.</param>
    /// <param name="Character">The character the driver plays as, 0 to 19.</param>
    /// <param name="Points">The championship points.</param>
    /// <param name="Wins">The races won.</param>
    /// <param name="Races">The races run.</param>
    /// <param name="LastPrize">The prize of the last race.</param>
    /// <param name="TotalIncome">The total income.</param>
    /// <param name="Mines">The mines the driver carries.</param>
    /// <param name="Spikes">The spikes the driver carries.</param>
    /// <param name="Rockets">The rockets the driver carries.</param>
    /// <param name="Sabotage">The sabotage the driver carries.</param>
    public sealed record DriverModel(
        string Name,
        int Damage,
        int Engine,
        int Tires,
        int Armor,
        int Car,
        int Colour,
        int Cash,
        int Character,
        int Points,
        int Wins,
        int Races,
        int LastPrize,
        int TotalIncome,
        int Mines,
        int Spikes,
        int Rockets,
        int Sabotage)
    {
        /// <summary>
        /// Gives the driver another car. The upgrades the new car does not take are lowered to what it takes, as a car with more than
        /// its limit is very slow in the game.
        /// </summary>
        /// <param name="car">The new car.</param>
        /// <returns>The driver with the car and the upgrades it takes.</returns>
        public DriverModel WithCar(Car car) => this with
        {
            Car = car.Code,
            Engine = Math.Min(this.Engine, car.MaxEngine),
            Tires = Math.Min(this.Tires, car.MaxTires),
            Armor = Math.Min(this.Armor, car.MaxArmor),
        };

        /// <summary>
        /// Sets the races the driver won: no fewer than none and no more than the races it ran.
        /// </summary>
        /// <param name="wins">The races won.</param>
        /// <returns>The driver with the wins.</returns>
        public DriverModel WithWins(int wins) => this with { Wins = RangeGuard.Clamp(wins, 0, Math.Max(this.Races, 0)) };

        /// <summary>
        /// Sets the races the driver ran. A driver cannot have won more races than it ran, so the wins are lowered to the races.
        /// </summary>
        /// <param name="races">The races run.</param>
        /// <returns>The driver with the races, and no more wins than races.</returns>
        public DriverModel WithRaces(int races)
        {
            var run = RangeGuard.Clamp(races, 0, Constants.Driver.MaxRaces);
            return this with { Races = run, Wins = Math.Min(this.Wins, run) };
        }

        /// <summary>
        /// Sets the engine, tire and armor upgrades, each no higher than the car of the driver takes. A car the editor does not know
        /// takes any upgrade up to <see cref="Constants.Driver.MaxUpgrade"/>.
        /// </summary>
        /// <param name="engine">The engine upgrade.</param>
        /// <param name="tires">The tire upgrade.</param>
        /// <param name="armor">The armor upgrade.</param>
        /// <returns>The driver with the upgrades.</returns>
        public DriverModel WithUpgrades(int engine, int tires, int armor)
        {
            var car = Entities.Car.Find(this.Car);
            return this with
            {
                Engine = RangeGuard.Clamp(engine, Constants.Driver.MinUpgrade, car?.MaxEngine ?? Constants.Driver.MaxUpgrade),
                Tires = RangeGuard.Clamp(tires, Constants.Driver.MinUpgrade, car?.MaxTires ?? Constants.Driver.MaxUpgrade),
                Armor = RangeGuard.Clamp(armor, Constants.Driver.MinUpgrade, car?.MaxArmor ?? Constants.Driver.MaxUpgrade),
            };
        }
    }
}
