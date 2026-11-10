namespace Siniskalc.Core.Tests.Runtime
{
    using Siniskalc.Core.Runtime;

    /// <summary>
    /// A game that does not exist: its savefiles start with a byte of its own.
    /// </summary>
    internal sealed class MarkerGameModule : IGameModule<object>
    {
        private readonly byte marker;

        public MarkerGameModule(string id, string shortName, byte marker)
        {
            this.Id = id;
            this.ShortName = shortName;
            this.marker = marker;
        }

        public string Id { get; }

        public string Name => this.ShortName;

        public string ShortName { get; }

        public GameAbout About { get; } = new([]);

        public string OpenPattern => "*.*";

        public string SavePattern => "*.*";

        public int HeadLength => 1;

        public bool IsOwnSavefile(string filePath, ReadOnlySpan<byte> head) => head.Length >= 1 && head[0] == this.marker;

        public object CreateEditor() => throw new NotSupportedException();
    }
}
