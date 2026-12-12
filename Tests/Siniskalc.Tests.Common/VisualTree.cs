namespace Siniskalc.Tests.Common
{
    using System.Windows;
    using System.Windows.Media;
    using System.Windows.Threading;

    /// <summary>
    /// Looks at what a window shows: a test of a styled control checks the elements its templates made, not only its bindings.
    /// </summary>
    public static class VisualTree
    {
        /// <summary>
        /// Lists the elements of a type under <paramref name="root"/>, each before what it holds.
        /// </summary>
        /// <typeparam name="T">The type of the elements.</typeparam>
        /// <param name="root">Where to look; it is not listed itself.</param>
        /// <returns>The elements, in the order of the tree.</returns>
        public static IEnumerable<T> Descendants<T>(DependencyObject root)
            where T : DependencyObject
        {
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is T match)
                {
                    yield return match;
                }

                foreach (var nested in Descendants<T>(child))
                {
                    yield return nested;
                }
            }
        }

        /// <summary>
        /// Finds the first element of a type under <paramref name="root"/>.
        /// </summary>
        /// <typeparam name="T">The type of the element.</typeparam>
        /// <param name="root">Where to look.</param>
        /// <returns>The element, or <see langword="null"/> when there is none.</returns>
        public static T? Find<T>(DependencyObject root)
            where T : DependencyObject => Descendants<T>(root).FirstOrDefault();

        /// <summary>
        /// Shows an element in a window of its own, so its template and its triggers are applied; dispose the result to close the window.
        /// </summary>
        /// <param name="element">The element.</param>
        /// <returns>What closes the window when disposed.</returns>
        public static IDisposable Show(FrameworkElement element)
        {
            var window = new Window { Content = element };
            window.Show();
            window.UpdateLayout();
            return new Hosted(window);
        }

        /// <summary>
        /// Lets the dispatcher finish what it has queued (navigation, bindings, templates).
        /// </summary>
        public static void Pump() => Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);

        /// <summary>
        /// Lets a window finish what it has queued (navigation, bindings, templates) and lays it out, so the tree is what the user would see.
        /// </summary>
        /// <param name="window">The window.</param>
        public static void Settle(Window window)
        {
            Pump();
            window.UpdateLayout();
        }

        private sealed class Hosted(Window window) : IDisposable
        {
            public void Dispose() => window.Close();
        }
    }
}
