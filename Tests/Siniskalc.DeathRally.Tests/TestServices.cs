namespace Siniskalc.DeathRally.Tests
{
    using Moq;
    using Siniskalc.Core.Data;
    using Siniskalc.Core.Runtime;
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.Models;
    using Siniskalc.DeathRally.Runtime;

    /// <summary>
    /// Builds the real graph that loads and saves a Death Rally savegame, with the backups turned off, for the tests that read and write files.
    /// </summary>
    internal static class TestServices
    {
        /// <summary>Builds the parser of savegames.</summary>
        /// <returns>The parser.</returns>
        public static SavegameParser Parser()
        {
            var factory = new SaveDocumentFactory(
                new RecordKit<SaveHeaderChunk, SaveHeaderModel>(new SaveHeaderDeserializer(), new SafeSaveHeaderSerializer(), new SaveHeaderDiffer()),
                new RecordKit<DriverChunk, DriverModel>(new DriverDeserializer(), new SafeDriverSerializer(), new DriverDiffer()),
                new SavefileBytesPatcher());
            return new SavegameParser(new SaveLayoutLocator(), factory);
        }

        /// <summary>Builds the service that loads and saves files.</summary>
        /// <returns>The service.</returns>
        public static SavegameService<Game> Service()
        {
            var backups = new Mock<IFileBackupServiceProvider>();
            backups.Setup(provider => provider.GetService()).Returns(new DisabledFileBackupService());
            return new SavegameService<Game>(Parser(), new DeathRallyCodec(new RawSavefileCodec()), backups.Object);
        }
    }
}
