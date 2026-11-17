namespace Siniskalc.DeathRally.Tests.Data
{
    using Siniskalc.DeathRally.Data;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class SafeDriverSerializerTests
    {
        private readonly DriverDeserializer deserializer = new();

        private readonly SafeDriverSerializer serializer = new();

        [Test]
        public void WritingTheModelThatWasReadLeavesEveryByteAsItWas()
        {
            var chunk = DriverSamples.Record();

            var written = this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk));

            Assert.That(written.ToArray(), Is.EqualTo(chunk.ToArray()));
        }

        [Test]
        public void ChangingTheMinesChangesOnlyTheFourBytesOfTheMines()
        {
            var chunk = DriverSamples.Record();

            var written = this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk) with { Mines = 32 });

            var expected = chunk.ToArray();
            DriverSamples.Set(expected, DriverLayout.MinesOffset, 32);
            Assert.That(written.ToArray(), Is.EqualTo(expected));
        }

        [Test]
        public void TheBytesWhoseUseIsUnknownSurviveAnEdit()
        {
            var chunk = DriverSamples.Record();

            var written = this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk) with { Car = 5, Cash = 1, Points = 9 });

            Assert.That(written.ToArray()[DriverSamples.UnknownOffset..(DriverSamples.UnknownOffset + 12)], Is.EqualTo(chunk.ToArray()[DriverSamples.UnknownOffset..(DriverSamples.UnknownOffset + 12)]));
        }

        [Test]
        public void ANewNameIsWrittenWithZerosToTheEndOfTheField()
        {
            var chunk = DriverSamples.Record();

            var written = this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk) with { Name = "Mimidi" });

            Assert.That(written.ToArray()[..DriverLayout.NameLength], Is.EqualTo("Mimidi\0\0\0\0\0\0"u8.ToArray()));
        }

        [Test]
        public void ANameThatDidNotChangeKeepsTheBytesTheGameLeftAfterItsZero()
        {
            var bytes = DriverSamples.Record().ToArray();
            "Easy\0R TED\0\0"u8.CopyTo(bytes.AsSpan(DriverLayout.NameOffset));
            var chunk = DriverSamples.Record().WithBytes(bytes);

            var written = this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk) with { Mines = 32 });

            Assert.That(written.ToArray()[..DriverLayout.NameLength], Is.EqualTo("Easy\0R TED\0\0"u8.ToArray()));
        }

        [Test]
        public void ANameLongerThanElevenCharactersIsRejected()
        {
            var chunk = DriverSamples.Record();

            Assert.That(
                () => this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk) with { Name = "TwelveChars!" }),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test]
        public void ADamageAbove100ThatTheRecordAlreadyHoldsIsLeftAsItIsWhenTheMinesAreEdited()
        {
            var bytes = DriverSamples.Record().ToArray();
            DriverSamples.Set(bytes, DriverLayout.DamageOffset, 120);
            var chunk = new DriverChunk("Jane", bytes, DriverLayout.RecordStart(3));

            var written = this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk) with { Mines = 32 });

            var expected = chunk.ToArray();
            DriverSamples.Set(expected, DriverLayout.MinesOffset, 32);
            Assert.That(written.ToArray(), Is.EqualTo(expected));
        }

        [Test]
        public void ADamageAbove100IsRejected()
        {
            var chunk = DriverSamples.Record();

            Assert.That(
                () => this.serializer.Serialize(chunk, this.deserializer.Deserialize(chunk) with { Damage = 101 }),
                Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }
}
