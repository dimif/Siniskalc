namespace Siniskalc.Wpf.ViewModels
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using Siniskalc.Core.Data;

    /// <summary>
    /// The tree the user picks pages from: the game (what the savefile contains), which holds what the game has to show, in general one
    /// node per player. A game fills it through an <see cref="INavigationBuilder{TGame}"/>; the tree keeps the nodes by what they
    /// stand for, applies the filter, reveals a node and marks the nodes that have unsaved edits.
    /// </summary>
    public sealed class NavigationTree
    {
        private readonly IReadOnlyDictionary<NavNodeKind, ChunkKind> chunkKinds;
        private readonly Dictionary<NavNodeKind, NavNodeViewModel> byKind = [];
        private readonly Dictionary<(NavNodeKind Kind, int Index), NavNodeViewModel> byIndex = [];
        private readonly Dictionary<(NavNodeKind Kind, int Index, int Tab), NavNodeViewModel> byTab = [];
        private string filter = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationTree"/> class.
        /// </summary>
        /// <param name="onSelected">Called with the node when the user picks one.</param>
        /// <param name="chunkKinds">The kind of chunk a node of each kind stands for, to mark the nodes whose chunk has edits.</param>
        public NavigationTree(Action<NavNodeViewModel> onSelected, IReadOnlyDictionary<NavNodeKind, ChunkKind> chunkKinds)
        {
            this.OnSelected = onSelected;
            this.chunkKinds = chunkKinds;
        }

        /// <summary>
        /// Gets what is called with a node the user picks, for the builder to give to the nodes that are pages.
        /// </summary>
        public Action<NavNodeViewModel> OnSelected { get; }

        /// <summary>
        /// Gets the top level nodes: the game, which holds the rest.
        /// </summary>
        public ObservableCollection<NavNodeViewModel> Nodes { get; } = [];

        /// <summary>
        /// Gets the node of the overview page, or <see langword="null"/> until the tree is built.
        /// </summary>
        public NavNodeViewModel? Overview { get; private set; }

        /// <summary>
        /// Returns the node of a kind, for a kind the tree has one node of (the last one registered, when it has several).
        /// </summary>
        /// <param name="kind">The kind of node.</param>
        /// <returns>The node, or <see langword="null"/> if the tree has none of that kind.</returns>
        public NavNodeViewModel? Node(NavNodeKind kind) => this.byKind.GetValueOrDefault(kind);

        /// <summary>
        /// Returns the node of a kind with a number: the node of a record, whatever its tab (the last one registered, when several
        /// nodes of the kind have the number).
        /// </summary>
        /// <param name="kind">The kind of node.</param>
        /// <param name="index">The number of the node (<see cref="NavNodeViewModel.Index"/>).</param>
        /// <returns>The node, or <see langword="null"/> if there is none.</returns>
        public NavNodeViewModel? Node(NavNodeKind kind, int index) => this.byIndex.GetValueOrDefault((kind, index));

        /// <summary>
        /// Returns the node of a kind with a number and a tab.
        /// </summary>
        /// <param name="kind">The kind of node.</param>
        /// <param name="index">The number of the node (<see cref="NavNodeViewModel.Index"/>).</param>
        /// <param name="tab">The tab of the page the node opens (<see cref="NavNodeViewModel.Tab"/>).</param>
        /// <returns>The node, or <see langword="null"/> if there is none.</returns>
        public NavNodeViewModel? Node(NavNodeKind kind, int index, int tab) => this.byTab.GetValueOrDefault((kind, index, tab));

        /// <summary>
        /// Returns the nodes of a kind, each with its number.
        /// </summary>
        /// <param name="kind">The kind of node.</param>
        /// <returns>The nodes by their number.</returns>
        public IEnumerable<KeyValuePair<int, NavNodeViewModel>> NodesOf(NavNodeKind kind) =>
            this.byIndex.Where(pair => pair.Key.Kind == kind).Select(pair => KeyValuePair.Create(pair.Key.Index, pair.Value));

        /// <summary>
        /// Empties the tree, for the builder to fill it again.
        /// </summary>
        public void Clear()
        {
            this.Nodes.Clear();
            this.Overview = null;
            this.byKind.Clear();
            this.byIndex.Clear();
            this.byTab.Clear();
        }

        /// <summary>
        /// Makes <paramref name="node"/> the root of the tree.
        /// </summary>
        /// <param name="node">The node of the game.</param>
        public void SetOverview(NavNodeViewModel node)
        {
            this.Overview = node;
            this.Nodes.Add(node);
        }

        /// <summary>
        /// Remembers <paramref name="node"/> by what it stands for, so the editor can find it again: a hero, a castle, a player or a
        /// tab of a player's page, a mine or a dwelling.
        /// </summary>
        /// <param name="node">The node to remember.</param>
        public void Register(NavNodeViewModel node)
        {
            this.byKind[node.Kind] = node;
            this.byIndex[(node.Kind, node.Index)] = node;
            this.byTab[(node.Kind, node.Index, node.Tab)] = node;
        }

        /// <summary>
        /// Narrows the tree to the nodes matching <paramref name="text"/>.
        /// </summary>
        /// <param name="text">The text to look for in the titles; empty to show every node.</param>
        public void ApplyFilter(string text)
        {
            this.filter = text ?? string.Empty;
            foreach (var node in this.Nodes)
            {
                node.ApplyFilter(this.filter);
            }
        }

        /// <summary>
        /// Applies the filter that was set to the nodes that were built since.
        /// </summary>
        public void ReapplyFilter()
        {
            if (this.filter.Length > 0)
            {
                this.ApplyFilter(this.filter);
            }
        }

        /// <summary>
        /// Selects <paramref name="node"/> and makes sure it is on screen: the nodes above it may be collapsed.
        /// </summary>
        /// <param name="node">The node to show, or <see langword="null"/> for none.</param>
        public void Reveal(NavNodeViewModel? node)
        {
            if (node == null)
            {
                return;
            }

            foreach (var ancestor in this.Nodes.SelectMany(n => Ancestors(n, node)))
            {
                ancestor.IsExpanded = true;
            }

            node.IsSelected = true;
        }

        /// <summary>
        /// Marks the nodes whose chunk has <paramref name="changes"/> (the kinds of chunk the tree was given), and the nodes above them.
        /// </summary>
        /// <param name="changes">The pending changes.</param>
        public void MarkChanges(IEnumerable<PendingChange> changes)
        {
            var changed = changes.Select(c => (c.Kind, c.Index)).ToHashSet();

            foreach (var node in this.Nodes)
            {
                this.Mark(node, changed);
            }
        }

        private static IEnumerable<NavNodeViewModel> Ancestors(NavNodeViewModel from, NavNodeViewModel target)
        {
            foreach (var child in from.Children)
            {
                if (child == target)
                {
                    return [from];
                }

                var path = Ancestors(child, target).ToList();
                if (path.Count > 0)
                {
                    return path.Append(from);
                }
            }

            return [];
        }

        private bool Mark(NavNodeViewModel node, HashSet<(ChunkKind Kind, int Index)> changed)
        {
            var below = false;
            foreach (var child in node.Children)
            {
                below |= this.Mark(child, changed);
            }

            var own = this.chunkKinds.TryGetValue(node.Kind, out var kind) && changed.Contains((kind, node.Index));

            node.HasChanges = own || below;
            return node.HasChanges;
        }
    }
}
