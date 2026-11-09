namespace Siniskalc.DeathRally.Tests.Integration.Data
{
    using Siniskalc.DeathRally.Data;

    [TestFixture]
    [Category(TestKinds.Integration)]
    internal sealed class DriverSavesTests
    {
        [TestCaseSource(typeof(Saves), nameof(Saves.Names))]
        public void EncryptingTheDecryptedBytesOfASaveGivesTheFileBack(string save)
        {
            var file = Saves.ReadFile(save);

            Assert.Multiple(() =>
            {
                Assert.That(file, Has.Length.EqualTo(Constants.SaveLength));
                Assert.That(DeathRallyCipher.Encrypt(DeathRallyCipher.Decrypt(file)), Is.EqualTo(file));
            });
        }

        [TestCaseSource(typeof(Saves), nameof(Saves.Names))]
        public void WritingBackTheModelOfEveryDriverOfASaveLeavesTheSaveUnchanged(string save)
        {
            var deserializer = new DriverDeserializer();
            var serializer = new SafeDriverSerializer();

            for (var index = 0; index < Constants.DriverCount; index++)
            {
                var chunk = Saves.Driver(save, index);
                Assert.That(serializer.Serialize(chunk, deserializer.Deserialize(chunk)).ToArray(), Is.EqualTo(chunk.ToArray()), $"driver {index}");
            }
        }

        [Test]
        public void ThePlayerOfTheDeliveratorSaveIsTheFourthDriverWithCar5AndAnEngineOfZero()
        {
            var plain = Saves.ReadPlain("mimidi_deliverator_rank_4");
            var player = new DriverDeserializer().Deserialize(Saves.Driver("mimidi_deliverator_rank_4", plain[DriverLayout.PlayerIndexOffset]));

            Assert.Multiple(() =>
            {
                Assert.That(plain[DriverLayout.PlayerIndexOffset], Is.EqualTo(3));
                Assert.That((player.Name, player.Car, player.Engine, player.Tires, player.Armor), Is.EqualTo(("Mimidi", 5, 0, 2, 0)));
                Assert.That((player.Cash, player.Points), Is.EqualTo((9755, 201)));
            });
        }

        [Test]
        public void TheFreshSaveHasTheLeaderOn100PointsAndThePlayerLastOnZero()
        {
            var deserializer = new DriverDeserializer();

            var first = deserializer.Deserialize(Saves.Driver("fresh_dimi_vagabond", 0));
            var last = deserializer.Deserialize(Saves.Driver("fresh_dimi_vagabond", Constants.DriverCount - 1));

            Assert.Multiple(() =>
            {
                Assert.That(first.Points, Is.EqualTo(100));
                Assert.That(last.Name, Is.EqualTo("Dimi"));
                Assert.That(last.Points, Is.EqualTo(0));
            });
        }
    }
}
