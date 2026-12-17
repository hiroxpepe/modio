// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>One step over the leaves: its kind, the leaf it ends in, and how far a jump goes (TASK-109).</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct Step {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a step.</summary>
        public Step(CellMove move, int leaf, float length) {
            Move = move;
            Leaf = leaf;
            Length = length;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The kind of the step.</summary>
        public CellMove Move { get; }

        /// <summary>The leaf it ends in.</summary>
        public int Leaf { get; }

        /// <summary>How far, in m, a jump goes from the place to stand at to the place to land at; 0 for the others.</summary>
        public float Length { get; }
    }
}
