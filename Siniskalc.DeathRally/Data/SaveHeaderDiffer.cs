namespace Siniskalc.DeathRally.Data
{
    using System.Collections.Generic;
    using Siniskalc.Core.Data;
    using Siniskalc.Core.Models;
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
            sink.AddIfChanged(DeathRallyChangeAreas.General, "Difficulty", original, current, m => m.Difficulty.Name, (m, _) => m with { Difficulty = original.Difficulty });
            if (original.PlayerIndex == current.PlayerIndex)
            {
                return sink.All;
            }

            // The player's record changes place when the records are moved, so it is put back with their order: the number alone would
            // make another driver the player. Only when the records did not move is the number put back by itself.
            var player = new PendingChange(
                "Savegame",
                new Change(DeathRallyChangeAreas.General, "Player's record", $"{original.PlayerIndex}", $"{current.PlayerIndex}"),
                DeathRallyChunkKinds.Header,
                index,
                history =>
                {
                    if (!history.RestoreDriverOrder())
                    {
                        history.CreateHeaderSession().Update(m => m with { PlayerIndex = original.PlayerIndex });
                    }
                });
            return [.. sink.All, player];
        }
    }
}
