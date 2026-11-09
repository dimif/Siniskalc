namespace Siniskalc.Core.Runtime
{
    using System;
    using System.Collections.Generic;

    /// <summary>The most-recently-used lists of savegame paths, one per game, each keyed by the id of the game (<c>IGameModule.Id</c>).</summary>
    public interface IRecentFilesStore
    {
        /// <summary>Raised after a list changed.</summary>
        event EventHandler? Changed;

        /// <summary>Returns the paths of one game, the most recent first (at most <see cref="CoreConstants.RecentFiles.MaxEntriesPerGame"/>).</summary>
        /// <param name="gameId">The id of the game.</param>
        /// <returns>The paths; empty for a game that has none.</returns>
        IReadOnlyList<string> GetEntries(string gameId);

        /// <summary>
        /// Puts <paramref name="path"/> at the top of the list of a game, taking it from where it was, also when it was in the list of another game
        /// (a file is a savegame of one game). Blank paths are ignored.
        /// </summary>
        /// <param name="gameId">The id of the game that opened the file.</param>
        /// <param name="path">The path of a savegame.</param>
        void Add(string gameId, string path);

        /// <summary>Takes <paramref name="path"/> out of every list it is in.</summary>
        /// <param name="path">The path of a savegame.</param>
        void Remove(string path);

        /// <summary>Empties the list of one game.</summary>
        /// <param name="gameId">The id of the game.</param>
        void Clear(string gameId);

        /// <summary>Empties the list of every game.</summary>
        void ClearAll();
    }
}
