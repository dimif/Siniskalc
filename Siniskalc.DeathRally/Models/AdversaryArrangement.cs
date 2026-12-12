namespace Siniskalc.DeathRally.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// How the driver records are put so that the player drives the Adversary's car in the next race (see <see cref="AdversaryRace"/>).
    /// </summary>
    /// <param name="Order">For each position of the new order, the position the record had before: the player's record is the last one.</param>
    /// <param name="PlayerPoints">The points of the player: more than every driver before the last two.</param>
    /// <param name="GuardPoints">The points of the driver in the record before the player's: more than the player, so the standings do not make the player the champion.</param>
    public sealed record AdversaryArrangement(IReadOnlyList<int> Order, int PlayerPoints, int GuardPoints);
}
