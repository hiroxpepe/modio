// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Enums [noun]

    /// <summary>Where a piece is from the body: under, over, or on one side. North is +z, east is +x.</summary>
    public enum TouchSide {
        Under,

        Over,

        North,

        East,

        South,

        West
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Touch, the body's own feel (modio TASK-051): the side of a piece from
    /// the normal of a contact. See docs/modio_spec.md 5.7.1.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Touch {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The up part of a normal at or over which the piece is under the body (45 degrees).</summary>
        public const float UP_MOST = 0.707f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>Where the piece is from the body, for a normal that points from the piece to the body.</summary>
        public static TouchSide SideOf(Vector3 normal) {
            if (normal.Y >= UP_MOST) {
                return TouchSide.Under;
            }
            if (normal.Y <= -UP_MOST) {
                return TouchSide.Over;
            }
            float x_size = normal.X < 0f ? -normal.X : normal.X;
            float z_size = normal.Z < 0f ? -normal.Z : normal.Z;
            if (z_size >= x_size) {
                return normal.Z < 0f ? TouchSide.North : TouchSide.South;
            }
            return normal.X < 0f ? TouchSide.East : TouchSide.West;
        }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What the body touches now (modio TASK-051): the piece stood on, the
    /// pieces it is against, and the pieces the RayBox is in. Arrays made
    /// once; no call makes garbage.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class TouchState {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many pieces against the body are kept.</summary>
        public const int AGAINST_MOST = 8;

        /// <summary>How many pieces the RayBox is in are kept.</summary>
        public const int RAY_MOST = 8;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The id of each piece against the body.</summary>
        readonly int[] _against_id = new int[AGAINST_MOST];

        /// <summary>The side of each piece against the body.</summary>
        readonly TouchSide[] _against_side = new TouchSide[AGAINST_MOST];

        /// <summary>The id of each piece the RayBox is in.</summary>
        readonly int[] _ray_id = new int[RAY_MOST];

        /// <summary>How many of _ray_id are kept.</summary>
        int _ray_count;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The id of the piece stood on, or 0.</summary>
        public int Standing { get; private set; }

        /// <summary>How many pieces the body is against.</summary>
        public int AgainstCount { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>The body touches a piece on a side: Under makes it the piece stood on; Over is not kept.</summary>
        public void Touch(int piece_id, TouchSide side) {
            if (side == TouchSide.Under) {
                Standing = piece_id;
                takeAgainst(piece_id: piece_id);
                return;
            }
            if (side == TouchSide.Over) {
                return;
            }
            for (int i = 0; i < AgainstCount; i++) {
                if (_against_id[i] == piece_id) {
                    _against_side[i] = side;
                    return;
                }
            }
            if (AgainstCount < AGAINST_MOST) {
                _against_id[AgainstCount] = piece_id;
                _against_side[AgainstCount] = side;
                AgainstCount++;
            }
        }

        /// <summary>The body no longer touches a piece.</summary>
        public void Leave(int piece_id) {
            if (Standing == piece_id) {
                Standing = 0;
            }
            takeAgainst(piece_id: piece_id);
        }

        /// <summary>The RayBox goes into a piece.</summary>
        public void RayIn(int piece_id) {
            if (IsRayIn(piece_id: piece_id) || _ray_count >= RAY_MOST) {
                return;
            }
            _ray_id[_ray_count] = piece_id;
            _ray_count++;
        }

        /// <summary>The RayBox comes out of a piece.</summary>
        public void RayOut(int piece_id) {
            for (int i = 0; i < _ray_count; i++) {
                if (_ray_id[i] == piece_id) {
                    _ray_count--;
                    _ray_id[i] = _ray_id[_ray_count];
                    return;
                }
            }
        }

        /// <summary>True when the RayBox is in the piece.</summary>
        public bool IsRayIn(int piece_id) {
            for (int i = 0; i < _ray_count; i++) {
                if (_ray_id[i] == piece_id) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>The piece against the body at a place in the list, and its side.</summary>
        public void AgainstAt(int index, out int piece_id, out TouchSide side) {
            piece_id = _against_id[index];
            side = _against_side[index];
        }

        /// <summary>True when the body is against the piece.</summary>
        public bool IsAgainst(int piece_id) {
            for (int i = 0; i < AgainstCount; i++) {
                if (_against_id[i] == piece_id) {
                    return true;
                }
            }
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Takes a piece out of the pieces against the body.</summary>
        void takeAgainst(int piece_id) {
            for (int i = 0; i < AgainstCount; i++) {
                if (_against_id[i] == piece_id) {
                    AgainstCount--;
                    _against_id[i] = _against_id[AgainstCount];
                    _against_side[i] = _against_side[AgainstCount];
                    return;
                }
            }
        }
    }
}
