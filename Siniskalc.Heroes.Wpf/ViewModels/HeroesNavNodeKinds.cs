namespace Siniskalc.Heroes.Wpf.ViewModels
{
    using Siniskalc.Wpf.ViewModels;

    /// <summary>
    /// The kinds of node of the navigation tree of a Heroes of Might and Magic game, beside those every game has
    /// (<see cref="NavNodeKind.Group"/>, <see cref="NavNodeKind.Overview"/>).
    /// </summary>
    public static class HeroesNavNodeKinds
    {
        /// <summary>A player; its number is that of the player's colour.</summary>
        public static readonly NavNodeKind Player = new("Player");

        /// <summary>A hero; its number is that of the hero's record.</summary>
        public static readonly NavNodeKind Hero = new("Hero");

        /// <summary>A castle; its number is that of the castle's record.</summary>
        public static readonly NavNodeKind Castle = new("Castle");

        /// <summary>The page of the objects of the map.</summary>
        public static readonly NavNodeKind Map = new("Map");

        /// <summary>A tab of the page of a player (its heroes, its towns, ...).</summary>
        public static readonly NavNodeKind PlayerTab = new("PlayerTab");

        /// <summary>What nobody owns, or a colour that has a page of that style.</summary>
        public static readonly NavNodeKind Neutral = new("Neutral");

        /// <summary>A tab of the neutral page.</summary>
        public static readonly NavNodeKind NeutralTab = new("NeutralTab");

        /// <summary>A mine; its number is that of the mine.</summary>
        public static readonly NavNodeKind Mine = new("Mine");

        /// <summary>A creature dwelling; its number is that of the dwelling.</summary>
        public static readonly NavNodeKind Dwelling = new("Dwelling");

        /// <summary>A group under an owner (its heroes, its mines) that opens the tab with that list.</summary>
        public static readonly NavNodeKind OwnerSubGroup = new("OwnerSubGroup");

        /// <summary>A section of the page of the map.</summary>
        public static readonly NavNodeKind MapSection = new("MapSection");

        /// <summary>One object of a section of the map.</summary>
        public static readonly NavNodeKind MapObject = new("MapObject");
    }
}
