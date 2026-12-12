namespace Siniskalc.DeathRally.Data
{
    using System.Linq;
    using Microsoft.Extensions.Logging;
    using Siniskalc.Core.Data;
    using Siniskalc.Core.Runtime;

    /// <summary>
    /// Puts the records of the drivers back in the order the savegame had, when an edit moved them (see <see cref="AdversaryRaceEdits"/>).
    /// </summary>
    /// <remarks>
    /// A record that moved cannot be put back alone, nor one of its fields: that would leave a driver twice in the list, or one driver
    /// with the name or the character of another. So the order is put back as a whole. Each record moves with everything it holds now,
    /// so what was edited in a driver stays edited, and the player stays the driver it is.
    /// </remarks>
    public static class DriverOrderEdits
    {
        private static readonly ILogger Logger = LogFactory.For(typeof(DriverOrderEdits));

        /// <summary>
        /// Moves each record to the place its character had in the savegame as it was read, and points the header at the place of the
        /// player's record, as one step of the history.
        /// </summary>
        /// <param name="history">The history of the savegame.</param>
        /// <returns>
        /// <see langword="true"/> if records were moved; <see langword="false"/> if they are in the order of the savegame already, or if the
        /// drivers do not hold the same characters, once each, as the savegame did (then nothing says where a record belongs).
        /// </returns>
        public static bool RestoreDriverOrder(this SaveDocumentHistory history)
        {
            var document = history.Current;
            var drivers = document.Drivers();
            var header = document.Header();
            var placed = drivers.GetModels().Select(m => m.Character).ToList();
            var wanted = history.Original.Drivers().GetModels().Select(m => m.Character).ToList();
            if (placed.SequenceEqual(wanted))
            {
                Logger.LogDebug("The drivers are in the order of the savegame already");
                return false;
            }

            if (placed.Distinct().Count() != placed.Count || wanted.Distinct().Count() != wanted.Count || placed.Except(wanted).Any())
            {
                Logger.LogWarning("The order of the drivers was not put back: the records do not hold the characters of the savegame once each");
                return false;
            }

            var next = document;
            for (var index = 0; index < drivers.Count; index++)
            {
                var chunk = drivers[index];
                var source = drivers[placed.IndexOf(wanted[index])];
                if (!source.HasSameBytes(chunk))
                {
                    next = next.WithChunk(DeathRallyChunkKinds.Driver, index, new DriverChunk(source.Name, source.ToArray(), chunk.StartIndex));
                }
            }

            var headerModel = header.GetModel(0);
            var player = wanted.IndexOf(placed[headerModel.PlayerIndex]);
            var writtenHeader = header.Serializer.Serialize(header[0], headerModel with { PlayerIndex = player });
            if (!writtenHeader.HasSameBytes(header[0]))
            {
                next = next.WithChunk(DeathRallyChunkKinds.Header, 0, writtenHeader);
            }

            Logger.LogInformation("Put the drivers back in the order of the savegame: the player is driver {Player} again", player + 1);
            history.Apply(next);
            return true;
        }
    }
}
