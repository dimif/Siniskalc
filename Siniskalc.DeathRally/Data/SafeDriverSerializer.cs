namespace Siniskalc.DeathRally.Data
{
    using System;
    using System.Buffers.Binary;
    using Siniskalc.Core;
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// Writes a <see cref="DriverModel"/> into a <see cref="DriverChunk"/>. The bytes the model does not describe (fields whose use is unknown) are left as they are.
    /// </summary>
    public sealed class SafeDriverSerializer : ISerializer<DriverChunk, DriverModel>
    {
        /// <inheritdoc/>
        public DriverChunk Serialize(DriverChunk chunk, DriverModel model)
        {
            var bytes = chunk.ToArray();

            // A damage the record already holds is left as it is, whatever it is; only a new one has to be one the game shows.
            if (BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(DriverLayout.DamageOffset)) != model.Damage)
            {
                RangeGuard.ThrowIfOutOfRange(model.Damage, Constants.Driver.MinDamage, Constants.Driver.MaxDamage, nameof(model));
            }

            var name = bytes.AsSpan(DriverLayout.NameOffset, DriverLayout.NameLength);
            if (ZeroTerminatedText.Read(name) != model.Name)
            {
                RangeGuard.ThrowIfOutOfRange(model.Name.Length, 0, Constants.Driver.MaxNameLength, nameof(model));
                ZeroTerminatedText.Write(name, model.Name);
            }

            Write(bytes, DriverLayout.DamageOffset, model.Damage);
            Write(bytes, DriverLayout.EngineOffset, model.Engine);
            Write(bytes, DriverLayout.TiresOffset, model.Tires);
            Write(bytes, DriverLayout.ArmorOffset, model.Armor);
            Write(bytes, DriverLayout.CarOffset, model.Car);
            Write(bytes, DriverLayout.ColourOffset, model.Colour);
            Write(bytes, DriverLayout.CashOffset, model.Cash);
            Write(bytes, DriverLayout.CharacterOffset, model.Character);
            Write(bytes, DriverLayout.PointsOffset, model.Points);
            Write(bytes, DriverLayout.WinsOffset, model.Wins);
            Write(bytes, DriverLayout.RacesOffset, model.Races);
            Write(bytes, DriverLayout.LastPrizeOffset, model.LastPrize);
            Write(bytes, DriverLayout.TotalIncomeOffset, model.TotalIncome);
            Write(bytes, DriverLayout.MinesOffset, model.Mines);
            Write(bytes, DriverLayout.SpikesOffset, model.Spikes);
            Write(bytes, DriverLayout.RocketsOffset, model.Rockets);
            Write(bytes, DriverLayout.SabotageOffset, model.Sabotage);
            return chunk.WithBytes(bytes);
        }

        private static void Write(byte[] bytes, int offset, int value) => BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(offset), value);
    }
}
