// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.Route;

namespace Modio.Simulator {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>One move of a run: the row of 13.4.5 that it was picked from, how many tops were in the row, its last step, and the top that it comes to.</summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public readonly struct RouteMove {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a move.</summary>
        public RouteMove(int row, int tops, Step step, int top) {
            Row = row;
            Tops = tops;
            Step = step;
            Top = top;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The row.</summary>
        public int Row { get; }

        /// <summary>How many tops were in the row.</summary>
        public int Tops { get; }

        /// <summary>The last step of the move.</summary>
        public Step Step { get; }

        /// <summary>The key of the top that it comes to.</summary>
        public int Top { get; }
    }
}
