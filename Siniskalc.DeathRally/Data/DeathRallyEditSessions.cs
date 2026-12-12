namespace Siniskalc.DeathRally.Data
{
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// Opens the edit sessions of a Death Rally savegame: the way a view model changes a record.
    /// </summary>
    public static class DeathRallyEditSessions
    {
        /// <summary>Opens a session on one driver.</summary>
        /// <param name="history">The history of the savegame.</param>
        /// <param name="driverIndex">The position of the driver in rank order.</param>
        /// <returns>The session.</returns>
        public static IEditSession<DriverModel> CreateDriverSession(this SaveDocumentHistory history, int driverIndex) =>
            new EditSession<DriverChunk, DriverModel>(history, DeathRallyChunkKinds.Driver, driverIndex);

        /// <summary>Opens a session on the header.</summary>
        /// <param name="history">The history of the savegame.</param>
        /// <returns>The session.</returns>
        public static IEditSession<SaveHeaderModel> CreateHeaderSession(this SaveDocumentHistory history) =>
            new EditSession<SaveHeaderChunk, SaveHeaderModel>(history, DeathRallyChunkKinds.Header, 0);
    }
}
