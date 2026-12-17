// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.World;

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What the guide writes in the note about the edges of what is known: the counts at the end of the guide, and the points round
    /// a leaf after a turn, so that the cause can be read (docs/modio_spec.md 13.5).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class EdgeNotes {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far round the body the edge leaves are counted for the note of a turn (m).</summary>
        const float NEAR_EDGES = 3f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Trail _trail;
        readonly Tree _tree;

        /// <summary>The leaves of a root cell, for the counts of the notes.</summary>
        readonly int[] _scan = new int[Tree.LEAVES_IN_ROOT];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the notes for a guide.</summary>
        public EdgeNotes(Trail trail, Tree tree) {
            _trail = trail;
            _tree = tree;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Puts in the note at the end of the guide the counts of what is known, so that the cause can be read.</summary>
        public void End() {
            Note note = _trail.Note;
            int known = 0, edges = 0;
            if (_trail.Known is not null) {
                count(from_across: _tree.FirstAcross, to_across: _tree.FirstAcross + _tree.RootsAcross - 1, from_ahead: _tree.FirstAhead, to_ahead: _tree.FirstAhead + _tree.RootsAhead - 1,
                    at_x: 0f, at_z: 0f, near: 0f, own: Tree.NO_LEAF, known: out known, edges: out edges, fresh: out _);
            }
            note.Write(text: " known ");
            note.Put(value: known);
            note.Write(text: " edges ");
            note.Put(value: edges);
            note.Write(text: " done ");
            note.Put(value: _trail.Done.Count);
            note.Write(text: " blocked ");
            note.Put(value: _trail.Blocked.Count);
            note.Write(text: " home (");
            note.Put(value: (long)System.Math.Floor(_trail.HomeX));
            note.Write(letter: ',');
            note.Put(value: (long)System.Math.Floor(_trail.HomeZ));
            note.Write(letter: ')');
        }

        /// <summary>Puts in the note, after a turn, which of the eight points round the leaf are not seen and how many edges are near.</summary>
        public void Around(int leaf) {
            Known? know = _trail.Known;
            if (know is null || !_tree.Stand(leaf: leaf, x: out float place_x, z: out float place_z)) {
                return;
            }
            Note note = _trail.Note;
            float half = _tree.Size(leaf: leaf) / 2f;
            float middle_y = _tree.LowUp(leaf: leaf) + half;
            float out_to = half + Trail.PROBE;
            int unseen = 0;
            for (int across = -1; across <= 1; across++) {
                for (int ahead = -1; ahead <= 1; ahead++) {
                    if ((across != 0 || ahead != 0) && !know.IsSeenAt(x: place_x + (across * out_to), y: middle_y, z: place_z + (ahead * out_to))) {
                        unseen++;
                    }
                }
            }
            note.Write(text: " unseen ");
            note.Put(value: unseen);
            note.Write(letter: ' ');
            for (int across = -1; across <= 1; across++) {
                for (int ahead = -1; ahead <= 1; ahead++) {
                    if (across != 0 || ahead != 0) {
                        note.Write(letter: know.IsSeenAt(x: place_x + (across * out_to), y: middle_y, z: place_z + (ahead * out_to)) ? '0' : '1');
                    }
                }
            }
            int from_across = (int)System.Math.Floor(place_x - NEAR_EDGES), to_across = (int)System.Math.Floor(place_x + NEAR_EDGES);
            int from_ahead = (int)System.Math.Floor(place_z - NEAR_EDGES), to_ahead = (int)System.Math.Floor(place_z + NEAR_EDGES);
            count(from_across: System.Math.Max(from_across, _tree.FirstAcross), to_across: System.Math.Min(to_across, _tree.FirstAcross + _tree.RootsAcross - 1),
                from_ahead: System.Math.Max(from_ahead, _tree.FirstAhead), to_ahead: System.Math.Min(to_ahead, _tree.FirstAhead + _tree.RootsAhead - 1),
                at_x: place_x, at_z: place_z, near: NEAR_EDGES, own: leaf, known: out _, edges: out int edges, fresh: out int fresh);
            note.Write(text: " edges ");
            note.Put(value: edges);
            note.Write(text: " fresh ");
            note.Put(value: fresh);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// Counts the floor leaves in the roots of the range that are seen (known), that are edges to go to (edges) and of those the ones that are not
        /// stood in (fresh). With near above 0 only the leaves whose place to stand at is within near of (at_x, at_z) are counted, and the leaf own is left out.
        /// </summary>
        void count(int from_across, int to_across, int from_ahead, int to_ahead, float at_x, float at_z, float near, int own, out int known, out int edges, out int fresh) {
            known = 0;
            edges = 0;
            fresh = 0;
            for (int across = from_across; across <= to_across; across++) {
                for (int up = _tree.FirstUp; up < _tree.FirstUp + _tree.RootsUp; up++) {
                    for (int ahead = from_ahead; ahead <= to_ahead; ahead++) {
                        int many = _tree.LeavesIn(across: across, up: up, ahead: ahead, leaves: _scan);
                        for (int at = 0; at < many; at++) {
                            int leaf = _scan[at];
                            if (leaf == own || !_tree.Floor(leaf: leaf) || !_tree.Stand(leaf: leaf, x: out float place_x, z: out float place_z)) {
                                continue;
                            }
                            if (near > 0f && ((place_x - at_x) * (place_x - at_x)) + ((place_z - at_z) * (place_z - at_z)) > near * near) {
                                continue;
                            }
                            if (_trail.SeenMiddle(leaf: leaf)) {
                                known++;
                            }
                            if (_trail.IsEdge(leaf: leaf) && !_trail.Done.Has(leaf: leaf) && !_trail.Blocked.Has(leaf: leaf)) {
                                edges++;
                                if (!_trail.Stood.Has(leaf: leaf)) {
                                    fresh++;
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
