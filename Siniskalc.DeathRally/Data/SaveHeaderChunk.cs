namespace Siniskalc.DeathRally.Data
{
    using Siniskalc.Core.Data;

    /// <summary>
    /// The 19 bytes of the header of a plain savegame.
    /// </summary>
    public sealed class SaveHeaderChunk : BytesChunk
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SaveHeaderChunk"/> class.
        /// </summary>
        /// <param name="bytes">The bytes of the header.</param>
        public SaveHeaderChunk(byte[] bytes)
            : base("Header", bytes, 0)
        {
        }

        /// <inheritdoc/>
        public override SaveHeaderChunk WithBytes(byte[] bytes)
        {
            return new SaveHeaderChunk(this.CheckReplacement(bytes));
        }
    }
}
