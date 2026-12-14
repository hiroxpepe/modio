// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The habit of a run: the seed picks one way for each of Goal, Edge and Look (docs/route_points_spec.md 5,
    /// rule G; TASK-088). A seed of 0 picks the first way, which is what the code did before.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Habit {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        // The cell number that the habit gives to the chance, so that it is not the number of a real cell.
        const int SALT = -3;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The point Goal.</summary>
        public const int GOAL = 1;

        /// <summary>The point Edge.</summary>
        public const int EDGE = 2;

        /// <summary>The point Look.</summary>
        public const int LOOK = 3;

        /// <summary>How many ways Goal has.</summary>
        public const int GOAL_WAYS = 3;

        /// <summary>How many ways Edge has.</summary>
        public const int EDGE_WAYS = 6;

        /// <summary>How many ways Look has.</summary>
        public const int LOOK_WAYS = 4;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The way, from 0 to ways less 1, that the seed picks for the point; 0 when there is no seed.</summary>
        public static int Of(uint seed, int point, int ways) {
            if (seed == 0u || ways <= 1) {
                return 0;
            }
            int way = (int)(Chance.Unit(seed: seed, cell: SALT, step: point) * ways);
            return way >= ways ? ways - 1 : way;
        }
    }
}
