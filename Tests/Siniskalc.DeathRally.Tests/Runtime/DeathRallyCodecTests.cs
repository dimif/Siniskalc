namespace Siniskalc.DeathRally.Tests.Runtime
{
    using Moq;
    using Siniskalc.Core.Runtime;
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.Runtime;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class DeathRallyCodecTests
    {
        private static readonly byte[] Plain = [0x11, 1, 2, 3, 4];

        [Test]
        public void ReadingDecryptsTheBytesTheInnerCodecRead()
        {
            var inner = new Mock<ISavefileCodec>();
            inner.Setup(codec => codec.Read("DR.SG1")).Returns(DeathRallyCipher.Encrypt(Plain));

            Assert.That(new DeathRallyCodec(inner.Object).Read("DR.SG1"), Is.EqualTo(Plain));
        }

        [Test]
        public void WritingGivesTheInnerCodecTheEncryptedBytes()
        {
            var inner = new Mock<ISavefileCodec>();

            new DeathRallyCodec(inner.Object).Write("DR.SG1", Plain);

            inner.Verify(codec => codec.Write("DR.SG1", DeathRallyCipher.Encrypt(Plain)), Times.Once);
        }
    }
}
