namespace Siniskalc.DeathRally.Tests.Data
{
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Data;

    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class RecordRegionsTests
    {
        [Test]
        public void TheFieldsOfADriverCoverItsRecordWithoutOverlapping()
        {
            var fields = RecordRegions.Driver.OrderBy(f => f.Start).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(fields.Zip(fields.Skip(1)).Where(pair => pair.First.End > pair.Second.Start).Select(pair => pair.Second.Name), Is.Empty);
                Assert.That(fields.Max(f => f.End), Is.EqualTo(DriverLayout.RecordLength));
            });
        }

        [Test]
        public void WhatTheBlackMarketSellsIsAKindOfRegionOfItsOwnThatTheLegendCallsBlackMarket()
        {
            var sold = RecordRegions.Driver.Where(f => f.Kind.Label == "Black market").Select(f => f.Name);
            ByteRegionKind[] shared = [ByteRegionKind.Identity, ByteRegionKind.Stats, ByteRegionKind.Resources];

            Assert.Multiple(() =>
            {
                Assert.That(sold, Is.EqualTo(new[] { "Mines", "Spikes", "Rocket fuel", "Sabotage" }));
                Assert.That(RecordRegions.Driver.Where(f => f.Kind.Label != "Black market").Select(f => f.Kind).Distinct(), Is.SubsetOf(shared));
            });
        }
    }
}
