namespace Siniskalc.Wpf.ViewModels
{
    using System.Collections.Generic;
    using System.Windows.Input;
    using Siniskalc.Core.Runtime;

    /// <summary>
    /// One game in the About window: a link with its name, and what the game says about itself when the link is followed.
    /// </summary>
    public sealed class GameAboutViewModel
    {
        private readonly GameAbout about;

        /// <summary>
        /// Initializes a new instance of the <see cref="GameAboutViewModel"/> class.
        /// </summary>
        /// <param name="name">The name of the game.</param>
        /// <param name="about">What the game says about itself.</param>
        /// <param name="show">Shows this game in the window; called when the link is followed.</param>
        public GameAboutViewModel(string name, GameAbout about, ICommand show)
        {
            this.Name = name;
            this.about = about;
            this.ShowCommand = show;
        }

        /// <summary>
        /// Gets the name of the game, the text of its link.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the notices of the game, such as its trademarks.
        /// </summary>
        public IReadOnlyList<string> Notices => this.about.Notices;

        /// <summary>
        /// Gets the command of the link: it shows this game, or hides it when it is the one shown.
        /// </summary>
        public ICommand ShowCommand { get; }
    }
}
