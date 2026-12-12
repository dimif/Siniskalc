namespace Siniskalc.DeathRally.Data
{
    using System;
    using System.Buffers.Binary;
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.Extensions.Logging;
    using Siniskalc.Core.Data;
    using Siniskalc.Core.Runtime;

    /// <summary>
    /// Recognises a Death Rally savegame by what no other file has: its size (that of the full game or that of the shareware release,
    /// which has 16 more bytes after the records), a constant byte in the header, and 20 records most of which hold a character and a
    /// car the game has. The saves have no signature.
    /// </summary>
    /// <remarks>
    /// Not every record has to: a savegame with a car the editor does not know, or with a character twice (the bytes of a record can be
    /// edited freely), is still a savegame, and the editor that wrote it must be able to open it again.
    /// </remarks>
    public sealed class SaveLayoutLocator : ISaveLayoutLocator
    {
        // More than half of the records: bytes that are no savegame have next to none, a savegame with odd records has nearly all.
        private const int FewestKnownDrivers = (Constants.DriverCount / 2) + 1;

        private static readonly ILogger<SaveLayoutLocator> Logger = LogFactory.For<SaveLayoutLocator>();

        /// <inheritdoc/>
        public SaveLayout? Locate(byte[] plain)
        {
            if (plain.Length is not (Constants.SaveLength or Constants.SharewareSaveLength))
            {
                Logger.LogDebug("Not a Death Rally savegame: {Length} bytes, not {Expected} or {ExpectedShareware}", plain.Length, Constants.SaveLength, Constants.SharewareSaveLength);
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
                drivers.Add(new DriverChunk(ZeroTerminatedText.Read(record.AsSpan(DriverLayout.NameOffset, DriverLayout.NameLength)), record, start));
            }

            var characters = drivers.Select(d => BinaryPrimitives.ReadInt32LittleEndian(d.ToArray().AsSpan(DriverLayout.CharacterOffset))).ToList();
            var cars = drivers.Select(d => BinaryPrimitives.ReadInt32LittleEndian(d.ToArray().AsSpan(DriverLayout.CarOffset))).ToList();
            var known = Enumerable.Range(0, Constants.DriverCount).Count(i => characters[i] is >= 0 and < Constants.DriverCount && cars[i] is >= 0 and < Constants.CarCount);
            if (known < FewestKnownDrivers)
            {
                Logger.LogDebug("Not a Death Rally savegame: only {Known} of its records hold a character and a car of the game", known);
                return null;
            }

            if (known < Constants.DriverCount || characters.Distinct().Count() < Constants.DriverCount)
            {
                Logger.LogWarning("The savegame has {Known} records with a character and a car of the game and {Characters} different characters, where 20 of each are expected; it is opened as it is", known, characters.Distinct().Count());
            }

            return new SaveLayout(new SaveHeaderChunk(plain[..HeaderLayout.Length]), drivers);
        }
    }
}
