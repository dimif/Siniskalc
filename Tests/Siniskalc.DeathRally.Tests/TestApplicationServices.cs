namespace Siniskalc.DeathRally.Tests
{
    using Siniskalc.Core.Data;
    using Siniskalc.Core.Runtime;
    using Siniskalc.DeathRally.Runtime;
    using Siniskalc.DeathRally.ViewModels;
    using Siniskalc.Wpf.ViewModels;

    /// <summary>
    /// What the application hands a Death Rally editor and its window, built from the module factory of the game and the shared components
    /// of Siniskalc.Core, with the settings in a file of the test. It knows no other game.
    /// </summary>
    internal sealed class TestApplicationServices
    {
        private const string ApplicationName = "Siniskalc";

        private readonly DeathRallyModuleFactory factory;

        public TestApplicationServices(string settingsPath)
        {
            this.Settings = new SettingsStore(settingsPath);
            this.RecentFiles = new RecentFilesStore(this.Settings);
            this.factory = new DeathRallyModuleFactory(
                new FileBackupServiceProvider(this.Settings, new NumberedSavefileBackupService(), new DisabledFileBackupService()),
                new SavefileBytesPatcher());
        }

        public SettingsStore Settings { get; }

        public RecentFilesStore RecentFiles { get; }

        public AboutInfo About { get; } = new(ApplicationName, "test", "A savegame editor.", "https://example.invalid", "https://example.invalid", "MIT", []);

        public HelpLinks Help { get; } = new("https://example.invalid", "https://example.invalid");

        public IGameModule<DeathRallyEditorViewModel> Module => this.factory.Module;

        public DeathRallyEditorViewModel CreateEditor() => this.factory.CreateEditor();

        /// <summary>
        /// Makes a shell with the Death Rally module only.
        /// </summary>
        /// <returns>The shell.</returns>
        public ShellViewModel CreateShell() => new([this.Module], this.Settings, ApplicationName);
    }
}
