namespace Siniskalc.DeathRally.Tests
{
    /// <summary>
    /// Makes the application the windows need: one, with the styles of the shell and of the game merged in, as the exe does.
    /// </summary>
    internal static class TestApplication
    {
        public static void Ensure() => WpfTestApplication.Ensure("pack://application:,,,/Siniskalc.DeathRally;component/Views/Generic.xaml");
    }
}
