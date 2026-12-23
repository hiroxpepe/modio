// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.World {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Whether the eye must look down at the feet: when a place round the feet is not seen, one time for each root cell.
    /// The world of the game and the route simulator both ask it (docs/route_sim_spec.md 3.1).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class FeetLook {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far under the feet the points are that are looked at.</summary>
        const float UNDER = 0.1f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Known _know;

        /// <summary>The root cell of the last true.</summary>
        int _i, _j, _k;

        bool _has;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes it over what an NPC knows.</summary>
        public FeetLook(Known know) {
            _know = know;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>True when the eye must look down at the feet.</summary>
        public bool Needed(float x, float feet, float z, bool grounded) {
            if (!grounded) {
                return false;
            }
            int i = (int)System.Math.Floor(x);
            int j = (int)System.Math.Floor(z);
            float under = feet - UNDER;
            int k = (int)System.Math.Floor(under);
            if (_has && i == _i && j == _j && k == _k) {
                return false;
            }
            for (int across = -1; across <= 1; across++) {
                for (int ahead = -1; ahead <= 1; ahead++) {
                    if (_know.IsUnseenAt(x: i + across + 0.5f, y: under, z: j + ahead + 0.5f)) {
                        _has = true;
                        _i = i;
                        _j = j;
                        _k = k;
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
