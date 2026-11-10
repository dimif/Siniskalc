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
            this.hexEditor.Bind(viewModel.CreateByteEditTarget());
        }
    }
}
