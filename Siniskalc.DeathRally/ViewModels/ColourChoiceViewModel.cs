namespace Siniskalc.DeathRally.ViewModels
{
    using System.Windows.Input;

    /// <summary>
    /// One colour a car can be painted in: its number in the savegame, how it looks, and the command that paints the car of the driver.
    /// </summary>
    public sealed class ColourChoiceViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ColourChoiceViewModel"/> class.
        /// </summary>
        /// <param name="index">The number of the colour in the record of a driver.</param>
        /// <param name="hex">The colour as <c>#RRGGBB</c>.</param>
        /// <param name="toolTip">What the pointer says over the colour.</param>
        /// <param name="selectCommand">Paints the car of the driver in this colour.</param>
        public ColourChoiceViewModel(int index, string hex, string toolTip, ICommand selectCommand)
        {
            this.ToolTip = toolTip;
            this.Index = index;
            this.Hex = hex;
            this.SelectCommand = selectCommand;
        }

        /// <summary>
        /// Gets the number of the colour in the record of a driver.
        /// </summary>
        public int Index { get; }

        /// <summary>
        /// Gets the colour as <c>#RRGGBB</c>.
        /// </summary>
        public string Hex { get; }

        /// <summary>
        /// Gets what the pointer says over the colour.
        /// </summary>
        public string ToolTip { get; }

        /// <summary>
        /// Gets the command that paints the car of the driver in this colour.
        /// </summary>
        public ICommand SelectCommand { get; }
    }
}
