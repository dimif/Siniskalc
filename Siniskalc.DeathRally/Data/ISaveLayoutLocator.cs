namespace Siniskalc.DeathRally.Data
{
    /// <summary>
    /// Finds out whether a file is a Death Rally savegame and splits it into its chunks.
    /// </summary>
    public interface ISaveLayoutLocator
    {
        /// <summary>
        /// Splits the plain bytes of a savegame (see <see cref="DeathRallyCipher.Decrypt"/>).
        /// </summary>
        /// <param name="plain">The decrypted bytes of the file.</param>
        /// <returns>The chunks, or <see langword="null"/> when the bytes are not a Death Rally savegame. A file is never read with a guess.</returns>
        SaveLayout? Locate(byte[] plain);
    }
}
