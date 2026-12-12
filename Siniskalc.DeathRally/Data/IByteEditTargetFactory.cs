namespace Siniskalc.DeathRally.Data
{
    using Siniskalc.Core.Data;

    /// <summary>
    /// Makes the targets of the hex editor: the raw bytes of one record of a savegame, edited through its session so that the edits
    /// take part in undo, redo and the pending changes.
    /// </summary>
    public interface IByteEditTargetFactory
    {
        /// <summary>
        /// Makes the target for the bytes of one driver.
        /// </summary>
        /// <param name="history">The history of the savegame.</param>
        /// <param name="driverIndex">The position of the driver in rank order.</param>
        /// <returns>The target; the caller disposes it.</returns>
        IByteEditTarget ForDriver(SaveDocumentHistory history, int driverIndex);
    }
}
