namespace Siniskalc.Wpf.ViewModels
{
    using System;

    /// <summary>
    /// A list of things of the open game that the user can look up, read only (every artifact with its byte code, say). A game offers
    /// the ones it has through <see cref="IObservableGameEditor.Catalogs"/>, and the window lists them in its View menu.
    /// </summary>
    /// <param name="Name">What the catalog lists, as the menu and the title of its window say it (<c>Artifacts</c>).</param>
    /// <param name="Create">Makes the finder of the catalog for the game that is open; its rows have no action.</param>
    public sealed record EditorCatalog(string Name, Func<AbstractFinderViewModel> Create);
}
