namespace Siniskalc.DeathRally.Runtime
{
    using Microsoft.Extensions.Logging;
    using Siniskalc.Core.Data;
    using Siniskalc.Core.Runtime;
    using Siniskalc.DeathRally.Data;

    /// <summary>
    /// Turns the plain bytes of a Death Rally savegame into a <see cref="Game"/>.
    /// </summary>
    public sealed class SavegameParser : ISavegameParser<Game>
    {
        private static readonly ILogger<SavegameParser> Logger = LogFactory.For<SavegameParser>();

        private readonly ISaveLayoutLocator locator;
        private readonly ISaveDocumentFactory documentFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SavegameParser"/> class.
        /// </summary>
        /// <param name="locator">Recognises the savegame and splits it.</param>
        /// <param name="documentFactory">Builds the document.</param>
        public SavegameParser(ISaveLayoutLocator locator, ISaveDocumentFactory documentFactory)
        {
            this.locator = locator;
            this.documentFactory = documentFactory;
        }

        /// <inheritdoc/>
        public Game Parse(byte[] bytes, string? file, string? name = null)
        {
            var layout = this.locator.Locate(bytes)
                ?? throw new UnsupportedSavefileException("This is not a Death Rally savegame, or it is damaged.");
            var game = new Game(file, bytes, new SaveDocumentHistory(this.documentFactory.Create(bytes, layout)), name);
            Logger.LogInformation("Opened {File} as a Death Rally savegame: the player is driver {Player}", LogPaths.Label(file, name), game.PlayerIndex);
            return game;
        }
    }
}
