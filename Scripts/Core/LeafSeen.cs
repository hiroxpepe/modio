// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The flags of what the NPC has seen, kept for each leaf of a cell tree (docs/modio_spec.md 13.5; TASK-111).
    /// A leaf is seen when it or any cell above it is marked, so a cut leaf gives its flag to its children.
    /// No garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class LeafSeen {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly CellTree _tree;
        readonly bool[] _seen;
        readonly bool[] _view;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the flags for the leaves of a tree.</summary>
        public LeafSeen(CellTree tree) {
            _tree = tree;
            _seen = new bool[tree.LeafRoom];
            _view = new bool[tree.LeafRoom];
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Marks a leaf as seen.</summary>
        public void Mark(int leaf) {
            if (leaf >= 0 && leaf < _seen.Length) {
                _seen[leaf] = true;
            }
        }

        /// <summary>Marks a leaf as in view now. A leaf that is not seen is not marked.</summary>
        public void MarkView(int leaf) {
            if (leaf >= 0 && leaf < _view.Length && IsSeen(leaf: leaf)) {
                _view[leaf] = true;
            }
        }

        /// <summary>Clears the leaves in view.</summary>
        public void ClearView() {
            System.Array.Clear(_view, 0, _view.Length);
        }

        /// <summary>True when the leaf, or a cell above it, is marked as seen.</summary>
        public bool IsSeen(int leaf) {
            while (leaf != CellTree.NO_LEAF) {
                if (leaf >= 0 && leaf < _seen.Length && _seen[leaf]) {
                    return true;
                }
                leaf = _tree.Parent(leaf: leaf);
            }
            return false;
        }

        /// <summary>True when the leaf is seen and is marked in view now.</summary>
        public bool IsInView(int leaf) {
            return leaf >= 0 && leaf < _view.Length && _view[leaf] && IsSeen(leaf: leaf);
        }
    }
}
