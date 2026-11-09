namespace Siniskalc.DeathRally.Tests.Data
{
    using Siniskalc.DeathRally.Data;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class DeathRallyCipherTests
    {
        [Test]
        public void ByteZeroIsTheSeedAndIsNeverChanged()
        {
            Assert.That(DeathRallyCipher.Encrypt([0x5A, 1, 2, 3])[0], Is.EqualTo(0x5A));
            Assert.That(DeathRallyCipher.Decrypt([0x5A, 1, 2, 3])[0], Is.EqualTo(0x5A));
        }

        [Test]
        public void ASeedOf5AndAPlainZeroInPosition1IsEncryptedAs6()
        {
            // (0 - 5 - 0xEF) mod 256 = 12, rotated right by 1 = 6.
            Assert.That(DeathRallyCipher.Encrypt([5, 0]), Is.EqualTo(new byte[] { 5, 6 }));
        }

        [Test]
        public void DecryptingTheEncryptedBytesOfAnyContentGivesBackTheContent()
        {
            var plain = new byte[Constants.SaveLength];
            new Random(1996).NextBytes(plain);

            Assert.That(DeathRallyCipher.Decrypt(DeathRallyCipher.Encrypt(plain)), Is.EqualTo(plain));
        }

        [Test]
        public void AnEmptyFileStaysEmpty()
        {
            Assert.That(DeathRallyCipher.Encrypt([]), Is.Empty);
            Assert.That(DeathRallyCipher.Decrypt([]), Is.Empty);
        }
    }
}
