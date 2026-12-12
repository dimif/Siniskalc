namespace Siniskalc.DeathRally.Data
{
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Models;

    /// <inheritdoc/>
    public sealed class ByteEditTargetFactory : IByteEditTargetFactory
    {
        /// <inheritdoc/>
        public IByteEditTarget ForDriver(SaveDocumentHistory history, int driverIndex)
        {
            var session = new EditSession<DriverChunk, DriverModel>(history, DeathRallyChunkKinds.Driver, driverIndex);
            return new ChunkByteEditTarget<DriverChunk, DriverModel>(session, RecordRegions.Driver, () => session.Current.Name);
        }
    }
}
