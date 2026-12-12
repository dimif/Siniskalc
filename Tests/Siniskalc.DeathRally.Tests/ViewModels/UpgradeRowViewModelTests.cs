namespace Siniskalc.DeathRally.Tests.ViewModels
{
    using Siniskalc.DeathRally.ViewModels;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class UpgradeRowViewModelTests
    {
        private int value;
        private int capacity;

        [SetUp]
        public void StartWithTwoOfThree()
        {
            this.value = 2;
            this.capacity = 3;
        }

        [Test]
        public void TheRowShowsOneMarkForEachStepTheCarTakesFilledAsFarAsTheUpgradeGoes()
        {
            var row = this.Row();

            Assert.That((row.Pips, row.ValueText, row.IsChanged), Is.EqualTo((new[] { true, true, false }, "2 / 3", true)));
        }

        [Test]
        public void AnUpgradeBeyondWhatTheCarTakesShowsEveryMarkFilledAndCanOnlyGoDown()
        {
            this.value = 4;
            var row = this.Row();

            Assert.Multiple(() =>
            {
                Assert.That(row.Pips, Is.EqualTo(new[] { true, true, true }));
                Assert.That(row.IncreaseCommand.CanExecute(null), Is.False);
                Assert.That(row.DecreaseCommand.CanExecute(null), Is.True);
                Assert.That(row.MaxCommand.CanExecute(null), Is.True, "Max brings it back to what the car takes");
            });
        }

        [Test]
        public void TheButtonsWriteOneStepMoreOneLessTheMostAndNone()
        {
            var row = this.Row();
            var written = new List<int>();

            foreach (var command in new[] { row.IncreaseCommand, row.DecreaseCommand, row.NoneCommand, row.MaxCommand })
            {
                command.Execute(null);
                written.Add(this.value);
            }

            Assert.That(written, Is.EqualTo(new[] { 3, 2, 0, 3 }));
        }

        [Test]
        public void AtTheMostThereIsNoStepUpAndAtNoneThereIsNoStepDown()
        {
            var row = this.Row();

            this.value = 3;
            var atMost = (row.IncreaseCommand.CanExecute(null), row.MaxCommand.CanExecute(null));
            this.value = 0;
            var atNone = (row.DecreaseCommand.CanExecute(null), row.NoneCommand.CanExecute(null));

            Assert.That((atMost, atNone), Is.EqualTo(((false, false), (false, false))));
        }

        [Test]
        public void RefreshTellsTheViewToReadTheMarksAgain()
        {
            var row = this.Row();
            var raised = 0;
            row.PropertyChanged += (_, _) => raised++;

            this.capacity = 4;
            row.Refresh();

            Assert.That((raised, row.Pips.Count), Is.EqualTo((1, 4)));
        }

        private UpgradeRowViewModel Row() => new("Engine", () => this.value, () => 0, () => this.capacity, v => this.value = v, (v, c) => $"{v} / {c}");
    }
}
