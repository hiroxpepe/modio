// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The edges of what is known (docs/modio_spec.md 13.5): the edge that is gone to when Home is not known, the look round at an
    /// edge, and the turns of that look. The habit of the run (rule G) says which edge is taken and how the look round is made.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Edges {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many calls of a turn go by between two looks for an edge in another leaf.</summary>
        const int TURN_LOOK = 12;

        /// <summary>How near to the heading that is aimed at the body is turned (degrees).</summary>
        const float AIM_ROOM = 4f;

        /// <summary>How far round the body the edge leaves are counted for the note of a turn (m).</summary>
        const float NEAR_EDGES = 3f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Trail _trail;
        readonly Tree _tree;
        readonly Search _search;
        readonly Tops _tops;
        readonly MindUse _use;
        readonly EdgeGoal _edge_goal;
        readonly EdgeScore _edge_score;

        /// <summary>The leaves of a root cell, for the counts of the notes.</summary>
        readonly int[] _scan = new int[Tree.LEAVES_IN_ROOT];

        /// <summary>The leaf where the look round is made.</summary>
        int _look_place = Tree.NO_LEAF;

        /// <summary>The heading that the body is turned to.</summary>
        float? _aim;

        /// <summary>How many calls of the turn have gone by.</summary>
        int _turn_calls;

        bool _fresh_only, _own, _first_turn;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the edges for a guide.</summary>
        public Edges(Trail trail, Tree tree, Search search, Tops tops, MindUse use) {
            _trail = trail;
            _tree = tree;
            _search = search;
            _tops = tops;
            _use = use;
            _edge_goal = new EdgeGoal(edges: this);
            _edge_score = new EdgeScore(edges: this);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Enums [noun]

        /// <summary>What the search for an edge found: none, an edge to go to, or an edge that is the leaf of the body itself.</summary>
        public enum Pick { None, Here, Edge }

        /// <summary>The state of a turn: no turn, a turn that goes on, or a turn that has just ended.</summary>
        public enum Aim { None, On, Done }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The look of the eye that covers the directions that are looked at.</summary>
        public Look Look { get; } = new Look();

        /// <summary>The half of the yaw of the eye, in degrees: the look round covers the directions within it.</summary>
        public float LookHalfYaw { get; set; } = 90f;

        /// <summary>The edge leaf that is gone to.</summary>
        public int SeekLeaf { get; private set; } = Tree.NO_LEAF;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// The edge leaf that is nearest by cost, leaving out the leaves that are done or blocked. Edge: it is another leaf, kept in SeekLeaf.
        /// Here: it is the leaf of the body, which is not yet looked round. A leaf that is looked round is made done and the search is made again.
        /// </summary>
        public Pick PickEdge(int leaf) {
            for (int tries = 0; tries < 8; tries++) {
                _fresh_only = true;
                bool found = edgeFind(leaf: leaf, goal: out int goal);
                _fresh_only = false;
                if (!found) {
                    found = edgeFind(leaf: leaf, goal: out goal);
                }
                if (!found) {
                    return Pick.None;
                }
                if (goal == leaf) {
                    if (!_trail.Looked.Has(leaf: leaf)) {
                        return Pick.Here;
                    }
                    _trail.Done.Set(leaf: leaf);
                    continue;
                }
                SeekLeaf = goal;
                return Pick.Edge;
            }
            return Pick.None;
        }

        /// <summary>
        /// Looks for an edge to go to; when there is none in view the body is turned: true with the button of the turn. When the
        /// place is looked round and nothing was found, false, and edge says if one was found after all.
        /// </summary>
        public bool SeekEdge(int leaf, float heading, out WalkButtons held, out bool edge) {
            held = WalkButtons.None;
            edge = false;
            Pick pick = PickEdge(leaf: leaf);
            if (pick == Pick.Edge) {
                edge = true;
                return false;
            }
            _own = pick == Pick.Here;
            if (lookRound(leaf: leaf, heading: heading, held: out held)) {
                return true;
            }
            edge = PickEdge(leaf: leaf) == Pick.Edge;
            return false;
        }

        /// <summary>
        /// The turn that is made at the call: On with the button of the turn, Done when the turn has just ended (the look then covers
        /// the heading that was aimed at), None when there is no turn.
        /// </summary>
        public Aim Turn(int leaf, float heading, out WalkButtons held) {
            held = WalkButtons.None;
            if (_aim is null) {
                return Aim.None;
            }
            float diff = Turns.Wrap(angle: _aim.Value - heading);
            _turn_calls++;
            bool found = _turn_calls % TURN_LOOK == 0 && wayInView(leaf: leaf);
            if (System.Math.Abs(diff) > AIM_ROOM && !found) {
                held = diff > 0f ? WalkButtons.Right : WalkButtons.Left;
                return Aim.On;
            }
            Look.Cover(heading_degrees: found ? heading : _aim.Value, half_yaw: LookHalfYaw);
            _aim = null;
            return Aim.Done;
        }

        /// <summary>Puts in the note at the end of the guide the counts of what is known, so that the cause can be read.</summary>
        public void PutEnd() {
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

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>The edge that the way of Edge of the habit takes (rule G): the top first when it is wanted, then the nearest by cost or the best by the score of the way.</summary>
        bool edgeFind(int leaf, out int goal) {
            _tops.Drop();
            if (_tops.Wants && _tops.Find(leaf: leaf, goal: out goal)) {
                _tops.Choose(goal: goal);
                return true;
            }
            int way = _use.EdgeWay == 2 && !_trail.HomeKnown ? 0 : _use.EdgeWay;
            if (way == 0) {
                return _search.Nearest(leaf: leaf, goal: _edge_goal, goal_leaf: out goal);
            }
            _edge_score.Begin(way: way, leaf: leaf);
            return _search.Best(leaf: leaf, goal: _edge_goal, score: _edge_score, goal_leaf: out goal);
        }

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

        /// <summary>Puts in the note, after a turn, which of the eight points round the leaf are not seen and how many edges are near.</summary>
        void putAround(int leaf) {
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

        /// <summary>The next turn of the look round of this leaf: true with the button; false when the leaf is looked round (it is then not looked round again).</summary>
        bool lookRound(int leaf, float heading, out WalkButtons held) {
            held = WalkButtons.None;
            if (_trail.Looked.Has(leaf: leaf)) {
                return false;
            }
            if (_look_place != leaf) {
                Look.NewPlace();
                _look_place = leaf;
                _first_turn = true;
            }
            Look.Cover(heading_degrees: heading, half_yaw: LookHalfYaw);
            float? toward = null;
            if (_first_turn && _use.LookWay == 3 && _trail.HomeKnown && _tree.Stand(leaf: leaf, x: out float place_x, z: out float place_z)) {
                toward = Turns.Bearing(from_x: place_x, from_z: place_z, to_x: _trail.HomeX, to_z: _trail.HomeZ);
            } else if (_first_turn && _use.LookWay == 2) {
                toward = heading + 180f;
            }
            _first_turn = false;
            float? turn = Look.Next(heading_degrees: heading, edge_in_view: false, home_in_view: false, toward: toward);
            if (turn is null) {
                _trail.Looked.Set(leaf: leaf);
                return false;
            }
            _aim = heading + turn.Value;
            _turn_calls = 0;
            held = turn.Value > 0f ? WalkButtons.Right : WalkButtons.Left;
            Note note = _trail.Note;
            note.Write(text: "turn ");
            note.Put(value: (int)System.Math.Round(turn.Value));
            note.Write(text: _own ? " own_edge" : " no_edge_in_view");
            note.Write(text: " leaf ");
            note.Put(value: leaf);
            putAround(leaf: leaf);
            return true;
        }

        /// <summary>True when an edge in another leaf, that is not stood in, is known now.</summary>
        bool wayInView(int leaf) {
            _fresh_only = true;
            bool found = _search.Nearest(leaf: leaf, goal: _edge_goal, goal_leaf: out int goal);
            _fresh_only = false;
            return found && goal != leaf;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>The score of an edge for the ways 1 to 4 of Edge of the habit (the least score is taken).</summary>
        sealed class EdgeScore : IScore {
            ///////////////////////////////////////////////////////////////////////////////////////////
            // Fields

            /// <summary>The edges whose Home, heading and known world are read.</summary>
            readonly Edges _edges;

            /// <summary>The way of Edge.</summary>
            int _way;

            /// <summary>The place to stand at of the leaf of the body that the search is begun from.</summary>
            float _from_x, _from_z;

            ///////////////////////////////////////////////////////////////////////////////////////////
            // Constructor

            /// <summary>Makes the score for the edges.</summary>
            public EdgeScore(Edges edges) {
                _edges = edges;
            }

            ///////////////////////////////////////////////////////////////////////////////////////////
            // public Methods [verb]

            /// <summary>Takes the way of Edge and the leaf of the body for the search that is to be made.</summary>
            public void Begin(int way, int leaf) {
                _way = way;
                if (!_edges._tree.Stand(leaf: leaf, x: out _from_x, z: out _from_z)) {
                    _from_x = 0f;
                    _from_z = 0f;
                }
            }

            /// <summary>
            /// Way 1: the edge that costs the most to reach (the cost taken from zero). Way 2: the edge nearest to Home in a straight line.
            /// Way 3: the edge with the least turn from the heading. Way 4: the edge with the most of the eight points round it not seen.
            /// </summary>
            public double Of(int leaf, double cost) {
                if (_way == 1) {
                    return -cost;
                }
                Tree tree = _edges._tree;
                Trail trail = _edges._trail;
                if (!tree.Stand(leaf: leaf, x: out float place_x, z: out float place_z)) {
                    return 0.0;
                }
                if (_way == 2) {
                    double across = place_x - trail.HomeX;
                    double ahead = place_z - trail.HomeZ;
                    return (across * across) + (ahead * ahead);
                }
                if (_way == 3) {
                    return System.Math.Abs(Turns.Wrap(angle: Turns.Bearing(from_x: _from_x, from_z: _from_z, to_x: place_x, to_z: place_z) - trail.Heading));
                }
                Known? know = trail.Known;
                if (know is null) {
                    return 0.0;
                }
                float half = tree.Size(leaf: leaf) / 2f;
                float middle_y = tree.LowUp(leaf: leaf) + half;
                float out_to = half + Trail.PROBE;
                int unseen = 0;
                for (int across = -1; across <= 1; across++) {
                    for (int ahead = -1; ahead <= 1; ahead++) {
                        if ((across != 0 || ahead != 0) && !know.IsSeenAt(x: place_x + (across * out_to), y: middle_y, z: place_z + (ahead * out_to))) {
                            unseen++;
                        }
                    }
                }
                return -unseen;
            }
        }

        /// <summary>The goal of the search for an edge: a floor leaf that is an edge, is not done and is not blocked (in the first search, also not stood in).</summary>
        sealed class EdgeGoal : IGoal {
            ///////////////////////////////////////////////////////////////////////////////////////////
            // Fields

            /// <summary>The edges whose leaves are done or blocked.</summary>
            readonly Edges _edges;

            ///////////////////////////////////////////////////////////////////////////////////////////
            // Constructor

            /// <summary>Makes the goal for the edges.</summary>
            public EdgeGoal(Edges edges) {
                _edges = edges;
            }

            ///////////////////////////////////////////////////////////////////////////////////////////
            // public Methods [verb]

            /// <summary>True when the leaf is an edge to go to.</summary>
            public bool IsGoal(int leaf) {
                Trail trail = _edges._trail;
                return _edges._tree.Floor(leaf: leaf) && trail.IsEdge(leaf: leaf) && !trail.Done.Has(leaf: leaf) && !trail.Blocked.Has(leaf: leaf)
                    && !(_edges._fresh_only && trail.Stood.Has(leaf: leaf));
            }
        }
    }
}
