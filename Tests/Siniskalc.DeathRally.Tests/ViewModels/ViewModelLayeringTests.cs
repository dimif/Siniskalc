using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace Siniskalc.DeathRally.Tests.ViewModels
{
    /// <summary>
    /// The rule in CLAUDE.md: view models never touch byte chunks or the byte layout of a record. They work with models and ask the
    /// collection classes and the edit sessions for them.
    /// </summary>
    [TestFixture]
    [Category(TestKinds.Unit)]
    internal sealed class ViewModelLayeringTests
    {
        private static readonly Regex Forbidden = new(
            @"\b(DriverChunk|SaveHeaderChunk|BytesChunk|RawBytesChunk)\b|\b[A-Za-z]+Layout\.|\b[A-Za-z]+Offsets\.|\.GetByteAt\(|\.GetBytesAt\(|\.Chunk\b|\.OriginalChunk\b",
            RegexOptions.Compiled);

        private static readonly string[] Allowed = [];

        private static string ViewModelsFolder([CallerFilePath] string thisFile = "")
        {
            // This file is Tests/Siniskalc.DeathRally.Tests/ViewModels/ViewModelLayeringTests.cs, so the root is three folders up.
            var root = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(thisFile)!, "..", "..", ".."));
            Assert.That(File.Exists(Path.Combine(root, "Siniskalc.sln")), Is.True, "the repository root was not found");
            return Path.Combine(root, "Siniskalc.DeathRally", "ViewModels");
        }

        [Test]
        public void ViewModelsDoNotUseChunksOrTheByteLayout()
        {
            var offenders = ViewModelLayering.Offenders(ViewModelsFolder(), Forbidden, Allowed);

            Assert.That(offenders, Is.Empty, string.Join(Environment.NewLine, offenders));
        }
    }
}
