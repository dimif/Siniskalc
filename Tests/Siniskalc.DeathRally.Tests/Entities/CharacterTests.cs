namespace Siniskalc.DeathRally.Tests.Entities
{
    using Siniskalc.DeathRally.Entities;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class CharacterTests
    {
        [Test]
        public void TheTwentyCharactersHaveTheCodes0To19()
        {
            Assert.That(Character.All.Select(c => (int)c.Code), Is.EqualTo(Enumerable.Range(0, Constants.DriverCount)));
        }

        [Test]
        public void EveryCharacterIsFoundByItsCodeAndACodeBeyondTheLastFindsNothing()
        {
            Assert.Multiple(() =>
            {
                Assert.That(Character.All.Select(c => Character.Find(c.Code)), Is.EqualTo(Character.All));
                Assert.That(Character.Find(Constants.DriverCount), Is.Null);
            });
        }
    }
}
