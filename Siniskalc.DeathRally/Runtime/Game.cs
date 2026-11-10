namespace Siniskalc.DeathRally.Runtime
{
    using Siniskalc.Core.Data;
    using Siniskalc.Core.Runtime;
    using Siniskalc.DeathRally.Data;

    /// <summary>
    /// An open Death Rally savegame: its plain bytes and the history of the edits made to them.
    /// </summary>
    public sealed class Game : AbstractSavegame
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Game"/> class.
        /// </summary>
        /// <param name="file">The file it was opened from, if any.</param>
        /// <param name="bytes">The plain (decrypted) bytes.</param>
        /// <param name="history">The history of the edits.</param>
        /// <param name="name">The name to show when there is no file.</param>
        public Game(string? file, byte[] bytes, SaveDocumentHistory history, string? name)
            : base(file, bytes, history, name)
        {
        }

        /// <summary>Gets "Shareware" for a savegame of the shareware release and nothing for one of the full game, which needs no name beside the game.</summary>
        public override string VersionName => this.Bytes.Length == Constants.SharewareSaveLength ? "Shareware" : string.Empty;

        /// <summary>Gets the position, in rank order, of the driver the player controls.</summary>
        public int PlayerIndex => this.History.Current.Header().GetModel(0).PlayerIndex;
    }
}
