namespace Siniskalc.DeathRally.Tests.Data
{
    using System.Buffers.Binary;
    using System.Text;
    using Siniskalc.DeathRally.Data;

    /// <summary>
    /// Builds driver records of known content for the unit tests, so they need no savegame.
    /// </summary>
    internal static class DriverSamples
    {
        /// <summary>The offset of three bytes the editor does not know the use of (they hold -1, -1 and a number in the saves).</summary>
        public const int UnknownOffset = 52;

        /// <summary>Returns a record with <c>Jane</c>, damage 28, car 3, cash 28053, points 142 and mines 8, and a recognisable pattern in the unknown bytes.</summary>
        /// <returns>The chunk.</returns>
        public static DriverChunk Record()
        {
            var bytes = new byte[DriverLayout.RecordLength];
            Encoding.Latin1.GetBytes("Jane", bytes.AsSpan(DriverLayout.NameOffset, DriverLayout.NameLength));
            Set(bytes, DriverLayout.DamageOffset, 28);
            Set(bytes, DriverLayout.EngineOffset, 3);
            Set(bytes, DriverLayout.TiresOffset, 3);
            Set(bytes, DriverLayout.ArmorOffset, 2);
            Set(bytes, DriverLayout.CarOffset, 3);
            Set(bytes, DriverLayout.ColourOffset, 5);
            Set(bytes, DriverLayout.CashOffset, 28053);
            Set(bytes, DriverLayout.CharacterOffset, 1);
            Set(bytes, DriverLayout.PointsOffset, 142);
            Set(bytes, DriverLayout.WinsOffset, 7);
            Set(bytes, DriverLayout.RacesOffset, 12);
            Set(bytes, DriverLayout.LastPrizeOffset, 700);
            Set(bytes, DriverLayout.TotalIncomeOffset, 9100);
            Set(bytes, DriverLayout.MinesOffset, 8);
            Set(bytes, DriverLayout.SabotageOffset, 1);
            Set(bytes, UnknownOffset, -1);
            Set(bytes, UnknownOffset + 4, -1);
            Set(bytes, UnknownOffset + 8, 0x1234);
            return new DriverChunk("Jane", bytes, DriverLayout.RecordStart(3));
        }

        /// <summary>Writes a little-endian int32 into a record.</summary>
        /// <param name="bytes">The record.</param>
        /// <param name="offset">The offset of the field.</param>
        /// <param name="value">The value.</param>
        public static void Set(byte[] bytes, int offset, int value) => BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(offset), value);
    }
}
