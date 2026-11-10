namespace Siniskalc.DeathRally.Tests.Data
{
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.Entities;
    using Siniskalc.DeathRally.Models;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class SaveHeaderDifferTests
    {
        private readonly SaveHeaderDiffer differ = new();

        [Test]
        public void AHeaderThatWasNotEditedHasNoChanges()
        {
            var model = new SaveHeaderModel(3, "d2", Difficulty.Medium);

            Assert.That(this.differ.Diff(0, model, model), Is.Empty);
        }

        [Test]
        public void ChangingTheDifficultyIsOneChangeWithTheOldAndTheNewName()
        {
            var original = new SaveHeaderModel(3, "d2", Difficulty.Medium);

            var changes = this.differ.Diff(0, original, original with { Difficulty = Difficulty.Hard });

            Assert.That(changes, Has.Count.EqualTo(1));
            Assert.Multiple(() =>
            {
                Assert.That(changes[0].Change.Area, Is.EqualTo(DeathRallyChangeAreas.General));
                Assert.That(changes[0].Change.Description, Is.EqualTo("Difficulty"));
                Assert.That((changes[0].Change.Before, changes[0].Change.After), Is.EqualTo(("Medium", "Hard")));
            });
        }
    }
}
