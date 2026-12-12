namespace Siniskalc.DeathRally.Tests.Runtime
{
    using Moq;
    using Siniskalc.Core.Runtime;
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.Runtime;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class SavegameParserTests
    {
        [Test]
        public void BytesThatTheLocatorDoesNotRecogniseAreAnUnsupportedSavefile()
        {
            var locator = new Mock<ISaveLayoutLocator>();
            locator.Setup(l => l.Locate(It.IsAny<byte[]>())).Returns((SaveLayout?)null);
            var parser = new SavegameParser(locator.Object, Mock.Of<ISaveDocumentFactory>());

            Assert.That(() => parser.Parse([1, 2, 3], "x.SG0"), Throws.TypeOf<UnsupportedSavefileException>());
        }
    }
}
