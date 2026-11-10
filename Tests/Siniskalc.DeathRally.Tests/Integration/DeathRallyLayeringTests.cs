namespace Siniskalc.DeathRally.Tests.Integration
{
    /// <summary>
    /// Tests that the tests of a game need nothing of another game, of what only the Heroes games share, or of the application that hosts them.
    /// </summary>
    [TestFixture]
    [Category(TestKinds.Integration)]
    internal sealed class DeathRallyLayeringTests
    {
        [TestCase("Siniskalc.Homm3.dll")]
        [TestCase("Siniskalc.Homm2.dll")]
        [TestCase("Siniskalc.Heroes.dll")]
        [TestCase("Siniskalc.Heroes.Wpf.dll")]
        [TestCase("Siniskalc.Tests.Homm.Common.dll")]
        [TestCase("Siniskalc.dll")]
        public void TheTestsOfTheGameDoNotLoad(string assembly) =>
            Assert.That(File.Exists(Path.Combine(AppContext.BaseDirectory, assembly)), Is.False, $"{assembly} is next to the tests of Death Rally; they must reference only Siniskalc.DeathRally.");
    }
}
