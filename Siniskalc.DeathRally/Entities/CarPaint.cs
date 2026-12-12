namespace Siniskalc.DeathRally.Entities
{
    using System;

    /// <summary>
    /// The colours of the cars. The colour of a driver is a number in one of two tables of the game, each of 256 colours of three bytes
    /// (red, green, blue, 0 to 63 each): the player's number is a place on the paint strip of the game (<c>copper.pal</c>, a wheel of
    /// hues from red through green and blue back to red), a rival's number is a place in the table of the rivals (<c>carcol.pal</c>),
    /// where the game gives each of the twenty characters the number of the character. Both tables were read from <c>MENU.BPA</c>.
    /// </summary>
    public static class CarPaint
    {
        /// <summary>
        /// The colour shown for a number that is in no table.
        /// </summary>
        public const string Unknown = "#9AA3B2";

        private const int ColourCount = 256;
        private const int Channels = 3;
        private const int MaxChannel = 63;

        private static readonly byte[] PlayerTable = Convert.FromBase64String(
            "OAUFOAYFOAcFOAgFOAoFOAsFOAwFNw0GNw8GNxAGNxEGNxIGNxMGNxUGNxYGNxcHNhgHNhkHNhsHNhwHNh0HNh4HNh8HNiAINSEINSIINSMINSQINSUINSYINScINSgI" +
            "NSkJNCoJNCsJNCwJNC0JNC4JNC8JNDAJNDEKMzEJMzIKMzMKMjMKMTMKMDMKLzMKLjMKLTIJKzIJKjIJKTIJKDIJJzIJJjIJJTEJIzEIIjEIITEIIDEIHzEIHjEIHTAI" +
            "HDAIGzAIGjAIGTAIGDAHFzAHFS8HFC8HEy8HEi8HES8HEC8HDy8HDi4HDS4GDC4GCy4GCi4GCS4GCC4GBy0GBi0GBi0GBi0HBi0IBi0JBi0KBi0LBi0MBi0NBi0OBi0P" +
            "Bi0QBi0RBi0SBi0SBi0TBi0UBi0VBi0WBi0XBi0YBi0ZBi0aBi0bBi0cBi0cBi0dBi0eBi0fBi0gBi0hBy0iBy0jBywjBywkBywlBywmBywnBywoBywpBywqBywrBywr" +
            "BywsByssByssByotByktByktBygtBycuBycuByYuByUuByQvCCQvCCMvCCIvCCIvCCEwCCAwCB8wCB4wCB4xCB0xCBwxCBsxCBoyCBoyCBkyCRgyCRczCRYzCRYzCRUz" +
            "CRQzCRM0CRI0CRE0CRA0CQ81CQ41CQ01CQw1CQs2Cgs2Cgo2Cwo2DAo2DQo1Dgo1Dwo1EAo0EQo0Ego0EwozFAozFQozFQoyFgoyFwoxGAoxGQoxGQowGgowGwswHAov" +
            "HQsvHQsvHgsuHwsuHwsuIAstIQstIQstIgssIgssIwssIwsrJAsrJAsrJQsqJQsqJgsqJgspJwspJwspKAsoKAsoKAsnKQsnKQsnKQsmKgomKgomKgolKwolKwokLAok" +
            "LAojLAojLQoiLQohLgkhLgkgLgkfLwkfLwkeLwkdMAkcMAkcMQgbMQgaMQgZMggYMggXMwgWMwcVMwcUNAcTNAcSNQcRNQYQNQYPNgYNNgYMNgYLNwYKNwUIOAUHOAUG");

        // The colours of the twenty characters, in the order of the characters; the game holds more places, which no savegame uses.
        private static readonly byte[] RivalTable = Convert.FromBase64String(
            "NjMACh84MAMDHQgDNxwkIQApBx0OJx0PNTIbBQkfFBQUNCE5Jw4MDxQtOCkcDCEnOx8BFi0ULS0tJSQN");

        /// <summary>
        /// Gets the number of colours a rival can have: one for each character.
        /// </summary>
        public static int RivalColourCount => RivalTable.Length / Channels;

        /// <summary>
        /// Gets the number of colours of the paint strip of the player.
        /// </summary>
        public static int PlayerColourCount => ColourCount;

        /// <summary>
        /// Says the colour of the car of a driver as the screen shows it.
        /// </summary>
        /// <param name="colour">The number of the colour in the record of the driver.</param>
        /// <param name="isPlayer">Whether the driver is the player, whose number is a place on the paint strip.</param>
        /// <returns>The colour as <c>#RRGGBB</c>, or <see cref="Unknown"/> for a number that is in no table.</returns>
        public static string HexOf(int colour, bool isPlayer) => isPlayer ? Hex(PlayerTable, colour) : Hex(RivalTable, colour);

        private static string Hex(byte[] table, int colour)
        {
            if (colour < 0 || colour >= table.Length / Channels)
            {
                return Unknown;
            }

            var at = colour * Channels;
            return $"#{Scale(table[at]):X2}{Scale(table[at + 1]):X2}{Scale(table[at + 2]):X2}";
        }

        // The game holds a channel in six bits, as a VGA palette does.
        private static int Scale(byte channel) => ((Math.Min(channel, (byte)MaxChannel) * byte.MaxValue) + (MaxChannel / 2)) / MaxChannel;
    }
}
