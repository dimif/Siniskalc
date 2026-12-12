namespace Siniskalc.Wpf.ViewModels
{
    using System.Collections.ObjectModel;
    using System.ComponentModel;

    /// <summary>
    /// What the view of an editor with a navigation tree and a page frame needs of the editor.
    /// </summary>
    public interface INavigationEditor : INotifyPropertyChanged
    {
        /// <summary>
        /// Gets the top level nodes of the navigation tree.
        /// </summary>
        ObservableCollection<NavNodeViewModel> NavigationNodes { get; }

        /// <summary>
        /// Gets or sets the text the navigation tree is filtered by.
        /// </summary>
        string NavigationFilter { get; set; }

        /// <summary>
        /// Gets what the search box of the tree shows while it is empty: what the game lets the user search for.
        /// </summary>
        string NavigationSearchPlaceholder { get; }

        /// <summary>
        /// Gets the tool tip of the search box of the tree.
        /// </summary>
        string NavigationSearchHint { get; }

        /// <summary>
        /// Gets a value indicating whether a savegame is open.
        /// </summary>
        bool IsGameLoaded { get; }

        /// <summary>
        /// Gets what the editor shows, or nothing while no savegame is loaded.
        /// </summary>
        object? CurrentPage { get; }
    }
}
