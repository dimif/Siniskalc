using Siniskalc.Homm3.Entities;
namespace Siniskalc.Homm3.Tests
{
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Media;
    using Siniskalc.Wpf.Views;

    /// <summary>
    /// Lets a test reach into the window of the shell, which shows the HoMM3 editor through a data template.
    /// </summary>
    internal static class ShellWindowExtensions
    {
        /// <summary>
        /// Returns the frame that shows the pages of the HoMM3 editor, which is in the view the shell makes for the editor.
        /// </summary>
        public static Frame HeroFrame(this Window window)
        {
            window.UpdateLayout();
            var view = VisualTree.Find<NavigationEditorView>(window) ?? throw new AssertionException("The window shows no editor with a navigation tree.");
            return (Frame)view.FindName("pageFrame");
        }
    }
}
