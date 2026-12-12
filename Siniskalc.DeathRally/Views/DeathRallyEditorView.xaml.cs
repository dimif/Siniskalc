namespace Siniskalc.DeathRally.Views
{
    using System;
    using System.Windows.Controls;
    using Siniskalc.DeathRally.ViewModels;

    /// <summary>
    /// What the shell shows for the Death Rally editor: the navigation tree of the drivers, and the page of what is picked in it.
    /// </summary>
    public partial class DeathRallyEditorView : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeathRallyEditorView"/> class.
        /// </summary>
        public DeathRallyEditorView()
        {
            this.InitializeComponent();
            this.navigator.PageFactory = CreatePage;
        }

        private static Page CreatePage(object viewModel) => viewModel switch
        {
            DriverViewModel driver => new DriverPage(driver),
            OverviewViewModel overview => new OverviewPage(overview),
            _ => throw new InvalidOperationException($"No page for {viewModel.GetType().Name}."),
        };
    }
}
