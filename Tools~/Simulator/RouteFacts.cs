// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Modio.Simulator {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>What is kept of a run when it is over: how it ended, its moves and its panels. The world that its NPC knew is let go.</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class RouteFacts {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Keeps the facts of a run that is over.</summary>
        public RouteFacts(int number, uint seed, RouteRun run) {
            Number = number;
            Seed = seed;
            Reached = run.Reached;
            Path = run.Path;
            Again = run.Again();
            LastLeaf = run.Leaf;
            var moves = new RouteMove[run.Moves];
            for (int at = 0; at < moves.Length; at++) {
                moves[at] = run.MoveAt(index: at);
            }
            Moves = moves;
        }

        /// <summary>Keeps facts that are given, for the report of runs that were not made here.</summary>
        public RouteFacts(int number, uint seed, bool reached, RouteMove[] moves, HashSet<int> path, float again) {
            Number = number;
            Seed = seed;
            Reached = reached;
            Moves = moves;
            Path = path;
            Again = again;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The number of the run, from 1.</summary>
        public int Number { get; }

        /// <summary>The seed of the run.</summary>
        public uint Seed { get; }

        /// <summary>Which of the four starts of the mind the seed gives.</summary>
        public int Entry => (int)(Seed & 3u);

        /// <summary>True when the goal was got to.</summary>
        public bool Reached { get; }

        /// <summary>The moves, in order.</summary>
        public RouteMove[] Moves { get; }

        /// <summary>The panels that were gone over.</summary>
        public HashSet<int> Path { get; }

        /// <summary>The part of the area gone over that was come to more than one time.</summary>
        public float Again { get; }

        /// <summary>The leaf that the body was in at the end, or none.</summary>
        public int LastLeaf { get; } = -1;
    }
}
