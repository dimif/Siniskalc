namespace Siniskalc.DeathRally.Data
{
    using System.Collections.Generic;
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// Lists what an edit changed in the header of a savegame.
    /// </summary>
    public sealed class SaveHeaderDiffer : IDiffer<SaveHeaderModel>
    {
        /// <inheritdoc/>
        public IReadOnlyList<PendingChange> Diff(int index, SaveHeaderModel original, SaveHeaderModel current)
        {
            var sink = new ChangeSink<SaveHeaderModel>((change, revert) =>
                ChunkPendingChange.For<SaveHeaderChunk, SaveHeaderModel>(DeathRallyChunkKinds.Header, "Savegame", index, change, revert));
            sink.AddIfChanged(DeathRallyChangeAreas.General, "Slot name", original, current, m => m.SlotName, (m, v) => m with { SlotName = v });
            sink.AddIfChanged(DeathRallyChangeAreas.General, "Player's record", original, current, m => m.PlayerIndex, (m, v) => m with { PlayerIndex = v });
            sink.AddIfChanged(DeathRallyChangeAreas.General, "Difficulty", original, current, m => m.Difficulty.Name, (m, _) => m with { Difficulty = original.Difficulty });

            return sink.All;
        }
    }
}
