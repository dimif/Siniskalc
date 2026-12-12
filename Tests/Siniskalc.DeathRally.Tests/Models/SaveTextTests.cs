namespace Siniskalc.DeathRally.Tests.Models
{
    using Siniskalc.DeathRally.Models;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class SaveTextTests
    {
        [Test]
        public void CharactersTheGameCannotShowAreLeftOut()
        {
            Assert.That(SaveText.Clean("Méx\tico~", 11), Is.EqualTo("Mxico~"));
        }

        [Test]
        public void ATextLongerThanTheFieldIsCutToItsLength()
        {
            Assert.That(SaveText.Clean("Farmer Ted Junior", 11), Is.EqualTo("Farmer Ted "));
        }

        [Test]
        public void NoTextIsTheEmptyText()
        {
            Assert.That(SaveText.Clean(null, 11), Is.Empty);
        }
    }
}
