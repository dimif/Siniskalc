namespace Siniskalc.DeathRally.Models
{
    /// <summary>
    /// What the editor knows of one driver of a savegame. Cars, characters and colours are the numbers of the savegame until their entities exist.
    /// </summary>
    /// <param name="Name">The name of the driver.</param>
    /// <param name="Damage">The damage of the car in percent.</param>
    /// <param name="Engine">The engine upgrades.</param>
    /// <param name="Tires">The tire upgrades.</param>
    /// <param name="Armor">The armor upgrades.</param>
    /// <param name="Car">The car, 0 (Vagabond) to 5 (Deliverator).</param>
    /// <param name="Colour">The palette index of the car.</param>
    /// <param name="Cash">The cash.</param>
    /// <param name="Character">The character the driver plays as, 0 to 19.</param>
    /// <param name="Points">The championship points.</param>
    /// <param name="Wins">The races won.</param>
    /// <param name="Races">The races run.</param>
    /// <param name="LastPrize">The prize of the last race.</param>
    /// <param name="TotalIncome">The total income.</param>
    /// <param name="Mines">The mines the driver carries.</param>
    /// <param name="Spikes">The spikes the driver carries.</param>
    /// <param name="Rockets">The rockets the driver carries.</param>
    /// <param name="Sabotage">The sabotage the driver carries.</param>
    public sealed record DriverModel(
        string Name,
        int Damage,
        int Engine,
        int Tires,
        int Armor,
        int Car,
        int Colour,
        int Cash,
        int Character,
        int Points,
        int Wins,
        int Races,
        int LastPrize,
        int TotalIncome,
        int Mines,
        int Spikes,
        int Rockets,
        int Sabotage);
}
