// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Interfaces

    /// <summary>
    /// The score of a goal cell, for the search that takes the goal cell with the least score (TASK-088). The
    /// guide holds one for each way of Edge, so that no function is made on each call.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public interface ICellScore {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>The score of the cell, with the cost of the way to it. The least score is taken.</summary>
        double Of(int i, int k, int j, double cost);
    }
}
