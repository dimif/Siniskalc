namespace Siniskalc.DeathRally.Tests.Data
{
    using Siniskalc.DeathRally.Data;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class SafeSaveHeaderSerializerTests
    {
        private readonly SaveHeaderDeserializer deserializer = new();

        private readonly SafeSaveHeaderSerializer serializer = new();

        private static SaveHeaderChunk Header()
        {
            var bytes = new byte[HeaderLayout.Length];
            bytes[HeaderLayout.SeedOffset] = 0x9C;
            bytes[HeaderLayout.PlayerIndexOffset] = 3;
            bytes[HeaderLayout.ConstantOffset] = 1;
            bytes[3] = 1;
            "d2"u8.CopyTo(bytes.AsSpan(HeaderLayout.SlotNameOffset));
            return new SaveHeaderChunk(bytes);
        }

        [Test]
        public void ThePlayerIndexAndTheSlotNameAreRead()
        {
            var model = this.deserializer.Deserialize(Header());

            Assert.That((model.PlayerIndex, model.SlotName), Is.EqualTo((3, "d2")));
        }

        [Test]
        public void WritingTheModelThatWasReadLeavesEveryByteAsItWas()
        {
            var chunk = Header();

            Assert.That(this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk)).ToArray(), Is.EqualTo(chunk.ToArray()));
        }

        [Test]
        public void ANewPlayerIndexChangesOnlyTheByteOfThePlayerIndex()
        {
            var chunk = Header();

            var written = this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk) with { PlayerIndex = 7 }).ToArray();

            var expected = chunk.ToArray();
            expected[HeaderLayout.PlayerIndexOffset] = 7;
            Assert.That(written, Is.EqualTo(expected));
        }

        [Test]
        public void ANewSlotNameIsWrittenWithZerosToTheEndOfTheField()
        {
            var chunk = Header();

            var written = this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk) with { SlotName = "Boss fight" }).ToArray();

            Assert.That(written[HeaderLayout.SlotNameOffset..], Is.EqualTo("Boss fight\0\0\0\0\0"u8.ToArray()));
        }

        [Test]
        public void ASlotNameLongerThanFourteenCharactersIsRejected()
        {
            var chunk = Header();

            Assert.That(
                () => this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk) with { SlotName = "123456789012345" }),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test]
        public void APlayerIndexOf20IsRejected()
        {
            var chunk = Header();

            Assert.That(
                () => this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk) with { PlayerIndex = 20 }),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }
}
