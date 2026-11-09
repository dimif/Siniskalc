namespace Siniskalc.DeathRally.Data
{
    using System;
    using System.Collections.Generic;
    using Siniskalc.Core.Data;
    using Siniskalc.Core.Models;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// Lists what an edit changed in one driver, each change with the way to put it back.
    /// </summary>
    public sealed class DriverDiffer : IDiffer<DriverModel>
    {
        /// <inheritdoc/>
        public IReadOnlyList<PendingChange> Diff(int index, DriverModel original, DriverModel current)
        {
            var sink = new ChangeSink<DriverModel>((change, revert) =>
                ChunkPendingChange.For<DriverChunk, DriverModel>(DeathRallyChunkKinds.Driver, current.Name, index, change, revert));

            void Add<T>(ChangeArea area, string what, Func<DriverModel, T> get, Func<DriverModel, T, DriverModel> set)
            {
                if (!EqualityComparer<T>.Default.Equals(get(original), get(current)))
                {
                    sink.Add(area, what, $"{get(original)}", $"{get(current)}", model => set(model, get(original)));
                }
            }

            Add(DeathRallyChangeAreas.General, "Name", m => m.Name, (m, v) => m with { Name = v });
            Add(DeathRallyChangeAreas.General, "Character", m => m.Character, (m, v) => m with { Character = v });
            Add(DeathRallyChangeAreas.Car, "Car", m => m.Car, (m, v) => m with { Car = v });
            Add(DeathRallyChangeAreas.Car, "Colour", m => m.Colour, (m, v) => m with { Colour = v });
            Add(DeathRallyChangeAreas.Car, "Damage", m => m.Damage, (m, v) => m with { Damage = v });
            Add(DeathRallyChangeAreas.Upgrades, "Engine", m => m.Engine, (m, v) => m with { Engine = v });
            Add(DeathRallyChangeAreas.Upgrades, "Tires", m => m.Tires, (m, v) => m with { Tires = v });
            Add(DeathRallyChangeAreas.Upgrades, "Armor", m => m.Armor, (m, v) => m with { Armor = v });
            Add(DeathRallyChangeAreas.BlackMarket, "Mines", m => m.Mines, (m, v) => m with { Mines = v });
            Add(DeathRallyChangeAreas.BlackMarket, "Spikes", m => m.Spikes, (m, v) => m with { Spikes = v });
            Add(DeathRallyChangeAreas.BlackMarket, "Rockets", m => m.Rockets, (m, v) => m with { Rockets = v });
            Add(DeathRallyChangeAreas.BlackMarket, "Sabotage", m => m.Sabotage, (m, v) => m with { Sabotage = v });
            Add(DeathRallyChangeAreas.Career, "Cash", m => m.Cash, (m, v) => m with { Cash = v });
            Add(DeathRallyChangeAreas.Career, "Points", m => m.Points, (m, v) => m with { Points = v });
            Add(DeathRallyChangeAreas.Career, "Wins", m => m.Wins, (m, v) => m with { Wins = v });
            Add(DeathRallyChangeAreas.Career, "Races", m => m.Races, (m, v) => m with { Races = v });
            Add(DeathRallyChangeAreas.Career, "Last prize", m => m.LastPrize, (m, v) => m with { LastPrize = v });
            Add(DeathRallyChangeAreas.Career, "Total income", m => m.TotalIncome, (m, v) => m with { TotalIncome = v });
            return sink.All;
        }
    }
}
