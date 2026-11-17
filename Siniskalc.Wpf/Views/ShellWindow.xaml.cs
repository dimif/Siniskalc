namespace Siniskalc.Wpf.Views
{
    using System;
    using System.ComponentModel;
    using System.IO;
    using System.Linq;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Input;
    using Siniskalc.Core.Runtime;
    using Siniskalc.Wpf.ViewModels;

    /// <summary>
    /// The window of the application: the menus, the toolbar and the panel of pending changes around the editor of the
    /// game that is open. It knows no game; the editor is shown through the data template of its type.
    /// </summary>
    public partial class ShellWindow : Window
    {
        private readonly IUrlLauncher urlLauncher;
        private readonly AboutInfo about;
        private readonly HelpLinks help;
        private readonly IMessageService messages;
        private readonly SavegameFileCommands files;
        private readonly Func<LoggingSettingsViewModel>? loggingSettings;

        /// <summary>
        /// Initializes a new instance of the <see cref="ShellWindow"/> class.
        /// </summary>
        /// <param name="recentMenu">The menu of the recent files.</param>
        /// <param name="urlLauncher">Opens web addresses and folders.</param>
        /// <param name="about">What the About window shows.</param>
        /// <param name="help">The links of the Help menu.</param>
        /// <param name="messages">Shows messages to the user.</param>
        /// <param name="files">The commands to open and save a savegame.</param>
        /// <param name="loggingSettings">Makes the page of the logging settings, or <see langword="null"/> when the window has none.</param>
        public ShellWindow(RecentFilesMenuViewModel recentMenu, IUrlLauncher urlLauncher, AboutInfo about, HelpLinks help, IMessageService messages, SavegameFileCommands files, Func<LoggingSettingsViewModel>? loggingSettings = null)
        {
            this.loggingSettings = loggingSettings;
            this.messages = messages;
            this.files = files;
            this.urlLauncher = urlLauncher;
            this.about = about;
            this.help = help;
            this.InitializeComponent();
            this.recentMenuItem.DataContext = recentMenu;
            this.showLogsMenuItem.Visibility = help.LogFolder is null ? Visibility.Collapsed : Visibility.Visible;
            recentMenu.OpenRequested += path =>
            {
                this.WithViewModel(shell => this.files.OpenRecent(shell, path));
                this.RequeryCommands();
            };
            HexEditor.SetExportFailedHandler(this, ex => this.files.ReportError("Export bytes", "export the bytes", ex));
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        private ShellViewModel? ViewModel => this.DataContext as ShellViewModel;

        private bool IsGameLoaded => this.ViewModel?.IsGameLoaded ?? false;

        /// <inheritdoc/>
        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            if (!e.Cancel && this.ViewModel is { } viewModel)
            {
                e.Cancel = !this.files.ConfirmClose(viewModel);
            }
        }

        private void ClosePendingChangesClick(object sender, RoutedEventArgs e)
        {
            if (this.ViewModel != null)
            {
                this.ViewModel.IsPendingChangesOpen = false;
            }
        }

        private void AlwaysCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void GameLoadedCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = this.IsGameLoaded;
        }

        private void OpenCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            this.WithViewModel(this.files.Open);
            this.RequeryCommands();
        }

        private void SaveCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            this.WithViewModel(this.files.Save);
            this.RequeryCommands();
        }

        private void SaveAsCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            this.WithViewModel(this.files.SaveAs);
            this.RequeryCommands();
        }

        private void UndoCmdCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = this.ViewModel?.CanUndo ?? false;
        }

        private void UndoCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            this.ViewModel?.Undo();
        }

        private void RedoCmdCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = this.ViewModel?.CanRedo ?? false;
        }

        private void RedoCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            this.ViewModel?.Redo();
        }

        private void ReloadCmdCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = this.ViewModel?.CanReload ?? false;
        }

        private void ReloadCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            this.WithViewModel(this.files.Reload);
        }

        private void GoToSaveFileFolderCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (this.ViewModel?.File is { } file && Path.GetDirectoryName(Path.GetFullPath(file)) is { Length: > 0 } folder && !this.urlLauncher.TryOpenFolder(folder))
            {
                this.messages.ShowInformation("Go to save file folder", $"Could not open the folder of the savegame. It is at:\n{folder}");
            }
        }

        private async void DumpToFileCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (this.ViewModel is { } viewModel)
            {
                await this.files.ExportBytesAsync(viewModel);
                this.RequeryCommands();
            }
        }

        private void ViewSaveHexCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (this.ViewModel is not { IsGameLoaded: true } viewModel)
            {
                return;
            }

            var dump = viewModel.CreateSaveHexDump;
            this.files.Run(() => new SaveHexWindow(dump) { Owner = this }.Show(), "View save hex", "show the savefile bytes");
        }

        // The catalogs are those of the game that is shown, which changes with the file that is opened: they are listed anew each time
        // the menu opens, after the entries the menu always has.
        private void ViewMenuOpened(object sender, RoutedEventArgs e)
        {
            if (!ReferenceEquals(e.OriginalSource, this.viewMenu))
            {
                return;
            }

            foreach (var old in this.viewMenu.Items.OfType<MenuItem>().Where(item => item.Tag is EditorCatalog).ToList())
            {
                this.viewMenu.Items.Remove(old);
            }

            foreach (var catalog in this.ViewModel?.Catalogs ?? [])
            {
                // The alignments are set here because the default ones are bound to the menu the entry is in, and that binding fails,
                // with an error in the trace, once the entry is taken out of the menu again.
                var item = new MenuItem
                {
                    Header = $"View {catalog.Name}...",
                    Tag = catalog,
                    IsEnabled = this.IsGameLoaded,
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    VerticalContentAlignment = VerticalAlignment.Center,
                };
                item.Click += (_, _) => this.ShowCatalog(catalog);
                this.viewMenu.Items.Add(item);
            }
        }

        private void ShowCatalog(EditorCatalog catalog)
        {
            if (!this.IsGameLoaded)
            {
                return;
            }

            this.files.Run(() => new CatalogWindow($"View {catalog.Name}", catalog.Create()) { Owner = this }.Show(), $"View {catalog.Name}", $"show the {catalog.Name.ToLowerInvariant()}");
        }

        private void LoadFromDumpCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            this.WithViewModel(this.files.LoadBytes);
            this.RequeryCommands();
        }

        private void HelpCmdExecuted(object sender, ExecutedRoutedEventArgs e) => this.OpenInBrowser(this.help.UserGuideUrl);

        private void OpenIssuesCmdExecuted(object sender, ExecutedRoutedEventArgs e) => this.OpenInBrowser(this.help.IssuesUrl);

        private void EditSettingsCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (this.ViewModel is { } shell && new SettingsWindow(new SettingsViewModel(shell, this.loggingSettings?.Invoke())) { Owner = this }.ShowDialog() == true)
            {
                this.messages.ShowInformation("Settings", this.loggingSettings is null ? "Settings saved." : "Settings saved. The logging choices apply the next time the editor starts.");
                this.RequeryCommands();
            }
        }

        private void ShowLogsCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (this.help.LogFolder is { } folder && !this.urlLauncher.TryOpenFolder(folder))
            {
                this.messages.ShowInformation("Help", $"Could not open the folder of the logs. It is at:\n{folder}");
            }
        }

        private void AboutCmdExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            new AboutWindow(new AboutViewModel(this.about, this.urlLauncher, this.ViewModel?.Modules ?? [])) { Owner = this }.ShowDialog();
        }

        private T? WithViewModel<T>(Func<ShellViewModel, T> action)
        {
            return this.ViewModel is { } viewModel ? action(viewModel) : default;
        }

        private void RequeryCommands()
        {
            CommandManager.InvalidateRequerySuggested();
        }

        private void OpenInBrowser(string url)
        {
            if (!this.urlLauncher.TryOpen(url))
            {
                this.messages.ShowInformation("Help", $"Could not open the browser. The page is at:\n{url}");
            }
        }

        private void Exit(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
