namespace Siniskalc.DeathRally.Data
{
    using System;
    using Microsoft.Extensions.Logging;
    using Siniskalc.Core.Data;
    using Siniskalc.Core.Runtime;
    using Siniskalc.DeathRally.Entities;
    using Siniskalc.DeathRally.Models;

    /// <summary>
    /// Reads a <see cref="SaveHeaderModel"/> from a <see cref="SaveHeaderChunk"/>. A difficulty that is none of the three reads as
    /// <see cref="Difficulty.Easy"/>.
    /// </summary>
    public sealed class SaveHeaderDeserializer : IDeserializer<SaveHeaderChunk, SaveHeaderModel>
    {
        private static readonly ILogger<SaveHeaderDeserializer> Logger = LogFactory.For<SaveHeaderDeserializer>();

        /// <inheritdoc/>
        public SaveHeaderModel Deserialize(SaveHeaderChunk chunk)
        {
            var bytes = chunk.ToArray();
            var difficulty = Difficulty.Find(bytes[HeaderLayout.DifficultyOffset]);
            if (difficulty == null)
            {
                Logger.LogWarning("The header holds the difficulty {Difficulty}, which is none the editor knows; it is shown as easy and kept as it is", bytes[HeaderLayout.DifficultyOffset]);
            }

            return new SaveHeaderModel(
                bytes[HeaderLayout.PlayerIndexOffset],
                ZeroTerminatedText.Read(bytes.AsSpan(HeaderLayout.SlotNameOffset, HeaderLayout.SlotNameLength)),
                difficulty ?? Difficulty.Easy);
        }
    }
}
