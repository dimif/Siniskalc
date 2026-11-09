namespace Siniskalc.DeathRally.Data
{
    using System;
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// Reads a <see cref="SaveHeaderModel"/> from a <see cref="SaveHeaderChunk"/>.
    /// </summary>
    public sealed class SaveHeaderDeserializer : IDeserializer<SaveHeaderChunk, SaveHeaderModel>
    {
        /// <inheritdoc/>
        public SaveHeaderModel Deserialize(SaveHeaderChunk chunk)
        {
            var bytes = chunk.ToArray();
            return new SaveHeaderModel(
                bytes[HeaderLayout.PlayerIndexOffset],
                NameField.Read(bytes.AsSpan(HeaderLayout.SlotNameOffset, HeaderLayout.SlotNameLength)));
        }
    }
}
