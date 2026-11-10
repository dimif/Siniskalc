namespace Siniskalc.DeathRally.Tests.Data
{
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.Entities;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class SaveHeaderDeserializerTests
    {
        private readonly SaveHeaderDeserializer deserializer = new();

        [TestCase(0, "Easy")]
        [TestCase(1, "Medium")]
        [TestCase(2, "Hard")]
        public void TheByteOfTheDifficultyIsReadAsTheDifficultyWithThatCode(byte code, string expected)
        {
            Assert.That(this.deserializer.Deserialize(Header(code)).Difficulty.Name, Is.EqualTo(expected));
        }

        [Test]
        public void ADifficultyThatIsNoneOfTheThreeIsReadAsEasy()
        {
            Assert.That(this.deserializer.Deserialize(Header(7)).Difficulty, Is.SameAs(Difficulty.Easy));
        }

        private static SaveHeaderChunk Header(byte difficulty)
        {
            var bytes = new byte[HeaderLayout.Length];
            bytes[HeaderLayout.ConstantOffset] = 1;
            bytes[HeaderLayout.DifficultyOffset] = difficulty;
            return new SaveHeaderChunk(bytes);
        }
    }
}
