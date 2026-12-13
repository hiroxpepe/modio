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

        /// <summary>The way now.</summary>
        IReadOnlyList<CellStep>? _way;

        /// <summary>The next step of the way.</summary>
        int _at;

        /// <summary>The cell the last step was to end in.</summary>
        (int i, int k, int j) _want;

        /// <summary>True while a step is being walked; true once the last run to Home is begun.</summary>
        bool _walking, _touching;

        /// <summary>The cells that are done, as the cell of the body when it was looked round (TASK-077).</summary>
        readonly HashSet<(int i, int k, int j)> _done = new HashSet<(int i, int k, int j)>();

        /// <summary>The places (across, ahead) of an edge that has no way to it.</summary>
        readonly HashSet<(int i, int j)> _blocked = new HashSet<(int i, int j)>();

        /// <summary>The place of the edge the body goes to while Home is not known.</summary>
        int _seek_i, _seek_j;

        /// <summary>True once the note that there is no edge to go to was given.</summary>
        bool _waited;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the map from the boxes; the goal is the cell under Home.</summary>
        public CellGuide(float[,] boxes, float home_x, float home_z) {
            _map = new CellMap(boxes: boxes);
            _home_x = home_x;
            _home_z = home_z;
            _goal_i = (int)System.Math.Floor(home_x);
            _goal_j = (int)System.Math.Floor(home_z);
            HomeKnown = true;
        }

        /// <summary>Makes the guide over a map, with no Home yet: Home is known only after it has been seen (TASK-071, §11.7.5).</summary>
        public CellGuide(CellMap map) {
            _map = map;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True once Home is known: from the start for the guide made with the boxes, and after SeeHome for the other.</summary>
        public bool HomeKnown { get; private set; }

        /// <summary>True once the body is at Home, or there is no way.</summary>
        public bool Ended { get; private set; }

        /// <summary>True only after the body has walked to Home and the walk did not fail (TASK-066 RED).</summary>
        public bool ReachedHome { get; private set; }

        /// <summary>One line for each new step, for the console; empty when there is none this frame.</summary>
        public string Note { get; private set; } = "";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Takes the place of Home as seen: the goal is the cell under it.</summary>
        public void SeeHome(float home_x, float home_z) {
            _home_x = home_x;
            _home_z = home_z;
            _goal_i = (int)System.Math.Floor(home_x);
            _goal_j = (int)System.Math.Floor(home_z);
            _way = null;
            HomeKnown = true;
        }

        /// <summary>The buttons for now.</summary>
        public WalkButtons Next(float x, float y, float z, float heading, float speed, float speed_up, bool grounded, double time) {
            Note = "";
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
                Note = "done; ";
                if (_walk.Failed) {
                    _way = null;
                    Note = "failed; ";
                }
                if (_touching) {
                    Ended = true;
                    ReachedHome = !_walk.Failed;
                    Note += "ended at home";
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
                Note += "touch from (" + i + "," + k + "," + j + ")";
                return _walk.Next(x: x, y: y, z: z, heading: heading, speed: speed, speed_up: speed_up, grounded: grounded, time: time);
            }
            if (_way is null || _at >= _way.Count || (i, k, j) != _want) {
                if (!HomeKnown && !pickEdge(i: i, k: k, j: j)) {
                    if (!_waited) {
                        _waited = true;
                        Note += "no edge to go to";
                    }
                    return WalkButtons.None;
                }
                _waited = false;
                _way = HomeKnown
                    ? CellWay.Find(map: _map, i: i, k: k, j: j, goal_i: _goal_i, goal_j: _goal_j)
                    : CellWay.Find(map: _map, i: i, k: k, j: j, goal_i: _seek_i, goal_j: _seek_j);
                _at = 0;
                bool to_edge = !HomeKnown;
                if (_way.Count == 0 && HomeKnown && pickEdge(i: i, k: k, j: j)) {
                    to_edge = true;
                    _way = CellWay.Find(map: _map, i: i, k: k, j: j, goal_i: _seek_i, goal_j: _seek_j);
                }
                if (_way.Count == 0) {
                    if (to_edge) {
                        _blocked.Add((_seek_i, _seek_j));
                        Note += "no way to the edge (" + _seek_i + "," + _seek_j + ")";
                        return WalkButtons.None;
                    }
                    Ended = true;
                    Note += "no way from (" + i + "," + k + "," + j + ")";
                    return WalkButtons.None;
                }
                Note += "way " + _way.Count + " ";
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
            Note += step.Move + (step.Move == CellMove.Jump ? " " + step.Cells : "") + " from (" + i + "," + k + "," + j + ") to (" + step.I + "," + step.K + "," + step.J + ")" + (go_on ? " on" : "");
            return _walk.Next(x: x, y: y, z: z, heading: heading, speed: speed, speed_up: speed_up, grounded: grounded, time: time);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // The edge of the known that is the nearest to the cell of the body, leaving out the cells that are done and
        // the edges with no way. When it is over the cell of the body itself, that cell is put in the cells that are
        // done (the look round with a turn comes with TASK-073) and the search is made again. False when there is none.
        bool pickEdge(int i, int k, int j) {
            for (int tries = 0; tries < 8; tries++) {
                bool found = CellFrontier.Nearest(map: _map, from_i: i, from_k: k, from_j: j, skip: (a, b, c) => _done.Contains((a, b, c)) || _blocked.Contains((a, c)), goal_i: out int goal_i, goal_j: out int goal_j);
                if (!found) {
                    return false;
                }
                if (goal_i == i && goal_j == j) {
                    _done.Add((i, k, j));
                    continue;
                }
                _seek_i = goal_i;
                _seek_j = goal_j;
                return true;
            }
            return false;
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
    }
}
