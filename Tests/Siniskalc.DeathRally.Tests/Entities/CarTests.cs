namespace Siniskalc.DeathRally.Tests.Entities
{
    using Siniskalc.DeathRally.Entities;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class CarTests
    {
        [Test]
        public void TheSixCarsHaveTheCodes0To5InTheOrderTheGameSellsThem()
        {
            Assert.That(
                Car.All.Select(c => (c.Name, (int)c.Code)),
                Is.EqualTo(new[] { ("Vagabond", 0), ("Dervish", 1), ("Sentinel", 2), ("Shrieker", 3), ("Wraith", 4), ("Deliverator", 5) }));
        }

        [TestCase(6)]
        [TestCase(-1)]
        [TestCase(1000)]
        public void ACodeThatIsNoCarFindsNothing(int code) => Assert.That(Car.Find(code), Is.Null);

        [Test]
        public void ACarNeverTakesFewerUpgradesThanTheCarBeforeIt()
        {
            var cars = Car.All;

            for (var i = 1; i < cars.Count; i++)
            {
                Assert.Multiple(() =>
                {
                    Assert.That(cars[i].MaxEngine, Is.GreaterThanOrEqualTo(cars[i - 1].MaxEngine), cars[i].Name);
                    Assert.That(cars[i].MaxTires, Is.GreaterThanOrEqualTo(cars[i - 1].MaxTires), cars[i].Name);
                    Assert.That(cars[i].MaxArmor, Is.GreaterThanOrEqualTo(cars[i - 1].MaxArmor), cars[i].Name);
                });
            }
        }
    }
}
