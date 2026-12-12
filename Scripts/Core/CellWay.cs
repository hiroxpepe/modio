// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Enums [noun]

    /// <summary>The kind of a step over the cells (TASK-057).</summary>
    public enum CellMove { Walk, Climb, Drop, Jump }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>One step over the cells: its kind and the cell it ends in (TASK-057).</summary>
    public readonly struct CellStep {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a step.</summary>
        public CellStep(CellMove move, int i, int k, int j, int cells) {
            Move = move;
            I = i;
            K = k;
            J = j;
            Cells = cells;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The kind of the step.</summary>
        public CellMove Move { get; }

        /// <summary>The cell it ends in, across.</summary>
        public int I { get; }

        /// <summary>The cell it ends in, up.</summary>
        public int K { get; }

        /// <summary>The cell it ends in, ahead.</summary>
        public int J { get; }

        /// <summary>How many cells a jump goes; 0 for the others.</summary>
        public int Cells { get; }
    }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The way of least cost over the cells, from a start to a goal (TASK-057, §11.3).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class CellWay {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The most a walk goes up or down.</summary>
        const float WALK_STEP = 0.25f;

        /// <summary>The most a climb goes up.</summary>
        const float CLIMB_UP = 1f;

        /// <summary>The most a jump goes up (the trace of the master, Level_3).</summary>
        const float JUMP_UP = 1.25f;

        /// <summary>The most a jump goes down.</summary>
        const float JUMP_DOWN = 2f;

        /// <summary>The length of a jump from rest (the PoC).</summary>
        const double JUMP_AT_REST = 3.6;

        /// <summary>The length of a jump after a run (the PoC).</summary>
        const double JUMP_AFTER_RUN = 4.5;

        /// <summary>The length of a step on a corner way, in cells.</summary>
        const double CORNER = 1.414;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>The 8 ways, across and ahead, in their order.</summary>
        static readonly int[,] WAYS = { { 0, 1 }, { 1, 0 }, { 0, -1 }, { -1, 0 }, { 1, 1 }, { 1, -1 }, { -1, -1 }, { -1, 1 } };

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The way from (i, k, j) to a cell over (goal_i, goal_j), not with the start in it; empty when there is none.</summary>
        public static IReadOnlyList<CellStep> Find(CellMap map, int i, int k, int j, int goal_i, int goal_j) {
            var cost = new Dictionary<(int, int, int), double>();
            var before = new Dictionary<(int, int, int), ((int, int, int) cell, CellStep step)>();
            var open = new Heap();
            var start = (i, k, j);
            cost[start] = 0;
            open.Push(cost: 0, cell: start);
            while (open.Count > 0) {
                (double now, (int, int, int) cell) = open.Pop();
                if (now > cost[cell]) {
                    continue;
                }
                if (cell.Item1 == goal_i && cell.Item3 == goal_j) {
                    var way = new List<CellStep>();
                    var at = cell;
                    while (before.TryGetValue(at, out var back)) {
                        way.Add(back.step);
                        at = back.cell;
                    }
                    way.Reverse();
                    return way;
                }
                foreach ((CellStep step, double step_cost) in stepsOf(map: map, i: cell.Item1, k: cell.Item2, j: cell.Item3)) {
                    var next = (step.I, step.K, step.J);
                    if (!inside(map: map, i: step.I, k: step.K, j: step.J)) {
                        continue;
                    }
                    double total = now + step_cost;
                    if (cost.TryGetValue(next, out double known) && known <= total) {
                        continue;
                    }
                    cost[next] = total;
                    before[next] = (cell, step);
                    open.Push(cost: total, cell: next);
                }
            }
            return new List<CellStep>();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static bool inside(CellMap map, int i, int k, int j) {
            return i >= map.LowAcross - 1 && i <= map.HighAcross && j >= map.LowAhead - 1 && j <= map.HighAhead && k >= map.LowUp && k <= map.HighUp + 2;
        }

        static bool clear(CellMap map, int i, int k, int j) {
            return !map.Solid(i: i, k: k, j: j) && !map.Solid(i: i, k: k + 1, j: j);
        }

        static IEnumerable<(CellStep step, double cost)> stepsOf(CellMap map, int i, int k, int j) {
            float? stand = map.StandHeight(i: i, k: k, j: j);
            if (stand is null) {
                yield break;
            }
            float height = stand.Value;
            for (int way = 0; way < WAYS.GetLength(0); way++) {
                int step_i = WAYS[way, 0];
                int step_j = WAYS[way, 1];
                bool corner = step_i != 0 && step_j != 0;
                int next_i = i + step_i;
                int next_j = j + step_j;
                bool sides = !corner || (clear(map: map, i: next_i, k: k, j: j) && clear(map: map, i: i, k: k, j: next_j));
                // Walk.
                float? walk = map.StandHeight(i: next_i, k: k, j: next_j);
                if (walk is not null && System.Math.Abs(walk.Value - height) <= WALK_STEP + CellMap.NEAR && sides) {
                    yield return (new CellStep(move: CellMove.Walk, i: next_i, k: k, j: next_j, cells: 0), corner ? 1.4 : 1.0);
                }
                // Climb.
                if (!corner && map.Solid(i: next_i, k: k, j: next_j)) {
                    float? up = map.StandHeight(i: next_i, k: k + 1, j: next_j);
                    if (up is not null && up.Value - height <= CLIMB_UP + CellMap.NEAR && !map.Solid(i: i, k: k + 1, j: j) && !map.Solid(i: i, k: k + 2, j: j)) {
                        yield return (new CellStep(move: CellMove.Climb, i: next_i, k: k + 1, j: next_j, cells: 0), 2.0);
                    }
                }
                // Drop.
                if (clear(map: map, i: next_i, k: k, j: next_j) && walk is null && sides) {
                    for (int down = k - 1; down >= k - 2; down--) {
                        if (map.Solid(i: next_i, k: down, j: next_j)) {
                            break;
                        }
                        if (map.StandHeight(i: next_i, k: down, j: next_j) is not null) {
                            yield return (new CellStep(move: CellMove.Drop, i: next_i, k: down, j: next_j, cells: 0), 1.5);
                            break;
                        }
                    }
                }
                // Jump.
                float? behind = map.StandHeight(i: i - step_i, k: k, j: j - step_j);
                bool run = behind is not null && System.Math.Abs(behind.Value - height) <= WALK_STEP + CellMap.NEAR;
                for (int n = 2; n <= 4; n++) {
                    double length = corner ? n * CORNER : n;
                    if (length > (run ? JUMP_AFTER_RUN : JUMP_AT_REST)) {
                        break;
                    }
                    bool open_way = true;
                    for (int on = 1; on < n; on++) {
                        int on_i = i + (step_i * on);
                        int on_j = j + (step_j * on);
                        bool side_cells = !corner || (clear(map: map, i: on_i, k: k, j: on_j - step_j) && clear(map: map, i: on_i - step_i, k: k, j: on_j));
                        if (!clear(map: map, i: on_i, k: k, j: on_j) || !side_cells) {
                            open_way = false;
                            break;
                        }
                    }
                    if (!open_way) {
                        break;
                    }
                    int end_i = i + (step_i * n);
                    int end_j = j + (step_j * n);
                    for (int to = k + 2; to >= k - 2; to--) {
                        float? land = map.StandHeight(i: end_i, k: to, j: end_j);
                        if (land is not null) {
                            if (land.Value - height <= JUMP_UP + CellMap.NEAR && height - land.Value <= JUMP_DOWN + CellMap.NEAR) {
                                yield return (new CellStep(move: CellMove.Jump, i: end_i, k: to, j: end_j, cells: n), 2.0 + n);
                            }
                            break;
                        }
                        if (map.Solid(i: end_i, k: to, j: end_j)) {
                            break;
                        }
                    }
                }
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // inner Classes

        /// <summary>A heap of the cells to look at, the least cost first.</summary>
        sealed class Heap {
            ///////////////////////////////////////////////////////////////////////////////////////////
            // Fields

            /// <summary>The cells and their costs, as a heap.</summary>
            readonly List<(double cost, (int, int, int) cell)> _items = new List<(double cost, (int, int, int) cell)>();

            ///////////////////////////////////////////////////////////////////////////////////////////
            // public Properties [noun, adjective]

            /// <summary>The number of cells in the heap.</summary>
            public int Count => _items.Count;

            ///////////////////////////////////////////////////////////////////////////////////////////
            // public Methods [verb]

            /// <summary>Puts a cell in, with its cost.</summary>
            public void Push(double cost, (int, int, int) cell) {
                _items.Add((cost, cell));
                int at = _items.Count - 1;
                while (at > 0) {
                    int up = (at - 1) / 2;
                    if (_items[up].cost <= _items[at].cost) {
                        break;
                    }
                    (_items[up], _items[at]) = (_items[at], _items[up]);
                    at = up;
                }
            }

            /// <summary>Takes out the cell of the least cost.</summary>
            public (double cost, (int, int, int) cell) Pop() {
                var first = _items[0];
                int last = _items.Count - 1;
                _items[0] = _items[last];
                _items.RemoveAt(last);
                int at = 0;
                while (true) {
                    int left = (at * 2) + 1;
                    int right = left + 1;
                    int least = at;
                    if (left < _items.Count && _items[left].cost < _items[least].cost) {
                        least = left;
                    }
                    if (right < _items.Count && _items[right].cost < _items[least].cost) {
                        least = right;
                    }
                    if (least == at) {
                        break;
                    }
                    (_items[least], _items[at]) = (_items[at], _items[least]);
                    at = least;
                }
                return first;
            }
        }
    }
}
