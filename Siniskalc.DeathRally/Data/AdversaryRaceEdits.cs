namespace Siniskalc.DeathRally.Data
{
    using Microsoft.Extensions.Logging;
    using Siniskalc.Core.Data;
    using Siniskalc.Core.Runtime;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// The edit that gives the player the Adversary's car in the next race, as one step of the history (see <see cref="AdversaryRace"/>).
    /// </summary>
    public static class AdversaryRaceEdits
    {
        private static readonly ILogger Logger = LogFactory.For(typeof(AdversaryRaceEdits));

        /// <summary>
        /// Moves the player's record to the end, gives the player and the driver before them the points that make the game give the player the
        /// Adversary's car, and points the header at the player's new place. Whole records are moved, so the bytes the editor does not know go
        /// with their driver.
        /// </summary>
        /// <param name="history">The history of the savegame.</param>
        /// <returns><see langword="true"/> when the savegame was changed; <see langword="false"/> when it was already arranged or the points leave no room.</returns>
        public static bool ArrangeAdversaryRace(this SaveDocumentHistory history)
        {
            var document = history.Current;
            var header = document.Header();
            var drivers = document.Drivers();
            var headerModel = header.GetModel(0);
            var plan = AdversaryRace.Plan(drivers.GetModels(), headerModel.PlayerIndex);
            if (plan == null)
            {
                Logger.LogWarning("The Adversary race was not arranged: the points of the drivers leave no room below the greatest points");
                return false;
            }

            var last = drivers.Count - 1;
            var next = document;
            for (var index = 0; index < drivers.Count; index++)
            {
                var chunk = drivers[index];
                var source = drivers[plan.Order[index]];
                var moved = new DriverChunk(source.Name, source.ToArray(), chunk.StartIndex);
                var model = drivers.Deserializer.Deserialize(moved);
                var points = index == last ? plan.PlayerPoints : index == last - 1 ? plan.GuardPoints : model.Points;
                var written = drivers.Serializer.Serialize(moved, model with { Points = points });
                if (!written.HasSameBytes(chunk))
                {
                    next = next.WithChunk(DeathRallyChunkKinds.Driver, index, written);
                }
            }

            var writtenHeader = header.Serializer.Serialize(header[0], headerModel with { PlayerIndex = last });
            if (!writtenHeader.HasSameBytes(header[0]))
            {
                next = next.WithChunk(DeathRallyChunkKinds.Header, 0, writtenHeader);
            }

            if (ReferenceEquals(next, document))
            {
                Logger.LogDebug("The Adversary race was already arranged");
                return false;
            }

            Logger.LogInformation("Arranged the Adversary race: the player is now driver {Player} with {Points} points", last + 1, plan.PlayerPoints);
            history.Apply(next);
            return true;
        }
    }
}
