namespace Siniskalc.DeathRally.Tests.Data
{
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.Entities;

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
            bytes[HeaderLayout.DifficultyOffset] = 1;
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
        public void ANewDifficultyChangesOnlyTheByteOfTheDifficulty()
        {
            var chunk = Header();

            var written = this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk) with { Difficulty = Difficulty.Hard }).ToArray();

            var expected = chunk.ToArray();
            expected[HeaderLayout.DifficultyOffset] = 2;
            Assert.That(written, Is.EqualTo(expected));
        }

        [Test]
        public void ADifficultyThatIsNoneOfTheThreeIsLeftAsItIsWhileTheModelHoldsEasy()
        {
            var chunk = Header();
            var model = this.deserializer.Deserialize(chunk) with { Difficulty = Difficulty.Easy };
            var bytes = chunk.ToArray();
            bytes[HeaderLayout.DifficultyOffset] = 7;

            var written = this.serializer.Serialize(new SaveHeaderChunk(bytes), model).ToArray();

            Assert.That(written, Is.EqualTo(bytes));
        }

        [Test]
        public void ADifficultyThatIsNoneOfTheThreeIsReplacedWhenTheModelHoldsMedium()
        {
            var chunk = Header();
            var model = this.deserializer.Deserialize(chunk) with { Difficulty = Difficulty.Medium };
            var bytes = chunk.ToArray();
            bytes[HeaderLayout.DifficultyOffset] = 7;

            var written = this.serializer.Serialize(new SaveHeaderChunk(bytes), model).ToArray();

            Assert.That(written[HeaderLayout.DifficultyOffset], Is.EqualTo(1));
        }

        [Test]
        public void ANewSlotNameIsWrittenWithZerosToTheEndOfTheField()
        {
            var chunk = Header();

            var written = this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk) with { SlotName = "Boss fight" }).ToArray();

            Assert.That(written[HeaderLayout.SlotNameOffset..], Is.EqualTo("Boss fight\0\0\0\0\0"u8.ToArray()));
        }

        [Test]
        public void ASlotNameThatFillsTheFieldToItsLastByteIsLeftAsItIsWhenTheDifficultyIsEdited()
        {
            var bytes = Header().ToArray();
            "123456789012345"u8.CopyTo(bytes.AsSpan(HeaderLayout.SlotNameOffset));
            var chunk = new SaveHeaderChunk(bytes);

            var written = this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk) with { Difficulty = Difficulty.Hard });

            var expected = chunk.ToArray();
            expected[HeaderLayout.DifficultyOffset] = 2;
            Assert.That(written.ToArray(), Is.EqualTo(expected));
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
