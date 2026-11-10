namespace Siniskalc.DeathRally.Data
{
    using System;

    /// <summary>
    /// The cipher of a Death Rally savegame. Byte 0 is a plain seed; every other byte is rotated, offset by its position and by the seed.
    /// There is no checksum. The shareware release uses the same scheme with other constants (a rotation that repeats every 5 bytes and a
    /// step of <c>0xF3</c>), and its savegames are 16 bytes longer, so the length of the savegame says which one is meant.
    /// </summary>
    public static class DeathRallyCipher
    {
        private const int FullStep = 0xEF;

        private const int FullRotationCycle = 6;

        private const int SharewareStep = 0xF3;

        private const int SharewareRotationCycle = 5;

        /// <summary>
        /// Returns the plain bytes of an encrypted savegame.
        /// </summary>
        /// <param name="encrypted">The bytes of the file; a length of <see cref="Constants.SharewareSaveLength"/> means the shareware cipher.</param>
        /// <returns>A new array with the plain bytes; the seed stays byte 0.</returns>
        public static byte[] Decrypt(ReadOnlySpan<byte> encrypted)
        {
            var plain = encrypted.ToArray();
            if (plain.Length == 0)
            {
                return plain;
            }

            var (step, cycle) = ParametersFor(encrypted.Length);
            var seed = encrypted[0];
            for (var i = 1; i < plain.Length; i++)
            {
                var x = RotateLeft(encrypted[i], i % cycle);
                plain[i] = unchecked((byte)(x + (i * step) + seed));
            }

            return plain;
        }

        /// <summary>
        /// Returns the bytes of a file for plain savegame bytes. The inverse of <see cref="Decrypt"/>.
        /// </summary>
        /// <param name="plain">The plain bytes; byte 0 is the seed. A length of <see cref="Constants.SharewareSaveLength"/> means the shareware cipher.</param>
        /// <returns>A new array with the bytes to write to the file.</returns>
        public static byte[] Encrypt(ReadOnlySpan<byte> plain)
        {
            var encrypted = plain.ToArray();
            if (encrypted.Length == 0)
            {
                return encrypted;
            }

            var (step, cycle) = ParametersFor(plain.Length);
            var seed = plain[0];
            for (var i = 1; i < encrypted.Length; i++)
            {
                var x = unchecked((byte)(plain[i] - seed - (i * step)));
                encrypted[i] = RotateLeft(x, 8 - (i % cycle));
            }

            return encrypted;
        }

        private static (int Step, int Cycle) ParametersFor(int length) =>
            length == Constants.SharewareSaveLength ? (SharewareStep, SharewareRotationCycle) : (FullStep, FullRotationCycle);

        private static byte RotateLeft(byte value, int count)
        {
            var n = count & 7;
            return unchecked((byte)((value << n) | (value >> (8 - n))));
        }
    }
}
