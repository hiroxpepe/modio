// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The near tops that the guide may go to (rule H, docs/modio_spec.md 13.5 and 13.38): the nearest seen floor leaf of another top,
    /// at most NEAR_TOP from the body, that the search reaches with any step.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Tops {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far, across and ahead, a near top may be from the body, in metres (docs/modio_spec.md 13.38.4).</summary>
        public const float NEAR_TOP = 6f;

        /// <summary>How many near tops the pick by the seed is made among (docs/modio_spec.md 13.38.8).</summary>
        public const int NEAR_MOST = 16;

        /// <summary>How many times the cost of the first near top a near top may cost and still be picked from (docs/modio_spec.md 13.38.8).</summary>
        public const float NEAR_BAND = 2f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Trail _trail;
        readonly Tree _tree;
        readonly Search _search;
        readonly TopGoal _goal;

        /// <summary>The first leaf of each near top, by cost, that the pick by the seed is made among.</summary>
        readonly int[] _near = new int[NEAR_MOST];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the tops for a guide.</summary>
        public Tops(Trail trail, Tree tree, Search search) {
            _trail = trail;
            _tree = tree;
            _search = search;
            _goal = new TopGoal(tops: this);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True when the mind wants the top.</summary>
        public bool Wants { get; set; }

        /// <summary>True when a top is picked and the way that is taken goes to it, but the note has not said so.</summary>
        public bool Picked { get; private set; }

        /// <summary>True when the way that is taken goes to a top.</summary>
        public bool On { get; private set; }

        /// <summary>The top leaf that is picked.</summary>
        public int Leaf { get; private set; } = Tree.NO_LEAF;

        /// <summary>How many tops have been taken as the stop in this run: the pick by the seed moves with it.</summary>
        public int Stops { get; private set; }

        /// <summary>The floor leaves that the search of the last Find asked about, the leaves that the search reaches (13.42).</summary>
        public int Asked => _goal.Asked;

        /// <summary>The floor leaves that the last Find left out because they are stood in, done or blocked (13.42).</summary>
        public int LeftMarked => _goal.Marked;

        /// <summary>The floor leaves that the last Find left out because of the forward rule (13.42).</summary>
        public int LeftForward => _goal.Forward;

        /// <summary>The floor leaves that the last Find left out because they are far from the body (13.42).</summary>
        public int LeftFar => _goal.Far;

        /// <summary>The floor leaves that the last Find left out because of their top number (13.42).</summary>
        public int LeftKey => _goal.Key;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// The nearest seen near top (a floor leaf of another top than the body is on, at most NEAR_TOP from the body, not stood in,
        /// done or blocked) that the search reaches with any step. The way is left in ViewWay of the trail. False when there is none.
        /// </summary>
        public bool Find(int leaf, out int goal) {
            goal = Tree.NO_LEAF;
            if (_trail.Known is null) {
                return false;
            }
            if (!_tree.Stand(leaf: leaf, x: out float body_x, z: out float body_z)) {
                return false;
            }
            return findBy(blocks: false, leaf: leaf, body_x: body_x, body_z: body_z, goal: out goal);
        }

        /// <summary>
        /// A block to climb (docs/modio_spec.md 13.58): a small near top that the search gets to by a climb. The way is left in ViewWay of the
        /// trail, and ends with the climb. False when there is none.
        /// </summary>
        public bool FindBlock(int leaf, out int goal) {
            goal = Tree.NO_LEAF;
            if (_trail.Known is null || !_tree.Stand(leaf: leaf, x: out float body_x, z: out float body_z) || !blockNear(key: _tree.TopKey(leaf: leaf), x: body_x, z: body_z)) {
                return false;
            }
            return findBy(blocks: true, leaf: leaf, body_x: body_x, body_z: body_z, goal: out goal) && _trail.ViewWay[_trail.ViewWay.Count - 1].Move == CellMove.Climb;
        }

        /// <summary>The top is picked: the way that is taken goes to it.</summary>
        public void Choose(int goal) {
            Picked = true;
            Leaf = goal;
            Stops++;
        }

        /// <summary>No top is picked.</summary>
        public void Drop() {
            Picked = false;
        }

        /// <summary>A new way is planned: the way is no longer one to a top.</summary>
        public void Reset() {
            On = false;
            Picked = false;
        }

        /// <summary>The way to the top that was picked did not hold: the top leaf is left out from now on.</summary>
        public void Fail() {
            if (On && Leaf != Tree.NO_LEAF) {
                _trail.Blocked.Set(leaf: Leaf);
                if (_tree.SmallTop(leaf: Leaf, most: Ways.BLOCK_WIDE)) {
                    _trail.FailedTops.Set(key: _tree.TopKey(leaf: Leaf));
                }
            }
        }

        /// <summary>Puts the word top in the note when the way that is taken goes to a top (rule H).</summary>
        public void PutTop() {
            if (Picked) {
                Picked = false;
                On = true;
                writeTop();
            }
        }

        /// <summary>
        /// With a way to Home and the want to climb: the way to the nearest top takes the place of the way to Home. False when there is
        /// no top that can be climbed to.
        /// </summary>
        public bool Trip(int leaf, List<Step> way) {
            _trail.OnTrip = true;
            bool found = Find(leaf: leaf, goal: out int top);
            _trail.OnTrip = false;
            if (!found) {
                return false;
            }
            _trail.TakeView(way: way);
            Leaf = top;
            Stops++;
            On = true;
            writeTop();
            return true;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>The pick by the seed among the near tops of a like cost, or among the blocks alone (13.58). The way is left in ViewWay of the trail.</summary>
        bool findBy(bool blocks, int leaf, float body_x, float body_z, out int goal) {
            goal = Tree.NO_LEAF;
            _goal.Begin(blocks: blocks, key: _tree.TopKey(leaf: leaf), x: body_x, z: body_z);
            if (!_search.Several(leaf: leaf, goal: _goal, band: NEAR_BAND, goals: _near, count: out int count)) {
                return false;
            }
            int pick = 0;
            if (_search.Seed != 0u && count > 1) {
                pick = Math.Min(count - 1, (int)(Chance.Unit(seed: _search.Seed, cell: leaf, step: Stops) * count));
            }
            goal = _near[pick];
            return _search.FindLeaf(leaf: leaf, goal_leaf: goal, way: _trail.ViewWay) && _trail.ViewWay.Count > 0;
        }

        /// <summary>True when a box that is known can be a block to climb (13.58 rule 4): small, near the body, seen, not behind, and not stood on or given up.</summary>
        bool blockNear(int key, float x, float z) {
            for (int box = 0; box < _tree.Boxes; box++) {
                if (!_tree.SmallBox(box: box, most: Ways.BLOCK_WIDE)) {
                    continue;
                }
                _tree.Sides(box: box, low_x: out float low_x, high_x: out float high_x, low_z: out float low_z, high_z: out float high_z);
                float at_x = (low_x + high_x) / 2f, at_z = (low_z + high_z) / 2f;
                if (Flat.Distance(from_x: x, from_z: z, to_x: at_x, to_z: at_z) > NEAR_TOP + Ways.BLOCK_WIDE || (_trail.ForwardOn && !_trail.Forward.Allows(body_x: x, body_z: z, goal_x: at_x, goal_z: at_z, room: Ways.BLOCK_WIDE))) {
                    continue;
                }
                int top = _tree.BoxKey(box: box);
                if (top != key && !_trail.StoodTops.Has(key: top) && !_trail.FailedTops.Has(key: top) && seenTop(box: box, low_x: low_x, high_x: high_x, low_z: low_z, high_z: high_z)) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>True when a leaf over the top of the box is seen: a box that was not seen gives no cause to search (13.60).</summary>
        bool seenTop(int box, float low_x, float high_x, float low_z, float high_z) {
            float over = _tree.TopOf(box: box) + (Tree.LEAST / 2f);
            for (float x = low_x + (Tree.LEAST / 2f); x < high_x; x += Tree.LEAST) {
                for (float z = low_z + (Tree.LEAST / 2f); z < high_z; z += Tree.LEAST) {
                    if (_trail.SeenMiddle(leaf: _tree.Find(x: x, y: over, z: z))) {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>Puts in the note that a way goes to a top, with the counts of the leaves that the last Find left out (docs/modio_spec.md 13.42).</summary>
        void writeTop() {
            _trail.Note.Write(text: "top; asked ");
            _trail.Note.Put(value: _goal.Asked);
            _trail.Note.Write(text: " marked ");
            _trail.Note.Put(value: _goal.Marked);
            _trail.Note.Write(text: " forward ");
            _trail.Note.Put(value: _goal.Forward);
            _trail.Note.Write(text: " far ");
            _trail.Note.Put(value: _goal.Far);
            _trail.Note.Write(text: " key ");
            _trail.Note.Put(value: _goal.Key);
            _trail.Note.Write(text: "; ");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>The goal of the search for the near tops: a seen floor leaf of another top than the body is on, at most NEAR_TOP from the body, not stood in, not done and not blocked; the first leaf of each top says true (the top is then taken).</summary>
        sealed class TopGoal : IGoal {
            ///////////////////////////////////////////////////////////////////////////////////////////
            // Fields

            /// <summary>The tops whose leaves are seen, stood in, done or blocked.</summary>
            readonly Tops _tops;

            /// <summary>The top numbers that are taken as goals in this search, and how many.</summary>
            readonly int[] _taken = new int[NEAR_MOST];

            /// <summary>How many top numbers are taken.</summary>
            int _taken_count;

            /// <summary>True when only the blocks that are got to by a climb are goals (13.58).</summary>
            bool _blocks;

            /// <summary>The top number of the body.</summary>
            int _key;

            /// <summary>The stand of the body, across.</summary>
            float _x;

            /// <summary>The stand of the body, ahead.</summary>
            float _z;

            ///////////////////////////////////////////////////////////////////////////////////////////
            // public Fields

            /// <summary>The floor leaves asked about, and those left out by the first reason (13.42): marked, the forward rule, far, the top number.</summary>
            public int Asked, Marked, Forward, Far, Key;

            ///////////////////////////////////////////////////////////////////////////////////////////
            // Constructor

            /// <summary>Makes the goal for the tops.</summary>
            public TopGoal(Tops tops) {
                _tops = tops;
            }

            ///////////////////////////////////////////////////////////////////////////////////////////
            // public Methods [verb]

            /// <summary>The top number and the stand of the body, for the search that follows.</summary>
            public void Begin(bool blocks, int key, float x, float z) {
                _blocks = blocks;
                _key = key;
                _taken_count = 0;
                Asked = Marked = Forward = Far = Key = 0;
                _x = x;
                _z = z;
            }

            /// <summary>True when the leaf is a near top.</summary>
            public bool IsGoal(int leaf) {
                Trail trail = _tops._trail;
                Tree tree = _tops._tree;
                if (!tree.Floor(leaf: leaf)) {
                    return false;
                }
                Asked++;
                if (!trail.SeenMiddle(leaf: leaf)) {
                    return false;
                }
                if (trail.Stood.Has(leaf: leaf) || trail.Closed(leaf: leaf)) {
                    Marked++;
                    return false;
                }
                if (!tree.Stand(leaf: leaf, x: out float x, z: out float z)) {
                    return false;
                }
                if (trail.ForwardOn && !trail.Forward.Allows(body_x: _x, body_z: _z, goal_x: x, goal_z: z)) {
                    Forward++;
                    return false;
                }
                float across = x - _x, ahead = z - _z;
                if ((across * across) + (ahead * ahead) > NEAR_TOP * NEAR_TOP) {
                    Far++;
                    return false;
                }
                int key = tree.TopKey(leaf: leaf);
                if (key == _key || trail.StoodTops.Has(key: key) || trail.FailedTops.Has(key: key) || (_blocks && !(_tops._search.ByClimb && tree.SmallTop(leaf: leaf, most: Ways.BLOCK_WIDE)))) {
                    Key++;
                    return false;
                }
                for (int at = 0; at < _taken_count; at++) {
                    if (_taken[at] == key) {
                        return false;
                    }
                }
                if (_taken_count < _taken.Length) {
                    _taken[_taken_count++] = key;
                }
                return true;
            }
        }
    }
}
