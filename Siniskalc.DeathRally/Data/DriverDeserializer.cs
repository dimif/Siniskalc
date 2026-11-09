namespace Siniskalc.DeathRally.Data
{
    using System;
    using System.Buffers.Binary;
    using System.Text;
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
                ReadName(r),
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

        /// <summary>
        /// Reads the name of a record: its bytes up to the first zero, as Latin-1. The serializer calls this on the bytes it is about to write, to see whether the name changed.
        /// </summary>
        /// <param name="record">The bytes of the record.</param>
        /// <returns>The name.</returns>
        internal static string ReadName(ReadOnlySpan<byte> record)
        {
            var field = record.Slice(DriverLayout.NameOffset, DriverLayout.NameLength);
            var end = field.IndexOf((byte)0);
            return Encoding.Latin1.GetString(end < 0 ? field : field[..end]);
        }

        private static int Int(ReadOnlySpan<byte> record, int offset) => BinaryPrimitives.ReadInt32LittleEndian(record[offset..]);
    }
}
