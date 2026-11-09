namespace Siniskalc.DeathRally.Data
{
    using System;

    /// <summary>
    /// The cipher of a Death Rally savegame. Byte 0 is a plain seed; every other byte is rotated, offset by its position and by the seed.
    /// There is no checksum.
    /// </summary>
    public static class DeathRallyCipher
    {
        private const int Step = 0xEF;

        private const int RotationCycle = 6;

        /// <summary>
        /// Returns the plain bytes of an encrypted savegame.
        /// </summary>
        /// <param name="encrypted">The bytes of the file.</param>
        /// <returns>A new array with the plain bytes; the seed stays byte 0.</returns>
        public static byte[] Decrypt(ReadOnlySpan<byte> encrypted)
        {
            var plain = encrypted.ToArray();
            if (plain.Length == 0)
            {
                return plain;
            }

            var seed = encrypted[0];
            for (var i = 1; i < plain.Length; i++)
            {
                var x = RotateLeft(encrypted[i], i % RotationCycle);
                plain[i] = unchecked((byte)(x + (i * Step) + seed));
            }

            return plain;
        }

        /// <summary>
        /// Returns the bytes of a file for plain savegame bytes. The inverse of <see cref="Decrypt"/>.
        /// </summary>
        /// <param name="plain">The plain bytes; byte 0 is the seed.</param>
        /// <returns>A new array with the bytes to write to the file.</returns>
        public static byte[] Encrypt(ReadOnlySpan<byte> plain)
        {
            var encrypted = plain.ToArray();
            if (encrypted.Length == 0)
            {
                return encrypted;
            }

            var seed = plain[0];
            for (var i = 1; i < encrypted.Length; i++)
            {
                var x = unchecked((byte)(plain[i] - seed - (i * Step)));
                encrypted[i] = RotateLeft(x, 8 - (i % RotationCycle));
            }

            return encrypted;
        }

        private static byte RotateLeft(byte value, int count)
        {
            var n = count & 7;
            return unchecked((byte)((value << n) | (value >> (8 - n))));
        }
    }
}
