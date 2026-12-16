// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// One flag for each leaf of a cell tree, for the guide (done, looked round, stood in, blocked; docs/modio_spec.md 13.5; TASK-111).
    /// A leaf is marked when it or any cell above it is marked, so a cut leaf gives its flag to its children.
    /// No garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class LeafMarks {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly CellTree _tree;
        readonly bool[] _marked;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the flags for the leaves of a tree.</summary>
        public LeafMarks(CellTree tree) {
            _tree = tree;
            _marked = new bool[tree.LeafRoom];
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many leaves have been marked (a leaf marked twice is counted once).</summary>
        public int Count { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Marks a leaf.</summary>
        public void Set(int leaf) {
            if (leaf >= 0 && leaf < _marked.Length && !_marked[leaf]) {
                _marked[leaf] = true;
                Count++;
            }
        }

        /// <summary>True when the leaf, or a cell above it, is marked.</summary>
        public bool Has(int leaf) {
            while (leaf != CellTree.NO_LEAF) {
                if (leaf >= 0 && leaf < _marked.Length && _marked[leaf]) {
                    return true;
                }
                leaf = _tree.Parent(leaf: leaf);
            }
            return false;
        }
    }
}
