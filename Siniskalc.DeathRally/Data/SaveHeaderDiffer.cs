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
            if (original.SlotName != current.SlotName)
            {
                sink.Add(DeathRallyChangeAreas.General, "Slot name", original.SlotName, current.SlotName, model => model with { SlotName = original.SlotName });
            }

            if (original.PlayerIndex != current.PlayerIndex)
            {
                sink.Add(DeathRallyChangeAreas.General, "Player's record", $"{original.PlayerIndex}", $"{current.PlayerIndex}", model => model with { PlayerIndex = original.PlayerIndex });
            }

            return sink.All;
        }
    }
}
