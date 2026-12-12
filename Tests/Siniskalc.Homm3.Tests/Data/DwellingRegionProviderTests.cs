using Siniskalc.Core.Data;
using Siniskalc.Heroes.Data;
using Siniskalc.Homm3.Data;

namespace Siniskalc.Homm3.Tests.Data
{
    /// <summary>
    /// Where the hex editor is told each field of the record of a dwelling lives.
    /// </summary>
    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class DwellingRegionProviderTests
    {
        private readonly DwellingRegionProvider provider = new();

        private static RecordChunk Record(int length) => new("Dwelling", new byte[length], 500, 0);

        [Test]
        public void TheRecordOfADwellingIsDescribedFieldByFieldInTheOrderOfItsBytes()
        {
            var regions = this.provider.GetRegions(Record(150));

            Assert.That(regions.Select(r => (r.Name, r.Start, r.Length)), Is.EqualTo(new[]
            {
                ("Owner", 0, 1),
                ("Object type", 1, 1),
                ("Creature", 3, 4),
                ("Creatures to hire", 7, 4),
                ("Pos X", 15, 1),
                ("Pos Y", 16, 1),
                ("Pos Lvl", 17, 1),
            }));
        }

        [Test]
        public void TheCreatureAndTheStockAreCreatureFieldsAndThePlaceIsPosition()
        {
            var regions = this.provider.GetRegions(Record(150));

            Assert.That(regions.Where(r => r.Kind == HeroesByteRegionKinds.Creatures).Select(r => r.Name), Is.EqualTo(new[] { "Creature", "Creatures to hire" }));
            Assert.That(regions.Where(r => r.Kind == ByteRegionKind.Position).Select(r => r.Name), Is.EqualTo(new[] { "Pos X", "Pos Y", "Pos Lvl" }));
        }

        [Test]
        public void ARecordCutShortLeavesOutTheFieldsThatWouldRunPastItsEnd()
        {
            var regions = this.provider.GetRegions(Record(10));

            Assert.That(regions.Select(r => r.Name), Is.EqualTo(new[] { "Owner", "Object type", "Creature" }));
        }

        [Test]
        public void ARecordTooShortForAnyFieldHasNoRegions()
        {
            Assert.That(this.provider.GetRegions(Record(0)), Is.Empty);
        }
    }
}
