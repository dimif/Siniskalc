namespace Siniskalc.DeathRally.Tests.Entities
{
    using Siniskalc.DeathRally.Entities;

    /// <summary>
    /// Tests the colours of the cars against what the game showed for the savegames of the project's owner.
    /// </summary>
    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class CarPaintTests
    {
        [TestCase(0, "#E31414", Description = "the strip starts at red")]
        [TestCase(128, "#1CB2B2", Description = "the sky blue of a new game")]
        [TestCase(192, "#752DBE", Description = "purple")]
        [TestCase(255, "#E31418", Description = "the strip ends at red again")]
        public void ThePlayersNumberIsAPlaceOnThePaintStrip(int colour, string hex) => Assert.That(CarPaint.HexOf(colour, isPlayer: true), Is.EqualTo(hex));

        [TestCase(0, "#DBCE00")]
        [TestCase(2, "#C20C0C")]
        [TestCase(19, "#969235")]
        public void ARivalsNumberIsAPlaceInTheTableOfTheCharacters(int colour, string hex) => Assert.That(CarPaint.HexOf(colour, isPlayer: false), Is.EqualTo(hex));

        [Test]
        public void ThePaintStripHas256ColoursAndTheRivalsHaveOneForEachCharacter()
        {
            Assert.That((CarPaint.PlayerColourCount, CarPaint.RivalColourCount), Is.EqualTo((256, Constants.DriverCount)));
        }

        [Test]
        public void TheTwentyRivalsHaveTwentyDifferentColours()
        {
            Assert.That(Enumerable.Range(0, CarPaint.RivalColourCount).Select(c => CarPaint.HexOf(c, isPlayer: false)).Distinct().Count(), Is.EqualTo(20));
        }

        [TestCase(-1, true)]
        [TestCase(256, true)]
        [TestCase(-1, false)]
        [TestCase(20, false)]
        [TestCase(192, false)]
        public void ANumberThatIsInNoTableShowsTheColourOfTheUnknown(int colour, bool isPlayer) =>
            Assert.That(CarPaint.HexOf(colour, isPlayer), Is.EqualTo(CarPaint.Unknown));
    }
}
