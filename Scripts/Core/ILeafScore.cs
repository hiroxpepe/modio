// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Interfaces

    /// <summary>
    /// The score of a goal leaf, for the search that takes the goal leaf with the least score (TASK-110).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public interface ILeafScore {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>The score of the leaf, with the cost of the way to it. The least score is taken.</summary>
        double Of(int leaf, double cost);
    }
}
