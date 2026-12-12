namespace Siniskalc.DeathRally.Runtime
{
    using Siniskalc.Core.Runtime;
    using Siniskalc.DeathRally.Data;

    /// <summary>
    /// Reads and writes Death Rally savegame files: the editor works on the plain bytes, the file holds them encrypted. The disk access is the inner codec's.
    /// </summary>
    public sealed class DeathRallyCodec : ISavefileCodec
    {
        private readonly ISavefileCodec inner;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeathRallyCodec"/> class.
        /// </summary>
        /// <param name="inner">Reads and writes the bytes of the file as they are.</param>
        public DeathRallyCodec(ISavefileCodec inner)
        {
            this.inner = inner;
        }

        /// <inheritdoc/>
        public byte[] Read(string filePath) => DeathRallyCipher.Decrypt(this.inner.Read(filePath));

        /// <inheritdoc/>
        public void Write(string filePath, byte[] bytes) => this.inner.Write(filePath, DeathRallyCipher.Encrypt(bytes));
    }
}
