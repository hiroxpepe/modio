// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The guide of the NPC over the leaves of a cell tree (docs/modio_spec.md 13.5; TASK-111b). It finds the leaf the
    /// body is in, plans a way with LeafSearch, and gives the buttons of the walk, step by step. With Home not known it goes
    /// to the edges of what the eye has seen and looks round there (TASK-111b-2); the habits come in the next part.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class LeafGuide {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room of a way and of a note.</summary>
        const int WAY_ROOM = 512, NOTE_ROOM = 256;

        /// <summary>The pitch of the places that are tried round the body.</summary>
        const float PITCH = 0.25f;

        /// <summary>How many of those places are tried each way (the room is PITCH times AROUND).</summary>
        const int AROUND = 6;

        /// <summary>How far the place to stand at in a leaf may be from the body (the square of it is used), when the body is in no floor leaf.</summary>
        const float PLACE_ROOM = 1.5f;

        /// <summary>How near to the same direction two steps must be (the cross of the unit lines) for a run to go on.</summary>
        const float SAME_LINE = 0.02f;

        /// <summary>How far from the straight line the place to stand at of a leaf between may be, when runs are joined in one step.</summary>
        const float STRAIGHT_ROOM = 0.1f;

        /// <summary>How near to the heading that is aimed at the body is turned (degrees).</summary>
        const float AIM_ROOM = 4f;

        /// <summary>How many calls of a turn go by between two looks for an edge in another leaf.</summary>
        const int TURN_LOOK = 12;

        /// <summary>How far outside the side of a leaf the points are that tell if the leaf is an edge.</summary>
        const float PROBE = 0.125f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The height of the feet under the height of the body.</summary>
        public const float FEET = 0.055f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly CellTree _tree;
        readonly CellJoins _joins;
        readonly LeafSearch _search;
        readonly CellWalk _walk = new CellWalk();
        readonly List<LeafStep> _way = new List<LeafStep>(WAY_ROOM);
        readonly System.Text.StringBuilder _note = new System.Text.StringBuilder(NOTE_ROOM);
        readonly LeafKnown? _know;
        readonly LeafMarks _done, _looked, _stood, _blocked;
        readonly Look _look = new Look();
        readonly EdgeGoal _edge_goal;
        float _home_x, _home_z;

        /// <summary>The edge leaf that is gone to, and the leaf where the look round is made.</summary>
        int _seek_leaf = CellTree.NO_LEAF, _look_place = CellTree.NO_LEAF;

        /// <summary>The heading that the body is turned to.</summary>
        float? _aim;

        /// <summary>How many calls of the turn have gone by.</summary>
        int _turn_calls;

        bool _fresh_only, _waited, _own;

        /// <summary>The place in the way that is next, and the leaf the step that is walked goes to.</summary>
        int _at, _want = CellTree.NO_LEAF;

        bool _have_way, _walking, _touching, _timed;
        CellMove _step_move;
        double _step_time, _last_time;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the guide over a tree, with Home known.</summary>
        public LeafGuide(CellTree tree, float home_x, float home_z) : this(tree: tree, known: null) {
            _home_x = home_x;
            _home_z = home_z;
            HomeKnown = true;
        }

        /// <summary>Makes the guide over what the NPC knows, with Home not known: the edges are gone to until Home is seen (SeeHome).</summary>
        public LeafGuide(LeafKnown known) : this(tree: known.Known, known: known) {
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the guide over a tree, with what is known or none.</summary>
        LeafGuide(CellTree tree, LeafKnown? known) {
            _tree = tree;
            _know = known;
            _joins = new CellJoins(tree: tree);
            _search = new LeafSearch(tree: tree, ways: new LeafWays(tree: tree, joins: _joins));
            _done = new LeafMarks(tree: tree);
            _looked = new LeafMarks(tree: tree);
            _stood = new LeafMarks(tree: tree);
            _blocked = new LeafMarks(tree: tree);
            _edge_goal = new EdgeGoal(guide: this);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Enums [noun]

        /// <summary>What the search for an edge found: none, an edge to go to, or an edge that is the leaf of the body itself.</summary>
        enum Seek { None, Here, Edge }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True once Home is known: from the start for the guide made with Home, and after SeeHome for the other.</summary>
        public bool HomeKnown { get; private set; }

        /// <summary>The half of the yaw of the eye, in degrees: the look round covers the directions within it.</summary>
        public float LookHalfYaw { get; set; } = 90f;

        /// <summary>True when the guide has ended: at Home, or with no way.</summary>
        public bool Ended { get; private set; }

        /// <summary>True when the body has got to Home.</summary>
        public bool ReachedHome { get; private set; }

        /// <summary>The note of the last call of Next: what the guide did.</summary>
        public string Note => _note.ToString();

        /// <summary>How long the note of the last call is.</summary>
        public int NoteLength => _note.Length;

        /// <summary>The mind of the NPC: its doors and its seed go to the search. It may be null.</summary>
        public StubMind? Mind { get; set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Home is seen at (home_x, home_z): the guide goes to it, by a new way.</summary>
        public void SeeHome(float home_x, float home_z) {
            _home_x = home_x;
            _home_z = home_z;
            HomeKnown = true;
            _have_way = false;
        }

        /// <summary>The buttons to hold at this frame, from the state of the body.</summary>
        public WalkButtons Next(float x, float y, float z, float heading, float speed, float speed_up, bool grounded, double time) {
            _note.Clear();
            StubMind? mind = Mind;
            if (mind is not null) {
                useMind(mind: mind, time: time);
            }
            if (Ended) {
                return WalkButtons.None;
            }
            WalkButtons held = WalkButtons.None;
            if (_walking) {
                held = _walk.Next(x: x, y: y, z: z, heading: heading, speed: speed, speed_up: speed_up, grounded: grounded, time: time);
                if (!_walk.Done && !_walk.Failed) {
                    return held;
                }
                _walking = false;
                if (mind is not null && !_touching) {
                    MindReport.Apply(mind: mind, move: _step_move, failed: _walk.Failed, seconds: (float)(time - _step_time));
                }
                _note.Append("done; ");
                if (_walk.Failed) {
                    _have_way = false;
                    _note.Clear();
                    _note.Append("failed; ");
                }
                if (_touching) {
                    Ended = true;
                    ReachedHome = !_walk.Failed;
                    _note.Append("ended at home");
                    return WalkButtons.None;
                }
            }
            if (!grounded) {
                return held;
            }
            int leaf = find(x: x, feet: y - FEET, z: z);
            if (leaf == CellTree.NO_LEAF) {
                return held;
            }
            _stood.Set(leaf: leaf);
            if (_aim is not null) {
                float diff = wrap(angle: _aim.Value - heading);
                _turn_calls++;
                bool found = _turn_calls % TURN_LOOK == 0 && wayInView(leaf: leaf);
                if (System.Math.Abs(diff) > AIM_ROOM && !found) {
                    return diff > 0f ? WalkButtons.Right : WalkButtons.Left;
                }
                _look.Cover(heading_degrees: found ? heading : _aim.Value, half_yaw: LookHalfYaw);
                _aim = null;
                _have_way = false;
            }
            if (!_have_way || _at >= _way.Count || leaf != _want) {
                bool to_edge = !HomeKnown;
                float goal_x = _home_x, goal_z = _home_z;
                if (to_edge) {
                    if (seekEdge(leaf: leaf, heading: heading, held: out WalkButtons turn, edge: out bool edge)) {
                        return turn;
                    }
                    if (!edge) {
                        if (!_waited) {
                            _waited = true;
                            _note.Append("no edge to go to");
                        }
                        return WalkButtons.None;
                    }
                    _tree.Stand(leaf: _seek_leaf, x: out goal_x, z: out goal_z);
                }
                _waited = false;
                if (!_search.Find(leaf: leaf, goal_x: goal_x, goal_z: goal_z, way: _way)) {
                    if (to_edge) {
                        _blocked.Set(leaf: _seek_leaf);
                        _note.Append("no way to the edge leaf ");
                        putInt(value: _seek_leaf);
                        return WalkButtons.None;
                    }
                    Ended = true;
                    _note.Append("no way from leaf ");
                    putInt(value: leaf);
                    return WalkButtons.None;
                }
                _have_way = true;
                _at = 0;
                if (_way.Count == 0 && to_edge) {
                    _done.Set(leaf: _seek_leaf);
                    _have_way = false;
                    return WalkButtons.None;
                }
                if (_way.Count == 0) {
                    _touching = true;
                    _walking = true;
                    _walk.BeginTo(target_x: _home_x, target_z: _home_z, x: x, y: y, z: z, time: time);
                    _note.Append("touch from leaf ");
                    putInt(value: leaf);
                    return _walk.Next(x: x, y: y, z: z, heading: heading, speed: speed, speed_up: speed_up, grounded: grounded, time: time);
                }
                _note.Append("way ");
                putInt(value: _way.Count);
                _note.Append(' ');
            }
            LeafStep step = _way[_at];
            if (!_tree.Stand(leaf: leaf, x: out float line_x, z: out float line_z)) {
                line_x = x;
                line_z = z;
            }
            int last = joinRuns(from_x: line_x, from_z: line_z);
            LeafStep end = _way[last];
            _tree.Stand(leaf: end.Leaf, x: out float target_x, z: out float target_z);
            bool go_on = goesOn(last: last, from_x: line_x, from_z: line_z, to_x: target_x, to_z: target_z);
            _walk.Begin(move: step.Move, line_x: line_x, line_z: line_z, target_x: target_x, target_z: target_z, stand: _tree.LowUp(leaf: end.Leaf), x: x, y: y, z: z, time: time, go_on: go_on);
            _want = end.Leaf;
            _at = last + 1;
            _walking = true;
            _step_move = step.Move;
            _step_time = time;
            _note.Append(moveName(move: step.Move));
            if (step.Move == CellMove.Jump) {
                _note.Append(' ');
                putInt(value: (int)System.Math.Round(step.Length));
            }
            _note.Append(" from leaf ");
            putInt(value: leaf);
            _note.Append(" to leaf ");
            putInt(value: end.Leaf);
            if (go_on) {
                _note.Append(" on");
            }
            return _walk.Next(x: x, y: y, z: z, heading: heading, speed: speed, speed_up: speed_up, grounded: grounded, time: time);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>An angle in degrees, over -180 and up to 180.</summary>
        static float wrap(float angle) {
            while (angle > 180f) {
                angle -= 360f;
            }
            while (angle <= -180f) {
                angle += 360f;
            }
            return angle;
        }

        /// <summary>The name of a kind of step, as the note gives it.</summary>
        static string moveName(CellMove move) {
            switch (move) {
                case CellMove.Run:
                    return "Run";
                case CellMove.Climb:
                    return "Climb";
                case CellMove.Drop:
                    return "Drop";
                default:
                    return "Jump";
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// True when the floor leaf is an edge of what is known: it is seen (the true leaf at its middle is seen) and a point just outside
        /// one of its sides, at the height of its middle, is in a true leaf that is not seen.
        /// </summary>
        bool isEdge(int leaf) {
            LeafKnown? know = _know;
            if (know is null) {
                return false;
            }
            float half = _tree.Size(leaf: leaf) / 2f;
            float middle_x = _tree.LowAcross(leaf: leaf) + half, middle_y = _tree.LowUp(leaf: leaf) + half, middle_z = _tree.LowAhead(leaf: leaf) + half;
            if (!know.IsSeenAt(x: middle_x, y: middle_y, z: middle_z)) {
                return false;
            }
            float out_to = half + PROBE;
            for (int across = -1; across <= 1; across++) {
                for (int ahead = -1; ahead <= 1; ahead++) {
                    if ((across != 0 || ahead != 0) && know.IsUnseenAt(x: middle_x + (across * out_to), y: middle_y, z: middle_z + (ahead * out_to))) {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// The edge leaf that is nearest by cost, leaving out the leaves that are done or blocked. Edge: it is another leaf, kept in _seek_leaf.
        /// Here: it is the leaf of the body, which is not yet looked round. A leaf that is looked round is made done and the search is made again.
        /// </summary>
        Seek pickEdge(int leaf) {
            for (int tries = 0; tries < 8; tries++) {
                _fresh_only = true;
                bool found = _search.Nearest(leaf: leaf, goal: _edge_goal, goal_leaf: out int goal);
                _fresh_only = false;
                if (!found) {
                    found = _search.Nearest(leaf: leaf, goal: _edge_goal, goal_leaf: out goal);
                }
                if (!found) {
                    return Seek.None;
                }
                if (goal == leaf) {
                    if (!_looked.Has(leaf: leaf)) {
                        return Seek.Here;
                    }
                    _done.Set(leaf: leaf);
                    continue;
                }
                _seek_leaf = goal;
                return Seek.Edge;
            }
            return Seek.None;
        }

        /// <summary>
        /// Looks for an edge to go to; when there is none in view the body is turned: true with the button of the turn. When the
        /// place is looked round and nothing was found, false, and edge says if one was found after all.
        /// </summary>
        bool seekEdge(int leaf, float heading, out WalkButtons held, out bool edge) {
            held = WalkButtons.None;
            edge = false;
            Seek seek = pickEdge(leaf: leaf);
            if (seek == Seek.Edge) {
                edge = true;
                return false;
            }
            _own = seek == Seek.Here;
            if (lookRound(leaf: leaf, heading: heading, held: out held)) {
                return true;
            }
            edge = pickEdge(leaf: leaf) == Seek.Edge;
            return false;
        }

        /// <summary>The next turn of the look round of this leaf: true with the button; false when the leaf is looked round (it is then not looked round again).</summary>
        bool lookRound(int leaf, float heading, out WalkButtons held) {
            held = WalkButtons.None;
            if (_looked.Has(leaf: leaf)) {
                return false;
            }
            if (_look_place != leaf) {
                _look.NewPlace();
                _look_place = leaf;
            }
            _look.Cover(heading_degrees: heading, half_yaw: LookHalfYaw);
            float? turn = _look.Next(heading_degrees: heading, edge_in_view: false, home_in_view: false);
            if (turn is null) {
                _looked.Set(leaf: leaf);
                return false;
            }
            _aim = heading + turn.Value;
            _turn_calls = 0;
            held = turn.Value > 0f ? WalkButtons.Right : WalkButtons.Left;
            _note.Append("turn ");
            putInt(value: (int)System.Math.Round(turn.Value));
            _note.Append(_own ? " own_edge" : " no_edge_in_view");
            _note.Append(" leaf ");
            putInt(value: leaf);
            return true;
        }

        /// <summary>True when an edge in another leaf, that is not stood in, is known now.</summary>
        bool wayInView(int leaf) {
            _fresh_only = true;
            bool found = _search.Nearest(leaf: leaf, goal: _edge_goal, goal_leaf: out int goal);
            _fresh_only = false;
            return found && goal != leaf;
        }

        /// <summary>
        /// With a mind: the time since the last call goes to the mind, and the doors and the seed go to the search.
        /// No string is made.
        /// </summary>
        void useMind(StubMind mind, double time) {
            if (_timed && time > _last_time) {
                mind.Pass(seconds: (float)(time - _last_time));
            }
            _last_time = time;
            _timed = true;
            _search.Doors = mind.Doors;
            _search.Seed = mind.Seed;
        }

        /// <summary>
        /// The floor leaf the body is in. The body may be where no floor leaf is (a leaf is a floor only when its middle is a quarter from
        /// the edge of the top), so then the floor leaf whose place to stand at is the nearest, within PLACE_ROOM, is taken. NO_LEAF when there is none.
        /// </summary>
        int find(float x, float feet, float z) {
            int leaf = _joins.FloorAt(x: x, z: z, feet: feet);
            if (leaf != CellTree.NO_LEAF) {
                return leaf;
            }
            float nearest = PLACE_ROOM * PLACE_ROOM;
            for (int across = -AROUND; across <= AROUND; across++) {
                for (int ahead = -AROUND; ahead <= AROUND; ahead++) {
                    int other = _joins.FloorAt(x: x + (across * PITCH), z: z + (ahead * PITCH), feet: feet);
                    if (other == CellTree.NO_LEAF || !_tree.Stand(leaf: other, x: out float place_x, z: out float place_z)) {
                        continue;
                    }
                    float far = ((place_x - x) * (place_x - x)) + ((place_z - z) * (place_z - z));
                    if (far < nearest) {
                        nearest = far;
                        leaf = other;
                    }
                }
            }
            return leaf;
        }

        /// <summary>
        /// The last step that is joined to the step that is next, in one run: a run is joined to the runs after it while the
        /// places to stand at of the leaves between are within STRAIGHT_ROOM of the straight line from the start to the far
        /// one. The steps of a leaf are short, and the walk was made for steps of 1 m, so a straight way is walked as one step.
        /// </summary>
        int joinRuns(float from_x, float from_z) {
            int last = _at;
            if (_way[_at].Move != CellMove.Run) {
                return last;
            }
            while (last + 1 < _way.Count && _way[last + 1].Move == CellMove.Run) {
                _tree.Stand(leaf: _way[last + 1].Leaf, x: out float far_x, z: out float far_z);
                float line_x = far_x - from_x, line_z = far_z - from_z;
                float length = (float)System.Math.Sqrt((line_x * line_x) + (line_z * line_z));
                if (length < 0.0001f) {
                    break;
                }
                bool straight = true;
                for (int between = _at; between <= last && straight; between++) {
                    _tree.Stand(leaf: _way[between].Leaf, x: out float at_x, z: out float at_z);
                    float along = (((at_x - from_x) * line_x) + ((at_z - from_z) * line_z)) / length;
                    float side = (((at_x - from_x) * line_z) - ((at_z - from_z) * line_x)) / length;
                    straight = along > 0f && System.Math.Abs(side) <= STRAIGHT_ROOM;
                }
                if (!straight) {
                    break;
                }
                last++;
            }
            return last;
        }

        /// <summary>True when the step after the last one joined goes on in the same line, so the run does not stop.</summary>
        bool goesOn(int last, float from_x, float from_z, float to_x, float to_z) {
            if (last + 1 >= _way.Count || _way[last].Move != CellMove.Run || _way[last + 1].Move != CellMove.Run) {
                return false;
            }
            _tree.Stand(leaf: _way[last + 1].Leaf, x: out float after_x, z: out float after_z);
            float first_x = to_x - from_x, first_z = to_z - from_z;
            float second_x = after_x - to_x, second_z = after_z - to_z;
            float first = (float)System.Math.Sqrt((first_x * first_x) + (first_z * first_z));
            float second = (float)System.Math.Sqrt((second_x * second_x) + (second_z * second_z));
            if (first < 0.0001f || second < 0.0001f) {
                return false;
            }
            float cross = ((first_x * second_z) - (first_z * second_x)) / (first * second);
            float dot = ((first_x * second_x) + (first_z * second_z)) / (first * second);
            return System.Math.Abs(cross) <= SAME_LINE && dot > 0f;
        }

        /// <summary>Puts a whole number in the note, with no string made.</summary>
        void putInt(long value) {
            long rest = value;
            if (rest < 0) {
                _note.Append('-');
                rest = -rest;
            }
            long place = 1;
            while (rest / place >= 10) {
                place *= 10;
            }
            while (place > 0) {
                _note.Append((char)('0' + (int)((rest / place) % 10)));
                place /= 10;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>The goal of the search for an edge: a floor leaf that is an edge, is not done and is not blocked (in the first search, also not stood in).</summary>
        sealed class EdgeGoal : ILeafGoal {
            ///////////////////////////////////////////////////////////////////////////////////////////
            // Fields

            /// <summary>The guide whose leaves are done or blocked.</summary>
            readonly LeafGuide _guide;

            ///////////////////////////////////////////////////////////////////////////////////////////
            // Constructor

            /// <summary>Makes the goal for a guide.</summary>
            public EdgeGoal(LeafGuide guide) {
                _guide = guide;
            }

            ///////////////////////////////////////////////////////////////////////////////////////////
            // public Methods [verb]

            /// <summary>True when the leaf is an edge to go to.</summary>
            public bool IsGoal(int leaf) {
                return _guide._tree.Floor(leaf: leaf) && _guide.isEdge(leaf: leaf) && !_guide._done.Has(leaf: leaf) && !_guide._blocked.Has(leaf: leaf)
                    && !(_guide._fresh_only && _guide._stood.Has(leaf: leaf));
            }
        }
    }
}
