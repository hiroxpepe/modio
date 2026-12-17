// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Interfaces

    /// <summary>
    /// The goal of a search of the nearest leaf (TASK-110, docs/modio_spec.md 13.4): an object that says if a floor leaf is
    /// one to stop at, so that no function is made on each call.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public interface IGoal {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>True when the search is to stop at the leaf.</summary>
        bool IsGoal(int leaf);
    }
}
