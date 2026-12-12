namespace Siniskalc.DeathRally.Tests.Data
{
    using Siniskalc.DeathRally.Data;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class SaveLayoutLocatorTests
    {
        private readonly SaveLayoutLocator locator = new();

        [Test]
        public void BytesOfAnotherSizeAreNotASavegame()
        {
            Assert.That(this.locator.Locate(new byte[Constants.SaveLength - 1]), Is.Null);
            Assert.That(this.locator.Locate(new byte[Constants.SaveLength + 1]), Is.Null);
        }

        [Test]
        public void ABufferOfTheRightSizeWithNoHeaderIsNotASavegame()
        {
            Assert.That(this.locator.Locate(new byte[Constants.SaveLength]), Is.Null);
        }

        [Test]
        public void ABufferOfTheSharewareSizeWithNoHeaderIsNotASavegame()
        {
            Assert.That(this.locator.Locate(new byte[Constants.SharewareSaveLength]), Is.Null);
        }

        [Test]
        public void ABufferWithTheHeaderAndTwentyCharactersAndKnownCarsIsASavegame()
        {
            Assert.That(this.locator.Locate(Savegame())?.Drivers, Has.Count.EqualTo(Constants.DriverCount));
        }

        [Test]
        public void ASavegameWithACarTheEditorDoesNotKnowIsStillASavegame()
        {
            var bytes = Savegame();
            DriverSamples.Set(bytes, DriverLayout.RecordStart(5) + DriverLayout.CarOffset, 9);

            Assert.That(this.locator.Locate(bytes), Is.Not.Null);
        }

        [Test]
        public void ASavegameWithACharacterTwiceIsStillASavegame()
        {
            var bytes = Savegame();
            DriverSamples.Set(bytes, DriverLayout.RecordStart(5) + DriverLayout.CharacterOffset, 6);

            Assert.That(this.locator.Locate(bytes), Is.Not.Null);
        }

        [Test]
        public void ABufferWithTheHeaderWhereOnlyHalfOfTheRecordsHoldAKnownCarIsNotASavegame()
        {
            var bytes = Savegame();
            for (var index = 0; index < Constants.DriverCount / 2; index++)
            {
                DriverSamples.Set(bytes, DriverLayout.RecordStart(index) + DriverLayout.CarOffset, 77);
            }

            Assert.That(this.locator.Locate(bytes), Is.Null);
        }

        [Test]
        public void ARandomBufferOfTheRightSizeIsNotASavegame()
        {
            var bytes = new byte[Constants.SaveLength];
            new Random(7).NextBytes(bytes);
            bytes[HeaderLayout.ConstantOffset] = 1;
            bytes[HeaderLayout.PlayerIndexOffset] = 3;

            Assert.That(this.locator.Locate(bytes), Is.Null);
        }

        // The plain bytes of a savegame: the header, and twenty records with the twenty characters and the first car.
        private static byte[] Savegame()
        {
            var bytes = new byte[Constants.SaveLength];
            bytes[HeaderLayout.ConstantOffset] = 1;
            bytes[HeaderLayout.PlayerIndexOffset] = 3;
            for (var index = 0; index < Constants.DriverCount; index++)
            {
                DriverSamples.Set(bytes, DriverLayout.RecordStart(index) + DriverLayout.CharacterOffset, index);
            }

            return bytes;
        }
    }
}
