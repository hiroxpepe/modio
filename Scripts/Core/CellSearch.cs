// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The search of CellWay (the way of least cost, and the nearest cell) that makes no garbage once it
    /// has been run before (TASK-078, §11.7.10). It is made once for a map, and it keeps, for each cell
    /// of the block that CellWay looks at, the cost, the cell before and the kind of the step.
    /// A search larger than any before makes the heap larger, once. The answer is the answer of CellWay,
    /// step for step, for a start in the block; from a start outside the block CellWay itself is asked.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class CellSearch {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many cells the heap has room for at the start.</summary>
        const int HEAP_ROOM = 32768;

        /// <summary>The cost under which two costs are taken as the same, as in CellWay.</summary>
        const double SAME = 0.000001;

        /// <summary>The cell before the start of a search, which is in the block.</summary>
        const int NO_CELL = -1;

        /// <summary>The cell before a cell that the first step of a search from outside the block reaches.</summary>
        const int OUTSIDE = -2;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How much the cost of a step may go up by the chance: 0.5 is up to 1.5 times; a first guess, set and not measured.</summary>
        public const double BAND = 0.5;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The map.</summary>
        readonly CellMap _map;

        /// <summary>The least cell of the block, and how many cells it has across, up and ahead.</summary>
        readonly int _low_i, _low_k, _low_j, _count_i, _count_k, _count_j;

        /// <summary>The cost to each cell, and the search in which it was set (a cell not set in this search is not reached).</summary>
        readonly double[] _cost;

        /// <summary>The search in which the cost of each cell was set.</summary>
        readonly int[] _round_of;

        /// <summary>The cell before each cell on its best way, and the kind and the cells of the step that came into it.</summary>
        readonly int[] _before;

        /// <summary>The kind of the step that came into each cell.</summary>
        readonly byte[] _move;

        /// <summary>How many cells the jump that came into each cell went.</summary>
        readonly byte[] _cells;

        /// <summary>The steps from the cell that is looked at, and their costs.</summary>
        readonly CellStep[] _steps = new CellStep[CellWay.MOST_STEPS];

        /// <summary>The costs of those steps.</summary>
        readonly double[] _costs = new double[CellWay.MOST_STEPS];

        /// <summary>The heap of the cells to look at: the costs and the cells.</summary>
        double[] _heap_cost = new double[HEAP_ROOM];

        /// <summary>The cells of the heap.</summary>
        int[] _heap_cell = new int[HEAP_ROOM];

        /// <summary>How many cells are in the heap.</summary>
        int _heap_count;

        /// <summary>The number of the search now.</summary>
        int _round;

        /// <summary>The give of the search now: how far the line of no is moved back (TASK-084).</summary>
        int _give;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the search for a map: the block is the one CellWay looks at.</summary>
        public CellSearch(CellMap map) {
            _map = map;
            _low_i = map.LowAcross - 1;
            _low_k = map.LowUp;
            _low_j = map.LowAhead - 1;
            _count_i = (map.HighAcross - _low_i) + 1;
            _count_k = ((map.HighUp + 2) - _low_k) + 1;
            _count_j = (map.HighAhead - _low_j) + 1;
            int cells = _count_i * _count_k * _count_j;
            _cost = new double[cells];
            _round_of = new int[cells];
            _before = new int[cells];
            _move = new byte[cells];
            _cells = new byte[cells];
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The doors that the cost reads (docs/route_points_spec.md 5, rule A); at the middle the costs are the base costs.</summary>
        public RouteDoors Doors { get; set; } = RouteDoors.Middle;

        /// <summary>The seed of the chance (docs/route_points_spec.md 5, rules D and F; TASK-085); 0 means no chance.</summary>
        public uint Seed { get; set; }

        /// <summary>The give of the last call of Find or Nearest (TASK-084); 0 when no give was needed.</summary>
        public int Given { get; private set; }

        /// <summary>How many cells the block has.</summary>
        public int CellCount => _cost.Length;

        /// <summary>How many columns (across and ahead) the block has.</summary>
        public int ColumnCount => _count_i * _count_j;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>The place of a cell in the block, for a flat array of CellCount; -1 when it is outside the block.</summary>
        public int CellAt(int i, int k, int j) {
            int across = i - _low_i, up = k - _low_k, ahead = j - _low_j;
            if (across < 0 || across >= _count_i || up < 0 || up >= _count_k || ahead < 0 || ahead >= _count_j) {
                return -1;
            }
            return (((across * _count_k) + up) * _count_j) + ahead;
        }

        /// <summary>The place of a column in the block, for a flat array of ColumnCount; -1 when it is outside the block.</summary>
        public int ColumnAt(int i, int j) {
            int across = i - _low_i, ahead = j - _low_j;
            if (across < 0 || across >= _count_i || ahead < 0 || ahead >= _count_j) {
                return -1;
            }
            return (across * _count_j) + ahead;
        }

        /// <summary>
        /// The way from (i, k, j) to a cell over (goal_i, goal_j), put in the list (cleared first; it may be null
        /// to ask only if there is one). True when there is a way, or when the start is over the goal (then the
        /// list is empty).
        /// </summary>
        public bool Find(int i, int k, int j, int goal_i, int goal_j, List<CellStep>? way) {
            for (int give = 0; give <= Line.MOST_GIVE; give++) {
                _give = give;
                if (findAt(i: i, k: k, j: j, goal_i: goal_i, goal_j: goal_j, way: way)) {
                    Given = give;
                    return true;
                }
            }
            Given = Line.MOST_GIVE;
            return false;
        }

        /// <summary>The goal cell with the least score, and the least cost on a tie; false when there is none.</summary>
        public bool Best(int i, int k, int j, ICellGoal goal, ICellScore score, out int goal_i, out int goal_j) {
            goal_i = 0;
            goal_j = 0;
            for (int give = 0; give <= Line.MOST_GIVE; give++) {
                _give = give;
                if (bestAt(i: i, k: k, j: j, goal: goal, score: score, goal_i: out goal_i, goal_j: out goal_j)) {
                    Given = give;
                    return true;
                }
            }
            Given = Line.MOST_GIVE;
            return false;
        }

        /// <summary>The nearest cell, by cost, for which the goal says true; false when there is none.</summary>
        public bool Nearest(int i, int k, int j, ICellGoal goal, out int goal_i, out int goal_j) {
            goal_i = 0;
            goal_j = 0;
            for (int give = 0; give <= Line.MOST_GIVE; give++) {
                _give = give;
                if (nearestAt(i: i, k: k, j: j, goal: goal, goal_i: out goal_i, goal_j: out goal_j)) {
                    Given = give;
                    return true;
                }
            }
            Given = Line.MOST_GIVE;
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // One search at the give that is in _give (TASK-084).
        bool findAt(int i, int k, int j, int goal_i, int goal_j, List<CellStep>? way) {
            way?.Clear();
            int start = CellAt(i: i, k: k, j: j);
            if (start >= 0) {
                begin(start: start);
                push(cost: CellWay.Far(i: i, j: j, goal_i: goal_i, goal_j: goal_j), cell: start);
            } else {
                if (i == goal_i && j == goal_j) {
                    return true;
                }
                round();
                seed(i: i, k: k, j: j, goal_i: goal_i, goal_j: goal_j, use_goal: true);
            }
            while (_heap_count > 0) {
                double key = pop(cell: out int cell);
                double now = _cost[cell];
                readCell(cell: cell, i: out int cell_i, k: out int cell_k, j: out int cell_j);
                if (key > now + CellWay.Far(i: cell_i, j: cell_j, goal_i: goal_i, goal_j: goal_j) + SAME) {
                    continue;
                }
                if (cell_i == goal_i && cell_j == goal_j) {
                    if (way != null) {
                        collect(cell: cell, way: way);
                    }
                    return true;
                }
                spread(cell: cell, now: now, cell_i: cell_i, cell_k: cell_k, cell_j: cell_j, goal_i: goal_i, goal_j: goal_j, use_goal: true);
            }
            return false;
        }

        // One search at the give that is in _give (TASK-084).
        bool nearestAt(int i, int k, int j, ICellGoal goal, out int goal_i, out int goal_j) {
            goal_i = 0;
            goal_j = 0;
            int start = CellAt(i: i, k: k, j: j);
            if (start >= 0) {
                begin(start: start);
                push(cost: 0, cell: start);
            } else {
                if (goal.IsGoal(i: i, k: k, j: j)) {
                    goal_i = i;
                    goal_j = j;
                    return true;
                }
                round();
                seed(i: i, k: k, j: j, goal_i: 0, goal_j: 0, use_goal: false);
            }
            while (_heap_count > 0) {
                double key = pop(cell: out int cell);
                double now = _cost[cell];
                if (key > now + SAME) {
                    continue;
                }
                readCell(cell: cell, i: out int cell_i, k: out int cell_k, j: out int cell_j);
                if (goal.IsGoal(i: cell_i, k: cell_k, j: cell_j)) {
                    goal_i = cell_i;
                    goal_j = cell_j;
                    return true;
                }
                spread(cell: cell, now: now, cell_i: cell_i, cell_k: cell_k, cell_j: cell_j, goal_i: 0, goal_j: 0, use_goal: false);
            }
            return false;
        }

        // One search at the give that is in _give, over all the cells that can be reached: the goal cell with the least score, and the least cost on a tie (TASK-088).
        bool bestAt(int i, int k, int j, ICellGoal goal, ICellScore score, out int goal_i, out int goal_j) {
            goal_i = 0;
            goal_j = 0;
            bool found = false;
            double least = 0.0;
            int start = CellAt(i: i, k: k, j: j);
            if (start >= 0) {
                begin(start: start);
                push(cost: 0, cell: start);
            } else {
                if (goal.IsGoal(i: i, k: k, j: j)) {
                    goal_i = i;
                    goal_j = j;
                    return true;
                }
                round();
                seed(i: i, k: k, j: j, goal_i: 0, goal_j: 0, use_goal: false);
            }
            while (_heap_count > 0) {
                double key = pop(cell: out int cell);
                double now = _cost[cell];
                if (key > now + SAME) {
                    continue;
                }
                readCell(cell: cell, i: out int cell_i, k: out int cell_k, j: out int cell_j);
                if (goal.IsGoal(i: cell_i, k: cell_k, j: cell_j)) {
                    double mark = score.Of(i: cell_i, k: cell_k, j: cell_j, cost: now);
                    if (!found || mark < least - SAME) {
                        found = true;
                        least = mark;
                        goal_i = cell_i;
                        goal_j = cell_j;
                    }
                }
                spread(cell: cell, now: now, cell_i: cell_i, cell_k: cell_k, cell_j: cell_j, goal_i: 0, goal_j: 0, use_goal: false);
            }
            return found;
        }

        // Begins a round of search: the heap is empty, and no cell has been reached.
        void round() {
            _round++;
            if (_round == int.MaxValue) {
                System.Array.Clear(array: _round_of, index: 0, length: _round_of.Length);
                _round = 1;
            }
            _heap_count = 0;
        }

        // Begins a search from a cell of the block: the start has the cost 0.
        void begin(int start) {
            round();
            _cost[start] = 0;
            _round_of[start] = _round;
            _before[start] = NO_CELL;
        }

        // Begins a search from a cell outside the block: the cells of the block that its steps reach are put in the heap,
        // and the step into each is kept, with OUTSIDE as the cell before.
        void seed(int i, int k, int j, int goal_i, int goal_j, bool use_goal) {
            int count = CellWay.Steps(map: _map, i: i, k: k, j: j, steps: _steps, costs: _costs);
            count = feel(count: count, cell: -1);
            for (int at = 0; at < count; at++) {
                CellStep step = _steps[at];
                int next = CellAt(i: step.I, k: step.K, j: step.J);
                if (next < 0) {
                    continue;
                }
                double total = _costs[at];
                if (_round_of[next] == _round && _cost[next] <= total) {
                    continue;
                }
                _cost[next] = total;
                _round_of[next] = _round;
                _before[next] = OUTSIDE;
                _move[next] = (byte)step.Move;
                _cells[next] = (byte)step.Cells;
                push(cost: use_goal ? total + CellWay.Far(i: step.I, j: step.J, goal_i: goal_i, goal_j: goal_j) : total, cell: next);
            }
        }

        // Puts out the steps that the line says no to (rule E, at the give of the call), and turns the base costs of
        // the rest into the felt costs (rule A, rule B: never under the base cost), times a factor from 1 up to
        // 1 plus BAND by the seed when there is one (rules D and F). The step number is the one before the steps are put
        // out, so a line does not change the chance of the steps that are left. Gives how many steps are left.
        int feel(int count, int cell) {
            int kept = 0;
            for (int at = 0; at < count; at++) {
                if (!Line.Lets(move: _steps[at].Move, doors: Doors, give: _give)) {
                    continue;
                }
                double cost = _costs[at] * Cost.Of(move: _steps[at].Move, doors: Doors);
                if (Seed != 0u) {
                    cost *= 1.0 + (BAND * Chance.Unit(seed: Seed, cell: cell, step: at));
                }
                _steps[kept] = _steps[at];
                _costs[kept] = cost;
                kept++;
            }
            return kept;
        }

        // Looks at the steps from a cell, and puts in the heap each cell that is reached by a lower cost.
        void spread(int cell, double now, int cell_i, int cell_k, int cell_j, int goal_i, int goal_j, bool use_goal) {
            int count = CellWay.Steps(map: _map, i: cell_i, k: cell_k, j: cell_j, steps: _steps, costs: _costs);
            count = feel(count: count, cell: cell);
            for (int at = 0; at < count; at++) {
                CellStep step = _steps[at];
                int next = CellAt(i: step.I, k: step.K, j: step.J);
                if (next < 0) {
                    continue;
                }
                double total = now + _costs[at];
                if (_round_of[next] == _round && _cost[next] <= total) {
                    continue;
                }
                _cost[next] = total;
                _round_of[next] = _round;
                _before[next] = cell;
                _move[next] = (byte)step.Move;
                _cells[next] = (byte)step.Cells;
                push(cost: use_goal ? total + CellWay.Far(i: step.I, j: step.J, goal_i: goal_i, goal_j: goal_j) : total, cell: next);
            }
        }

        // Puts in the list the steps from the start to the cell, in order.
        void collect(int cell, List<CellStep> way) {
            int at = cell;
            while (_before[at] != NO_CELL) {
                readCell(cell: at, i: out int i, k: out int k, j: out int j);
                way.Add(new CellStep(move: (CellMove)_move[at], i: i, k: k, j: j, cells: _cells[at]));
                if (_before[at] == OUTSIDE) {
                    break;
                }
                at = _before[at];
            }
            way.Reverse();
        }

        // The cell (across, up, ahead) of a place in the block.
        void readCell(int cell, out int i, out int k, out int j) {
            j = (cell % _count_j) + _low_j;
            int rest = cell / _count_j;
            k = (rest % _count_k) + _low_k;
            i = (rest / _count_k) + _low_i;
        }

        // Puts a cell in the heap, with its cost.
        void push(double cost, int cell) {
            if (_heap_count == _heap_cost.Length) {
                System.Array.Resize(array: ref _heap_cost, newSize: _heap_cost.Length * 2);
                System.Array.Resize(array: ref _heap_cell, newSize: _heap_cell.Length * 2);
            }
            _heap_cost[_heap_count] = cost;
            _heap_cell[_heap_count] = cell;
            _heap_count++;
            int at = _heap_count - 1;
            while (at > 0) {
                int up = (at - 1) / 2;
                if (_heap_cost[up] <= _heap_cost[at]) {
                    break;
                }
                exchange(first: up, second: at);
                at = up;
            }
        }

        // Takes out the cell of the least cost, and gives its cost.
        double pop(out int cell) {
            double first = _heap_cost[0];
            cell = _heap_cell[0];
            int last = _heap_count - 1;
            _heap_cost[0] = _heap_cost[last];
            _heap_cell[0] = _heap_cell[last];
            _heap_count--;
            int at = 0;
            while (true) {
                int left = (at * 2) + 1;
                int right = left + 1;
                int least = at;
                if (left < _heap_count && _heap_cost[left] < _heap_cost[least]) {
                    least = left;
                }
                if (right < _heap_count && _heap_cost[right] < _heap_cost[least]) {
                    least = right;
                }
                if (least == at) {
                    break;
                }
                exchange(first: least, second: at);
                at = least;
            }
            return first;
        }

        // Swaps two places of the heap.
        void exchange(int first, int second) {
            (_heap_cost[first], _heap_cost[second]) = (_heap_cost[second], _heap_cost[first]);
            (_heap_cell[first], _heap_cell[second]) = (_heap_cell[second], _heap_cell[first]);
        }
    }
}
