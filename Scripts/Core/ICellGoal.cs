// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Interfaces

    /// <summary>
    /// The goal of a search of the nearest cell (TASK-078, §11.7.10): an object that says if a cell is
    /// one to stop at, so that no function is made on each call.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public interface ICellGoal {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>True when the search is to stop at the cell.</summary>
        bool IsGoal(int i, int k, int j);
    }
}
