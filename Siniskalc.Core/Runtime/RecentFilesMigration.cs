namespace Siniskalc.Core.Runtime
{
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Moves the single list of recent files that older versions kept (<see cref="UserSettings.RecentFiles"/>) to the list of each game.
    /// </summary>
    /// <remarks>
    /// A path goes to the game whose module recognises the file by its first bytes. A file that exists but that no game recognises (or that
    /// cannot be read) goes to the list of the first game, as the shell gives such a file to the editor that is shown, which is the first
    /// game's, and tells the user why it cannot be opened. A file that no longer exists cannot be recognised, and opening it would only
    /// take it off the list again, so it is dropped. The old list is emptied afterwards, so the migration runs once.
    /// </remarks>
    public class RecentFilesMigration
    {
        private static readonly ILogger<RecentFilesMigration> Logger = LogFactory.For<RecentFilesMigration>();

        private readonly ISettingsStore settings;
        private readonly IRecentFilesStore recentFiles;
        private readonly IReadOnlyList<IGameModule<object>> modules;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecentFilesMigration"/> class.
        /// </summary>
        /// <param name="settings">The store whose settings hold the old list.</param>
        /// <param name="recentFiles">The lists of the games, to put the paths in.</param>
        /// <param name="modules">The games, in the order of the menu; the first takes the files no game recognises.</param>
        public RecentFilesMigration(ISettingsStore settings, IRecentFilesStore recentFiles, IReadOnlyList<IGameModule<object>> modules)
        {
            this.settings = settings;
            this.recentFiles = recentFiles;
            this.modules = modules;
        }

        /// <summary>
        /// Moves the old list, if there is one. Does nothing when it is empty or there is no game.
        /// </summary>
        /// <exception cref="SettingsException">The settings file cannot be written.</exception>
        public void Run()
        {
            var old = this.settings.Settings.RecentFiles?.Where(p => !string.IsNullOrWhiteSpace(p)).ToList() ?? [];
            if (old.Count == 0 || this.modules.Count == 0)
            {
                return;
            }

            // The oldest first, so the most recent ends at the top of its list.
            foreach (var path in Enumerable.Reverse(old))
            {
                if (!File.Exists(path))
                {
                    Logger.LogDebug("Dropped the recent file {File}: it no longer exists", Path.GetFileName(path));
                    continue;
                }

                var game = this.modules.Recognize(path) ?? this.modules[0];
                this.recentFiles.Add(game.Id, path);
            }

            this.settings.Settings.RecentFiles = [];
            this.settings.Save();
            Logger.LogInformation("Moved {Count} recent files to the list of each game", old.Count);
        }
    }
}
