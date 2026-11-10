namespace Siniskalc.Core.Tests.Data
{
    using Siniskalc.Core.Data;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class ZeroTerminatedTextTests
    {
        [Test]
        public void TheTextIsReadUpToTheFirstZero()
        {
            Assert.That(ZeroTerminatedText.Read("Jane\0R TED\0\0"u8), Is.EqualTo("Jane"));
        }

        [Test]
        public void AFieldWithoutAZeroIsReadWhole()
        {
            Assert.That(ZeroTerminatedText.Read("Jane"u8), Is.EqualTo("Jane"));
        }

        [Test]
        public void AByteAbove127IsReadAsItsLatin1Character()
        {
            Assert.That(ZeroTerminatedText.Read(new byte[] { 0xE9, 0 }), Is.EqualTo("é"));
        }

        [Test]
        public void WritingATextPutsZerosOverTheRestOfTheField()
        {
            var field = "Farmer Ted\0\0"u8.ToArray();

            ZeroTerminatedText.Write(field, "Max");

            Assert.That(field, Is.EqualTo("Max\0\0\0\0\0\0\0\0\0"u8.ToArray()));
        }

        [Test]
        public void ATextLongerThanTheFieldIsRejected()
        {
            Assert.That(() => ZeroTerminatedText.Write(new byte[3], "Jane"), Throws.ArgumentException);
        }
    }
}
