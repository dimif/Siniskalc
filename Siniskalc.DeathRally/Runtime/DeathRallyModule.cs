namespace Siniskalc.DeathRally.Runtime
{
    using System;
    using System.IO;
    using Siniskalc.Core.Runtime;
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.ViewModels;

    /// <summary>
    /// Death Rally (1996) as a game of the application: its savegames are the eight files <c>DR.SG0</c> to <c>DR.SG7</c> beside the game,
    /// each of 2179 bytes under a cipher (the shareware release has <c>DR.SW0</c> to <c>DR.SW7</c>, of 2195 bytes under a cipher of its
    /// own), and its editor is a <see cref="DeathRallyEditorViewModel"/>.
    /// </summary>
    public sealed class DeathRallyModule : IGameModule<DeathRallyEditorViewModel>
    {
        private const string SavegameStem = "DR";
        private const string ExtensionStart = ".SG";
        private const string SharewareExtensionStart = ".SW";
        private const int SlotCount = 8;

        private readonly ISaveLayoutLocator locator;
        private readonly Func<DeathRallyEditorViewModel> createEditor;
        private readonly DriverTextProvider text;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeathRallyModule"/> class.
        /// </summary>
        /// <param name="locator">Tells whether the bytes of a file, without the cipher, are a savegame of the game.</param>
        /// <param name="createEditor">Makes an editor with nothing loaded (the composition root builds its collaborators).</param>
        public DeathRallyModule(ISaveLayoutLocator locator, Func<DeathRallyEditorViewModel> createEditor, DriverTextProvider text)
        {
            this.text = text;
            this.locator = locator;
            this.createEditor = createEditor;
        }

        /// <inheritdoc/>
        public string Id => "deathrally";

        /// <inheritdoc/>
        public string Name => "Death Rally";

        /// <inheritdoc/>
        public string ShortName => "Death Rally";

        /// <inheritdoc/>
        public GameAbout About { get; } = new(
            ["Death Rally is a trademark of Remedy Entertainment. This project is not affiliated with or endorsed by Remedy Entertainment or Apogee."]);

        /// <inheritdoc/>
        public string OpenPattern => "*.SG?;*.SW?";

        /// <inheritdoc/>
        public string SavePattern => "*.SG?;*.SW?";

        /// <summary>
        /// Gets one byte more than a savegame has, so a longer file is told apart from a savegame.
        /// </summary>
        public int HeadLength => Constants.SharewareSaveLength + 1;

        /// <summary>
        /// A savegame of Death Rally has no signature: it is a file of exactly 2179 bytes (2195 for the shareware release) that, without
        /// its cipher, holds the twenty characters once each and known cars.
        /// </summary>
        /// <param name="filePath">The path of the file.</param>
        /// <param name="head">The first bytes of the file, at most <see cref="HeadLength"/>.</param>
        /// <returns>Whether the file is a savegame of Death Rally.</returns>
        public bool IsOwnSavefile(string filePath, ReadOnlySpan<byte> head) =>
            head.Length is Constants.SaveLength or Constants.SharewareSaveLength && this.locator.Locate(DeathRallyCipher.Decrypt(head)) != null;

        /// <inheritdoc/>
        public DeathRallyEditorViewModel CreateEditor() => this.createEditor();

        /// <summary>
        /// Death Rally only reads the files <c>DR.SG0</c> to <c>DR.SG7</c> (the last is the quick save), and the shareware release the files
        /// <c>DR.SW0</c> to <c>DR.SW7</c>; a savegame under another name is not in its list.
        /// </summary>
        /// <param name="fileName">The name of the file.</param>
        /// <returns>A message that says why the name is not accepted, or <see langword="null"/> when it is.</returns>
        public string? ValidateSavegameName(string fileName)
        {
            var stem = Path.GetFileNameWithoutExtension(fileName);
            var extension = Path.GetExtension(fileName);
            var isSlot = stem.Equals(SavegameStem, StringComparison.OrdinalIgnoreCase)
                && extension.Length == ExtensionStart.Length + 1
                && (extension.StartsWith(ExtensionStart, StringComparison.OrdinalIgnoreCase) || extension.StartsWith(SharewareExtensionStart, StringComparison.OrdinalIgnoreCase))
                && extension[^1] >= '0'
                && extension[^1] < '0' + SlotCount;
            return isSlot
                ? null
                : this.text.SavegameNameProblem(
                    Path.GetFileName(fileName),
                    $"{SavegameStem}{ExtensionStart}0",
                    $"{SavegameStem}{ExtensionStart}{SlotCount - 1}",
                    $"{SavegameStem}{SharewareExtensionStart}0",
                    $"{SavegameStem}{SharewareExtensionStart}{SlotCount - 1}");
        }
    }
}
