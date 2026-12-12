namespace Siniskalc.Wpf.ViewModels
{
    using System.Collections.Generic;
    using System.ComponentModel;
    using Siniskalc.Core.Runtime;

    /// <summary>
    /// An <see cref="IGameEditor"/> that tells the window when something it shows has changed: what the shell binds to.
    /// </summary>
    public interface IObservableGameEditor : IGameEditor, INotifyPropertyChanged
    {
        /// <summary>
        /// Gets the catalogs of the game of this editor, in the order of the View menu; none when the game has nothing to list. A catalog
        /// is made for the game that is open, so <see cref="EditorCatalog.Create"/> throws <see cref="System.InvalidOperationException"/>
        /// when none is.
        /// </summary>
        IReadOnlyList<EditorCatalog> Catalogs { get; }
    }
}
