namespace Siniskalc.DeathRally.Tests.Data
{
    using Siniskalc.DeathRally.Data;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class DriverDifferTests
    {
        private readonly DriverDeserializer deserializer = new();

        private readonly DriverDiffer differ = new();

        [Test]
        public void ADriverThatWasNotEditedHasNoChanges()
        {
            var model = this.deserializer.Deserialize(DriverSamples.Record());

            Assert.That(this.differ.Diff(3, model, model), Is.Empty);
        }

        [Test]
        public void ChangingTheMinesIsOneChangeUnderTheBlackMarketWithTheOldAndNewCount()
        {
            var original = this.deserializer.Deserialize(DriverSamples.Record());

            var changes = this.differ.Diff(3, original, original with { Mines = 32 });

            Assert.That(changes, Has.Count.EqualTo(1));
            Assert.Multiple(() =>
            {
                Assert.That(changes[0].Change.Area, Is.EqualTo(DeathRallyChangeAreas.BlackMarket));
                Assert.That(changes[0].Change.Description, Is.EqualTo("Mines"));
                Assert.That((changes[0].Change.Before, changes[0].Change.After), Is.EqualTo(("8", "32")));
                Assert.That((changes[0].OwnerName, changes[0].Kind, changes[0].Index), Is.EqualTo(("Jane", DeathRallyChunkKinds.Driver, 3)));
            });
        }

        [Test]
        public void ARecordThatHoldsAnotherCharacterIsOneChangeOfItsPlaceInTheListWhateverElseDiffers()
        {
            var original = this.deserializer.Deserialize(DriverSamples.Record());

            var changes = this.differ.Diff(3, original, original with { Character = 7, Name = "Clint", Car = 5, Points = 1 });

            Assert.That(changes.Select(c => (c.Change.Description, c.Change.Before, c.Change.After, c.OwnerName)), Is.EqualTo(new[] { ("Place in the list", "Jane", "Clint", "Clint") }));
        }

        [Test]
        public void ChangingTheCarAndTheEngineGivesOneChangeEachUnderTheirOwnArea()
        {
            var original = this.deserializer.Deserialize(DriverSamples.Record());

            var changes = this.differ.Diff(3, original, original with { Car = 5, Engine = 4 });

            Assert.That(changes.Select(c => (c.Change.Area.DisplayName, c.Change.Description)), Is.EqualTo(new[] { ("Car", "Car"), ("Upgrades", "Engine") }));
        }
    }
}
