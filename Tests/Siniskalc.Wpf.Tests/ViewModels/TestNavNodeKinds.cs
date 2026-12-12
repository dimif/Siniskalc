namespace Siniskalc.Wpf.Tests.ViewModels
{
    using Siniskalc.Wpf.ViewModels;

    /// <summary>
    /// Kinds of node a game declares for its own tree, for the tests of the tree that knows no game.
    /// </summary>
    internal static class TestNavNodeKinds
    {
        public static readonly NavNodeKind Hero = new("Hero");

        public static readonly NavNodeKind Castle = new("Castle");

        public static readonly NavNodeKind Player = new("Player");

        public static readonly NavNodeKind PlayerTab = new("PlayerTab");

        public static readonly NavNodeKind Map = new("Map");
    }
}
