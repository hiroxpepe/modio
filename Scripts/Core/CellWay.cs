// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Enums [noun]

    /// <summary>The kind of a step over the cells (TASK-057).</summary>
    public enum CellMove { Run, Climb, Drop, Jump }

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

        /// <summary>The most the height of the next cell is off, for a run.</summary>
        const float RUN_STEP = 0.3f;

        /// <summary>The rise up to which a climb costs CLIMB_COST (11.2.2).</summary>
        const float CLIMB_FLAT = 1f;

        /// <summary>The cost of a climb with a rise of CLIMB_FLAT or less, in seconds.</summary>
        const double CLIMB_COST = 1.6;

        /// <summary>The speed of a climb, in m a second (5.7, row 8).</summary>
        const double CLIMB_SPEED = 1.5;

        /// <summary>The most cells a drop goes down.</summary>
        const int DROP_CELLS = 3;

        /// <summary>The most a jump goes up.</summary>
        const float JUMP_UP = 1.5f;

        /// <summary>The most cells a jump goes on.</summary>
        const int JUMP_CELLS = 5;

        /// <summary>How far the body runs before the jump button.</summary>
        const float JUMP_RUN = 0.2f;

        /// <summary>The least and the most speed of a run.</summary>
        const float LOW_SPEED = 3.3f, HIGH_SPEED = 4.9f;

        /// <summary>The time kept free at the long end of a jump.</summary>
        const float AIR_ROOM = 0.05f;

        /// <summary>The cost of a run of 1 m, in seconds.</summary>
        const double RUN_COST = 0.28;

        /// <summary>The length of a corner way.</summary>
        const double CORNER = 1.414;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The most steps from one cell: 8 ways, each with a run, a climb, a drop and 4 jumps (TASK-078).</summary>
        public const int MOST_STEPS = 64;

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
            var steps = new CellStep[MOST_STEPS];
            var costs = new double[MOST_STEPS];
            var start = (i, k, j);
            cost[start] = 0;
            open.Push(cost: Far(i: i, j: j, goal_i: goal_i, goal_j: goal_j), cell: start);
            while (open.Count > 0) {
                (double key, (int, int, int) cell) = open.Pop();
                double now = cost[cell];
                if (key > now + Far(i: cell.Item1, j: cell.Item3, goal_i: goal_i, goal_j: goal_j) + 0.000001) {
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
                int count = Steps(map: map, i: cell.Item1, k: cell.Item2, j: cell.Item3, steps: steps, costs: costs);
                for (int at = 0; at < count; at++) {
                    CellStep step = steps[at];
                    var next = (step.I, step.K, step.J);
                    if (!inside(map: map, i: step.I, k: step.K, j: step.J)) {
                        continue;
                    }
                    double total = now + costs[at];
                    if (cost.TryGetValue(next, out double known) && known <= total) {
                        continue;
                    }
                    cost[next] = total;
                    before[next] = (cell, step);
                    open.Push(cost: total + Far(i: step.I, j: step.J, goal_i: goal_i, goal_j: goal_j), cell: next);
                }
            }
            return new List<CellStep>();
        }

        /// <summary>
        /// The search of Find with no goal cell: it stops at the first cell, in the order of cost,
        /// for which is_goal is true (the start may be that cell), and gives the cell over which
        /// it is (goal_i, goal_j). False when there is none. It makes garbage, as Find does.
        /// </summary>
        public static bool Nearest(CellMap map, int i, int k, int j, System.Func<int, int, int, bool> is_goal, out int goal_i, out int goal_j) {
            goal_i = 0;
            goal_j = 0;
            var cost = new Dictionary<(int, int, int), double>();
            var open = new Heap();
            var steps = new CellStep[MOST_STEPS];
            var costs = new double[MOST_STEPS];
            var start = (i, k, j);
            cost[start] = 0;
            open.Push(cost: 0, cell: start);
            while (open.Count > 0) {
                (double key, (int, int, int) cell) = open.Pop();
                double now = cost[cell];
                if (key > now + 0.000001) {
                    continue;
                }
                if (is_goal(cell.Item1, cell.Item2, cell.Item3)) {
                    goal_i = cell.Item1;
                    goal_j = cell.Item3;
                    return true;
                }
                int count = Steps(map: map, i: cell.Item1, k: cell.Item2, j: cell.Item3, steps: steps, costs: costs);
                for (int at = 0; at < count; at++) {
                    CellStep step = steps[at];
                    var next = (step.I, step.K, step.J);
                    if (!inside(map: map, i: step.I, k: step.K, j: step.J)) {
                        continue;
                    }
                    double total = now + costs[at];
                    if (cost.TryGetValue(next, out double known) && known <= total) {
                        continue;
                    }
                    cost[next] = total;
                    open.Push(cost: total, cell: next);
                }
            }
            return false;
        }

        /// <summary>The least cost from a cell to the goal: a straight run. It keeps the search toward the goal.</summary>
        public static double Far(int i, int j, int goal_i, int goal_j) {
            return RUN_COST * System.Math.Sqrt(((goal_i - i) * (goal_i - i)) + ((goal_j - j) * (goal_j - j)));
        }

        /// <summary>True when the wall at the next cell can be climbed from the cell (i, k, j) with the feet at the height (11.2.2); gives the top cell and the rise.</summary>
        public static bool Climbs(CellMap map, int i, int k, int j, int next_i, int next_j, float height, out int top_k, out float rise) {
            top_k = k;
            rise = 0f;
            if (!map.Solid(i: next_i, k: k, j: next_j)) {
                return false;
            }
            for (int target = k + 1; target <= map.HighUp; target++) {
                float? up = map.StandHeight(i: next_i, k: target, j: next_j);
                if (up is not null) {
                    if (!map.RayClimbs(i: next_i, j: next_j, feet: height, top: up.Value)) {
                        return false;
                    }
                    for (int room = k + 1; room <= target + 1; room++) {
                        if (map.Solid(i: i, k: room, j: j)) {
                            return false;
                        }
                    }
                    top_k = target;
                    rise = up.Value - height;
                    return true;
                }
                if (!map.Solid(i: next_i, k: target, j: next_j)) {
                    return false;
                }
            }
            return false;
        }

        /// <summary>
        /// The steps that can be made from the cell and their costs, put in the two arrays (each of the room of
        /// MOST_STEPS) in the order of the way, and how many there are. It makes no garbage (TASK-078).
        /// </summary>
        public static int Steps(CellMap map, int i, int k, int j, CellStep[] steps, double[] costs) {
            int count = 0;
            float? stand = map.StandPlace(i: i, k: k, j: j, x: out float from_x, z: out float from_z);
            if (stand is null) {
                return 0;
            }
            float height = stand.Value;
            for (int way = 0; way < WAYS.GetLength(0); way++) {
                int step_i = WAYS[way, 0];
                int step_j = WAYS[way, 1];
                bool corner = step_i != 0 && step_j != 0;
                int next_i = i + step_i;
                int next_j = j + step_j;
                bool sides = !corner || (map.Fits(i: next_i, k: k, j: j) && map.Fits(i: i, k: k, j: next_j));
                // Run.
                float? run = map.StandPlace(i: next_i, k: k, j: next_j, x: out float run_x, z: out float run_z);
                if (run is not null && System.Math.Abs(run.Value - height) <= RUN_STEP + CellMap.NEAR && map.Open(from_x: from_x, from_z: from_z, from_height: height, to_x: run_x, to_z: run_z, step: RUN_STEP)) {
                    steps[count] = new CellStep(move: CellMove.Run, i: next_i, k: k, j: next_j, cells: 0);
                    costs[count] = RUN_COST * (corner ? CORNER : 1.0);
                    count++;
                }
                // Climb.
                if (!corner && Climbs(map: map, i: i, k: k, j: j, next_i: next_i, next_j: next_j, height: height, top_k: out int top_k, rise: out float rise)) {
                    steps[count] = new CellStep(move: CellMove.Climb, i: next_i, k: top_k, j: next_j, cells: 0);
                    costs[count] = rise <= CLIMB_FLAT + CellMap.NEAR ? CLIMB_COST : CLIMB_COST + ((rise - CLIMB_FLAT) / CLIMB_SPEED);
                    count++;
                }
                // Drop.
                if (map.Fits(i: next_i, k: k, j: next_j) && run is null && sides) {
                    for (int down = k - 1; down >= k - DROP_CELLS; down--) {
                        if (map.Solid(i: next_i, k: down, j: next_j)) {
                            break;
                        }
                        if (map.StandHeight(i: next_i, k: down, j: next_j) is not null) {
                            steps[count] = new CellStep(move: CellMove.Drop, i: next_i, k: down, j: next_j, cells: 0);
                            costs[count] = 1.0 + (0.3 * (k - down));
                            count++;
                            break;
                        }
                    }
                }
                // Jump.
                for (int n = 2; n <= JUMP_CELLS; n++) {
                    bool open_way = true;
                    for (int on = 1; on < n; on++) {
                        int on_i = i + (step_i * on);
                        int on_j = j + (step_j * on);
                        bool side_cells = !corner || (clear(map: map, i: on_i, k: k, j: on_j - step_j) && clear(map: map, i: on_i - step_i, k: k, j: on_j));
                        if (!clear(map: map, i: on_i, k: k, j: on_j) || map.Solid(i: on_i, k: k + 2, j: on_j) || !side_cells) {
                            open_way = false;
                            break;
                        }
                    }
                    if (!open_way) {
                        break;
                    }
                    int end_i = i + (step_i * n);
                    int end_j = j + (step_j * n);
                    for (int to = k + 2; to >= k - DROP_CELLS; to--) {
                        float? land = map.StandPlace(i: end_i, k: to, j: end_j, x: out float land_x, z: out float land_z);
                        if (land is not null) {
                            float length = (float)System.Math.Sqrt(((land_x - from_x) * (land_x - from_x)) + ((land_z - from_z) * (land_z - from_z))) - JUMP_RUN;
                            if (reach(length: length, rise: land.Value - height)) {
                                steps[count] = new CellStep(move: CellMove.Jump, i: end_i, k: to, j: end_j, cells: n);
                                costs[count] = 1.2 + (0.25 * n);
                                count++;
                            }
                            break;
                        }
                        if (map.Solid(i: end_i, k: to, j: end_j)) {
                            break;
                        }
                    }
                }
            }
            return count;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static bool inside(CellMap map, int i, int k, int j) {
            return i >= map.LowAcross - 1 && i <= map.HighAcross && j >= map.LowAhead - 1 && j <= map.HighAhead && k >= map.LowUp && k <= map.HighUp + 2;
        }

        static bool clear(CellMap map, int i, int k, int j) {
            return !map.Solid(i: i, k: k, j: j) && !map.Solid(i: i, k: k + 1, j: j);
        }

        // True when a jump of this length, up this rise, is one the body can do at any speed of a run.
        static bool reach(float length, float rise) {
            if (rise > JUMP_UP + CellMap.NEAR) {
                return false;
            }
            float longest = JumpFlight.AirTime(hold: JumpFlight.FULL_HOLD, rise: rise);
            float least_hold = JumpFlight.HoldFor(air_time: 0f, rise: rise);
            if (longest < 0f || least_hold < 0f) {
                return false;
            }
            float shortest = JumpFlight.AirTime(hold: least_hold, rise: rise);
            return length / HIGH_SPEED >= shortest && length / LOW_SPEED <= longest - AIR_ROOM;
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
