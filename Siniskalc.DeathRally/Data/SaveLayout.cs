namespace Siniskalc.DeathRally.Data
{
    using System.Collections.Generic;

    /// <summary>
    /// A Death Rally savegame split into its chunks.
    /// </summary>
    /// <param name="Header">The header.</param>
    /// <param name="Drivers">The 20 driver records in rank order.</param>
    public sealed record SaveLayout(SaveHeaderChunk Header, IReadOnlyList<DriverChunk> Drivers);
}
