namespace Siniskalc.Wpf.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using Siniskalc.Core.Runtime;

    /// <summary>
    /// The lines of the recent files menu, kept up to date with the lists of recent files: for each game the application has a header, its
    /// files (or a note that there are none) and a command that clears its list, and at the end a command that clears every list.
    /// Picking a file raises <see cref="OpenRequested"/>: what opening means is up to whoever listens.
    /// </summary>
    public sealed class RecentFilesMenuViewModel : IDisposable
    {
        private readonly IRecentFilesStore store;
        private readonly IReadOnlyList<IGameModule<object>> modules;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecentFilesMenuViewModel"/> class.
        /// </summary>
        /// <param name="store">Where the lists of recent files are kept; the menu follows its changes.</param>
        /// <param name="modules">The games that have a group in the menu, in the order of the groups.</param>
        public RecentFilesMenuViewModel(IRecentFilesStore store, IReadOnlyList<IGameModule<object>> modules)
        {
            this.store = store;
            this.modules = modules;
            this.store.Changed += this.OnStoreChanged;
            this.Rebuild();
        }

        /// <summary>
        /// Raised with the path of the file the user picked.
        /// </summary>
        public event Action<string>? OpenRequested;

        /// <summary>
        /// Gets the lines of the menu, a group per game with the newest file first, then a separator and the command that clears every list.
        /// </summary>
        public ObservableCollection<RecentMenuItemViewModel> Items { get; } = new();

        /// <inheritdoc/>
        public void Dispose() => this.store.Changed -= this.OnStoreChanged;

        private void OnStoreChanged(object? sender, EventArgs e) => this.Rebuild();

        private void Rebuild()
        {
            this.Items.Clear();
            var any = false;
            foreach (var module in this.modules)
            {
                var gameId = module.Id;
                var entries = this.store.GetEntries(gameId);
                any |= entries.Count > 0;
                this.Items.Add(new RecentMenuItemViewModel(RecentMenuItemKind.Header, module.ShortName));
                if (entries.Count == 0)
                {
                    this.Items.Add(new RecentMenuItemViewModel(RecentMenuItemKind.Empty, "(empty)"));
                }

                var number = 1;
                foreach (var path in entries)
                {
                    // A menu takes the character after an underscore as the access key, so the underscores of a path are doubled.
                    var picked = path;
                    this.Items.Add(new RecentMenuItemViewModel(
                        RecentMenuItemKind.File,
                        $"_{number++} {path.Replace("_", "__")}",
                        path,
                        new DelegateCommand(_ => this.OpenRequested?.Invoke(picked))));
                }

                this.Items.Add(new RecentMenuItemViewModel(
                    RecentMenuItemKind.Clear,
                    "_Clear list",
                    command: new DelegateCommand(_ => this.store.Clear(gameId)),
                    isEnabled: entries.Count > 0));
                this.Items.Add(new RecentMenuItemViewModel(RecentMenuItemKind.Separator, string.Empty));
            }

            this.Items.Add(new RecentMenuItemViewModel(RecentMenuItemKind.ClearAll, "Clear _all", command: new DelegateCommand(_ => this.store.ClearAll()), isEnabled: any));
        }
    }
}
