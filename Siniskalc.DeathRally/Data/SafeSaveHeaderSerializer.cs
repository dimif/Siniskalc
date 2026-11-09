namespace Siniskalc.DeathRally.Data
{
    using System;
    using Siniskalc.Core;
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// Writes a <see cref="SaveHeaderModel"/> into a <see cref="SaveHeaderChunk"/>. The seed, the constant byte and the byte of unknown use are left as they are,
    /// and so is a slot name that the model still holds as it was read.
    /// </summary>
    public sealed class SafeSaveHeaderSerializer : ISerializer<SaveHeaderChunk, SaveHeaderModel>
    {
        /// <inheritdoc/>
        public SaveHeaderChunk Serialize(SaveHeaderChunk chunk, SaveHeaderModel model)
        {
            RangeGuard.ThrowIfOutOfRange(model.PlayerIndex, 0, Constants.DriverCount - 1, nameof(model));
            RangeGuard.ThrowIfOutOfRange(model.SlotName.Length, 0, Constants.Header.MaxSlotNameLength, nameof(model));
            var bytes = chunk.ToArray();
            bytes[HeaderLayout.PlayerIndexOffset] = (byte)model.PlayerIndex;
            var slot = bytes.AsSpan(HeaderLayout.SlotNameOffset, HeaderLayout.SlotNameLength);
            if (NameField.Read(slot) != model.SlotName)
            {
                NameField.Write(slot, model.SlotName);
            }

            return chunk.WithBytes(bytes);
        }
    }
}
