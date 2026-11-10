namespace Siniskalc.DeathRally.Tests.Integration.Data
{
    using Siniskalc.DeathRally.Data;

    /// <summary>
    /// Tests the regions the hex view shows, with the save <c>mimidi_deliverator_rank_4</c>.
    /// </summary>
    [TestFixture]
    [Category(TestKinds.Integration)]
    internal sealed class SaveRegionProviderTests
    {
        private const string Save = "mimidi_deliverator_rank_4";

        [Test]
        public void TheHeaderAndTheTwentyDriversCoverTheWholeSaveWithoutAGap()
        {
            var game = TestServices.Service().LoadGameFromFile(Saves.PathOf(Save));

            var regions = new SaveRegionProvider().GetRegions(game.History.Current, game.Bytes);

            Assert.Multiple(() =>
            {
                Assert.That(regions, Has.Count.EqualTo(1 + Constants.DriverCount));
                Assert.That(regions[0].Start, Is.EqualTo(0));
                Assert.That(regions.Zip(regions.Skip(1), (a, b) => b.Start - a.End), Is.All.EqualTo(0));
                Assert.That(regions[^1].End, Is.EqualTo(Constants.SaveLength));
            });
        }

        [Test]
        public void TheRegionOfThePlayerIsNamedAfterItsRankAndNameAndPointsAtItsCash()
        {
            var game = TestServices.Service().LoadGameFromFile(Saves.PathOf(Save));

            var player = new SaveRegionProvider().GetRegions(game.History.Current, game.Bytes)[1 + game.PlayerIndex];
            var cash = player.Elements.Single(part => part.Name == "Cash");

            Assert.Multiple(() =>
            {
                Assert.That(player.Name, Is.EqualTo("4. Mimidi"));
                Assert.That(cash.FullName, Is.EqualTo("Mimidi: Cash"));
                Assert.That(BitConverter.ToInt32(game.Bytes, cash.Start), Is.EqualTo(9755));
                Assert.That(cash.Length, Is.EqualTo(4));
            });
        }

        [Test]
        public void BytesThatAreNotOfTheLengthOfASavegameHaveNoRegions()
        {
            var game = TestServices.Service().LoadGameFromFile(Saves.PathOf(Save));

            Assert.That(new SaveRegionProvider().GetRegions(game.History.Current, new byte[100]), Is.Empty);
        }
    }
}
