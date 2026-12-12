namespace Siniskalc.DeathRally.Data
{
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// Builds the document of a savegame with the readers, writers and differs it was given.
    /// </summary>
    public sealed class SaveDocumentFactory : ISaveDocumentFactory
    {
        private readonly RecordKit<SaveHeaderChunk, SaveHeaderModel> header;
        private readonly RecordKit<DriverChunk, DriverModel> driver;
        private readonly ISavefileBytesPatcher patcher;

        /// <summary>
        /// Initializes a new instance of the <see cref="SaveDocumentFactory"/> class.
        /// </summary>
        /// <param name="header">What reads, writes and compares the header.</param>
        /// <param name="driver">What reads, writes and compares a driver.</param>
        /// <param name="patcher">Writes the chunks back into the bytes of the savegame.</param>
        public SaveDocumentFactory(RecordKit<SaveHeaderChunk, SaveHeaderModel> header, RecordKit<DriverChunk, DriverModel> driver, ISavefileBytesPatcher patcher)
        {
            this.header = header;
            this.driver = driver;
            this.patcher = patcher;
        }

        /// <inheritdoc/>
        public SaveDocument Create(byte[] bytes, SaveLayout layout) =>
            DeathRallySaveDocuments.Create(
                bytes,
                new RecordChunkCollection<SaveHeaderChunk, SaveHeaderModel>([layout.Header], this.header),
                new RecordChunkCollection<DriverChunk, DriverModel>(layout.Drivers, this.driver),
                this.patcher);
    }
}
