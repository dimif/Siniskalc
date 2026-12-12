namespace Siniskalc.DeathRally.Data
{
    using System;
    using Siniskalc.Core;
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Entities;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// Writes a <see cref="SaveHeaderModel"/> into a <see cref="SaveHeaderChunk"/>. The seed and the constant byte are left as they are,
    /// and so are a slot name that the model still holds as it was read and a difficulty that is none of the three while the model
    /// holds <see cref="Difficulty.Easy"/>, which is what such a byte reads as.
    /// </summary>
    public sealed class SafeSaveHeaderSerializer : ISerializer<SaveHeaderChunk, SaveHeaderModel>
    {
        /// <inheritdoc/>
        public SaveHeaderChunk Serialize(SaveHeaderChunk chunk, SaveHeaderModel model)
        {
            RangeGuard.ThrowIfOutOfRange(model.PlayerIndex, 0, Constants.DriverCount - 1, nameof(model));
            var bytes = chunk.ToArray();
            bytes[HeaderLayout.PlayerIndexOffset] = (byte)model.PlayerIndex;
            var difficultyIsKnown = bytes[HeaderLayout.DifficultyOffset] <= Difficulty.Hard.Code;
            if (difficultyIsKnown || model.Difficulty != Difficulty.Easy)
            {
                bytes[HeaderLayout.DifficultyOffset] = model.Difficulty.Code;
            }

            var slot = bytes.AsSpan(HeaderLayout.SlotNameOffset, HeaderLayout.SlotNameLength);
            if (ZeroTerminatedText.Read(slot) != model.SlotName)
            {
                // A name the field already holds is left as it is, also one that fills it to the last byte; only a new one has to fit.
                RangeGuard.ThrowIfOutOfRange(model.SlotName.Length, 0, Constants.Header.MaxSlotNameLength, nameof(model));
                ZeroTerminatedText.Write(slot, model.SlotName);
            }

            return chunk.WithBytes(bytes);
        }
    }
}
