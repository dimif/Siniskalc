namespace Siniskalc.DeathRally.Data
{
    using System.Collections.Generic;
    using System.Linq;
    using Siniskalc.Core.Data;

    /// <summary>
    /// Describes where each known field lives in a Death Rally savegame, for the hex view: the header, then each driver as one region
    /// whose elements are its fields. The hex view shows the bytes without the cipher of the file.
    /// </summary>
    public sealed class SaveRegionProvider : ISaveRegionProvider
    {
        private const int NumberLength = 4;

        /// <inheritdoc/>
        public IReadOnlyList<ByteRegion> GetRegions(SaveDocument document, byte[] bytes)
        {
            var regions = new List<ByteRegion>();
            if (bytes.Length is not (Constants.SaveLength or Constants.SharewareSaveLength))
            {
                return regions;
            }

            regions.Add(new ByteRegion(
                "Header",
                0,
                HeaderLayout.Length,
                ByteRegionKind.Header,
                null,
                null,
                [
                    new ByteRegion("Cipher seed", HeaderLayout.SeedOffset, 1, ByteRegionKind.Header, "Header", "The byte the cipher of the file starts from"),
                    new ByteRegion("Player", HeaderLayout.PlayerIndexOffset, 1, ByteRegionKind.Game, "Header", "The place of the player among the drivers, from 0"),
                    new ByteRegion("Difficulty", HeaderLayout.DifficultyOffset, 1, ByteRegionKind.Game, "Header", "0 easy, 1 medium, 2 hard"),
                    new ByteRegion("Slot name", HeaderLayout.SlotNameOffset, HeaderLayout.SlotNameLength, ByteRegionKind.Header, "Header", "Text, zero terminated"),
                ]));

            var drivers = document.Drivers();
            for (var index = 0; index < Constants.DriverCount; index++)
            {
                var start = DriverLayout.RecordStart(index);
                var name = drivers.GetModel(index).Name;
                regions.Add(new ByteRegion(
                    $"{index + 1}. {name}",
                    start,
                    DriverLayout.RecordLength,
                    ByteRegionKind.Identity,
                    null,
                    null,
                    RecordRegions.Driver.Select(f => new ByteRegion(f.Name, start + f.Start, f.Length, f.Kind, name, f.Description)).ToList()));
            }

            if (bytes.Length == Constants.SharewareSaveLength)
            {
                regions.Add(new ByteRegion("Shareware trailer", Constants.SaveLength, Constants.SharewareSaveLength - Constants.SaveLength, ByteRegionKind.Header, null, "Only the shareware release has these 16 bytes; their use is unknown"));
            }

            return regions;
        }
    }
}
