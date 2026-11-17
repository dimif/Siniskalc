namespace Siniskalc.DeathRally.Views
{
    using System.Windows.Controls;
    using Siniskalc.DeathRally.ViewModels;

    /// <summary>
    /// The page of one driver. All behaviour is in <see cref="DriverViewModel"/>; the page only binds to it.
    /// </summary>
    public partial class DriverPage : Page
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DriverPage"/> class.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        public DriverPage(DriverViewModel viewModel)
        {
            this.InitializeComponent();
            this.DataContext = viewModel;

            // The bytes are listened to only while the page is shown: a page that is kept for later, or that the editor made anew
            // (the player's record moved), then holds nothing of the history.
            this.Loaded += (_, _) => this.hexEditor.Bind(viewModel.CreateByteEditTarget());
            this.Unloaded += (_, _) => this.hexEditor.Unbind();
        }
    }
}
