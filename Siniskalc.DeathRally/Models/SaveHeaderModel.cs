namespace Siniskalc.DeathRally.Models
{
    /// <summary>
    /// What the editor knows of the header of a savegame.
    /// </summary>
    /// <param name="PlayerIndex">The position, in rank order, of the driver the player controls.</param>
    /// <param name="SlotName">The name the game lists for the slot.</param>
    public sealed record SaveHeaderModel(int PlayerIndex, string SlotName);
}
