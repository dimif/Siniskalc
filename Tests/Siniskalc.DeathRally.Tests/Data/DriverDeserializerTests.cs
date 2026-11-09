namespace Siniskalc.DeathRally.Tests.Data
{
    using Siniskalc.DeathRally.Data;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class DriverDeserializerTests
    {
        [Test]
        public void AllTheFieldsOfARecordAreRead()
        {
            var model = new DriverDeserializer().Deserialize(DriverSamples.Record());

            Assert.Multiple(() =>
            {
                Assert.That(model.Name, Is.EqualTo("Jane"));
                Assert.That(model.Damage, Is.EqualTo(28));
                Assert.That((model.Engine, model.Tires, model.Armor), Is.EqualTo((3, 3, 2)));
                Assert.That((model.Car, model.Colour, model.Character), Is.EqualTo((3, 5, 1)));
                Assert.That((model.Cash, model.Points), Is.EqualTo((28053, 142)));
                Assert.That((model.Wins, model.Races, model.LastPrize, model.TotalIncome), Is.EqualTo((7, 12, 700, 9100)));
                Assert.That((model.Mines, model.Spikes, model.Rockets, model.Sabotage), Is.EqualTo((8, 0, 0, 1)));
            });
        }

        [Test]
        public void ANameThatFillsTheWholeFieldIsReadWithoutAZero()
        {
            var bytes = DriverSamples.Record().ToArray();
            "ABCDEFGHIJKL"u8.CopyTo(bytes);

            Assert.That(new DriverDeserializer().Deserialize(DriverSamples.Record().WithBytes(bytes)).Name, Is.EqualTo("ABCDEFGHIJKL"));
        }
    }
}
