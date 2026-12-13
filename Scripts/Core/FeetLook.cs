// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Tells when the body must look down at its feet (TASK-093, §11.7.11): on the ground, when one of the
    /// 9 cells in the layer under the feet is not seen, and once for each cell that the body stands in.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class FeetLook {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The reason that the log gives for a look down.</summary>
        public const string REASON = "feet_not_seen";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        // The cell that the last look down was made in.
        bool _has;
        int _i, _j, _k;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>True when the eye must look down now.</summary>
        public bool Needed(CellMap map, float x, float feet, float z, bool grounded) {
            if (!grounded) {
                return false;
            }
            int i = (int)System.Math.Floor(x);
            int j = (int)System.Math.Floor(z);
            int k = (int)System.Math.Ceiling(feet - CellGuide.FEET_ROOM) - 1;
            if (_has && i == _i && k == _k && j == _j) {
                return false;
            }
            for (int across = -1; across <= 1; across++) {
                for (int ahead = -1; ahead <= 1; ahead++) {
                    if (!map.IsSeen(i: i + across, k: k, j: j + ahead)) {
                        _has = true;
                        _i = i;
                        _k = k;
                        _j = j;
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
