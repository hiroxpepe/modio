// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The guide of the NPC over the leaves of a cell tree (docs/modio_spec.md 13.5; TASK-111b). It finds the leaf the
    /// body is in, plans a way with LeafSearch, and gives the buttons of the walk, step by step. This is the part with
    /// Home known; the edges, the look round and the habits come in the next parts.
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
        readonly float _home_x, _home_z;

        /// <summary>The place in the way that is next, and the leaf the step that is walked goes to.</summary>
        int _at, _want = CellTree.NO_LEAF;

        bool _have_way, _walking, _touching, _timed;
        CellMove _step_move;
        double _step_time, _last_time;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the guide over a tree, with Home known.</summary>
        public LeafGuide(CellTree tree, float home_x, float home_z) {
            _tree = tree;
            _joins = new CellJoins(tree: tree);
            _search = new LeafSearch(tree: tree, ways: new LeafWays(tree: tree, joins: _joins));
            _home_x = home_x;
            _home_z = home_z;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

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
            if (!_have_way || _at >= _way.Count || leaf != _want) {
                if (!_search.Find(leaf: leaf, goal_x: _home_x, goal_z: _home_z, way: _way)) {
                    Ended = true;
                    _note.Append("no way from leaf ");
                    putInt(value: leaf);
                    return WalkButtons.None;
                }
                _have_way = true;
                _at = 0;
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
    }
}
