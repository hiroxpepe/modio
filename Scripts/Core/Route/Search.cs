// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using Modio.Core.World;

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The search over the floor leaves (docs/modio_spec.md 13.4; TASK-110): the way of least cost, the nearest leaf and the
    /// goal leaf with the least score. A turn costs time (docs/modio_spec.md 13.22), so a state is a leaf and the part of 45 degrees
    /// that the step into it points to. It is made once for a tree and makes no garbage once it has been run before.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Search {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many leaves the heap has room for at the start.</summary>
        const int HEAP_ROOM = 32768;

        /// <summary>How many states one search has room for; a power of two. A search that needs more ends with no way.</summary>
        const int STATES = 32768;

        /// <summary>How many of the places of the states may be in use.</summary>
        const int STATES_MOST = STATES * 3 / 4;

        /// <summary>The number that makes the place of a state from its number.</summary>
        const uint MIX = 2654435761u;

        /// <summary>No place.</summary>
        const int NO_PLACE = -1;

        /// <summary>The cost under which two costs are taken as the same.</summary>
        const float SAME = 0.0001f;

        /// <summary>The state before the start of a search.</summary>
        const int NO_BEFORE = -1;

        /// <summary>How many parts of the circle a state has (13.22 rule 4).</summary>
        const int PARTS = 8;

        /// <summary>The size of a part of the circle, in degrees.</summary>
        const float PART_SIZE = 45f;

        /// <summary>A step shorter than this, across and ahead, has no bearing: it keeps the one before.</summary>
        const float NO_LENGTH = 0.0001f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How much the cost of a step may go up by the chance: 0.5 is up to 1.5 times; a first guess, set and not measured.</summary>
        public const float BAND = 0.5f;

        /// <summary>The most that the chance puts on a step from one top to another, in seconds (docs/modio_spec.md 13.27).</summary>
        public const float LINK_MOST = 30f;

        /// <summary>How far out of a leaf the goal point may be, for the leaf to hold it: the inset of the place to stand at.</summary>
        public const float GOAL_MARGIN = 0.25f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Tree _tree;

        /// <summary>The steps of the leaves, made at the start of the level (13.60).</summary>
        readonly StepTable _table;

        /// <summary>The leaves that the NPC has seen; with none every leaf can be gone to.</summary>
        readonly Seen? _seen;

        /// <summary>The state in each place (the leaf number times the parts, and the part), and the search in which the place was taken.</summary>
        readonly int[] _state = new int[STATES];

        readonly int[] _round_of = new int[STATES];

        /// <summary>The cost to the state of each place.</summary>
        readonly float[] _cost = new float[STATES];

        /// <summary>The state before the state of each place on its best way.</summary>
        readonly int[] _before = new int[STATES];

        /// <summary>The kind of the step that came into the state of each place.</summary>
        readonly byte[] _move = new byte[STATES];

        /// <summary>How far the jump that came into the state of each place went.</summary>
        readonly float[] _length = new float[STATES];

        /// <summary>The exact bearing of the step that came into the state of each place, in degrees; at the start the heading of the body, which may be not a number.</summary>
        readonly float[] _bearing = new float[STATES];

        /// <summary>The steps from the leaf that is looked at, their costs and the tops of their targets.</summary>
        readonly Step[] _steps = new Step[Ways.MOST_STEPS];

        readonly float[] _costs = new float[Ways.MOST_STEPS];
        readonly int[] _tops = new int[Ways.MOST_STEPS];

        /// <summary>How many places of the states are taken in this search.</summary>
        int _taken;

        /// <summary>The heap of the states to look at: the costs and the states.</summary>
        float[] _heap_cost = new float[HEAP_ROOM];

        int[] _heap_state = new int[HEAP_ROOM];
        int _heap_count;

        /// <summary>The number of the search now.</summary>
        int _round;

        /// <summary>The give of the search now: how far the line of no is moved back.</summary>
        int _give;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the search for a tree, with the table of its steps and the leaves that are seen (or none, for all). All the memory of the search is made here; its size does not grow with the tree.</summary>
        public Search(Tree tree, StepTable table, Seen? seen) {
            _tree = tree;
            _table = table;
            _seen = seen;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The doors that the cost reads (docs/route_points_spec.md 5, rule A); at the middle the costs are the base costs.</summary>
        public RouteDoors Doors { get; set; } = RouteDoors.Middle;

        /// <summary>The seed of the chance (docs/route_points_spec.md 5, rules D and F); 0 means no chance.</summary>
        public uint Seed { get; set; }

        /// <summary>True when the last search had no more room for states: it may have ended with no way where there is one.</summary>
        public bool Full { get; private set; }

        /// <summary>The give of the last call (0 when no give was needed).</summary>
        public int Given { get; private set; }

        /// <summary>True when the leaf that the goal of Several is asked about was got to by a climb (docs/modio_spec.md 13.58).</summary>
        public bool ByClimb { get; private set; }

        /// <summary>The cost, in seconds, of the way to the goal that the last call found, with its turns (0 when there was none).</summary>
        public float WayCost { get; private set; }

        /// <summary>The heading of the body in degrees (13.22 rule 3); a value that is not a number means no turn into the first step.</summary>
        public float Heading { get; set; } = float.NaN;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The cost, in seconds, of a turn of this many degrees (13.22 rule 1): 0 up to Walk.RUN_OFF, over it the degrees by the turn speed.</summary>
        public static float Turn(float degrees) {
            float size = System.Math.Abs(degrees);
            return size > Walk.RUN_OFF ? size / Walk.TURN_SPEED : 0f;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// The way from the floor leaf to a floor leaf that holds the point (goal_x, goal_z), put in the list (cleared first;
        /// it may be null to ask only if there is one). True when there is a way, or when the start holds the point.
        /// </summary>
        public bool Find(int leaf, float goal_x, float goal_z, List<Step>? way) {
            WayCost = 0f;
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

        /// <summary>
        /// The way from the floor leaf to the floor leaf goal_leaf itself (docs/modio_spec.md 13.43), put in the list (cleared first; it may be null
        /// to ask only if there is one). True when there is a way, or when the start is the goal.
        /// </summary>
        public bool FindLeaf(int leaf, int goal_leaf, List<Step>? way) {
            if (!_tree.Stand(leaf: goal_leaf, x: out float goal_x, z: out float goal_z)) {
                way?.Clear();
                return false;
            }
            WayCost = 0f;
            for (int give = 0; give <= Line.MOST_GIVE; give++) {
                _give = give;
                if (findAt(leaf: leaf, goal_x: goal_x, goal_z: goal_z, way: way, goal_leaf: goal_leaf)) {
                    Given = give;
                    return true;
                }
            }
            Given = Line.MOST_GIVE;
            return false;
        }

        /// <summary>The goal leaf with the least score, and the least cost on a tie; false when there is none.</summary>
        public bool Best(int leaf, IGoal goal, IScore score, out int goal_leaf) {
            goal_leaf = Tree.NO_LEAF;
            WayCost = 0f;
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

        /// <summary>
        /// The goal leaves that the goal says true for, by cost, from the nearest to those that cost at most band times the nearest, put
        /// in the list (at most its length); count tells how many. False when there is none.
        /// </summary>
        public bool Several(int leaf, IGoal goal, float band, int[] goals, out int count) {
            count = 0;
            WayCost = 0f;
            for (int give = 0; give <= Line.MOST_GIVE; give++) {
                _give = give;
                if (severalAt(leaf: leaf, goal: goal, band: band, goals: goals, count: out count)) {
                    Given = give;
                    return true;
                }
            }
            Given = Line.MOST_GIVE;
            return false;
        }

        /// <summary>The nearest leaf, by cost, for which the goal says true; false when there is none.</summary>
        public bool Nearest(int leaf, IGoal goal, out int goal_leaf) {
            goal_leaf = Tree.NO_LEAF;
            WayCost = 0f;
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
        // private static Methods [verb]

        // The part of the circle, from 0 to 7, that a bearing in degrees is in: the parts are centred on 0, 45, 90 and so on.
        static int partOf(float bearing) {
            float turns = Flat.Wrap(angle: bearing);
            if (turns < 0f) {
                turns += 360f;
            }
            return (int)((turns + (PART_SIZE / 2f)) / PART_SIZE) % PARTS;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // One search at the give that is in _give.
        // The goal is the point, or the leaf goal_leaf itself when it is a leaf (13.43).
        bool findAt(int leaf, float goal_x, float goal_z, List<Step>? way, int goal_leaf = Tree.NO_LEAF) {
            way?.Clear();
            if (!begin(start: leaf)) {
                return false;
            }
            int first = stateOfStart(leaf: leaf);
            push(cost: farFrom(leaf: leaf, goal_x: goal_x, goal_z: goal_z), state: first);
            while (_heap_count > 0) {
                float key = pop(state: out int current);
                float now = _cost[placeOf(state: current, take: false)];
                int here = current / PARTS;
                if (key > now + farFrom(leaf: here, goal_x: goal_x, goal_z: goal_z) + SAME) {
                    continue;
                }
                if (goal_leaf == Tree.NO_LEAF ? holds(leaf: here, goal_x: goal_x, goal_z: goal_z) : here == goal_leaf) {
                    if (way != null) {
                        collect(state: current, way: way);
                    }
                    WayCost = now;
                    return true;
                }
                spread(state: current, now: now, goal_x: goal_x, goal_z: goal_z, use_goal: true);
            }
            return false;
        }

        // One search at the give that is in _give.
        bool nearestAt(int leaf, IGoal goal, out int goal_leaf) {
            goal_leaf = Tree.NO_LEAF;
            if (!begin(start: leaf)) {
                return false;
            }
            push(cost: 0f, state: stateOfStart(leaf: leaf));
            while (_heap_count > 0) {
                float key = pop(state: out int current);
                float now = _cost[placeOf(state: current, take: false)];
                if (key > now + SAME) {
                    continue;
                }
                if (goal.IsGoal(leaf: current / PARTS)) {
                    goal_leaf = current / PARTS;
                    WayCost = now;
                    return true;
                }
                spread(state: current, now: now, goal_x: 0f, goal_z: 0f, use_goal: false);
            }
            return false;
        }

        // One search at the give that is in _give: the goal leaves by cost, while the cost is at most band times the cost of the first.
        bool severalAt(int leaf, IGoal goal, float band, int[] goals, out int count) {
            count = 0;
            if (!begin(start: leaf)) {
                return false;
            }
            float limit = 0f;
            push(cost: 0f, state: stateOfStart(leaf: leaf));
            while (_heap_count > 0 && count < goals.Length) {
                float key = pop(state: out int current);
                int place = placeOf(state: current, take: false);
                float now = _cost[place];
                if (key > now + SAME) {
                    continue;
                }
                if (count > 0 && now > limit + SAME) {
                    break;
                }
                int here = current / PARTS;
                ByClimb = _before[place] != NO_BEFORE && _move[place] == (byte)CellMove.Climb;
                if (goal.IsGoal(leaf: here)) {
                    if (count == 0) {
                        limit = now * band;
                        WayCost = now;
                    }
                    goals[count++] = here;
                }
                spread(state: current, now: now, goal_x: 0f, goal_z: 0f, use_goal: false);
            }
            return count > 0;
        }

        // One search at the give that is in _give, over all the leaves that can be reached: the goal leaf with the least score, and the least cost on a tie.
        bool bestAt(int leaf, IGoal goal, IScore score, out int goal_leaf) {
            goal_leaf = Tree.NO_LEAF;
            if (!begin(start: leaf)) {
                return false;
            }
            bool found = false;
            double least = 0.0;
            push(cost: 0f, state: stateOfStart(leaf: leaf));
            while (_heap_count > 0) {
                float key = pop(state: out int current);
                float now = _cost[placeOf(state: current, take: false)];
                if (key > now + SAME) {
                    continue;
                }
                int here = current / PARTS;
                if (goal.IsGoal(leaf: here)) {
                    double mark = score.Of(leaf: here, cost: now);
                    if (!found || mark < least - SAME) {
                        found = true;
                        least = mark;
                        goal_leaf = here;
                        WayCost = now;
                    }
                }
                spread(state: current, now: now, goal_x: 0f, goal_z: 0f, use_goal: false);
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
            _taken = 0;
            Full = false;
            return true;
        }

        // The state of the start leaf, with the cost 0: its part is the part of the heading of the body (0 when there is none).
        int stateOfStart(int leaf) {
            float heading = Heading;
            int state = (leaf * PARTS) + (float.IsNaN(heading) ? 0 : partOf(bearing: heading));
            int place = placeOf(state: state, take: true);
            _cost[place] = 0f;
            _before[place] = NO_BEFORE;
            _bearing[place] = heading;
            return state;
        }

        // The straight cost from the place of a leaf to the goal point.
        float farFrom(int leaf, float goal_x, float goal_z) {
            _tree.Middle(leaf: leaf, x: out float x, z: out float z);
            return Ways.Far(from_x: x, from_z: z, to_x: goal_x, to_z: goal_z);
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
        int feel(int count, int leaf, int from) {
            int kept = 0;
            for (int at = 0; at < count; at++) {
                if (!Line.Lets(move: _steps[at].Move, doors: Doors, give: _give)) {
                    continue;
                }
                double cost = _costs[at] * Cost.Of(move: _steps[at].Move, doors: Doors);
                if (Seed != 0u) {
                    cost *= 1.0 + (BAND * Chance.Unit(seed: Seed, cell: leaf, step: at));
                    int to = _tops[at];
                    if (from != 0 && to != 0 && to != from) {
                        cost += LINK_MOST * Chance.Unit(seed: Seed, cell: from < to ? (from * 31) + to : (to * 31) + from, step: 0);
                    }
                }
                _steps[kept] = _steps[at];
                _costs[kept] = (float)cost;
                kept++;
            }
            return kept;
        }

        // Puts the steps of a leaf, with their felt costs, in _steps and _costs, and gives how many. The steps and their base costs
        // come from the table (13.60); the line, the doors, the give and the seed are put on them here.
        int stepsOf(int leaf) {
            int count = _table.Steps(leaf: leaf, seen: _seen, steps: _steps, costs: _costs, tops: _tops, top: out int from);
            return feel(count: count, leaf: leaf, from: from);
        }

        // The place of a state in this search, or NO_PLACE. With take, a state that has no place is given one (its cost is not
        // set); when no more may be taken, the search is marked as full.
        int placeOf(int state, bool take) {
            int place = (int)(((uint)state * MIX) >> 17) & (STATES - 1);
            while (_round_of[place] == _round) {
                if (_state[place] == state) {
                    return place;
                }
                place = (place + 1) & (STATES - 1);
            }
            if (!take) {
                return NO_PLACE;
            }
            if (_taken >= STATES_MOST) {
                Full = true;
                return NO_PLACE;
            }
            _state[place] = state;
            _round_of[place] = _round;
            _taken++;
            return place;
        }

        // Looks at the steps from a state, and puts in the heap each state that is reached by a lower cost. A turn over Walk.RUN_OFF
        // into a step is paid for (13.22): the bearing of the step is read from the place to stand at in both leaves, and a step with
        // no length keeps the bearing before it.
        void spread(int state, float now, float goal_x, float goal_z, bool use_goal) {
            int leaf = state / PARTS;
            int count = stepsOf(leaf: leaf);
            _tree.Middle(leaf: leaf, x: out float from_x, z: out float from_z);
            float held = _bearing[placeOf(state: state, take: false)];
            for (int at = 0; at < count; at++) {
                Step step = _steps[at];
                int next = step.Leaf;
                _tree.Middle(leaf: next, x: out float to_x, z: out float to_z);
                float bearing = held;
                if (Flat.Distance(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z) >= NO_LENGTH) {
                    bearing = Flat.Bearing(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z);
                }
                float turn = float.IsNaN(held) || float.IsNaN(bearing) ? 0f : Turn(degrees: Flat.Turn(from: held, to: bearing));
                float total = now + _costs[at] + turn;
                int next_state = (next * PARTS) + (float.IsNaN(bearing) ? 0 : partOf(bearing: bearing));
                int place = placeOf(state: next_state, take: false);
                if (place != NO_PLACE && _cost[place] <= total) {
                    continue;
                }
                if (place == NO_PLACE) {
                    place = placeOf(state: next_state, take: true);
                    if (place == NO_PLACE) {
                        continue;
                    }
                }
                _cost[place] = total;
                _before[place] = state;
                _move[place] = (byte)step.Move;
                _length[place] = step.Length;
                _bearing[place] = bearing;
                push(cost: use_goal ? total + farFrom(leaf: next, goal_x: goal_x, goal_z: goal_z) : total, state: next_state);
            }
        }

        // Puts in the list the steps from the start to the state, in order.
        void collect(int state, List<Step> way) {
            int at = state;
            int place = placeOf(state: at, take: false);
            while (_before[place] != NO_BEFORE) {
                way.Add(new Step(move: (CellMove)_move[place], leaf: at / PARTS, length: _length[place]));
                at = _before[place];
                place = placeOf(state: at, take: false);
            }
            way.Reverse();
        }

        // Puts a state in the heap, with its cost.
        void push(float cost, int state) {
            if (_heap_count == _heap_cost.Length) {
                System.Array.Resize(array: ref _heap_cost, newSize: _heap_cost.Length * 2);
                System.Array.Resize(array: ref _heap_state, newSize: _heap_state.Length * 2);
            }
            _heap_cost[_heap_count] = cost;
            _heap_state[_heap_count] = state;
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

        // Takes out the state of the least cost, and gives its cost.
        float pop(out int state) {
            float first = _heap_cost[0];
            state = _heap_state[0];
            int last = _heap_count - 1;
            _heap_cost[0] = _heap_cost[last];
            _heap_state[0] = _heap_state[last];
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
            (_heap_state[first], _heap_state[second]) = (_heap_state[second], _heap_state[first]);
        }
    }
}
