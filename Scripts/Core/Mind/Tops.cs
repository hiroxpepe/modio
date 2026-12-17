// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The tops that the guide may climb to (rule H, docs/modio_spec.md 13.5): the nearest seen top that is higher than the stand of
    /// the body, taken only when the way to it has a climb step.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Tops {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How near to a top the height of a leaf may be and still count as over the stand of the body.</summary>
        const float TOP_NEAR = 0.001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Trail _trail;
        readonly Tree _tree;
        readonly Search _search;
        readonly TopGoal _goal;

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

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// The nearest seen top that is TopWay.CLIMB_VIEW higher than the stand of the body and is not stood in, taken only when the
        /// way to it has a climb step. The way is left in ViewWay of the trail. False when there is none.
        /// </summary>
        public bool Find(int leaf, out int goal) {
            goal = Tree.NO_LEAF;
            if (_trail.Known is null) {
                return false;
            }
            _goal.From = _tree.LowUp(leaf: leaf);
            if (!_search.Nearest(leaf: leaf, goal: _goal, goal_leaf: out goal) || !_tree.Stand(leaf: goal, x: out float top_x, z: out float top_z)) {
                return false;
            }
            if (!_search.Find(leaf: leaf, goal_x: top_x, goal_z: top_z, way: _trail.ViewWay)) {
                return false;
            }
            for (int at = 0; at < _trail.ViewWay.Count; at++) {
                if (_trail.ViewWay[at].Move == CellMove.Climb) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>The top is picked: the way that is taken goes to it.</summary>
        public void Choose(int goal) {
            Picked = true;
            Leaf = goal;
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
            }
        }

        /// <summary>Puts the word top in the note when the way that is taken goes to a top (rule H).</summary>
        public void PutTop() {
            if (Picked) {
                Picked = false;
                On = true;
                _trail.Note.Write(text: "top; ");
            }
        }

        /// <summary>
        /// With a way to Home and the want to climb: the way to the nearest top takes the place of the way to Home. False when there is
        /// no top that can be climbed to.
        /// </summary>
        public bool Trip(int leaf, List<LeafStep> way) {
            if (!Find(leaf: leaf, goal: out int top)) {
                return false;
            }
            way.Clear();
            for (int at = 0; at < _trail.ViewWay.Count; at++) {
                way.Add(_trail.ViewWay[at]);
            }
            Leaf = top;
            On = true;
            _trail.Note.Write(text: "top; ");
            return true;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>The goal of the search for a top: a seen floor leaf that is TopWay.CLIMB_VIEW higher than the stand of the body, not stood in, not done and not blocked.</summary>
        sealed class TopGoal : IGoal {
            ///////////////////////////////////////////////////////////////////////////////////////////
            // Fields

            /// <summary>The tops whose leaves are seen, stood in, done or blocked.</summary>
            readonly Tops _tops;

            ///////////////////////////////////////////////////////////////////////////////////////////
            // Constructor

            /// <summary>Makes the goal for the tops.</summary>
            public TopGoal(Tops tops) {
                _tops = tops;
            }

            ///////////////////////////////////////////////////////////////////////////////////////////
            // public Properties [noun, adjective]

            /// <summary>The height of the stand of the body: a top must be TopWay.CLIMB_VIEW over it.</summary>
            public float From { get; set; }

            ///////////////////////////////////////////////////////////////////////////////////////////
            // public Methods [verb]

            /// <summary>True when the leaf is a top to climb to.</summary>
            public bool IsGoal(int leaf) {
                Trail trail = _tops._trail;
                return _tops._tree.Floor(leaf: leaf) && _tops._tree.LowUp(leaf: leaf) >= From + (float)TopWay.CLIMB_VIEW - TOP_NEAR && trail.SeenMiddle(leaf: leaf)
                    && !trail.Stood.Has(leaf: leaf) && !trail.Done.Has(leaf: leaf) && !trail.Blocked.Has(leaf: leaf);
            }
        }
    }
}
