namespace Siniskalc.Core.Runtime
{
    using System;

    /// <summary>
    /// One game the application can edit: how its savefiles are recognised and picked, and the editor that works on them.
    /// </summary>
    /// <typeparam name="TEditor">The editor of the game.</typeparam>
    public interface IGameModule<out TEditor>
    {
        /// <summary>
        /// Gets the stable identifier of the game, such as <c>homm3</c>. It keys what the settings keep per game (the recent files), so it
        /// never changes once released, and no two games share one.
        /// </summary>
        string Id { get; }

        /// <summary>
        /// Gets what the game is called, for the title of the window.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets the short name of the game, such as <c>HoMM3</c>, for the headers of the recent files menu.
        /// </summary>
        string ShortName { get; }

        /// <summary>
        /// Gets what the About window says about the game: the application lists its games there, and each links to this.
        /// </summary>
        GameAbout About { get; }

        /// <summary>
        /// Gets the file types to offer when opening a savefile of the game, as a Windows file dialog filter entry (<c>"*.GM1;*.GM2"</c>, no
        /// description).
        /// </summary>
        string OpenPattern { get; }

        /// <summary>
        /// Gets the file types to offer when saving a savefile of the game, in the same form as <see cref="OpenPattern"/>.
        /// </summary>
        string SavePattern { get; }

        /// <summary>
        /// Gets how many bytes from the start of the file <see cref="IsOwnSavefile"/> may need.
        /// </summary>
        int HeadLength { get; }

        /// <summary>
        /// Returns whether a file is a savefile of this game, from its first bytes.
        /// </summary>
        /// <param name="filePath">The path of the file; only its name and extension are looked at.</param>
        /// <param name="head">The first bytes of the file, as many as it has up to <see cref="HeadLength"/>.</param>
        /// <returns><see langword="true"/> if the file looks like a savefile of this game; otherwise <see langword="false"/>.</returns>
        bool IsOwnSavefile(string filePath, ReadOnlySpan<byte> head);

        /// <summary>
        /// Makes the editor of the game, with nothing loaded.
        /// </summary>
        /// <returns>A new editor.</returns>
        TEditor CreateEditor();

        /// <summary>
        /// Tells whether the game can list a savegame with this file name (the name with its extension, no folder): <c>null</c> when it can,
        /// else what is wrong, in a sentence for the user. Used before the game is saved to a new file: the user is told and may save under the name all the same. Any name is fine by default.
        /// </summary>
        /// <param name="fileName">The file name with its extension, without a folder.</param>
        /// <returns><see langword="null"/> if the name is fine; otherwise a sentence for the user saying what is wrong.</returns>
        string? ValidateSavegameName(string fileName) => null;
    }
}
