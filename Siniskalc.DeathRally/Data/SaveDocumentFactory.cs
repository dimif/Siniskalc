namespace Siniskalc.DeathRally.Data
{
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// Builds the document of a savegame with the readers, writers and differs it was given.
    /// </summary>
    public sealed class SaveDocumentFactory : ISaveDocumentFactory
    {
        private readonly IDeserializer<SaveHeaderChunk, SaveHeaderModel> headerDeserializer;
        private readonly ISerializer<SaveHeaderChunk, SaveHeaderModel> headerSerializer;
        private readonly IDiffer<SaveHeaderModel> headerDiffer;
        private readonly IDeserializer<DriverChunk, DriverModel> driverDeserializer;
        private readonly ISerializer<DriverChunk, DriverModel> driverSerializer;
        private readonly IDiffer<DriverModel> driverDiffer;
        private readonly ISavefileBytesPatcher patcher;

        /// <summary>
        /// Initializes a new instance of the <see cref="SaveDocumentFactory"/> class.
        /// </summary>
        /// <param name="headerDeserializer">Reads the header.</param>
        /// <param name="headerSerializer">Writes the header.</param>
        /// <param name="headerDiffer">Lists the changes of the header.</param>
        /// <param name="driverDeserializer">Reads a driver.</param>
        /// <param name="driverSerializer">Writes a driver.</param>
        /// <param name="driverDiffer">Lists the changes of a driver.</param>
        /// <param name="patcher">Writes the chunks back into the bytes of the savegame.</param>
        public SaveDocumentFactory(
            IDeserializer<SaveHeaderChunk, SaveHeaderModel> headerDeserializer,
            ISerializer<SaveHeaderChunk, SaveHeaderModel> headerSerializer,
            IDiffer<SaveHeaderModel> headerDiffer,
            IDeserializer<DriverChunk, DriverModel> driverDeserializer,
            ISerializer<DriverChunk, DriverModel> driverSerializer,
            IDiffer<DriverModel> driverDiffer,
            ISavefileBytesPatcher patcher)
        {
            this.headerDeserializer = headerDeserializer;
            this.headerSerializer = headerSerializer;
            this.headerDiffer = headerDiffer;
            this.driverDeserializer = driverDeserializer;
            this.driverSerializer = driverSerializer;
            this.driverDiffer = driverDiffer;
            this.patcher = patcher;
        }

        /// <inheritdoc/>
        public SaveDocument Create(byte[] bytes, SaveLayout layout) =>
            DeathRallySaveDocuments.Create(
                bytes,
                new SaveHeaderChunkCollection(layout.Header, this.headerDeserializer, this.headerSerializer, this.headerDiffer),
                new DriverChunkCollection(layout.Drivers, this.driverDeserializer, this.driverSerializer, this.driverDiffer),
                this.patcher);
    }
}
