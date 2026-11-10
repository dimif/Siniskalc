namespace Siniskalc.DeathRally.Tests.Data
{
    using Siniskalc.DeathRally.Data;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class SaveLayoutLocatorTests
    {
        private readonly SaveLayoutLocator locator = new();

        [Test]
        public void BytesOfAnotherSizeAreNotASavegame()
        {
            Assert.That(this.locator.Locate(new byte[Constants.SaveLength - 1]), Is.Null);
            Assert.That(this.locator.Locate(new byte[Constants.SaveLength + 1]), Is.Null);
        }

        [Test]
        public void ABufferOfTheRightSizeWithNoHeaderIsNotASavegame()
        {
            Assert.That(this.locator.Locate(new byte[Constants.SaveLength]), Is.Null);
        }

        [Test]
        public void ABufferOfTheSharewareSizeWithNoHeaderIsNotASavegame()
        {
            Assert.That(this.locator.Locate(new byte[Constants.SharewareSaveLength]), Is.Null);
        }

        [Test]
        public void ARandomBufferOfTheRightSizeIsNotASavegame()
        {
            var bytes = new byte[Constants.SaveLength];
            new Random(7).NextBytes(bytes);
            bytes[HeaderLayout.ConstantOffset] = 1;
            bytes[HeaderLayout.PlayerIndexOffset] = 3;

            Assert.That(this.locator.Locate(bytes), Is.Null);
        }
    }
}
