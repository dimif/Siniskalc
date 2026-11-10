namespace Siniskalc.DeathRally.Tests.Models
{
    using Siniskalc.DeathRally.Models;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class AdversaryRaceTests
    {
        [Test]
        public void ThePlayerGoesToTheEndAndTheOthersKeepTheirOrder()
        {
            var plan = AdversaryRace.Plan(Drivers(100, 90, 80, 70, 60), 1)!;

            Assert.That(plan.Order, Is.EqualTo(new[] { 0, 2, 3, 4, 1 }));
        }

        [Test]
        public void ThePlayerGetsOnePointMoreThanTheBestDriverBeforeTheLastTwoAndTheLastOtherDriverOneMoreThanThePlayer()
        {
            var plan = AdversaryRace.Plan(Drivers(100, 90, 80, 70, 60), 4)!;

            // The others are 100, 90, 80 and 70; the last of them is the guard, so the best before it is 100.
            Assert.That((plan.PlayerPoints, plan.GuardPoints), Is.EqualTo((101, 102)));
        }

        [Test]
        public void ThePointsThePlayerAlreadyHasStayWhenTheyAreMoreThanTheBestAndLeaveRoomForTheGuard()
        {
            var plan = AdversaryRace.Plan(Drivers(100, 90, 80, 5000, 60), 3)!;

            Assert.That((plan.PlayerPoints, plan.GuardPoints), Is.EqualTo((5000, 5001)));
        }

        [Test]
        public void TheGuardKeepsItsPointsWhenTheyAreAlreadyMoreThanThePlayers()
        {
            var plan = AdversaryRace.Plan(Drivers(5, 100, 90, 8000), 0)!;

            Assert.That((plan.PlayerPoints, plan.GuardPoints), Is.EqualTo((101, 8000)));
        }

        [Test]
        public void ThereIsNoArrangementWhenThePointsLeaveNoRoomBelowTheGreatest()
        {
            Assert.That(AdversaryRace.Plan(Drivers(Constants.Driver.MaxPoints - 1, 90, 80, 70, 60), 4), Is.Null);
        }

        [Test]
        public void APlayerThatIsNotARecordIsRefused()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => AdversaryRace.Plan(Drivers(1, 2, 3), 3));
        }

        private static List<DriverModel> Drivers(params int[] points) => points
            .Select((p, i) => new DriverModel($"Driver {i}", 0, 0, 0, 0, 0, i, 0, i, p, 0, 0, 0, 0, 0, 0, 0, 0))
            .ToList();
    }
}
