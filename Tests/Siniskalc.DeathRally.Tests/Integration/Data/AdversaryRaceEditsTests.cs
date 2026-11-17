namespace Siniskalc.DeathRally.Tests.Integration.Data
{
    using Siniskalc.DeathRally.Data;

    /// <summary>
    /// Tests the edit that gives the player the Adversary's car, with the save <c>mimidi_deliverator_rank_4</c> (the player is the fourth driver).
    /// </summary>
    [TestFixture]
    [Category(TestKinds.Integration)]
    internal sealed class AdversaryRaceEditsTests
    {
        private const string Save = "mimidi_deliverator_rank_4";

        [Test]
        public void ThePlayerIsTheLastRecordWithMorePointsThanTheFirstRecordsAndTheDriverBeforeHasMore()
        {
            var game = TestServices.Service().LoadGameFromFile(Saves.PathOf(Save));

            var changed = game.History.ArrangeAdversaryRace();

            var drivers = game.History.Current.Drivers().GetModels();
            Assert.Multiple(() =>
            {
                Assert.That(changed, Is.True);
                Assert.That(game.PlayerIndex, Is.EqualTo(19));
                Assert.That(drivers[19].Name, Is.EqualTo("Mimidi"));
                Assert.That(drivers.Take(18).Max(d => d.Points), Is.LessThan(drivers[19].Points));
                Assert.That(drivers[18].Points, Is.GreaterThan(drivers[19].Points));
            });
        }

        [Test]
        public void EveryOtherDriverKeepsTheOrderAndAllBytesOfItsRecordApartFromThePointsOfTheLastTwo()
        {
            var game = TestServices.Service().LoadGameFromFile(Saves.PathOf(Save));
            var before = Enumerable.Range(0, 20).Select(i => game.History.Current.Drivers()[i].ToArray()).ToList();

            game.History.ArrangeAdversaryRace();

            var after = Enumerable.Range(0, 20).Select(i => game.History.Current.Drivers()[i].ToArray()).ToList();
            var order = Enumerable.Range(0, 20).Where(i => i != 3).Append(3).ToList();
            for (var index = 0; index < 20; index++)
            {
                var expected = before[order[index]];
                var actual = after[index];
                var differing = Enumerable.Range(0, expected.Length).Where(b => expected[b] != actual[b]).ToList();
                var pointBytes = Enumerable.Range(DriverLayout.PointsOffset, 4).ToList();
                Assert.That(differing.Except(pointBytes), Is.Empty, $"record {index} moved whole, so only its points can differ");
                if (index < 18)
                {
                    Assert.That(differing, Is.Empty, $"record {index} keeps its points");
                }
            }
        }

        [Test]
        public void UndoPutsTheRecordsBackAsOneStep()
        {
            var game = TestServices.Service().LoadGameFromFile(Saves.PathOf(Save));
            var original = game.GetBytesToSave();

            game.History.ArrangeAdversaryRace();
            game.History.Undo();

            Assert.Multiple(() =>
            {
                Assert.That(game.GetBytesToSave(), Is.EqualTo(original));
                Assert.That(game.PlayerIndex, Is.EqualTo(3));
                Assert.That(game.History.CanUndo, Is.False, "the whole change was one step");
            });
        }

        [Test]
        public void RevertingThePlaceOfOneDriverPutsEveryRecordBackWithOnlyThePointsOfTheLastTwoStillChanged()
        {
            var game = TestServices.Service().LoadGameFromFile(Saves.PathOf(Save));
            var before = Enumerable.Range(0, 20).Select(i => game.History.Current.Drivers()[i].ToArray()).ToList();
            game.History.ArrangeAdversaryRace();

            game.History.Revert(game.History.GetPendingChanges().First(c => c.Change.Description == "Place in the list"));

            var after = Enumerable.Range(0, 20).Select(i => game.History.Current.Drivers()[i].ToArray()).ToList();
            var pointBytes = Enumerable.Range(DriverLayout.PointsOffset, 4).ToList();
            Assert.Multiple(() =>
            {
                Assert.That(game.PlayerIndex, Is.EqualTo(3));
                Assert.That(game.History.Current.Drivers().GetModels().Select(d => d.Character).Distinct().Count(), Is.EqualTo(20));
                for (var index = 0; index < 20; index++)
                {
                    var differing = Enumerable.Range(0, before[index].Length).Where(b => before[index][b] != after[index][b]).ToList();
                    Assert.That(differing.Except(pointBytes), Is.Empty, $"record {index} is the driver it was");
                }

                Assert.That(game.History.GetPendingChanges().Select(c => c.Change.Description), Is.All.EqualTo("Points"));
            });
        }

        [Test]
        public void RevertingThePlayersRecordPutsTheRecordsBackTooSoThePlayerIsTheSameDriver()
        {
            var game = TestServices.Service().LoadGameFromFile(Saves.PathOf(Save));
            game.History.ArrangeAdversaryRace();

            game.History.Revert(game.History.GetPendingChanges().Single(c => c.Change.Description == "Player's record"));

            var drivers = game.History.Current.Drivers().GetModels();
            Assert.Multiple(() =>
            {
                Assert.That(game.PlayerIndex, Is.EqualTo(3));
                Assert.That(drivers[3].Name, Is.EqualTo("Mimidi"));
                Assert.That(drivers.Select(d => d.Character).Distinct().Count(), Is.EqualTo(20));
            });
        }

        [Test]
        public void ArrangingASecondTimeChangesNothing()
        {
            var game = TestServices.Service().LoadGameFromFile(Saves.PathOf(Save));
            game.History.ArrangeAdversaryRace();
            var once = game.GetBytesToSave();

            var changed = game.History.ArrangeAdversaryRace();

            Assert.Multiple(() =>
            {
                Assert.That(changed, Is.False);
                Assert.That(game.GetBytesToSave(), Is.EqualTo(once));
            });
        }

        [Test]
        public void TheArrangedSaveIsStillASavegameThatTheEditorReadsBackWithItsPlayerLast()
        {
            var service = TestServices.Service();
            var game = service.LoadGameFromFile(Saves.PathOf(Save));
            game.History.ArrangeAdversaryRace();

            var reloaded = service.LoadGameFromBytes(DeathRallyCipher.Decrypt(DeathRallyCipher.Encrypt(game.GetBytesToSave())), "arranged");

            Assert.That((reloaded.PlayerIndex, reloaded.History.Current.Drivers().GetModel(19).Name), Is.EqualTo((19, "Mimidi")));
        }
    }
}
