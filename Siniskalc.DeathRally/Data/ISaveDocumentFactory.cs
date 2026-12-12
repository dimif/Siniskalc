namespace Siniskalc.DeathRally.Data
{
    using Siniskalc.Core.Data;

    /// <summary>
    /// Builds the document of a savegame from its chunks.
    /// </summary>
    public interface ISaveDocumentFactory
    {
        /// <summary>Builds the document.</summary>
        /// <param name="bytes">The plain bytes of the savegame.</param>
        /// <param name="layout">The chunks of the savegame.</param>
        /// <returns>The document.</returns>
        SaveDocument Create(byte[] bytes, SaveLayout layout);
    }
}
