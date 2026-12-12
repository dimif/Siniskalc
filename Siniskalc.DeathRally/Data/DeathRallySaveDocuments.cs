namespace Siniskalc.DeathRally.Data
{
    using System.Collections.Generic;
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// Builds the <see cref="SaveDocument"/> of a Death Rally savegame and gives typed access to its collections.
    /// </summary>
    public static class DeathRallySaveDocuments
    {
        /// <summary>Builds the document of a savegame.</summary>
        /// <param name="originalBytes">The plain bytes of the savegame.</param>
        /// <param name="header">The header: a collection of one chunk, so it is edited like every other record.</param>
        /// <param name="drivers">The 20 driver records, in rank order.</param>
        /// <param name="patcher">Writes the chunks back into the bytes.</param>
        /// <returns>The document.</returns>
        public static SaveDocument Create(byte[] originalBytes, RecordChunkCollection<SaveHeaderChunk, SaveHeaderModel> header, RecordChunkCollection<DriverChunk, DriverModel> drivers, ISavefileBytesPatcher patcher)
        {
            var collections = new Dictionary<ChunkKind, IChunkCollection>
            {
                [DeathRallyChunkKinds.Header] = header,
                [DeathRallyChunkKinds.Driver] = drivers,
            };

            return new SaveDocument(originalBytes, collections, patcher, NoDocumentReconciler.Instance);
        }

        /// <summary>Returns the header collection of a document.</summary>
        /// <param name="document">The document.</param>
        /// <returns>The header collection.</returns>
        public static RecordChunkCollection<SaveHeaderChunk, SaveHeaderModel> Header(this SaveDocument document) => (RecordChunkCollection<SaveHeaderChunk, SaveHeaderModel>)document.GetCollection(DeathRallyChunkKinds.Header);

        /// <summary>Returns the driver collection of a document.</summary>
        /// <param name="document">The document.</param>
        /// <returns>The driver collection.</returns>
        public static RecordChunkCollection<DriverChunk, DriverModel> Drivers(this SaveDocument document) => (RecordChunkCollection<DriverChunk, DriverModel>)document.GetCollection(DeathRallyChunkKinds.Driver);
    }
}
