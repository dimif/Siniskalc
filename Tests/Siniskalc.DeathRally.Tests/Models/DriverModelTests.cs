namespace Siniskalc.DeathRally.Tests.Models
{
    using Siniskalc.DeathRally.Entities;
    using Siniskalc.DeathRally.Models;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class DriverModelTests
    {
        [Test]
        public void ChangingToASmallerCarLowersTheUpgradesToWhatThatCarTakes()
        {
            var driver = Driver(Car.Deliverator, 4, 4, 4).WithCar(Car.Vagabond);

            Assert.That((driver.Car, driver.Engine, driver.Tires, driver.Armor), Is.EqualTo((0, 1, 2, 1)));
        }

        [Test]
        public void ChangingToABiggerCarKeepsTheUpgradesAndEverythingElse()
        {
            var before = Driver(Car.Vagabond, 1, 2, 0);

            Assert.That(before.WithCar(Car.Wraith), Is.EqualTo(before with { Car = 4 }));
        }

        [Test]
        public void UpgradesBeyondWhatTheCarTakesAreLoweredToItsLimits()
        {
            var driver = Driver(Car.Sentinel, 0, 0, 0).WithUpgrades(4, 4, 4);

            Assert.That((driver.Engine, driver.Tires, driver.Armor), Is.EqualTo((2, 3, 2)));
        }

        [Test]
        public void UpgradesBelowZeroBecomeZero()
        {
            var driver = Driver(Car.Sentinel, 2, 2, 2).WithUpgrades(-1, -5, 1);

            Assert.That((driver.Engine, driver.Tires, driver.Armor), Is.EqualTo((0, 0, 1)));
        }

        [Test]
        public void ADriverOfAnUnknownCarTakesUpToFourUpgradesOfEachKind()
        {
            var driver = (Driver(Car.Vagabond, 0, 0, 0) with { Car = 9 }).WithUpgrades(7, 4, 3);

            Assert.That((driver.Engine, driver.Tires, driver.Armor), Is.EqualTo((4, 4, 3)));
        }

        [Test]
        public void TheWinsAreNeverMoreThanTheRacesNorFewerThanNone()
        {
            var driver = Driver(Car.Vagabond, 0, 0, 0) with { Races = 7, Wins = 2 };

            Assert.That((driver.WithWins(9).Wins, driver.WithWins(-3).Wins, driver.WithWins(5).Wins), Is.EqualTo((7, 0, 5)));
        }

        [Test]
        public void FewerRacesThanWinsLowerTheWinsAndMoreRacesKeepThem()
        {
            var driver = Driver(Car.Vagabond, 0, 0, 0) with { Races = 7, Wins = 5 };

            var fewer = driver.WithRaces(3);
            var more = driver.WithRaces(12);

            Assert.That((fewer.Races, fewer.Wins, more.Races, more.Wins), Is.EqualTo((3, 3, 12, 5)));
        }

        private static DriverModel Driver(Car car, int engine, int tires, int armor) =>
            new("Jane", 0, engine, tires, armor, car.Code, 5, 1000, 1, 10, 0, 0, 0, 0, 0, 0, 0, 0);
    }
}
