namespace Siniskalc.DeathRally.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Windows.Input;
    using Siniskalc.Wpf.ViewModels;

    /// <summary>
    /// One upgrade of a car as a line of a card: as many marks as the car takes of it, filled as far as the upgrade goes, and the buttons
    /// that take it one step up or down, to the most the car takes, or to none.
    /// </summary>
    public sealed class UpgradeRowViewModel : AbstractViewModelBase
    {
        private readonly Func<int> current;
        private readonly Func<int> original;
        private readonly Func<int> capacity;
        private readonly Func<int, int, string> valueText;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpgradeRowViewModel"/> class.
        /// </summary>
        /// <param name="name">The name of the upgrade.</param>
        /// <param name="current">Reads the upgrade of the driver.</param>
        /// <param name="original">Reads the upgrade the savegame holds.</param>
        /// <param name="capacity">Reads how far the car of the driver takes the upgrade.</param>
        /// <param name="set">Writes the upgrade; whoever writes it keeps it within what the car takes.</param>
        /// <param name="valueText">Says an upgrade and how far the car takes it in words.</param>
        public UpgradeRowViewModel(string name, Func<int> current, Func<int> original, Func<int> capacity, Action<int> set, Func<int, int, string> valueText)
        {
            this.valueText = valueText;
            this.Name = name;
            this.current = current;
            this.original = original;
            this.capacity = capacity;
            this.IncreaseCommand = new DelegateCommand(_ => set(this.Value + 1), _ => this.Value < this.Capacity);
            this.DecreaseCommand = new DelegateCommand(_ => set(this.Value - 1), _ => this.Value > Constants.Driver.MinUpgrade);
            this.MaxCommand = new DelegateCommand(_ => set(this.Capacity), _ => this.Value != this.Capacity);
            this.NoneCommand = new DelegateCommand(_ => set(Constants.Driver.MinUpgrade), _ => this.Value != Constants.Driver.MinUpgrade);
        }

        /// <summary>
        /// Gets the name of the upgrade.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets how far the car is upgraded.
        /// </summary>
        public int Value => this.current();

        /// <summary>
        /// Gets how far the car of the driver takes the upgrade.
        /// </summary>
        public int Capacity => this.capacity();

        /// <summary>
        /// Gets one mark for each step the car takes, <see langword="true"/> for the steps the driver has. An upgrade the savegame holds
        /// beyond what the car takes shows every mark filled.
        /// </summary>
        public IReadOnlyList<bool> Pips => Enumerable.Range(0, this.Capacity).Select(step => step < this.Value).ToList();

        /// <summary>
        /// Gets the upgrade in words, such as "2 of 4".
        /// </summary>
        public string ValueText => this.valueText(this.Value, this.Capacity);

        /// <summary>
        /// Gets a value indicating whether the upgrade differs from what the savegame holds.
        /// </summary>
        public bool IsChanged => this.Value != this.original();

        /// <summary>
        /// Gets the command that takes the upgrade one step up.
        /// </summary>
        public ICommand IncreaseCommand { get; }

        /// <summary>
        /// Gets the command that takes the upgrade one step down.
        /// </summary>
        public ICommand DecreaseCommand { get; }

        /// <summary>
        /// Gets the command that takes the upgrade as far as the car takes it.
        /// </summary>
        public ICommand MaxCommand { get; }

        /// <summary>
        /// Gets the command that takes the upgrade away.
        /// </summary>
        public ICommand NoneCommand { get; }

        /// <summary>
        /// Reads the upgrade and the car again, after the driver changed.
        /// </summary>
        public void Refresh() => this.RaiseAllPropertiesChanged();
    }
}
