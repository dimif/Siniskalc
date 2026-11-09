namespace Siniskalc.DeathRally.Data
{
    using System;
    using System.Buffers.Binary;
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.Extensions.Logging;
    using Siniskalc.Core.Runtime;

    /// <summary>
    /// Recognises a Death Rally savegame by what no other file has: its size, a constant byte in the header, and 20 records that hold
    /// 20 different characters and a car the game has. The saves have no signature.
    /// </summary>
    public sealed class SaveLayoutLocator : ISaveLayoutLocator
    {
        private static readonly ILogger<SaveLayoutLocator> Logger = LogFactory.For<SaveLayoutLocator>();

        /// <inheritdoc/>
        public SaveLayout? Locate(byte[] plain)
        {
            if (plain.Length != Constants.SaveLength)
            {
                Logger.LogDebug("Not a Death Rally savegame: {Length} bytes, not {Expected}", plain.Length, Constants.SaveLength);
                return null;
            }

            if (plain[HeaderLayout.ConstantOffset] != 1 || plain[HeaderLayout.PlayerIndexOffset] >= Constants.DriverCount)
            {
                Logger.LogDebug("Not a Death Rally savegame: its header holds {Constant} where 1 is expected, or a player index of {Player}", plain[HeaderLayout.ConstantOffset], plain[HeaderLayout.PlayerIndexOffset]);
                return null;
            }

            var drivers = new List<DriverChunk>(Constants.DriverCount);
            for (var index = 0; index < Constants.DriverCount; index++)
            {
                var start = DriverLayout.RecordStart(index);
                var record = plain[start..(start + DriverLayout.RecordLength)];
                drivers.Add(new DriverChunk(DriverDeserializer.ReadName(record), record, start));
            }

            var characters = drivers.Select(d => BinaryPrimitives.ReadInt32LittleEndian(d.ToArray().AsSpan(DriverLayout.CharacterOffset))).Order().ToList();
            var cars = drivers.Select(d => BinaryPrimitives.ReadInt32LittleEndian(d.ToArray().AsSpan(DriverLayout.CarOffset)));
            if (!characters.SequenceEqual(Enumerable.Range(0, Constants.DriverCount)) || cars.Any(car => car is < 0 or >= Constants.CarCount))
            {
                Logger.LogDebug("Not a Death Rally savegame: its records do not hold the 20 characters once each and known cars");
                return null;
            }

            return new SaveLayout(new SaveHeaderChunk(plain[..HeaderLayout.Length]), drivers);
        }
    }
}
