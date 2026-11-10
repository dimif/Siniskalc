namespace Siniskalc.DeathRally.Tests.Entities
{
    using Siniskalc.DeathRally.Entities;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class DifficultyTests
    {
        [Test]
        public void EasyMediumAndHardHaveTheCodes0To2()
        {
            Assert.That(Difficulty.All.Select(d => (d.Name, (int)d.Code)), Is.EqualTo(new[] { ("Easy", 0), ("Medium", 1), ("Hard", 2) }));
        }

        [Test]
        public void EveryDifficultyIsFoundByItsCodeAndACodeBeyondTheLastFindsNothing()
        {
            Assert.Multiple(() =>
            {
                Assert.That(Difficulty.All.Select(d => Difficulty.Find(d.Code)), Is.EqualTo(Difficulty.All));
                Assert.That(Difficulty.Find(3), Is.Null);
            });
        }

        [Test]
        public void EveryDifficultyHasTheWordsTheGameShowsForIt()
        {
            Assert.That(Difficulty.All.Select(d => d.Title), Is.EqualTo(new[] { "Speed makes me dizzy", "I live to ride", "Petrol in my veins" }));
        }
    }
}
