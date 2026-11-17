namespace Siniskalc.DeathRally.Tests.Integration.Runtime
{
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.Runtime;
    using Siniskalc.DeathRally.ViewModels;

    /// <summary>
    /// Tests how the module tells the host which files are savegames of Death Rally, with the saves of <c>TestData/DeathRally/Careers</c>.
    /// </summary>
    [TestFixture]
    [Category(TestKinds.Integration)]
    internal sealed class DeathRallyModuleTests
    {
        [TestCaseSource(typeof(Saves), nameof(Saves.Names))]
        public void EverySaveIsItsOwnSavefile(string save)
        {
            Assert.That(Module().IsOwnSavefile("DR.SG0", Saves.ReadFile(save)), Is.True);
        }

        [Test]
        public void AFileThatIsLongerThanASavegameIsNotItsOwn()
        {
            var module = Module();
            var longer = Saves.ReadFile("fresh_dimi_vagabond").Append((byte)0).ToArray();

            Assert.Multiple(() =>
            {
                Assert.That(module.HeadLength, Is.EqualTo(Constants.SharewareSaveLength + 1), "the head must show that a file is longer");
                Assert.That(module.IsOwnSavefile("DR.SG0", longer), Is.False);
            });
        }

        [TestCaseSource(typeof(Saves), nameof(Saves.Names))]
        public void EverySaveAsTheSharewareReleaseWritesItIsItsOwnSavefile(string save)
        {
            Assert.That(Module().IsOwnSavefile("DR.SW0", SharewareSaves.ReadFile(save)), Is.True);
        }

        [Test]
        public void AFileOfTheLengthOfASharewareSavegameThatHoldsNoDriversIsNotItsOwn()
        {
            Assert.That(Module().IsOwnSavefile("DR.SW0", new byte[Constants.SharewareSaveLength]), Is.False);
        }

        [Test]
        public void AFileOfTheLengthOfASavegameThatHoldsNoDriversIsNotItsOwn()
        {
            Assert.That(Module().IsOwnSavefile("DR.SG0", new byte[Constants.SaveLength]), Is.False);
        }

        [Test]
        public void AShortFileIsNotItsOwn()
        {
            Assert.That(Module().IsOwnSavefile("DR.SG0", Saves.ReadFile("fresh_dimi_vagabond").AsSpan(0, 100)), Is.False);
        }

        [TestCase("DR.SG0")]
        [TestCase("DR.SG7")]
        [TestCase("DR.SW0")]
        [TestCase("dr.sw7")]
        [TestCase("dr.sg3")]
        [TestCase(@"C:\Games\DeathRally\DR.SG1")]
        public void TheNameOfOneOfTheEightSlotsIsAccepted(string name) => Assert.That(Module().ValidateSavegameName(name), Is.Null);

        [TestCase("DR.SG8")]
        [TestCase("DR.SW8")]
        [TestCase("DR.SGA")]
        [TestCase("MYSAVE.SG0")]
        [TestCase("DR.SG10")]
        [TestCase("DR.BAK")]
        public void ANameTheGameWouldNotListGetsAReasonWithTheNamesItReads(string name)
        {
            Assert.That(Module().ValidateSavegameName(name), Does.Contain("DR.SG0 to DR.SG7").And.Contain("DR.SW0 to DR.SW7").And.Contain(name));
        }

        [Test]
        public void TheModuleAsksForTheFilesOfTheSlotsAndKeepsItsIdForTheRecentFiles()
        {
            var module = Module();

            Assert.That((module.Id, module.Name, module.OpenPattern, module.SavePattern), Is.EqualTo(("deathrally", "Death Rally", "*.SG?;*.SW?", "*.SG?;*.SW?")));
        }

        [Test]
        public void TheModuleSaysOnlyWhoseTrademarkTheGameIs()
        {
            Assert.That(Module().About.Notices, Is.EqualTo(new[] { "Death Rally is a trademark of Remedy Entertainment. This project is not affiliated with or endorsed by Remedy Entertainment or Apogee." }));
        }

        private static DeathRallyModule Module() => new(new SaveLayoutLocator(), () => throw new InvalidOperationException("No editor is made here."), new DriverTextProvider());
    }
}
