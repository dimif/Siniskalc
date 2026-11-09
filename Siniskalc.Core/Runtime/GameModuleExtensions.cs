namespace Siniskalc.Core.Runtime
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// What is done with a list of <see cref="IGameModule{TEditor}"/>.
    /// </summary>
    public static class GameModuleExtensions
    {
        private static readonly ILogger Logger = LogFactory.For(typeof(GameModuleExtensions));

        /// <summary>
        /// Returns the game whose savegame the file is, from the first bytes of the file, or <c>null</c> when none recognises it or it
        /// cannot be read.
        /// </summary>
        /// <typeparam name="TEditor">The editor of the games.</typeparam>
        /// <param name="modules">The games to ask, in order; the first that recognises the file wins.</param>
        /// <param name="filePath">The path of the file.</param>
        /// <returns>The module of the game, or <see langword="null"/>.</returns>
        public static IGameModule<TEditor>? Recognize<TEditor>(this IReadOnlyList<IGameModule<TEditor>> modules, string filePath)
        {
            if (modules.Count == 0)
            {
                return null;
            }

            try
            {
                var head = new byte[modules.Max(m => m.HeadLength)];
                using var stream = File.OpenRead(filePath);
                var read = stream.Read(head, 0, head.Length);
                return modules.FirstOrDefault(m => m.IsOwnSavefile(filePath, head.AsSpan(0, Math.Min(read, m.HeadLength))));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // The editor that is shown tells the user why the file cannot be opened.
                Logger.LogDebug(ex, "Could not read {File} to find its game", Path.GetFileName(filePath));
                return null;
            }
        }
    }
}
