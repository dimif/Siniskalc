namespace Siniskalc.DeathRally.Data
{
    using Siniskalc.Core.Data;

    /// <summary>
    /// The kinds of chunk of a Death Rally savegame, in the order the editor lists them.
    /// </summary>
    public static class DeathRallyChunkKinds
    {
        /// <summary>The header of the savegame.</summary>
        public static readonly ChunkKind Header = new("Header", 0);

        /// <summary>A driver record.</summary>
        public static readonly ChunkKind Driver = new("Driver", 1);
    }
}
