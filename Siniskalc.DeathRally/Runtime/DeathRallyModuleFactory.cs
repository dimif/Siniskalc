namespace Siniskalc.DeathRally.Runtime
{
    using Siniskalc.Core.Data;
    using Siniskalc.Core.Runtime;
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.Models;
    using Siniskalc.DeathRally.ViewModels;

    /// <summary>
    /// Builds the components of Death Rally, once, and the module that holds them.
    /// </summary>
    public sealed class DeathRallyModuleFactory
    {
        private readonly DriverTextProvider text = new();
        private readonly ByteEditTargetFactory byteEditTargets = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeathRallyModuleFactory"/> class.
        /// </summary>
        /// <param name="backup">Keeps a copy of a savefile before it is replaced.</param>
        /// <param name="bytesPatcher">Applies the edits of a document to the bytes of a savefile.</param>
        public DeathRallyModuleFactory(IFileBackupServiceProvider backup, ISavefileBytesPatcher bytesPatcher)
        {
            var locator = new SaveLayoutLocator();
            var documents = new SaveDocumentFactory(
                new RecordKit<SaveHeaderChunk, SaveHeaderModel>(new SaveHeaderDeserializer(), new SafeSaveHeaderSerializer(), new SaveHeaderDiffer()),
                new RecordKit<DriverChunk, DriverModel>(new DriverDeserializer(), new SafeDriverSerializer(), new DriverDiffer()),
                bytesPatcher);
            this.GameService = new SavegameService<Game>(new SavegameParser(locator, documents), new DeathRallyCodec(new RawSavefileCodec()), backup);
            this.SaveRegionProvider = new SaveRegionProvider();
            this.Module = new DeathRallyModule(locator, this.CreateEditor, this.text);
        }

        /// <summary>
        /// Gets the game module of Death Rally.
        /// </summary>
        public IGameModule<DeathRallyEditorViewModel> Module { get; }

        /// <summary>
        /// Gets the service that opens, edits and saves a savegame.
        /// </summary>
        public ISavegameService<Game> GameService { get; }

        /// <summary>
        /// Gets what lists the regions of a savegame for the hex editor.
        /// </summary>
        public ISaveRegionProvider SaveRegionProvider { get; }

        /// <summary>
        /// Makes the editor of Death Rally, with nothing loaded.
        /// </summary>
        /// <returns>The view model of the editor.</returns>
        public DeathRallyEditorViewModel CreateEditor() => new(this.GameService, this.SaveRegionProvider, new NavigationBuilder(this.text), this.text, this.byteEditTargets);
    }
}
