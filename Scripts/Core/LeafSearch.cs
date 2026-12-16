// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The search over the floor leaves (docs/modio_spec.md 13.4; TASK-110): the way of least cost, the nearest leaf and the
    /// goal leaf with the least score. It is made once for a tree and makes no garbage once it has been run before.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class LeafSearch {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many leaves the heap has room for at the start.</summary>
        const int HEAP_ROOM = 32768;

        /// <summary>The cost under which two costs are taken as the same.</summary>
        const float SAME = 0.0001f;

        /// <summary>The leaf before the start of a search.</summary>
        const int NO_BEFORE = -1;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How much the cost of a step may go up by the chance: 0.5 is up to 1.5 times; a first guess, set and not measured.</summary>
        public const float BAND = 0.5f;

        /// <summary>How far out of a leaf the goal point may be, for the leaf to hold it: the inset of the place to stand at.</summary>
        public const float GOAL_MARGIN = 0.25f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly CellTree _tree;
        readonly LeafWays _ways;

        /// <summary>The cost to each leaf number, and the search in which it was set (a leaf not set in this search is not reached).</summary>
        readonly float[] _cost;

        /// <summary>The search in which the cost of each leaf was set.</summary>
        readonly int[] _round_of;

        /// <summary>The leaf before each leaf on its best way.</summary>
        readonly int[] _before;

        /// <summary>The kind of the step that came into each leaf.</summary>
        readonly byte[] _move;

        /// <summary>How far the jump that came into each leaf went.</summary>
        readonly float[] _length;

        /// <summary>The steps from the leaf that is looked at, and their costs.</summary>
        readonly LeafStep[] _steps = new LeafStep[LeafWays.MOST_STEPS];

        readonly float[] _costs = new float[LeafWays.MOST_STEPS];

        /// <summary>The heap of the leaves to look at: the costs and the leaves.</summary>
        float[] _heap_cost = new float[HEAP_ROOM];

        int[] _heap_leaf = new int[HEAP_ROOM];
        int _heap_count;

        /// <summary>The number of the search now.</summary>
        int _round;

        /// <summary>The give of the search now: how far the line of no is moved back.</summary>
        int _give;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the search for a tree, with its ways. All the memory of the search is made here, one place for each leaf number.</summary>
        public LeafSearch(CellTree tree, LeafWays ways) {
            _tree = tree;
            _ways = ways;
            int room = tree.LeafRoom;
            _cost = new float[room];
            _round_of = new int[room];
            _before = new int[room];
            _move = new byte[room];
            _length = new float[room];
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The doors that the cost reads (docs/route_points_spec.md 5, rule A); at the middle the costs are the base costs.</summary>
        public RouteDoors Doors { get; set; } = RouteDoors.Middle;

        /// <summary>The seed of the chance (docs/route_points_spec.md 5, rules D and F); 0 means no chance.</summary>
        public uint Seed { get; set; }

        /// <summary>The give of the last call (0 when no give was needed).</summary>
        public int Given { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// The way from the floor leaf to a floor leaf that holds the point (goal_x, goal_z), put in the list (cleared first;
        /// it may be null to ask only if there is one). True when there is a way, or when the start holds the point.
        /// </summary>
        public bool Find(int leaf, float goal_x, float goal_z, List<LeafStep>? way) {
            for (int give = 0; give <= Line.MOST_GIVE; give++) {
                _give = give;
                if (findAt(leaf: leaf, goal_x: goal_x, goal_z: goal_z, way: way)) {
                    Given = give;
                    return true;
                }
            }
            Given = Line.MOST_GIVE;
            return false;
        }

        /// <summary>The goal leaf with the least score, and the least cost on a tie; false when there is none.</summary>
        public bool Best(int leaf, ILeafGoal goal, ILeafScore score, out int goal_leaf) {
            goal_leaf = CellTree.NO_LEAF;
            for (int give = 0; give <= Line.MOST_GIVE; give++) {
                _give = give;
                if (bestAt(leaf: leaf, goal: goal, score: score, goal_leaf: out goal_leaf)) {
                    Given = give;
                    return true;
                }
            }
            Given = Line.MOST_GIVE;
            return false;
        }

        /// <summary>The nearest leaf, by cost, for which the goal says true; false when there is none.</summary>
        public bool Nearest(int leaf, ILeafGoal goal, out int goal_leaf) {
            goal_leaf = CellTree.NO_LEAF;
            for (int give = 0; give <= Line.MOST_GIVE; give++) {
                _give = give;
                if (nearestAt(leaf: leaf, goal: goal, goal_leaf: out goal_leaf)) {
                    Given = give;
                    return true;
                }
            }
            Given = Line.MOST_GIVE;
            return false;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // One search at the give that is in _give.
        bool findAt(int leaf, float goal_x, float goal_z, List<LeafStep>? way) {
            way?.Clear();
            if (!begin(start: leaf)) {
                return false;
            }
            push(cost: farFrom(leaf: leaf, goal_x: goal_x, goal_z: goal_z), leaf: leaf);
            while (_heap_count > 0) {
                float key = pop(leaf: out int current);
                float now = _cost[current];
                if (key > now + farFrom(leaf: current, goal_x: goal_x, goal_z: goal_z) + SAME) {
                    continue;
                }
                if (holds(leaf: current, goal_x: goal_x, goal_z: goal_z)) {
                    if (way != null) {
                        collect(leaf: current, way: way);
                    }
                    return true;
                }
                spread(leaf: current, now: now, goal_x: goal_x, goal_z: goal_z, use_goal: true);
            }
            return false;
        }

        // One search at the give that is in _give.
        bool nearestAt(int leaf, ILeafGoal goal, out int goal_leaf) {
            goal_leaf = CellTree.NO_LEAF;
            if (!begin(start: leaf)) {
                return false;
            }
            push(cost: 0f, leaf: leaf);
            while (_heap_count > 0) {
                float key = pop(leaf: out int current);
                float now = _cost[current];
                if (key > now + SAME) {
                    continue;
                }
                if (goal.IsGoal(leaf: current)) {
                    goal_leaf = current;
                    return true;
                }
                spread(leaf: current, now: now, goal_x: 0f, goal_z: 0f, use_goal: false);
            }
            return false;
        }

        // One search at the give that is in _give, over all the leaves that can be reached: the goal leaf with the least score, and the least cost on a tie.
        bool bestAt(int leaf, ILeafGoal goal, ILeafScore score, out int goal_leaf) {
            goal_leaf = CellTree.NO_LEAF;
            if (!begin(start: leaf)) {
                return false;
            }
            bool found = false;
            double least = 0.0;
            push(cost: 0f, leaf: leaf);
            while (_heap_count > 0) {
                float key = pop(leaf: out int current);
                float now = _cost[current];
                if (key > now + SAME) {
                    continue;
                }
                if (goal.IsGoal(leaf: current)) {
                    double mark = score.Of(leaf: current, cost: now);
                    if (!found || mark < least - SAME) {
                        found = true;
                        least = mark;
                        goal_leaf = current;
                    }
                }
                spread(leaf: current, now: now, goal_x: 0f, goal_z: 0f, use_goal: false);
            }
            return found;
        }

        // Begins a search from a leaf: false when it is not a floor leaf. The heap is empty, and the start has the cost 0.
        bool begin(int start) {
            if (start < 0 || !_tree.Floor(leaf: start)) {
                return false;
            }
            _round++;
            if (_round == int.MaxValue) {
                System.Array.Clear(array: _round_of, index: 0, length: _round_of.Length);
                _round = 1;
            }
            _heap_count = 0;
            _cost[start] = 0f;
            _round_of[start] = _round;
            _before[start] = NO_BEFORE;
            return true;
        }

        // The straight cost from the place of a leaf to the goal point.
        float farFrom(int leaf, float goal_x, float goal_z) {
            _tree.Stand(leaf: leaf, x: out float x, z: out float z);
            return LeafWays.Far(from_x: x, from_z: z, to_x: goal_x, to_z: goal_z);
        }

        // True when the leaf, with the margin, holds the point (across and ahead).
        bool holds(int leaf, float goal_x, float goal_z) {
            float size = _tree.Size(leaf: leaf);
            float low_across = _tree.LowAcross(leaf: leaf);
            float low_ahead = _tree.LowAhead(leaf: leaf);
            return goal_x >= low_across - GOAL_MARGIN && goal_x <= low_across + size + GOAL_MARGIN
                && goal_z >= low_ahead - GOAL_MARGIN && goal_z <= low_ahead + size + GOAL_MARGIN;
        }

        // Puts out the steps that the line says no to (rule E, at the give of the call), and turns the base costs of the rest into the
        // felt costs (rule A, rule B: never under the base cost), times a factor from 1 up to 1 plus BAND by the seed when there is
        // one (rules D and F). The step number is the one before the steps are put out, so a line does not change the chance of the
        // steps that are left. Gives how many steps are left.
        int feel(int count, int leaf) {
            int kept = 0;
            for (int at = 0; at < count; at++) {
                if (!Line.Lets(move: _steps[at].Move, doors: Doors, give: _give)) {
                    continue;
                }
                double cost = _costs[at] * Cost.Of(move: _steps[at].Move, doors: Doors);
                if (Seed != 0u) {
                    cost *= 1.0 + (BAND * Chance.Unit(seed: Seed, cell: leaf, step: at));
                }
                _steps[kept] = _steps[at];
                _costs[kept] = (float)cost;
                kept++;
            }
            return kept;
        }

        // Looks at the steps from a leaf, and puts in the heap each leaf that is reached by a lower cost.
        void spread(int leaf, float now, float goal_x, float goal_z, bool use_goal) {
            int count = _ways.Steps(leaf: leaf, steps: _steps, costs: _costs);
            count = feel(count: count, leaf: leaf);
            for (int at = 0; at < count; at++) {
                LeafStep step = _steps[at];
                int next = step.Leaf;
                float total = now + _costs[at];
                if (_round_of[next] == _round && _cost[next] <= total) {
                    continue;
                }
                _cost[next] = total;
                _round_of[next] = _round;
                _before[next] = leaf;
                _move[next] = (byte)step.Move;
                _length[next] = step.Length;
                push(cost: use_goal ? total + farFrom(leaf: next, goal_x: goal_x, goal_z: goal_z) : total, leaf: next);
            }
        }

        // Puts in the list the steps from the start to the leaf, in order.
        void collect(int leaf, List<LeafStep> way) {
            int at = leaf;
            while (_before[at] != NO_BEFORE) {
                way.Add(new LeafStep(move: (CellMove)_move[at], leaf: at, length: _length[at]));
                at = _before[at];
            }
            way.Reverse();
        }

        // Puts a leaf in the heap, with its cost.
        void push(float cost, int leaf) {
            if (_heap_count == _heap_cost.Length) {
                System.Array.Resize(array: ref _heap_cost, newSize: _heap_cost.Length * 2);
                System.Array.Resize(array: ref _heap_leaf, newSize: _heap_leaf.Length * 2);
            }
            _heap_cost[_heap_count] = cost;
            _heap_leaf[_heap_count] = leaf;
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

        // Takes out the leaf of the least cost, and gives its cost.
        float pop(out int leaf) {
            float first = _heap_cost[0];
            leaf = _heap_leaf[0];
            int last = _heap_count - 1;
            _heap_cost[0] = _heap_cost[last];
            _heap_leaf[0] = _heap_leaf[last];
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
            (_heap_leaf[first], _heap_leaf[second]) = (_heap_leaf[second], _heap_leaf[first]);
        }
    }
}
