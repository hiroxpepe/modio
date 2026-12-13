// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The one stub mind that lives through all the levels, so the doors of the route are carried from run to
    /// run (docs/route_points_spec.md 5, rule C). A static field is kept when a scene is loaded.
    /// See TASK-082 in TASKLIST.md.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class SharedMind {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>The one mind; null until the first call of Get, and again after Reset.</summary>
        static StubMind? _mind;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The one mind, made at the first call and at the middle.</summary>
        public static StubMind Get() {
            return _mind ??= new StubMind();
        }

        /// <summary>Drops the mind, so that the next call of Get gives a new one at the middle.</summary>
        public static void Reset() {
            _mind = null;
        }
    }
}
