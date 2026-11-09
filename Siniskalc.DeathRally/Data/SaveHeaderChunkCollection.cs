namespace Siniskalc.DeathRally.Data
{
    using System.Collections.Generic;
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// The header of a savegame: a collection of one chunk, so it is edited like every other record.
    /// </summary>
    public sealed class SaveHeaderChunkCollection : ModelChunkCollection<SaveHeaderChunk, SaveHeaderModel, IDeserializer<SaveHeaderChunk, SaveHeaderModel>, ISerializer<SaveHeaderChunk, SaveHeaderModel>>
    {
        private readonly IDiffer<SaveHeaderModel> differ;

        /// <summary>
        /// Initializes a new instance of the <see cref="SaveHeaderChunkCollection"/> class.
        /// </summary>
        /// <param name="header">The header chunk.</param>
        /// <param name="deserializer">Reads the header.</param>
        /// <param name="serializer">Writes the header.</param>
        /// <param name="differ">Lists what an edit changed in the header.</param>
        public SaveHeaderChunkCollection(
            SaveHeaderChunk header,
            IDeserializer<SaveHeaderChunk, SaveHeaderModel> deserializer,
            ISerializer<SaveHeaderChunk, SaveHeaderModel> serializer,
            IDiffer<SaveHeaderModel> differ)
            : this([header], deserializer, serializer, differ)
        {
        }

        private SaveHeaderChunkCollection(
            IEnumerable<SaveHeaderChunk> chunks,
            IDeserializer<SaveHeaderChunk, SaveHeaderModel> deserializer,
            ISerializer<SaveHeaderChunk, SaveHeaderModel> serializer,
            IDiffer<SaveHeaderModel> differ)
            : base(chunks, deserializer, serializer, differ.Diff)
        {
            this.differ = differ;
        }

        /// <inheritdoc/>
        public override SaveHeaderChunkCollection WithChunk(int index, SaveHeaderChunk chunk) =>
            new(this.Replace(index, chunk), this.Deserializer, this.Serializer, this.differ);
    }
}
