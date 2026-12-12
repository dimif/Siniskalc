namespace Siniskalc.Heroes.Wpf.Tests
{
    using System.Windows;

    /// <summary>
    /// Makes the application the controls need: one, with the styles of the pages merged in, the way a game's <c>Generic.xaml</c> does it.
    /// </summary>
    internal static class WpfTestApplication
    {
        private static readonly Uri PageStyles = new("pack://application:,,,/Siniskalc.Heroes.Wpf;component/Styles/PageStyles.xaml");

        public static void Ensure()
        {
            var application = Application.Current ?? new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            if (!application.Resources.MergedDictionaries.Any(d => d.Source == PageStyles))
            {
                application.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = PageStyles });
            }
        }
    }
}
