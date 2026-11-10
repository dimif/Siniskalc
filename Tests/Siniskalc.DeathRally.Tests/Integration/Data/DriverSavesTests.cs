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

        [TestCaseSource(typeof(Saves), nameof(Saves.Names))]
        public void EverySaveIsRecognisedAsADeathRallySaveWithTwentyDriversAndItsPlayerInTheHeader(string save)
        {
            var layout = new SaveLayoutLocator().Locate(Saves.ReadPlain(save));

            Assert.That(layout, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(layout!.Drivers, Has.Count.EqualTo(Constants.DriverCount));
                Assert.That(layout.Header.ToArray()[HeaderLayout.PlayerIndexOffset], Is.LessThan(Constants.DriverCount));
                Assert.That(layout.Drivers.Select(d => d.StartIndex), Is.EqualTo(Enumerable.Range(0, Constants.DriverCount).Select(DriverLayout.RecordStart)));
            });
        }

        [TestCase("new_career_easy", "Easy")]
        [TestCase("new_career_medium", "Medium")]
        [TestCase("new_career_hard", "Hard")]
        [TestCase("fresh_dimi_vagabond", "Easy")]
        [TestCase("mimidi_deliverator_rank_4", "Medium")]
        public void TheHeaderOfASaveHoldsTheDifficultyItsCareerWasStartedOn(string save, string expected)
        {
            var layout = new SaveLayoutLocator().Locate(Saves.ReadPlain(save));

            Assert.That(new SaveHeaderDeserializer().Deserialize(layout!.Header).Difficulty.Name, Is.EqualTo(expected));
        }

        [Test]
        public void TheThreeNewCareersStartThePlayerLastWithAVagabondAnd495Cash()
        {
            foreach (var save in new[] { "new_career_easy", "new_career_medium", "new_career_hard" })
            {
                var plain = Saves.ReadPlain(save);
                var player = new DriverDeserializer().Deserialize(Saves.Driver(save, plain[HeaderLayout.PlayerIndexOffset]));

                Assert.That((plain[HeaderLayout.PlayerIndexOffset], player.Car, player.Cash, player.Points), Is.EqualTo((19, 0, 495, 0)), save);
            }
        }

        [Test]
        public void TheEncryptedFileOfASaveIsNotRecognisedUntilItIsDecrypted()
        {
            Assert.That(new SaveLayoutLocator().Locate(Saves.ReadFile("fresh_dimi_vagabond")), Is.Null);
        }

        [Test]
        public void ThePlayerOfTheDeliveratorSaveIsTheFourthDriverWithCar5AndAnEngineOfZero()
        {
            var plain = Saves.ReadPlain("mimidi_deliverator_rank_4");
            var player = new DriverDeserializer().Deserialize(Saves.Driver("mimidi_deliverator_rank_4", plain[HeaderLayout.PlayerIndexOffset]));

            Assert.Multiple(() =>
            {
                Assert.That(plain[HeaderLayout.PlayerIndexOffset], Is.EqualTo(3));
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
