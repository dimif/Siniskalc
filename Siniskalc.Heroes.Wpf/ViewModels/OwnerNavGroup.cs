namespace Siniskalc.Heroes.Wpf.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Siniskalc.Wpf.ViewModels;

    /// <summary>
    /// Builds the node of one owner in the navigation tree of any game: the player's page (or a plain group for what nobody owns, or
    /// a colour with no data of its own), with its "Heroes" group and its "Towns" group.
    /// </summary>
    public static class OwnerNavGroup
    {
        /// <summary>
        /// Adds the node of an owner and the nodes under it to <paramref name="tree"/>, and returns it.
        /// </summary>
        /// <param name="tree">The tree the nodes are registered in.</param>
        /// <param name="ownerName">What the owner is called, "Neutral" for nobody.</param>
        /// <param name="colorHex">The colour of the owner's markers.</param>
        /// <param name="playerIndex">The number of the owner's page, or -1 when it has none (the group only holds heroes and towns).</param>
        /// <param name="owned">Whether a player owns it, which opens the group at first (the many neutral heroes and towns are one click away).</param>
        /// <param name="status">The first part of the summary, such as the days a player has left, or empty.</param>
        /// <param name="heroes">The heroes of the owner.</param>
        /// <param name="castles">The towns of the owner.</param>
        /// <param name="markCastle">Sets what a game shows on the node of a town (badges, notes), or <c>null</c>.</param>
        /// <param name="mines">The mines of the owner in groups (one per resource), or <c>null</c> for a game that shows none.</param>
        /// <param name="dwellings">The dwellings of the owner in groups (one per faction), or <c>null</c> for a game that shows none.</param>
        /// <param name="neutralPage">Whether the owner is what nobody owns and has a page of its own (<paramref name="playerIndex"/> is -1): its node and groups open that page.</param>
        /// <param name="disabledHeroes">The heroes the game keeps out of play (disabled in the map editor), shown in a group of their own after the heroes, or <c>null</c>.</param>
        public static NavNodeViewModel Create(
            NavigationTree tree,
            string ownerName,
            string colorHex,
            int playerIndex,
            bool owned,
            string status,
            IReadOnlyList<NavEntry> heroes,
            IReadOnlyList<NavEntry> castles,
            Action<NavNodeViewModel, int>? markCastle = null,
            IReadOnlyList<NavGroup>? mines = null,
            IReadOnlyList<NavGroup>? dwellings = null,
            bool neutralPage = false,
            IReadOnlyList<NavEntry>? disabledHeroes = null)
        {
            disabledHeroes ??= [];
            mines = NonEmpty(mines);
            dwellings = NonEmpty(dwellings);
            var parts = new List<string>();
            if (status.Length > 0)
            {
                parts.Add(status);
            }

            if (heroes.Count > 0)
            {
                parts.Add($"{heroes.Count} {(heroes.Count == 1 ? "hero" : "heroes")}");
            }

            if (disabledHeroes.Count > 0)
            {
                parts.Add($"{disabledHeroes.Count} disabled");
            }

            if (castles.Count > 0)
            {
                parts.Add($"{castles.Count} {(castles.Count == 1 ? "town" : "towns")}");
            }

            AddCount(parts, mines, "mine", "mines");
            AddCount(parts, dwellings, "dwelling", "dwellings");

            var isPlayer = playerIndex >= 0;
            var hasPage = isPlayer || neutralPage;
            var node = new NavNodeViewModel(
                ownerName,
                string.Join(" · ", parts),
                colorHex,
                isPlayer ? HeroesNavNodeKinds.Player : neutralPage ? HeroesNavNodeKinds.Neutral : NavNodeKind.Group,
                playerIndex,
                onSelected: hasPage ? tree.OnSelected : null)
            {
                DefaultExpanded = owned,
            };
            tree.Register(node);

            if (heroes.Count > 0)
            {
                node.Children.Add(Group(tree, "Heroes", OwnerTabs.Heroes, colorHex, playerIndex, neutralPage, owned, heroes, HeroesNavNodeKinds.Hero, null));
            }

            if (disabledHeroes.Count > 0)
            {
                node.Children.Add(Group(tree, "Disabled heroes", OwnerTabs.DisabledHeroes, colorHex, playerIndex, neutralPage, owned, disabledHeroes, HeroesNavNodeKinds.Hero, null));
            }

            if (castles.Count > 0)
            {
                node.Children.Add(Group(tree, "Towns", OwnerTabs.Towns, colorHex, playerIndex, neutralPage, owned, castles, HeroesNavNodeKinds.Castle, markCastle));
            }

            if (mines.Count > 0)
            {
                node.Children.Add(GroupedSection(tree, "Mines", OwnerTabs.Mines, colorHex, playerIndex, neutralPage, owned, mines, HeroesNavNodeKinds.Mine));
            }

            if (dwellings.Count > 0)
            {
                node.Children.Add(GroupedSection(tree, "Dwellings", OwnerTabs.Dwellings, colorHex, playerIndex, neutralPage, owned, dwellings, HeroesNavNodeKinds.Dwelling));
            }

            node.IsExpanded = node.DefaultExpanded;
            return node;
        }

        private static bool HasPage(int playerIndex, bool neutralPage) => playerIndex >= 0 || neutralPage;

        private static NavNodeKind TabKind(int playerIndex, bool neutralPage) => playerIndex >= 0 ? HeroesNavNodeKinds.PlayerTab : neutralPage ? HeroesNavNodeKinds.NeutralTab : NavNodeKind.Group;

        // The neutral page has no tab for the resources, so its tabs are numbered from the heroes.
        private static int TabOf(int ownerTab, bool neutralPage) => neutralPage ? NeutralTabs.Of(ownerTab) : ownerTab;

        private static IReadOnlyList<NavGroup> NonEmpty(IReadOnlyList<NavGroup>? groups) => (groups ?? []).Where(g => g.Entries.Count > 0).ToList();

        private static void AddCount(List<string> parts, IReadOnlyList<NavGroup> groups, string one, string many)
        {
            var count = groups.Sum(g => g.Entries.Count);
            if (count > 0)
            {
                parts.Add($"{count} {(count == 1 ? one : many)}");
            }
        }

        // A section of an owner whose entries are in groups: "Mines" holds "Gold", which holds the gold mines. The section opens the
        // owner's tab; a group opens the same tab and is not registered, as the tab is the section's.
        private static NavNodeViewModel GroupedSection(
            NavigationTree tree,
            string title,
            int tab,
            string colorHex,
            int playerIndex,
            bool neutralPage,
            bool owned,
            IReadOnlyList<NavGroup> groups,
            NavNodeKind leafKind)
        {
            var section = new NavNodeViewModel(title, groups.Sum(g => g.Entries.Count).ToString(), colorHex, TabKind(playerIndex, neutralPage), playerIndex, TabOf(tab, neutralPage), HasPage(playerIndex, neutralPage) ? tree.OnSelected : null)
            {
                DefaultExpanded = owned,
            };
            tree.Register(section);

            foreach (var group in groups)
            {
                var node = new NavNodeViewModel(group.Title, group.Entries.Count.ToString(), colorHex, HasPage(playerIndex, neutralPage) ? HeroesNavNodeKinds.OwnerSubGroup : NavNodeKind.Group, playerIndex, TabOf(tab, neutralPage), HasPage(playerIndex, neutralPage) ? tree.OnSelected : null);
                foreach (var entry in group.Entries)
                {
                    var leaf = new NavNodeViewModel(entry.Title, entry.Subtitle, colorHex, leafKind, entry.Index, onSelected: tree.OnSelected);
                    node.Children.Add(leaf);
                    tree.Register(leaf);
                }

                section.Children.Add(node);
            }

            section.IsExpanded = section.DefaultExpanded;
            return section;
        }

        private static NavNodeViewModel Group(
            NavigationTree tree,
            string title,
            int tab,
            string colorHex,
            int playerIndex,
            bool neutralPage,
            bool owned,
            IReadOnlyList<NavEntry> entries,
            NavNodeKind kind,
            Action<NavNodeViewModel, int>? mark)
        {
            var group = new NavNodeViewModel(title, entries.Count.ToString(), colorHex, TabKind(playerIndex, neutralPage), playerIndex, TabOf(tab, neutralPage), HasPage(playerIndex, neutralPage) ? tree.OnSelected : null)
            {
                DefaultExpanded = owned,
            };
            tree.Register(group);

            foreach (var entry in entries)
            {
                var child = new NavNodeViewModel(entry.Title, entry.Subtitle, colorHex, kind, entry.Index, onSelected: tree.OnSelected);
                mark?.Invoke(child, entry.Index);
                group.Children.Add(child);
                tree.Register(child);
            }

            group.IsExpanded = group.DefaultExpanded;
            return group;
        }
    }
}
