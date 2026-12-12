namespace Siniskalc.DeathRally.Data
{
    using Siniskalc.Core.Data;

    /// <summary>
    /// The 108 bytes of one driver record of a plain savegame.
    /// </summary>
    public sealed class DriverChunk : BytesChunk
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DriverChunk"/> class.
        /// </summary>
        /// <param name="name">The name of the driver.</param>
        /// <param name="bytes">The bytes of the record.</param>
        /// <param name="startIndex">The offset of the record in the plain savegame.</param>
        public DriverChunk(string name, byte[] bytes, int startIndex)
            : base(name, bytes, startIndex)
        {
        }

        /// <inheritdoc/>
        public override DriverChunk WithBytes(byte[] bytes)
        {
            return new DriverChunk(this.Name, this.CheckReplacement(bytes), this.StartIndex);
        }
    }
}
