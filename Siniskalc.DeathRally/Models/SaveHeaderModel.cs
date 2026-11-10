namespace Siniskalc.DeathRally.Models
{
    using Siniskalc.DeathRally.Entities;

    /// <summary>
    /// What the editor knows of the header of a savegame.
    /// </summary>
    /// <param name="PlayerIndex">The position, in rank order, of the driver the player controls.</param>
    /// <param name="SlotName">The name the game lists for the slot.</param>
    /// <param name="Difficulty">How hard the career is; <see cref="Entities.Difficulty.Easy"/> also stands for a number that is none of the three.</param>
    public sealed record SaveHeaderModel(int PlayerIndex, string SlotName, Difficulty Difficulty);
}
