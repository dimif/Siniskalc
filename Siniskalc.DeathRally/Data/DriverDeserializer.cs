namespace Siniskalc.DeathRally.Data
{
    using System;
    using System.Buffers.Binary;
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// Reads a <see cref="DriverModel"/> from a <see cref="DriverChunk"/>.
    /// </summary>
    public sealed class DriverDeserializer : IDeserializer<DriverChunk, DriverModel>
    {
        /// <inheritdoc/>
        public DriverModel Deserialize(DriverChunk chunk)
        {
            ReadOnlySpan<byte> r = chunk.ToArray();
            return new DriverModel(
                ZeroTerminatedText.Read(r.Slice(DriverLayout.NameOffset, DriverLayout.NameLength)),
                Int(r, DriverLayout.DamageOffset),
                Int(r, DriverLayout.EngineOffset),
                Int(r, DriverLayout.TiresOffset),
                Int(r, DriverLayout.ArmorOffset),
                Int(r, DriverLayout.CarOffset),
                Int(r, DriverLayout.ColourOffset),
                Int(r, DriverLayout.CashOffset),
                Int(r, DriverLayout.CharacterOffset),
                Int(r, DriverLayout.PointsOffset),
                Int(r, DriverLayout.WinsOffset),
                Int(r, DriverLayout.RacesOffset),
                Int(r, DriverLayout.LastPrizeOffset),
                Int(r, DriverLayout.TotalIncomeOffset),
                Int(r, DriverLayout.MinesOffset),
                Int(r, DriverLayout.SpikesOffset),
                Int(r, DriverLayout.RocketsOffset),
                Int(r, DriverLayout.SabotageOffset));
        }

        private static int Int(ReadOnlySpan<byte> record, int offset) => BinaryPrimitives.ReadInt32LittleEndian(record[offset..]);
    }
}
