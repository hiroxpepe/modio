// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using Modio.Core.Route;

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

        /// <summary>How far the height of a cell may be off the feet, and how far its place may be from the body, to be the cell of the body.</summary>
        const float HEIGHT_ROOM = 0.3f, PLACE_ROOM = 0.9f;

        /// <summary>How near, in degrees, the heading must be to the aim to end a turn of the look round (TASK-077, §11.7.6).</summary>
        const float AIM_ROOM = 4f;

        /// <summary>How many calls pass, in a turn, between two looks for an edge or a way.</summary>
        const int TURN_LOOK = 12;

        /// <summary>How many steps the lists of a way have room for at the start, and how long the note may be before it grows.</summary>
        const int WAY_ROOM = 512, NOTE_ROOM = 256;

        /// <summary>How far round the body, across and ahead and up and down, the edges are counted for the line of a turn (TASK-096, §11.7.13).</summary>
        const int AROUND = 12, AROUND_UP = 3;

        /// <summary>The reasons of a turn of the look round (TASK-096).</summary>
        const int WHY_NO_EDGE = 0, WHY_OWN_EDGE = 1;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far the place of the body is over its feet.</summary>
        public const float FEET = 0.055f;

        /// <summary>How far under the feet the cell of the body is looked for.</summary>
        public const float FEET_ROOM = 0.05f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The map of the cells.</summary>
        readonly CellMap _map;

        /// <summary>The walk of the step now.</summary>
        readonly Walk _walk = new Walk();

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

        /// <summary>The goal of the search for a seen top to climb to (rule H, TASK-099).</summary>
        readonly TopGoal _top_goal;

        /// <summary>True when the want to climb holds in this call: Curiosity is more than Fatigue (rule H, TASK-099).</summary>
        bool _wants_top;

        /// <summary>True when the last pick of an edge was a top (TASK-099).</summary>
        bool _top_pick;

        /// <summary>True while the way that is taken goes to a top (TASK-099).</summary>
        bool _on_top;

        /// <summary>The cell of the top that the way now taken goes to, across and ahead (TASK-099).</summary>
        int _top_i, _top_j;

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

        /// <summary>The cells that the body has been found in, one flag for each cell of the search: their edges are gone to last (TASK-096).</summary>
        readonly bool[] _stood;

        /// <summary>True while an edge in a cell that is stood in is left out of the search for an edge (TASK-096).</summary>
        bool _fresh_only;

        /// <summary>The reason of the turn now: 0 no edge at all, 1 the edge under the feet, 2 the look first of Look-3 (TASK-096).</summary>
        int _why;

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

        /// <summary>The ways of Goal, Edge and Look that the seed of the run picked (rule G, TASK-088); 0 with no seed.</summary>
        int _goal_way, _edge_way, _look_way;

        /// <summary>The trips to an edge made so far, while a way to Home was known (Goal-2 and Goal-3).</summary>
        int _trips;

        /// <summary>The heading of the body at the last call.</summary>
        float _heading;

        /// <summary>The score of an edge for the ways of Edge that take the best edge in place of the nearest (TASK-088).</summary>
        readonly EdgeScore _edge_score;

        /// <summary>True until the first turn of the look round of a place is made (Look-4 turns it to the side of Home).</summary>
        bool _first_turn;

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
            _stood = new bool[_search.CellCount];
            _blocked = new bool[_search.ColumnCount];
            _edge_goal = new EdgeGoal(guide: this);
            _top_goal = new TopGoal(guide: this);
            _edge_score = new EdgeScore(guide: this);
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

        /// <summary>The way of Goal that the seed of the run picked (rule G); 0 with no seed.</summary>
        public int GoalWay => _goal_way;

        /// <summary>The way of Edge that the seed of the run picked (rule G); 0 with no seed.</summary>
        public int EdgeWay => _edge_way;

        /// <summary>The way of Look that the seed of the run picked (rule G); 0 with no seed.</summary>
        public int LookWay => _look_way;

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
            _heading = heading;
            StubMind? mind = Mind;
            _wants_top = false;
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
                    if (_on_top) {
                        markBlocked(i: _top_i, j: _top_j);
                        _on_top = false;
                    }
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
            markStood(i: i, k: k, j: j);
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
                _on_top = false;
                _top_pick = false;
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
                if (!HomeKnown) {
                    noteTop();
                }
                _have_way = true;
                _at = 0;
                if (HomeKnown && _way.Count > 0 && !(_wants_top && topTrip(i: i, k: k, j: j)) && _goal_way != 0) {
                    tripToEdge(i: i, k: k, j: j);
                }
                if (_way.Count == 0 && HomeKnown) {
                    if (seekEdge(i: i, k: k, j: j, heading: heading, held: out WalkButtons turn_home, edge: out bool edge_home)) {
                        return turn_home;
                    }
                    if (edge_home) {
                        to_edge = true;
                        _search.Find(i: i, k: k, j: j, goal_i: _seek_i, goal_j: _seek_j, way: _way);
                        noteTop();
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
                    putEnd();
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

        // The direction, in degrees, from a place to another: 0 is ahead (more z), 90 is to the right (more x).
        static float bearing(float from_x, float from_z, float to_x, float to_z) {
            return (float)(System.Math.Atan2(to_x - from_x, to_z - from_z) * (180.0 / System.Math.PI));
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
            _goal_way = Habit.Of(seed: mind.Seed, point: Habit.GOAL, ways: Habit.GOAL_WAYS);
            _edge_way = Habit.Of(seed: mind.Seed, point: Habit.EDGE, ways: Habit.EDGE_WAYS);
            _look_way = Habit.Of(seed: mind.Seed, point: Habit.LOOK, ways: Habit.LOOK_WAYS);
            _look.LeftOnTie = _look_way == 1;
            _wants_top = TopWay.Wants(curiosity: mind.Curiosity, fatigue: mind.Fatigue);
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
                _note.Append("habit ");
                putInt(value: _goal_way);
                _note.Append(' ');
                putInt(value: _edge_way);
                _note.Append(' ');
                putInt(value: _look_way);
                _note.Append("; curiosity ");
                putInt(value: (int)((mind.Curiosity * 100f) + 0.5f));
                _note.Append("; ");
            }
        }

        // The edge that the way of Edge of the run takes (rule G): the nearest by cost, or the best by the score of the way.
        bool edgeFind(int i, int k, int j, out int goal_i, out int goal_j) {
            _top_pick = false;
            if (_wants_top && topFind(i: i, k: k, j: j, goal_i: out goal_i, goal_j: out goal_j)) {
                _top_pick = true;
                _top_i = goal_i;
                _top_j = goal_j;
                return true;
            }
            int way = _edge_way == 2 && !HomeKnown ? 0 : _edge_way;
            if (way == 0) {
                return _search.Nearest(i: i, k: k, j: j, goal: _edge_goal, goal_i: out goal_i, goal_j: out goal_j);
            }
            _edge_score.Begin(way: way, i: i, j: j);
            return _search.Best(i: i, k: k, j: j, goal: _edge_goal, score: _edge_score, goal_i: out goal_i, goal_j: out goal_j);
        }

        // Rule H (TASK-099): the nearest seen top that is CLIMB_VIEW higher than the stand of the body and is not stood in,
        // taken only when the way to it has a climb step. False when there is none, and the way of Edge-1 is then taken.
        bool topFind(int i, int k, int j, out int goal_i, out int goal_j) {
            goal_i = 0;
            goal_j = 0;
            float? from = _map.StandHeight(i: i, k: k, j: j);
            if (from is null) {
                return false;
            }
            _top_goal.From = from.Value;
            if (!_search.Nearest(i: i, k: k, j: j, goal: _top_goal, goal_i: out goal_i, goal_j: out goal_j)) {
                return false;
            }
            _search.Find(i: i, k: k, j: j, goal_i: goal_i, goal_j: goal_j, way: _view_way);
            for (int n = 0; n < _view_way.Count; n++) {
                if (_view_way[n].Move == CellMove.Climb) {
                    return true;
                }
            }
            return false;
        }

        // Puts the word top in the note when the way that is taken goes to a top (rule H, TASK-099).
        void noteTop() {
            if (_top_pick) {
                _top_pick = false;
                _on_top = true;
                _note.Append("top; ");
            }
        }

        // With a way to Home known and the want to climb: the way to the nearest top takes the place of the way to Home (rule H, row 2).
        // False when there is no top that can be climbed to.
        bool topTrip(int i, int k, int j) {
            if (!topFind(i: i, k: k, j: j, goal_i: out int goal_i, goal_j: out int goal_j)) {
                return false;
            }
            _way.Clear();
            for (int n = 0; n < _view_way.Count; n++) {
                _way.Add(_view_way[n]);
            }
            _top_i = goal_i;
            _top_j = goal_j;
            _on_top = true;
            _note.Append("top; ");
            return true;
        }

        // With a way to Home known: for the Goal ways 1 and 2 the body may go to an edge first (rule G). The way of the edge
        // takes the place of the way to Home when the habit says so; at most GoalWay.MOST_TRIPS times in a run.
        void tripToEdge(int i, int k, int j) {
            Seek seek = pickEdge(i: i, k: k, j: j);
            if (seek != Seek.Edge) {
                return;
            }
            _search.Find(i: i, k: k, j: j, goal_i: _seek_i, goal_j: _seek_j, way: _view_way);
            if (_view_way.Count == 0) {
                return;
            }
            int jumps = 0;
            for (int n = 0; n < _way.Count; n++) {
                if (_way[n].Move == CellMove.Jump) {
                    jumps++;
                }
            }
            if (!Modio.Core.GoalWay.TakesTrip(way: _goal_way, home_steps: _way.Count, home_jumps: jumps, edge_steps: _view_way.Count, trips: _trips)) {
                return;
            }
            _trips++;
            _way.Clear();
            for (int n = 0; n < _view_way.Count; n++) {
                _way.Add(_view_way[n]);
            }
            _note.Append("trip; ");
        }

        // The edge of the known that is the nearest to the cell of the body, leaving out the cells that are done and
        // the edges with no way. Edge: it is another cell, and its place is kept for the way. Here: it is over the cell
        // of the body, which is not yet looked round. A cell that is looked round is put in the done cells and the
        // search is made again.
        Seek pickEdge(int i, int k, int j) {
            for (int tries = 0; tries < 8; tries++) {
                _fresh_only = true;
                bool found = edgeFind(i: i, k: k, j: j, goal_i: out int goal_i, goal_j: out int goal_j);
                _fresh_only = false;
                if (!found) {
                    found = edgeFind(i: i, k: k, j: j, goal_i: out goal_i, goal_j: out goal_j);
                }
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
            Seek seek = pickEdge(i: i, k: k, j: j);
            if (seek == Seek.Edge) {
                edge = true;
                return false;
            }
            _why = seek == Seek.Here ? WHY_OWN_EDGE : WHY_NO_EDGE;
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
                _first_turn = true;
            }
            _look.Cover(heading_degrees: heading, half_yaw: LookHalfYaw);
            float? toward = null;
            if (_first_turn && _look_way == 3 && HomeKnown) {
                toward = bearing(from_x: i + 0.5f, from_z: j + 0.5f, to_x: _home_x, to_z: _home_z);
            } else if (_first_turn && _look_way == 2) {
                toward = heading + 180f;
            }
            _first_turn = false;
            float? turn = _look.Next(heading_degrees: heading, edge_in_view: false, home_in_view: false, toward: toward);
            if (turn is null) {
                markLooked(i: i, k: k, j: j);
                return false;
            }
            _aim = heading + turn.Value;
            _turn_calls = 0;
            held = turn.Value > 0f ? WalkButtons.Right : WalkButtons.Left;
            _note.Append("turn ");
            putInt(value: (int)System.Math.Round(turn.Value));
            _note.Append(_why == WHY_OWN_EDGE ? " own_edge" : " no_edge_in_view");
            putAround(i: i, k: k, j: j);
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
            _fresh_only = true;
            bool found = _search.Nearest(i: i, k: k, j: j, goal: _edge_goal, goal_i: out int goal_i, goal_j: out int goal_j);
            _fresh_only = false;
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

        // True when the body has been found in the cell.
        bool isStood(int i, int k, int j) {
            int at = _search.CellAt(i: i, k: k, j: j);
            return at >= 0 && _stood[at];
        }

        // Marks the cell as one that the body has been found in.
        void markStood(int i, int k, int j) {
            int at = _search.CellAt(i: i, k: k, j: j);
            if (at >= 0) {
                _stood[at] = true;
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

        // Puts what is round the body in the note of a turn: how many of the 8 cells next to it are not seen and which, the
        // edges near it, and how many of them are in cells not stood in (TASK-096, 11.7.13).
        void putAround(int i, int k, int j) {
            int unseen = 0;
            for (int across = -1; across <= 1; across++) {
                for (int ahead = -1; ahead <= 1; ahead++) {
                    if ((across != 0 || ahead != 0) && !_map.IsSeen(i: i + across, k: k, j: j + ahead)) {
                        unseen++;
                    }
                }
            }
            _note.Append(" unseen ");
            putInt(value: unseen);
            _note.Append(' ');
            for (int across = -1; across <= 1; across++) {
                for (int ahead = -1; ahead <= 1; ahead++) {
                    if (across != 0 || ahead != 0) {
                        _note.Append(_map.IsSeen(i: i + across, k: k, j: j + ahead) ? '0' : '1');
                    }
                }
            }
            int edges = 0, fresh = 0;
            for (int across = i - AROUND; across <= i + AROUND; across++) {
                for (int up = k - AROUND_UP; up <= k + AROUND_UP; up++) {
                    for (int ahead = j - AROUND; ahead <= j + AROUND; ahead++) {
                        bool own = across == i && up == k && ahead == j;
                        if (!own && Edge.IsEdge(map: _map, i: across, k: up, j: ahead) && !isDone(i: across, k: up, j: ahead) && !isBlocked(i: across, j: ahead)) {
                            edges++;
                            if (!isStood(i: across, k: up, j: ahead)) {
                                fresh++;
                            }
                        }
                    }
                }
            }
            _note.Append(" edges ");
            putInt(value: edges);
            _note.Append(" fresh ");
            putInt(value: fresh);
        }

        // Puts the counts of the map in the note at the end of the guide, so that the cause can be read (TASK-095, 11.7.12).
        void putEnd() {
            int known = 0, edges = 0, done = 0, blocked = 0;
            for (int across = _map.LowAcross; across < _map.HighAcross; across++) {
                for (int up = _map.LowUp; up < _map.HighUp; up++) {
                    for (int ahead = _map.LowAhead; ahead < _map.HighAhead; ahead++) {
                        if (_map.IsSeen(i: across, k: up, j: ahead)) {
                            known++;
                        }
                        if (Edge.IsEdge(map: _map, i: across, k: up, j: ahead)) {
                            edges++;
                        }
                    }
                }
            }
            for (int at = 0; at < _done.Length; at++) {
                if (_done[at]) {
                    done++;
                }
            }
            for (int at = 0; at < _blocked.Length; at++) {
                if (_blocked[at]) {
                    blocked++;
                }
            }
            _note.Append(" known ");
            putInt(value: known);
            _note.Append(" edges ");
            putInt(value: edges);
            _note.Append(" done ");
            putInt(value: done);
            _note.Append(" blocked ");
            putInt(value: blocked);
            _note.Append(" home (");
            putInt(value: _goal_i);
            _note.Append(',');
            putInt(value: _goal_j);
            _note.Append(')');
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
                return Edge.IsEdge(map: _guide._map, i: i, k: k, j: j) && !_guide.isDone(i: i, k: k, j: j) && !_guide.isBlocked(i: i, j: j) && !(_guide._fresh_only && _guide.isStood(i: i, k: k, j: j));
            }
        }

        /// <summary>The goal of the search for a top (rule H): a seen top, CLIMB_VIEW higher than the stand of the body, not stood in, not done and not blocked (TASK-099).</summary>
        sealed class TopGoal : ICellGoal {
            ///////////////////////////////////////////////////////////////////////////////////////////
            // Fields

            /// <summary>The guide whose map and cells are read.</summary>
            readonly CellGuide _guide;

            ///////////////////////////////////////////////////////////////////////////////////////////
            // Constructor

            /// <summary>Makes the goal for a guide.</summary>
            public TopGoal(CellGuide guide) {
                _guide = guide;
            }

            ///////////////////////////////////////////////////////////////////////////////////////////
            // public Properties [noun, adjective]

            /// <summary>The stand height of the body, which the search is begun from.</summary>
            public float From { get; set; }

            ///////////////////////////////////////////////////////////////////////////////////////////
            // public Methods [verb]

            /// <summary>True for a seen top that is high enough above the body and has not been stood in.</summary>
            public bool IsGoal(int i, int k, int j) {
                float? height = _guide._map.StandHeight(i: i, k: k, j: j);
                return height is not null && _guide._map.IsSeen(i: i, k: k, j: j) && height.Value >= From + (float)TopWay.CLIMB_VIEW - 0.001f && !_guide.isStood(i: i, k: k, j: j) && !_guide.isDone(i: i, k: k, j: j) && !_guide.isBlocked(i: i, j: j);
            }
        }

        /// <summary>The score of an edge for the ways 1 to 4 of Edge (TASK-088): the least score is taken, and the least cost on a tie.</summary>
        sealed class EdgeScore : ICellScore {
            ///////////////////////////////////////////////////////////////////////////////////////////
            // Fields

            /// <summary>The guide whose Home, heading and map are read.</summary>
            readonly CellGuide _guide;

            /// <summary>The way of Edge, and the cell of the body that the search is begun from.</summary>
            int _way, _from_i, _from_j;

            ///////////////////////////////////////////////////////////////////////////////////////////
            // Constructor

            /// <summary>Makes the score for a guide.</summary>
            public EdgeScore(CellGuide guide) {
                _guide = guide;
            }

            ///////////////////////////////////////////////////////////////////////////////////////////
            // public Methods [verb]

            /// <summary>Takes the way of Edge and the cell of the body for the search that is to be made.</summary>
            public void Begin(int way, int i, int j) {
                _way = way;
                _from_i = i;
                _from_j = j;
            }

            /// <summary>
            /// Way 1: the edge that costs the most to reach. Way 2: the edge nearest to Home in a straight line.
            /// Way 3: the edge with the least turn from the heading. Way 4: the edge with the most cells round it not seen.
            /// </summary>
            public double Of(int i, int k, int j, double cost) {
                switch (_way) {
                    case 1:
                        return -cost;
                    case 2:
                        double across = (i + 0.5) - _guide._home_x;
                        double ahead = (j + 0.5) - _guide._home_z;
                        return (across * across) + (ahead * ahead);
                    case 3:
                        float turn = wrap(angle: bearing(from_x: _from_i + 0.5f, from_z: _from_j + 0.5f, to_x: i + 0.5f, to_z: j + 0.5f) - _guide._heading);
                        return System.Math.Abs(turn);
                    default:
                        int unseen = 0;
                        for (int around_i = i - 1; around_i <= i + 1; around_i++) {
                            for (int around_j = j - 1; around_j <= j + 1; around_j++) {
                                if ((around_i != i || around_j != j) && !_guide._map.IsSeen(i: around_i, k: k, j: around_j)) {
                                    unseen++;
                                }
                            }
                        }
                        return -unseen;
                }
            }
        }
    }
}
