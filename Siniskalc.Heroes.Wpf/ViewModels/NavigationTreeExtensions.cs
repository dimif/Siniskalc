namespace Siniskalc.Heroes.Wpf.ViewModels
{
    using System.Collections.Generic;
    using Siniskalc.Wpf.ViewModels;

    /// <summary>
    /// Finds the nodes of a Heroes of Might and Magic game in a <see cref="NavigationTree"/>, by what they are
    /// (<see cref="HeroesNavNodeKinds"/>).
    /// </summary>
    public static class NavigationTreeExtensions
    {
        /// <summary>
        /// Returns the node of the page of the map's objects.
        /// </summary>
        /// <param name="tree">The tree.</param>
        /// <returns>The node, or <see langword="null"/> when the game has none.</returns>
        public static NavNodeViewModel? MapNode(this NavigationTree tree) => tree.Node(HeroesNavNodeKinds.Map);

        /// <summary>
        /// Returns the node of what nobody owns.
        /// </summary>
        /// <param name="tree">The tree.</param>
        /// <returns>The node, or <see langword="null"/> when the game has none.</returns>
        public static NavNodeViewModel? NeutralNode(this NavigationTree tree) => tree.Node(HeroesNavNodeKinds.Neutral, -1);

        /// <summary>
        /// Returns the nodes of the players, by the player's number.
        /// </summary>
        /// <param name="tree">The tree.</param>
        /// <returns>The nodes.</returns>
        public static IEnumerable<KeyValuePair<int, NavNodeViewModel>> PlayerNodes(this NavigationTree tree) => tree.NodesOf(HeroesNavNodeKinds.Player);

        /// <summary>
        /// Returns the nodes of the castles, by the castle's number.
        /// </summary>
        /// <param name="tree">The tree.</param>
        /// <returns>The nodes.</returns>
        public static IEnumerable<KeyValuePair<int, NavNodeViewModel>> CastleNodes(this NavigationTree tree) => tree.NodesOf(HeroesNavNodeKinds.Castle);

        /// <summary>
        /// Returns the node of a hero.
        /// </summary>
        /// <param name="tree">The tree.</param>
        /// <param name="heroIndex">The number of the hero.</param>
        /// <returns>The node, or <see langword="null"/> if there is none.</returns>
        public static NavNodeViewModel? HeroNode(this NavigationTree tree, int heroIndex) => tree.Node(HeroesNavNodeKinds.Hero, heroIndex);

        /// <summary>
        /// Returns the node of a player.
        /// </summary>
        /// <param name="tree">The tree.</param>
        /// <param name="playerIndex">The number of the player.</param>
        /// <returns>The node, or <see langword="null"/> if there is none.</returns>
        public static NavNodeViewModel? PlayerNode(this NavigationTree tree, int playerIndex) => tree.Node(HeroesNavNodeKinds.Player, playerIndex);

        /// <summary>
        /// Returns the node of the player's resources (tab 0), heroes (1) or towns (2), or the player's node when it has no such group.
        /// </summary>
        /// <param name="tree">The tree.</param>
        /// <param name="playerIndex">The number of the player.</param>
        /// <param name="tab">The tab of the player's page.</param>
        /// <returns>The node, or <see langword="null"/> if the player has none.</returns>
        public static NavNodeViewModel? PlayerTabNode(this NavigationTree tree, int playerIndex, int tab) =>
            tree.Node(HeroesNavNodeKinds.PlayerTab, playerIndex, tab) ?? tree.PlayerNode(playerIndex);

        /// <summary>
        /// Returns the node of a castle.
        /// </summary>
        /// <param name="tree">The tree.</param>
        /// <param name="castleIndex">The number of the castle.</param>
        /// <returns>The node, or <see langword="null"/> if there is none.</returns>
        public static NavNodeViewModel? CastleNode(this NavigationTree tree, int castleIndex) => tree.Node(HeroesNavNodeKinds.Castle, castleIndex);

        /// <summary>
        /// Returns the node of the tab <paramref name="tab"/> of the neutral page, or the neutral node when it has no such group. A colour
        /// that has no page of its own has a neutral-style page too, told apart by <paramref name="owner"/> (-1 for what nobody owns).
        /// </summary>
        /// <param name="tree">The tree.</param>
        /// <param name="tab">The tab of the neutral page (see <c>NeutralTabs</c>).</param>
        /// <param name="owner">The number of the colour with a neutral-style page; -1 for what nobody owns.</param>
        /// <returns>The node, or <see langword="null"/> if there is none.</returns>
        public static NavNodeViewModel? NeutralTabNode(this NavigationTree tree, int tab, int owner = -1) =>
            tree.Node(HeroesNavNodeKinds.NeutralTab, owner, tab) ?? tree.Node(HeroesNavNodeKinds.Neutral, owner);

        /// <summary>
        /// Returns the node of a mine.
        /// </summary>
        /// <param name="tree">The tree.</param>
        /// <param name="mineIndex">The number of the mine.</param>
        /// <returns>The node, or <see langword="null"/> if there is none.</returns>
        public static NavNodeViewModel? MineNode(this NavigationTree tree, int mineIndex) => tree.Node(HeroesNavNodeKinds.Mine, mineIndex);

        /// <summary>
        /// Returns the node of a dwelling.
        /// </summary>
        /// <param name="tree">The tree.</param>
        /// <param name="dwellingIndex">The number of the dwelling.</param>
        /// <returns>The node, or <see langword="null"/> if there is none.</returns>
        public static NavNodeViewModel? DwellingNode(this NavigationTree tree, int dwellingIndex) => tree.Node(HeroesNavNodeKinds.Dwelling, dwellingIndex);
    }
}
