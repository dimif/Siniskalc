namespace Siniskalc.Core.Runtime
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Maintains the most-recently-used list of savegame paths of each game inside the <see cref="UserSettings"/> of a <see cref="SettingsStore"/>.
    /// </summary>
    public class RecentFilesStore : IRecentFilesStore
    {
        private static readonly ILogger<RecentFilesStore> Logger = LogFactory.For<RecentFilesStore>();

        private readonly ISettingsStore store;
        private readonly Dictionary<string, List<string>> lists;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecentFilesStore"/> class and drops blank paths and those past
        /// <see cref="CoreConstants.RecentFiles.MaxEntriesPerGame"/> from each list.
        /// </summary>
        /// <param name="store">The store whose settings hold the lists.</param>
        public RecentFilesStore(ISettingsStore store)
        {
            this.store = store;
            this.lists = store.Settings.RecentFilesByGame ??= [];
            foreach (var gameId in this.lists.Keys.ToList())
            {
                this.lists[gameId] = Trimmed((this.lists[gameId] ?? []).Where(p => !string.IsNullOrWhiteSpace(p)).ToList());
            }

            Logger.LogDebug("Loaded the recent files of {Games} games", this.lists.Count);
        }

        /// <summary>
        /// Raised after a list changed.
        /// </summary>
        public event EventHandler? Changed;

        /// <inheritdoc/>
        public IReadOnlyList<string> GetEntries(string gameId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(gameId);
            return this.lists.TryGetValue(gameId, out var list) ? list : [];
        }

        /// <inheritdoc/>
        /// <exception cref="SettingsException">The settings file cannot be written.</exception>
        public void Add(string gameId, string path)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(gameId);
            if (string.IsNullOrWhiteSpace(path))
            {
                Logger.LogTrace("Ignored a blank path");
                return;
            }

            Logger.LogDebug("Added {File} to the recent files of {Game}", Path.GetFileName(path), gameId);

            foreach (var other in this.lists.Values)
            {
                other.RemoveAll(p => SamePath(p, path));
            }

            if (!this.lists.TryGetValue(gameId, out var list))
            {
                this.lists[gameId] = list = [];
            }

            list.Insert(0, path);
            this.lists[gameId] = Trimmed(list);

            this.store.Save();
            this.Changed?.Invoke(this, EventArgs.Empty);
        }

        /// <inheritdoc/>
        /// <exception cref="SettingsException">The settings file cannot be written.</exception>
        public void Remove(string path)
        {
            var removed = this.lists.Values.Sum(list => list.RemoveAll(p => SamePath(p, path)));
            if (removed > 0)
            {
                Logger.LogDebug("Removed {File} from the recent files", Path.GetFileName(path));
                this.store.Save();
                this.Changed?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <inheritdoc/>
        /// <exception cref="SettingsException">The settings file cannot be written.</exception>
        public void Clear(string gameId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(gameId);
            if (this.lists.TryGetValue(gameId, out var list) && list.Count > 0)
            {
                Logger.LogDebug("Cleared the {Count} recent files of {Game}", list.Count, gameId);
                list.Clear();
                this.store.Save();
                this.Changed?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <inheritdoc/>
        /// <exception cref="SettingsException">The settings file cannot be written.</exception>
        public void ClearAll()
        {
            var count = this.lists.Values.Sum(list => list.Count);
            if (count > 0)
            {
                Logger.LogDebug("Cleared the {Count} recent files of every game", count);
                foreach (var list in this.lists.Values)
                {
                    list.Clear();
                }

                this.store.Save();
                this.Changed?.Invoke(this, EventArgs.Empty);
            }
        }

        private static bool SamePath(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

        private static List<string> Trimmed(List<string> list)
        {
            var keep = RangeGuard.Clamp(list.Count, 0, CoreConstants.RecentFiles.MaxEntriesPerGame);
            list.RemoveRange(keep, list.Count - keep);
            return list;
        }
    }
}
