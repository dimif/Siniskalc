namespace Siniskalc.DeathRally.Data
{
    using System.Collections.Generic;
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// The 20 driver records of a savegame, in rank order, as chunks and as models.
    /// </summary>
    public sealed class DriverChunkCollection : ModelChunkCollection<DriverChunk, DriverModel, IDeserializer<DriverChunk, DriverModel>, ISerializer<DriverChunk, DriverModel>>
    {
        private readonly IDiffer<DriverModel> differ;

        /// <summary>
        /// Initializes a new instance of the <see cref="DriverChunkCollection"/> class.
        /// </summary>
        /// <param name="chunks">The driver records, in rank order.</param>
        /// <param name="deserializer">Reads a driver.</param>
        /// <param name="serializer">Writes a driver.</param>
        /// <param name="differ">Lists what an edit changed in a driver.</param>
        public DriverChunkCollection(
            IEnumerable<DriverChunk> chunks,
            IDeserializer<DriverChunk, DriverModel> deserializer,
            ISerializer<DriverChunk, DriverModel> serializer,
            IDiffer<DriverModel> differ)
            : base(chunks, deserializer, serializer, differ.Diff)
        {
            this.differ = differ;
        }

        /// <inheritdoc/>
        public override DriverChunkCollection WithChunk(int index, DriverChunk chunk) =>
            new(this.Replace(index, chunk), this.Deserializer, this.Serializer, this.differ);
    }
}
