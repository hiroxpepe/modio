// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Takes a body to Home over the cells: it joins the map, the way and the walk (TASK-064, §11.6).
    /// The part in the scene only reads the body and gives the buttons.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class CellGuide {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far the place of the body is over its feet.</summary>
        const float FEET = 0.055f;

        /// <summary>How far under the feet the cell of the body is looked for.</summary>
        const float FEET_ROOM = 0.05f;

        /// <summary>How far the height of a cell may be off the feet, and how far its place may be from the body, to be the cell of the body.</summary>
        const float HEIGHT_ROOM = 0.3f, PLACE_ROOM = 0.9f;

        /// <summary>How near, in degrees, the heading must be to the aim to end a turn of the look round (TASK-077, §11.7.6).</summary>
        const float AIM_ROOM = 4f;

        /// <summary>How many calls pass, in a turn, between two looks for an edge or a way.</summary>
        const int TURN_LOOK = 12;

        /// <summary>How many steps the lists of a way have room for at the start, and how long the note may be before it grows.</summary>
        const int WAY_ROOM = 512, NOTE_ROOM = 256;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The map of the cells.</summary>
        readonly CellMap _map;

        /// <summary>The walk of the step now.</summary>
        readonly CellWalk _walk = new CellWalk();

        /// <summary>The cell of Home.</summary>
        int _goal_i, _goal_j;

        /// <summary>The place of Home.</summary>
        float _home_x, _home_z;

        /// <summary>The search of the way and of the nearest edge, made once (TASK-078).</summary>
        readonly CellSearch _search;

        /// <summary>The way now, kept in one list; it holds a way only while _have_way is true.</summary>
        readonly List<CellStep> _way = new List<CellStep>(WAY_ROOM);

        /// <summary>True while the list of the way holds a way that was found.</summary>
        bool _have_way;

        /// <summary>The list for a look at whether a way is known, so that the way now is not changed.</summary>
        readonly List<CellStep> _view_way = new List<CellStep>(WAY_ROOM);

        /// <summary>The note being built, kept so that no string is made on a call.</summary>
        readonly System.Text.StringBuilder _note = new System.Text.StringBuilder(NOTE_ROOM);

        /// <summary>What the search for an edge stops at.</summary>
        readonly ICellGoal _edge_goal;

        /// <summary>The next step of the way.</summary>
        int _at;

        /// <summary>The cell the last step was to end in.</summary>
        (int i, int k, int j) _want;

        /// <summary>True while a step is being walked; true once the last run to Home is begun.</summary>
        bool _walking, _touching;

        /// <summary>The cells that are done, as the cell of the body when it was looked round (TASK-077): one flag for each cell of the search.</summary>
        readonly bool[] _done;

        /// <summary>The places (across, ahead) of an edge that has no way to it: one flag for each column of the search.</summary>
        readonly bool[] _blocked;

        /// <summary>The place of the edge the body goes to while Home is not known.</summary>
        int _seek_i, _seek_j;

        /// <summary>True once the note that there is no edge to go to was given.</summary>
        bool _waited;

        /// <summary>The look round of the place where the body stands (TASK-077, §11.7.6).</summary>
        readonly Look _look = new Look();

        /// <summary>The cell of the body when the look round was begun.</summary>
        (int i, int k, int j)? _look_place;

        /// <summary>The places that were looked round once, one flag for each cell of the search: they are not looked round again.</summary>
        readonly bool[] _looked;

        /// <summary>The heading a turn of the look round is to end at.</summary>
        float? _aim;

        /// <summary>The calls made since the turn was begun.</summary>
        int _turn_calls;

        /// <summary>The time of the last call: what the mind is given is the time between two calls.</summary>
        double _last_time;

        /// <summary>True once there was a call before this one.</summary>
        bool _timed;

        /// <summary>True once the first note has given the doors of the mind (TASK-081).</summary>
        bool _logged;

        /// <summary>The kind of the step being walked.</summary>
        CellMove _step_move;

        /// <summary>The time the step being walked began.</summary>
        double _step_time;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the map from the boxes; the goal is the cell under Home.</summary>
        public CellGuide(float[,] boxes, float home_x, float home_z) : this(map: new CellMap(boxes: boxes)) {
            _home_x = home_x;
            _home_z = home_z;
            _goal_i = (int)System.Math.Floor(home_x);
            _goal_j = (int)System.Math.Floor(home_z);
            HomeKnown = true;
        }

        /// <summary>Makes the guide over a map, with no Home yet: Home is known only after it has been seen (TASK-071, §11.7.5).</summary>
        public CellGuide(CellMap map) {
            _map = map;
            _search = new CellSearch(map: map);
            _done = new bool[_search.CellCount];
            _looked = new bool[_search.CellCount];
            _blocked = new bool[_search.ColumnCount];
            _edge_goal = new EdgeGoal(guide: this);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Enums [noun]

        /// <summary>What the search for an edge found: none, an edge to go to, or an edge over the cell of the body itself.</summary>
        enum Seek { None, Here, Edge }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True once Home is known: from the start for the guide made with the boxes, and after SeeHome for the other.</summary>
        public bool HomeKnown { get; private set; }

        /// <summary>True once the body is at Home, or there is no way.</summary>
        public bool Ended { get; private set; }

        /// <summary>True only after the body has walked to Home and the walk did not fail (TASK-066 RED).</summary>
        public bool ReachedHome { get; private set; }

        /// <summary>One line for each new step, for the console; empty when there is none this frame. The string is made when it is read.</summary>
        public string Note => _note.ToString();

        /// <summary>How long the note is; 0 when there is none. It makes no string.</summary>
        public int NoteLength => _note.Length;

        /// <summary>The half of the field of view across, in degrees, that a look round covers at one heading.</summary>
        public float LookHalfYaw { get; set; } = 90f;

        /// <summary>The stub mind that gives the doors of the route and takes the steps that ended; null for none (TASK-081).</summary>
        public StubMind? Mind { get; set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Takes the place of Home as seen: the goal is the cell under it.</summary>
        public void SeeHome(float home_x, float home_z) {
            _home_x = home_x;
            _home_z = home_z;
            _goal_i = (int)System.Math.Floor(home_x);
            _goal_j = (int)System.Math.Floor(home_z);
            _have_way = false;
            HomeKnown = true;
        }

        /// <summary>The buttons for now.</summary>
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
            if (!find(x: x, feet: y - FEET, z: z, i: out int i, k: out int k, j: out int j, place_x: out float place_x, place_z: out float place_z)) {
                return held;
            }
            if (HomeKnown && i == _goal_i && j == _goal_j) {
                _touching = true;
                _walking = true;
                _walk.BeginTo(target_x: _home_x, target_z: _home_z, x: x, y: y, z: z, time: time);
                _note.Append("touch from (");
                putCell(i: i, k: k, j: j);
                _note.Append(')');
                return _walk.Next(x: x, y: y, z: z, heading: heading, speed: speed, speed_up: speed_up, grounded: grounded, time: time);
            }
            if (_aim is not null) {
                float diff = wrap(angle: _aim.Value - heading);
                _turn_calls++;
                bool found = _turn_calls % TURN_LOOK == 0 && wayInView(i: i, k: k, j: j);
                if (System.Math.Abs(diff) > AIM_ROOM && !found) {
                    return diff > 0f ? WalkButtons.Right : WalkButtons.Left;
                }
                _look.Cover(heading_degrees: found ? heading : _aim.Value, half_yaw: LookHalfYaw);
                _aim = null;
                _have_way = false;
            }
            if (!_have_way || _at >= _way.Count || (i, k, j) != _want) {
                bool to_edge = !HomeKnown;
                if (!HomeKnown) {
                    if (seekEdge(i: i, k: k, j: j, heading: heading, held: out WalkButtons turn, edge: out bool edge)) {
                        return turn;
                    }
                    if (!edge) {
                        if (!_waited) {
                            _waited = true;
                            _note.Append("no edge to go to");
                        }
                        return WalkButtons.None;
                    }
                }
                _waited = false;
                _search.Find(i: i, k: k, j: j, goal_i: HomeKnown ? _goal_i : _seek_i, goal_j: HomeKnown ? _goal_j : _seek_j, way: _way);
                _have_way = true;
                _at = 0;
                if (_way.Count == 0 && HomeKnown) {
                    if (seekEdge(i: i, k: k, j: j, heading: heading, held: out WalkButtons turn_home, edge: out bool edge_home)) {
                        return turn_home;
                    }
                    if (edge_home) {
                        to_edge = true;
                        _search.Find(i: i, k: k, j: j, goal_i: _seek_i, goal_j: _seek_j, way: _way);
                    }
                }
                if (_way.Count == 0) {
                    if (to_edge) {
                        markBlocked(i: _seek_i, j: _seek_j);
                        _note.Append("no way to the edge (");
                        putInt(value: _seek_i);
                        _note.Append(',');
                        putInt(value: _seek_j);
                        _note.Append(')');
                        return WalkButtons.None;
                    }
                    Ended = true;
                    _note.Append("no way from (");
                    putCell(i: i, k: k, j: j);
                    _note.Append(')');
                    return WalkButtons.None;
                }
                _note.Append("way ");
                putInt(value: _way.Count);
                _note.Append(' ');
            }
            CellStep step = _way[_at];
            bool go_on = false;
            if (step.Move == CellMove.Run && _at + 1 < _way.Count && _way[_at + 1].Move == CellMove.Run) {
                CellStep after = _way[_at + 1];
                go_on = after.I - step.I == step.I - i && after.J - step.J == step.J - j;
            }
            float stand = _map.StandPlace(i: step.I, k: step.K, j: step.J, x: out float target_x, z: out float target_z) ?? (y - FEET);
            _walk.Begin(step: step, line_x: place_x, line_z: place_z, target_x: target_x, target_z: target_z, stand: stand, x: x, y: y, z: z, time: time, go_on: go_on);
            _want = (step.I, step.K, step.J);
            _at++;
            _walking = true;
            _step_move = step.Move;
            _step_time = time;
            _note.Append(moveName(move: step.Move));
            if (step.Move == CellMove.Jump) {
                _note.Append(' ');
                putInt(value: step.Cells);
            }
            _note.Append(" from (");
            putCell(i: i, k: k, j: j);
            _note.Append(") to (");
            putCell(i: step.I, k: step.K, j: step.J);
            _note.Append(')');
            if (go_on) {
                _note.Append(" on");
            }
            return _walk.Next(x: x, y: y, z: z, heading: heading, speed: speed, speed_up: speed_up, grounded: grounded, time: time);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The name of a kind of step, as the note gives it.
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

        // An angle in degrees, over -180 and up to 180.
        static float wrap(float angle) {
            while (angle > 180f) {
                angle -= 360f;
            }
            while (angle <= -180f) {
                angle += 360f;
            }
            return angle;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // With a mind: the time since the last call goes to the mind, the doors and the seed go to the search,
        // and the first note gives the doors and the seed (rule D). No string is made.
        void useMind(StubMind mind, double time) {
            if (_timed && time > _last_time) {
                mind.Pass(seconds: (float)(time - _last_time));
            }
            _last_time = time;
            _timed = true;
            _search.Doors = mind.Doors;
            _search.Seed = mind.Seed;
            if (!_logged) {
                _logged = true;
                _note.Append("doors fear ");
                putInt(value: (int)((mind.Fear * 100f) + 0.5f));
                _note.Append(" fatigue ");
                putInt(value: (int)((mind.Fatigue * 100f) + 0.5f));
                _note.Append("; ");
                if (mind.Seed != 0u) {
                    _note.Append("seed ");
                    putInt(value: mind.Seed);
                    _note.Append("; ");
                }
            }
        }

        // The edge of the known that is the nearest to the cell of the body, leaving out the cells that are done and
        // the edges with no way. Edge: it is another cell, and its place is kept for the way. Here: it is over the cell
        // of the body, which is not yet looked round. A cell that is looked round is put in the done cells and the
        // search is made again.
        Seek pickEdge(int i, int k, int j) {
            for (int tries = 0; tries < 8; tries++) {
                bool found = _search.Nearest(i: i, k: k, j: j, goal: _edge_goal, goal_i: out int goal_i, goal_j: out int goal_j);
                if (!found) {
                    return Seek.None;
                }
                if (goal_i == i && goal_j == j) {
                    if (!isLooked(i: i, k: k, j: j)) {
                        return Seek.Here;
                    }
                    markDone(i: i, k: k, j: j);
                    continue;
                }
                _seek_i = goal_i;
                _seek_j = goal_j;
                return Seek.Edge;
            }
            return Seek.None;
        }

        // Looks for an edge to go to; when there is none in view the body is turned: true with the button of the turn.
        // When the place is looked round and nothing was found, false, and edge says if one was found after all.
        bool seekEdge(int i, int k, int j, float heading, out WalkButtons held, out bool edge) {
            held = WalkButtons.None;
            edge = false;
            if (pickEdge(i: i, k: k, j: j) == Seek.Edge) {
                edge = true;
                return false;
            }
            if (lookRound(i: i, k: k, j: j, heading: heading, held: out held)) {
                return true;
            }
            edge = pickEdge(i: i, k: k, j: j) == Seek.Edge;
            return false;
        }

        // The next turn of the look round of this place: true with the button, and the aim is kept; false when the
        // place is looked round (it is then not looked round again).
        bool lookRound(int i, int k, int j, float heading, out WalkButtons held) {
            held = WalkButtons.None;
            if (isLooked(i: i, k: k, j: j)) {
                return false;
            }
            if (_look_place != (i, k, j)) {
                _look.NewPlace();
                _look_place = (i, k, j);
            }
            _look.Cover(heading_degrees: heading, half_yaw: LookHalfYaw);
            float? turn = _look.Next(heading_degrees: heading, edge_in_view: false, home_in_view: false);
            if (turn is null) {
                markLooked(i: i, k: k, j: j);
                return false;
            }
            _aim = heading + turn.Value;
            _turn_calls = 0;
            held = turn.Value > 0f ? WalkButtons.Right : WalkButtons.Left;
            _note.Append("turn ");
            putInt(value: (int)System.Math.Round(turn.Value));
            _note.Append(" no_edge_in_view");
            return true;
        }

        // True when a way to Home, or an edge in another cell, is known now.
        bool wayInView(int i, int k, int j) {
            if (HomeKnown) {
                _search.Find(i: i, k: k, j: j, goal_i: _goal_i, goal_j: _goal_j, way: _view_way);
                if (_view_way.Count > 0) {
                    return true;
                }
            }
            bool found = _search.Nearest(i: i, k: k, j: j, goal: _edge_goal, goal_i: out int goal_i, goal_j: out int goal_j);
            return found && (goal_i != i || goal_j != j);
        }

        // The cell the body is in: of the cells round it that it can stand in, at about the height of
        // its feet, the one whose place to stand at is nearest. False when there is none.
        bool find(float x, float feet, float z, out int i, out int k, out int j, out float place_x, out float place_z) {
            int at_i = (int)System.Math.Floor(x), at_j = (int)System.Math.Floor(z), at_k = (int)System.Math.Ceiling(feet - FEET_ROOM);
            i = at_i;
            k = at_k;
            j = at_j;
            place_x = x;
            place_z = z;
            float nearest = float.MaxValue;
            for (int step_i = -1; step_i <= 1; step_i++) {
                for (int step_j = -1; step_j <= 1; step_j++) {
                    for (int step_k = -1; step_k <= 1; step_k++) {
                        float? stand = _map.StandPlace(i: at_i + step_i, k: at_k + step_k, j: at_j + step_j, x: out float cell_x, z: out float cell_z);
                        if (stand is null || System.Math.Abs(stand.Value - feet) > HEIGHT_ROOM) {
                            continue;
                        }
                        float far = ((cell_x - x) * (cell_x - x)) + ((cell_z - z) * (cell_z - z));
                        if (far < nearest && far <= PLACE_ROOM * PLACE_ROOM) {
                            nearest = far;
                            i = at_i + step_i;
                            k = at_k + step_k;
                            j = at_j + step_j;
                            place_x = cell_x;
                            place_z = cell_z;
                        }
                    }
                }
            }
            return nearest < float.MaxValue;
        }

        // True when the place of the cell is marked done, looked round, or (for a column) blocked.
        bool isDone(int i, int k, int j) {
            int at = _search.CellAt(i: i, k: k, j: j);
            return at >= 0 && _done[at];
        }

        // Marks the place of the cell as done.
        void markDone(int i, int k, int j) {
            int at = _search.CellAt(i: i, k: k, j: j);
            if (at >= 0) {
                _done[at] = true;
            }
        }

        // True when the place was looked round once.
        bool isLooked(int i, int k, int j) {
            int at = _search.CellAt(i: i, k: k, j: j);
            return at >= 0 && _looked[at];
        }

        // Marks the place as looked round.
        void markLooked(int i, int k, int j) {
            int at = _search.CellAt(i: i, k: k, j: j);
            if (at >= 0) {
                _looked[at] = true;
            }
        }

        // True when the edge over the column has no way to it.
        bool isBlocked(int i, int j) {
            int at = _search.ColumnAt(i: i, j: j);
            return at >= 0 && _blocked[at];
        }

        // Marks the edge over the column as one that has no way to it.
        void markBlocked(int i, int j) {
            int at = _search.ColumnAt(i: i, j: j);
            if (at >= 0) {
                _blocked[at] = true;
            }
        }

        // Puts a whole number in the note, with no string made.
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

        // Puts a cell in the note, as "across,up,ahead".
        void putCell(int i, int k, int j) {
            putInt(value: i);
            _note.Append(',');
            putInt(value: k);
            _note.Append(',');
            putInt(value: j);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>The goal of the search for an edge: an edge that is not done and has no block on it (TASK-073).</summary>
        sealed class EdgeGoal : ICellGoal {
            ///////////////////////////////////////////////////////////////////////////////////////////
            // Fields

            /// <summary>The guide whose cells are done or blocked.</summary>
            readonly CellGuide _guide;

            ///////////////////////////////////////////////////////////////////////////////////////////
            // Constructor

            /// <summary>Makes the goal for a guide.</summary>
            public EdgeGoal(CellGuide guide) {
                _guide = guide;
            }

            ///////////////////////////////////////////////////////////////////////////////////////////
            // public Methods [verb]

            /// <summary>True for an edge of the known that is not done and has no block on it.</summary>
            public bool IsGoal(int i, int k, int j) {
                return Edge.IsEdge(map: _guide._map, i: i, k: k, j: j) && !_guide.isDone(i: i, k: k, j: j) && !_guide.isBlocked(i: i, j: j);
            }
        }
    }
}
