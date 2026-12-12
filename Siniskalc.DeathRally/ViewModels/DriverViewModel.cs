namespace Siniskalc.DeathRally.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Windows.Input;
    using Siniskalc.Core.Data;
    using Siniskalc.DeathRally.Data;
    using Siniskalc.DeathRally.Entities;
    using Siniskalc.DeathRally.Models;
    using Siniskalc.DeathRally.Runtime;
    using Siniskalc.Wpf.ViewModels;

    /// <summary>
    /// The page of one driver: the player, with everything the savegame holds of it, or a rival, with its car, upgrades, colour and points.
    /// The shared page base gives it the "edited" mark, Reset and the refresh after every edit, undo and redo.
    /// </summary>
    public sealed class DriverViewModel : SessionPageViewModelBase<DriverModel>
    {
        private const string NoColor = "#00000000";

        private readonly DriverTextProvider text;
        private readonly IByteEditTargetFactory byteEditTargets;
        private readonly SaveDocumentHistory history;
        private readonly List<Action> refreshes = [];

        /// <summary>
        /// Initializes a new instance of the <see cref="DriverViewModel"/> class.
        /// </summary>
        /// <param name="game">The open savegame.</param>
        /// <param name="driverIndex">The position of the driver in the ranking, from 0.</param>
        /// <param name="text">The wording about a driver.</param>
        /// <param name="byteEditTargets">Makes the target of the hex tab.</param>
        public DriverViewModel(Game game, int driverIndex, DriverTextProvider text, IByteEditTargetFactory byteEditTargets)
            : this(game, text, byteEditTargets, game.History.CreateDriverSession(driverIndex))
        {
        }

        private DriverViewModel(Game game, DriverTextProvider text, IByteEditTargetFactory byteEditTargets, IEditSession<DriverModel> session)
            : base(session.Current.Name, session)
        {
            this.text = text;
            this.byteEditTargets = byteEditTargets;
            this.history = game.History;
            this.DriverIndex = session.Index;
            this.IsPlayer = game.PlayerIndex == session.Index;

            this.Car = new ChoiceFieldViewModel("Car", Entities.Car.All.Select(c => c.Name).ToList(), () => this.text.CarName(this.Model.Car), this.SetCar);
            this.UpgradeCarCommand = new DelegateCommand(_ => this.StepCar(1), _ => this.CarAt(1) != null);
            this.DowngradeCarCommand = new DelegateCommand(_ => this.StepCar(-1), _ => this.CarAt(-1) != null);
            this.Colour = this.Amount("Colour", 0, Constants.Driver.MaxColour, 1, m => m.Colour, (m, v) => m with { Colour = v });
            this.ColourChoices = Enumerable.Range(0, this.IsPlayer ? CarPaint.PlayerColourCount : CarPaint.RivalColourCount)
                .Select(index => new ColourChoiceViewModel(
                    index,
                    CarPaint.HexOf(index, this.IsPlayer),
                    this.text.ColourHint(index),
                    new DelegateCommand(_ => this.Session.Update(m => m with { Colour = index }))))
                .ToList();
            this.Damage = this.Amount("Damage %", Constants.Driver.MinDamage, Constants.Driver.MaxDamage, 1, m => m.Damage, (m, v) => m with { Damage = v });
            this.Upgrades =
            [
                this.Upgrade("Engine", m => m.Engine, c => c.MaxEngine, (m, v) => m.WithUpgrades(v, m.Tires, m.Armor)),
                this.Upgrade("Tires", m => m.Tires, c => c.MaxTires, (m, v) => m.WithUpgrades(m.Engine, v, m.Armor)),
                this.Upgrade("Armor", m => m.Armor, c => c.MaxArmor, (m, v) => m.WithUpgrades(m.Engine, m.Tires, v)),
            ];

            var points = this.Amount("Points", 0, Constants.Driver.MaxPoints, 1, m => m.Points, (m, v) => m with { Points = v });
            this.Career = !this.IsPlayer
                ? [points]
                :
                [
                    this.Money("Cash", m => m.Cash, (m, v) => m with { Cash = v }),
                    points,
                    this.Amount("Wins", 0, Constants.Driver.MaxRaces, 1, m => m.Wins, (m, v) => m.WithWins(v), this.text.WinsNote),
                    this.Amount("Races", 0, Constants.Driver.MaxRaces, 1, m => m.Races, (m, v) => m.WithRaces(v)),
                    this.Money("Last prize", m => m.LastPrize, (m, v) => m with { LastPrize = v }),
                    this.Money("Total income", m => m.TotalIncome, (m, v) => m with { TotalIncome = v }),
                ];

            this.Mines = this.Amount("Mines", 0, Constants.Driver.MaxMines, 1, m => m.Mines, (m, v) => m with { Mines = v }, this.text.MinesNote);
            this.MaxMinesCommand = new DelegateCommand(_ => this.Session.Update(m => m with { Mines = Constants.Driver.MaxMines }), _ => this.Model.Mines != Constants.Driver.MaxMines);
            this.Items =
            [
                this.Item("Mines", m => m.Mines, (m, v) => m with { Mines = v }, Constants.Driver.MinesOwned),
                this.Item("Spikes", m => m.Spikes, (m, v) => m with { Spikes = v }, Constants.Driver.ItemOwned),
                this.Item("Rocket fuel", m => m.Rockets, (m, v) => m with { Rockets = v }, Constants.Driver.ItemOwned),
                this.Item("Sabotage", m => m.Sabotage, (m, v) => m with { Sabotage = v }, Constants.Driver.ItemOwned),
            ];
            this.AllItemsCommand = new DelegateCommand(_ => this.Session.Update(GiveEveryItem), _ => this.Items.Any(item => !item.IsChecked));

            this.refreshes.Add(this.Car.Refresh);
            this.UpdateIsDirty();
        }

        /// <summary>
        /// Gets the position of the driver in the ranking, from 0.
        /// </summary>
        public int DriverIndex { get; }

        /// <summary>
        /// Gets a value indicating whether the driver is the player; a rival shows only its car, upgrades, colour and points.
        /// </summary>
        public bool IsPlayer { get; }

        /// <summary>
        /// Gets or sets the name of the driver. Characters the game cannot hold are left out, and the name is cut to what fits.
        /// </summary>
        public string Name
        {
            get => this.Model.Name;
            set
            {
                var name = SaveText.Clean(value, Constants.Driver.MaxNameLength);
                this.Session.Update(m => m with { Name = name });
                this.RaisePropertyChanged(nameof(this.Name));
            }
        }

        /// <summary>
        /// Gets the greatest length of the name.
        /// </summary>
        public int MaxNameLength => Constants.Driver.MaxNameLength;

        /// <summary>
        /// Gets the line under the name: the player or a rival, and the rank.
        /// </summary>
        public string Role => this.text.Role(this.IsPlayer, this.DriverIndex + 1);

        /// <summary>
        /// Gets the line that says which character the driver is.
        /// </summary>
        public string CharacterText => this.text.CharacterOf(this.Model);

        /// <summary>
        /// Gets the note of the page of a rival, empty for the player.
        /// </summary>
        public string RivalNote => this.IsPlayer ? string.Empty : this.text.RivalNote();

        /// <summary>
        /// Gets the car of the driver.
        /// </summary>
        public ChoiceFieldViewModel Car { get; }

        /// <summary>
        /// Gets the command that gives the driver the next dearer car, when there is one. The upgrades stay.
        /// </summary>
        public ICommand UpgradeCarCommand { get; }

        /// <summary>
        /// Gets the command that gives the driver the next cheaper car, when there is one. The upgrades it does not take are lowered.
        /// </summary>
        public ICommand DowngradeCarCommand { get; }

        /// <summary>
        /// Gets the colour of the car, as its number in the table of the game.
        /// </summary>
        public AmountRowViewModel Colour { get; }

        /// <summary>
        /// Gets the colour of the car as the screen shows it, as <c>#RRGGBB</c>.
        /// </summary>
        public string ColourHex => CarPaint.HexOf(this.Model.Colour, this.IsPlayer);

        /// <summary>
        /// Gets the colours the car can be painted in: the paint strip of the game for the player, the colours of the twenty characters
        /// for a rival.
        /// </summary>
        public IReadOnlyList<ColourChoiceViewModel> ColourChoices { get; }

        /// <summary>
        /// Gets the damage of the car, in percent.
        /// </summary>
        public AmountRowViewModel Damage { get; }

        /// <summary>
        /// Gets the engine, tire and armor upgrades.
        /// </summary>
        public IReadOnlyList<UpgradeRowViewModel> Upgrades { get; }

        /// <summary>
        /// Gets the numbers of the career: only the points for a rival.
        /// </summary>
        public IReadOnlyList<AmountRowViewModel> Career { get; }

        /// <summary>
        /// Gets the mines the player carries.
        /// </summary>
        public AmountRowViewModel Mines { get; }

        /// <summary>
        /// Gets the command that gives the player as many mines as the editor writes.
        /// </summary>
        public ICommand MaxMinesCommand { get; }

        /// <summary>
        /// Gets the things of the black market, which the player has or has not: the mines, the spikes, the rocket fuel and the sabotage.
        /// </summary>
        public IReadOnlyList<ToggleRowViewModel> Items { get; }

        /// <summary>
        /// Gets the command that gives the player everything the black market sells.
        /// </summary>
        public ICommand AllItemsCommand { get; }

        private DriverModel Model => this.Session.Current;

        /// <summary>
        /// Creates the target the hex tab of the page works on: the raw bytes of the record of the driver. The caller disposes it.
        /// </summary>
        /// <returns>The target.</returns>
        public IByteEditTarget CreateByteEditTarget() => this.byteEditTargets.ForDriver(this.history, this.DriverIndex);

        /// <inheritdoc/>
        protected override void OnHistoryChanged()
        {
            this.UpdateIsDirty();
            foreach (var refresh in this.refreshes)
            {
                refresh();
            }

            this.RaisePropertyChanged(nameof(this.Name));
            this.RaisePropertyChanged(nameof(this.CharacterText));
            this.RaisePropertyChanged(nameof(this.ColourHex));
        }

        // What the black market sells, each as the game writes it; mines the player already has more of are kept.
        private static DriverModel GiveEveryItem(DriverModel driver) => driver with
        {
            Mines = Math.Max(driver.Mines, Constants.Driver.MinesOwned),
            Spikes = driver.Spikes != 0 ? driver.Spikes : Constants.Driver.ItemOwned,
            Rockets = driver.Rockets != 0 ? driver.Rockets : Constants.Driver.ItemOwned,
            Sabotage = driver.Sabotage != 0 ? driver.Sabotage : Constants.Driver.ItemOwned,
        };

        private void SetCar(string name)
        {
            if (Entities.Car.All.FirstOrDefault(c => c.Name == name) is { } car)
            {
                this.Session.Update(m => m.WithCar(car));
            }
        }

        // The car that many places further in the order of the shop; none for a car the editor does not know, and at either end.
        private Car? CarAt(int offset) => Entities.Car.Find(this.Model.Car) is { } car ? Entities.Car.Find(car.Code + offset) : null;

        private void StepCar(int offset)
        {
            if (this.CarAt(offset) is { } car)
            {
                this.Session.Update(m => m.WithCar(car));
            }
        }

        private AmountRowViewModel Amount(string name, int minimum, int maximum, int step, Func<DriverModel, int> get, Func<DriverModel, int, DriverModel> set, Func<string>? note = null)
        {
            var row = new AmountRowViewModel(name, NoColor, minimum, maximum, step, () => get(this.Model), () => get(this.Session.Original), value => this.Session.Update(m => set(m, (int)value)), note);
            this.refreshes.Add(row.Refresh);
            return row;
        }

        private AmountRowViewModel Money(string name, Func<DriverModel, int> get, Func<DriverModel, int, DriverModel> set) =>
            this.Amount(name, Constants.Driver.MinMoney, Constants.Driver.MaxMoney, Constants.Driver.MoneyStep, get, set);

        private UpgradeRowViewModel Upgrade(string name, Func<DriverModel, int> get, Func<Car, int> limit, Func<DriverModel, int, DriverModel> set)
        {
            var row = new UpgradeRowViewModel(
                name,
                () => get(this.Model),
                () => get(this.Session.Original),
                () => Entities.Car.Find(this.Model.Car) is { } car ? limit(car) : Constants.Driver.MaxUpgrade,
                value => this.Session.Update(m => set(m, value)),
                this.text.UpgradeLevel);
            this.refreshes.Add(row.Refresh);
            return row;
        }

        // The game writes a fixed number for a thing that was bought; another number that is not 0 is kept until the tile is cleared.
        private ToggleRowViewModel Item(string name, Func<DriverModel, int> get, Func<DriverModel, int, DriverModel> set, int owned)
        {
            var row = new ToggleRowViewModel(name, () => get(this.Model) != 0, has => this.Session.Update(m => set(m, has ? owned : 0)));
            this.refreshes.Add(row.Refresh);
            return row;
        }
    }
}
