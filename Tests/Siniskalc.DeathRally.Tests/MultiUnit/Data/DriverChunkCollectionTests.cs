namespace Siniskalc.DeathRally.Tests.MultiUnit.Data
{
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.Tests.Data;

    [TestFixture]
    [Category(TestKinds.MultiUnit)]
    internal sealed class DriverChunkCollectionTests
    {
        private static DriverChunkCollection Collection() =>
            new([DriverSamples.Record()], new DriverDeserializer(), new SafeDriverSerializer(), new DriverDiffer());

        [Test]
        public void TheModelOfAChunkIsTheDriverItHolds()
        {
            Assert.That(Collection().GetModel(0).Name, Is.EqualTo("Jane"));
        }

        [Test]
        public void ReplacingAChunkGivesANewCollectionAndKeepsTheOldOne()
        {
            var original = Collection();
            var edited = original[0].WithBytes(SetMines(original[0].ToArray(), 32));

            var changed = original.WithChunk(0, edited);

            Assert.Multiple(() =>
            {
                Assert.That(changed.GetModel(0).Mines, Is.EqualTo(32));
                Assert.That(original.GetModel(0).Mines, Is.EqualTo(8));
            });
        }

        [Test]
        public void TheChangesOfACollectionAreWhatDiffersFromTheOriginal()
        {
            var original = Collection();
            var changed = original.WithChunk(0, original[0].WithBytes(SetMines(original[0].ToArray(), 32)));

            var changes = changed.GetPendingChanges(original);

            Assert.That(changes.Select(c => c.Change.Description), Is.EqualTo(new[] { "Mines" }));
        }

        private static byte[] SetMines(byte[] record, int mines)
        {
            DriverSamples.Set(record, DriverLayout.MinesOffset, mines);
            return record;
        }
    }
}
