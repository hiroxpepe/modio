// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The guide of the NPC over the leaves of a cell tree (docs/modio_spec.md 13.5; TASK-111b). It finds the leaf the
    /// body is in, plans a way with Search, and gives the buttons of the walk, step by step. With Home not known it goes
    /// to the edges of what the eye has seen (Edges) and looks round there; the tops come from Tops, and what the mind gives
    /// from MindUse.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Guide {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room of a way.</summary>
        const int WAY_ROOM = 512;

        /// <summary>How many leaves have their steps made in a frame before a search needs them: in every frame, and more in a frame in which the guide thinks (docs/modio_spec.md 13.28).</summary>
        const int WARM = 1, THINK = 4;

        /// <summary>The wish codes of a way that is planned (13.22 step 3): the way to Home, to an edge, the trip to an edge, to a top, and no way.</summary>
        const int WISH_HOME = 1, WISH_EDGE = 2, WISH_TRIP = 3, WISH_TOP = 4, WISH_NONE = 5;

        /// <summary>The codes of the places where Next returns with no step walked (docs/npc_log_spec.md 5.1, the letter G).</summary>
        const int WHY_ENDED = 1, WHY_AT_HOME = 2, WHY_IN_AIR = 3, WHY_NO_FLOOR = 4, WHY_LOOK = 5, WHY_NO_WAY = 6, WHY_LOOK_EDGE = 7, WHY_NO_EDGE = 8, WHY_EDGE_BLOCKED = 9, WHY_AT_EDGE = 10, WHY_THINK = 11, WHY_CLIMB = 12;

        /// <summary>The kind of the step of a climb in the log.</summary>
        const int KIND_CLIMB = 3;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The height of the feet under the height of the body.</summary>
        public const float FEET = Walk.FEET;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Tree _tree;
        readonly Joins _joins;
        readonly Search _search;
        readonly Ways _ways;
        readonly Walk _walk = new Walk();
        readonly List<Step> _way = new List<Step>(WAY_ROOM);
        readonly Trail _trail;
        readonly MindUse _use;
        readonly Tops _tops;
        readonly Climb _climb;
        readonly Edges _edges;

        /// <summary>How many trips to an edge were made.</summary>
        int _trips;

        /// <summary>The place in the way that is next, and the leaf the step that is walked goes to.</summary>
        int _at, _want = Tree.NO_LEAF;

        /// <summary>True from the end of a climb that was done to the next plan or step (13.58).</summary>
        bool _after_climb;

        /// <summary>True when the run that was walked last ended at the place before a block: the leaf of that place may be another than the one of the step (13.58).</summary>
        bool _before_block;

        /// <summary>The leaf the body was on when the way that is taken was planned.</summary>
        int _way_from = Tree.NO_LEAF;

        bool _have_way, _walking, _touching, _waited;
        CellMove _step_move;
        double _step_time;

        /// <summary>How many calls of the walk there were when the last call of Next began.</summary>
        int _calls_before;

        /// <summary>The wish of the way planned last: the code, the steps in the way and its cost in seconds.</summary>
        int _wish;

        float _wish_first, _wish_second;

        /// <summary>The code of the place where the last call of Next returned (0 when the walk gave the buttons or there was no call), and its value.</summary>
        int _why;

        float _why_value;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the guide over a tree, with Home known.</summary>
        public Guide(Tree tree, float home_x, float home_z) : this(tree: tree, known: null) {
            _trail.HomeX = home_x;
            _trail.HomeZ = home_z;
            _trail.HomeKnown = true;
        }

        /// <summary>Makes the guide over what the NPC knows, with Home not known: the edges are gone to until Home is seen (SeeHome).</summary>
        public Guide(Known known) : this(tree: known.Map, known: known) {
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the guide over a tree, with what is known or none.</summary>
        Guide(Tree tree, Known? known) {
            _tree = tree;
            _joins = new Joins(tree: tree);
            _ways = new Ways(tree: tree, joins: _joins);
            _search = new Search(tree: tree, ways: _ways);
            _trail = new Trail(tree: tree, known: known);
            _use = new MindUse();
            _tops = new Tops(trail: _trail, tree: tree, search: _search);
            _climb = new Climb(ways: _ways);
            _edges = new Edges(trail: _trail, tree: tree, search: _search, tops: _tops, use: _use);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True once Home is known: from the start for the guide made with Home, and after SeeHome for the other.</summary>
        public bool HomeKnown => _trail.HomeKnown;

        /// <summary>The half of the yaw of the eye, in degrees: the look round covers the directions within it.</summary>
        public float LookHalfYaw {
            get => _edges.LookHalfYaw;
            set => _edges.LookHalfYaw = value;
        }

        /// <summary>The target of the step now, across (docs/modio_spec.md 13.17).</summary>
        public float TargetX => _walk.TargetX;

        /// <summary>The target of the step now, ahead.</summary>
        public float TargetZ => _walk.TargetZ;

        /// <summary>How far the body was from that target at the last call of Next (m).</summary>
        public float TargetFar => _walk.Far;

        /// <summary>How many degrees the body must turn to face that target at the last call of Next.</summary>
        public float TargetOff => _walk.Off;

        /// <summary>The steps of the leaves that the search of the guide keeps (docs/modio_spec.md 13.28).</summary>
        public Kept Kept => _search.Kept;

        /// <summary>True when the last call of Next made steps of leaves and no plan: the guide thinks, and the body is at rest (docs/modio_spec.md 13.28).</summary>
        public bool Thinking { get; private set; }

        /// <summary>True when the guide has ended: at Home, or with no way.</summary>
        public bool Ended { get; private set; }

        /// <summary>True when the body has got to Home.</summary>
        public bool ReachedHome { get; private set; }

        /// <summary>The note of the last call of Next: what the guide did.</summary>
        public string Note => _trail.Note.ToString();

        /// <summary>How long the note of the last call is.</summary>
        public int NoteLength => _trail.Note.Length;

        /// <summary>The mind of the NPC: its doors and its seed go to the search. It may be null.</summary>
        public StubMind? Mind { get; set; }

        /// <summary>The way of the habit for the trip to an edge (0 to 2), the way for the edge (0 to 4) and the way for the look round (0 to 3).</summary>
        public int GoalWay => _use.GoalWay;

        /// <summary>The way of the habit for the edge: 0 is the nearest by cost.</summary>
        public int EdgeWay => _use.EdgeWay;

        /// <summary>The sense of forward of the run, kept at the first call (docs/modio_spec.md 13.40).</summary>
        public Forward Forward => _trail.Forward;

        /// <summary>True when Home is known and no way to it is found (docs/modio_spec.md 13.40.11).</summary>
        public bool NoHomeWay => _trail.NoHomeWay;

        /// <summary>True while a trip to a top or to an edge is planned (docs/modio_spec.md 13.40.12).</summary>
        public bool OnTrip => _trail.OnTrip;

        /// <summary>True while the climb of a block is made by the part of its own (docs/modio_spec.md 13.48).</summary>
        public bool Climbing => _climb.On;

        /// <summary>The keys of the tops that the body has stood on (docs/modio_spec.md 13.41).</summary>
        public TopSet StoodTops => _trail.StoodTops;

        /// <summary>The keys of the tops whose climb was given up (docs/modio_spec.md 13.58).</summary>
        public TopSet FailedTops => _trail.FailedTops;

        /// <summary>The way of the habit for the look round.</summary>
        public int LookWay => _use.LookWay;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Puts the places of the leaves of the way that was taken last into the array given (3 numbers for each: across, the height of
        /// the floor, ahead), the place where the way ends last; gives how many. For the view of the panels only (docs/modio_spec.md
        /// 13.36). No memory is taken.
        /// </summary>
        public int WayPlaces(float[] into) {
            if (!_have_way) {
                return 0;
            }
            int count = 0;
            int first = _way.Count - (into.Length / 3);
            for (int n = first > 0 ? first : 0; n < _way.Count; n++) {
                int leaf = _way[n].Leaf;
                _tree.Middle(leaf: leaf, x: out float x, z: out float z);
                into[count * 3] = x;
                into[(count * 3) + 1] = _tree.LowUp(leaf: leaf);
                into[(count * 3) + 2] = z;
                count++;
            }
            return count;
        }

        /// <summary>
        /// Puts 6 numbers for each Climb or Drop step of the way that was taken last: the stand of the start (across, ahead), the stand of
        /// the end (across, ahead), the lower height and the higher height; gives how many faces (docs/modio_spec.md 13.46). No memory is taken.
        /// </summary>
        public int WayFaces(float[] into) {
            if (!_have_way) {
                return 0;
            }
            int faces = 0;
            for (int n = 0; n < _way.Count; n++) {
                if (_way[n].Move == CellMove.Climb || _way[n].Move == CellMove.Drop) {
                    faces++;
                }
            }
            int skip = faces - (into.Length / Panels.FACE_NUMBERS);
            int count = 0;
            for (int n = 0; n < _way.Count; n++) {
                CellMove move = _way[n].Move;
                if (move != CellMove.Climb && move != CellMove.Drop) {
                    continue;
                }
                if (skip > 0) {
                    skip--;
                    continue;
                }
                int start = n == 0 ? _way_from : _way[n - 1].Leaf;
                int end = _way[n].Leaf;
                if (start == Tree.NO_LEAF || !_tree.Stand(leaf: start, x: out float from_x, z: out float from_z) || !_tree.Stand(leaf: end, x: out float to_x, z: out float to_z)) {
                    continue;
                }
                float low = _tree.LowUp(leaf: start), high = _tree.LowUp(leaf: end);
                int at = count * Panels.FACE_NUMBERS;
                into[at] = from_x;
                into[at + 1] = from_z;
                into[at + 2] = to_x;
                into[at + 3] = to_z;
                into[at + 4] = low < high ? low : high;
                into[at + 5] = low < high ? high : low;
                count++;
            }
            return count;
        }

        /// <summary>Home is seen at (home_x, home_z): the guide goes to it, by a new way.</summary>
        public void SeeHome(float home_x, float home_z) {
            _trail.HomeX = home_x;
            _trail.HomeZ = home_z;
            _trail.HomeKnown = true;
            _have_way = false;
        }

        /// <summary>
        /// Puts what the last call of Next did into a record of the log (docs/npc_log_spec.md 3): the walk, the step and the target.
        /// The code is 0 for a frame in which the walk gave no buttons. The wish is the one of the way that was planned last (13.22 step 3).
        /// </summary>
        public void Fill(ref MoveRecord record) {
            bool gave = _walk.Calls != _calls_before;
            bool guided = _why != 0;
            record.Part = guided ? 'G' : gave ? 'W' : '\0';
            record.State = _walk.State;
            record.Code = guided ? _why : gave ? _walk.Why : 0;
            record.Value = guided ? _why_value : gave ? _walk.WhyValue : 0f;
            record.Limit = !guided && gave ? _walk.WhyLimit : 0f;
            record.Kind = _climb.On ? KIND_CLIMB : _walking ? _walk.Kind : 0;
            record.StepAt = _at;
            record.StepCount = _way.Count;
            record.Stopped = _walk.Stopped;
            record.Gone = _walk.Gone;
            record.NoTarget = _walking ? 0 : 1;
            record.TargetX = _walking ? _walk.TargetX : 0f;
            record.TargetZ = _walking ? _walk.TargetZ : 0f;
            record.Leaf = _walking ? _want : 0;
            record.Far = _walking ? _walk.Far : 0f;
            record.Turn = _walking ? _walk.Off : 0f;
            record.Cap = _walking && _walk.Cap < Ways.HIGH_SPEED ? _walk.Cap : 0f;
            record.Wish = _wish;
            record.WishFirst = _wish_first;
            record.WishSecond = _wish_second;
        }

        /// <summary>The buttons to hold at this frame, from the state of the body.</summary>
        public WalkButtons Next(float x, float y, float z, float heading, float speed, float speed_up, bool grounded, double time) {
            _calls_before = _walk.Calls;
            if (!Thinking) {
                _trail.Note.Clear();
            }
            Thinking = false;
            _why = 0;
            _why_value = 0f;
            _trail.Heading = heading;
            _trail.Forward.Set(heading_degrees: heading);
            _trail.Forward.Reach(x: x, z: z);
            _search.Heading = heading;
            _search.Kept.Warm(leaf: Tree.NO_LEAF, most: WARM);
            StubMind? mind = Mind;
            if (mind is not null) {
                useMind(mind: mind, time: time);
            }
            if (Ended) {
                return because(code: WHY_ENDED, value: 0f, held: WalkButtons.None);
            }
            if (_climb.On) {
                if (_climb.Next(x: x, y: y, z: z, heading: heading, grounded: grounded, time: time, held: out WalkButtons climbing)) {
                    return because(code: WHY_CLIMB, value: _climb.Top, held: climbing);
                }
                endClimb(mind: mind, time: time);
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
                _trail.Note.Write(text: "done; ");
                if (_walk.Failed) {
                    _have_way = false;
                    _trail.Note.Clear();
                    _trail.Note.Write(text: "failed; ");
                    _tops.Fail();
                }
                if (_touching) {
                    Ended = true;
                    ReachedHome = !_walk.Failed;
                    _trail.Note.Write(text: "ended at home");
                    return because(code: WHY_AT_HOME, value: 0f, held: WalkButtons.None);
                }
            }
            if (!grounded) {
                return because(code: WHY_IN_AIR, value: 0f, held: held);
            }
            int leaf = _joins.NearFloor(x: x, feet: y - FEET, z: z);
            if (leaf == Tree.NO_LEAF) {
                return because(code: WHY_NO_FLOOR, value: y - FEET, held: held);
            }
            _trail.Stood.Set(leaf: leaf);
            _trail.StoodTops.Set(key: _tree.TopKey(leaf: leaf));
            _search.Kept.Warm(leaf: leaf, most: THINK);
            if (_search.Kept.Waiting > 0) {
                Thinking = true;
                return because(code: WHY_THINK, value: _search.Kept.Waiting, held: WalkButtons.None);
            }
            Edges.Aim aim = _edges.Turn(leaf: leaf, heading: heading, held: out WalkButtons turned);
            if (aim == Edges.Aim.On) {
                return because(code: WHY_LOOK, value: 0f, held: turned);
            }
            if (aim == Edges.Aim.Done) {
                _have_way = false;
            }
            if (_after_climb) {
                _after_climb = false;
                if (_have_way && leaf != _want) {
                    goOnFrom(leaf: leaf);
                }
            }
            bool before_block = _before_block;
            _before_block = false;
            if (!_have_way || _at >= _way.Count || (leaf != _want && !before_block)) {
                _tops.Reset();
                bool to_edge = !_trail.HomeKnown;
                float goal_x = _trail.HomeX, goal_z = _trail.HomeZ;
                if (!to_edge) {
                    if (_search.Find(leaf: leaf, goal_x: _trail.HomeX, goal_z: _trail.HomeZ, way: _way)) {
                        _trail.NoHomeWay = false;
                        int wish = WISH_HOME;
                        float home_cost = _search.WayCost;
                        float cost = home_cost;
                        if (_trail.Known is not null) {
                            if (_tops.Wants && _tops.Trip(leaf: leaf, way: _way)) {
                                wish = WISH_TOP;
                                cost = _search.WayCost;
                            } else {
                                int trips = _trips;
                                tripToEdge(leaf: leaf);
                                if (_trips != trips) {
                                    wish = WISH_TRIP;
                                    cost = _search.WayCost;
                                }
                            }
                        }
                        wishOf(code: wish, cost: cost);
                    } else if (_trail.Known is not null) {
                        _trail.NoHomeWay = true;
                        to_edge = true;
                    } else {
                        return endNoWay(leaf: leaf);
                    }
                }
                if (to_edge) {
                    if (_edges.SeekEdge(leaf: leaf, heading: heading, held: out WalkButtons turn, edge: out bool edge)) {
                        return because(code: WHY_LOOK_EDGE, value: 0f, held: turn);
                    }
                    if (!edge) {
                        if (_trail.HomeKnown) {
                            return endNoWay(leaf: leaf);
                        }
                        if (!_waited) {
                            _waited = true;
                            _trail.Note.Write(text: "no edge to go to");
                        }
                        return because(code: WHY_NO_EDGE, value: 0f, held: WalkButtons.None);
                    }
                    _tree.Stand(leaf: _edges.SeekLeaf, x: out goal_x, z: out goal_z);
                    if (_tops.Picked) {
                        _trail.TakeView(way: _way);
                    } else if (!_search.Find(leaf: leaf, goal_x: goal_x, goal_z: goal_z, way: _way)) {
                        _trail.Blocked.Set(leaf: _edges.SeekLeaf);
                        wishOf(code: WISH_NONE, cost: 0f);
                        _trail.Note.Write(text: "no way to the edge leaf ");
                        _trail.Note.Put(value: _edges.SeekLeaf);
                        return because(code: WHY_EDGE_BLOCKED, value: _edges.SeekLeaf, held: WalkButtons.None);
                    }
                    wishOf(code: _tops.Picked ? WISH_TOP : WISH_EDGE, cost: _search.WayCost);
                    _tops.PutTop();
                }
                _waited = false;
                _have_way = true;
                _way_from = leaf;
                _at = 0;
                if (_way.Count == 0 && to_edge) {
                    _trail.Done.Set(leaf: _edges.SeekLeaf);
                    _have_way = false;
                    return because(code: WHY_AT_EDGE, value: _edges.SeekLeaf, held: WalkButtons.None);
                }
                if (_way.Count == 0) {
                    _touching = true;
                    _walking = true;
                    _walk.BeginTo(target_x: _trail.HomeX, target_z: _trail.HomeZ, x: x, y: y, z: z, time: time);
                    _trail.Note.Write(text: "touch from leaf ");
                    _trail.Note.Put(value: leaf);
                    return _walk.Next(x: x, y: y, z: z, heading: heading, speed: speed, speed_up: speed_up, grounded: grounded, time: time);
                }
                _trail.Note.Write(text: "way ");
                _trail.Note.Put(value: _way.Count);
                _trail.Note.Write(letter: ' ');
            }
            Step step = _way[_at];
            if (!_tree.Stand(leaf: leaf, x: out float line_x, z: out float line_z)) {
                line_x = x;
                line_z = z;
            }
            int last = Runs.Join(tree: _tree, way: _way, at: _at, from_x: line_x, from_z: line_z);
            float place_x = 0f, place_z = 0f;
            _before_block = step.Move == CellMove.Run && placeBefore(at: last + 1, from_x: line_x, from_z: line_z, to_x: out place_x, to_z: out place_z);
            if (step.Move == CellMove.Climb) {
                return beginClimb(leaf: leaf, x: x, y: y, z: z, heading: heading, grounded: grounded, time: time);
            }
            Step end = _way[last];
            _tree.Stand(leaf: end.Leaf, x: out float target_x, z: out float target_z);
            if (_before_block) {
                target_x = place_x;
                target_z = place_z;
            }
            bool go_on = !_before_block && Runs.GoesOn(tree: _tree, way: _way, last: last, from_x: line_x, from_z: line_z, to_x: target_x, to_z: target_z);
            float cap = step.Move == CellMove.Jump ? _ways.CapFor(from: leaf, land: end.Leaf) : float.PositiveInfinity;
            _walk.Begin(move: step.Move, line_x: line_x, line_z: line_z, target_x: target_x, target_z: target_z, stand: _tree.LowUp(leaf: end.Leaf), x: x, y: y, z: z, time: time, go_on: go_on, cap: cap);
            _want = end.Leaf;
            _at = last + 1;
            _walking = true;
            _step_move = step.Move;
            _step_time = time;
            noteStep(step: step, from: leaf, to: end.Leaf);
            if (go_on) {
                _trail.Note.Write(text: " on");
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

        /// <summary>The note of a step that begins: its move, and the two leaves.</summary>
        void noteStep(Step step, int from, int to) {
            _trail.Note.Write(text: moveName(move: step.Move));
            if (step.Move == CellMove.Jump) {
                _trail.Note.Write(letter: ' ');
                _trail.Note.Put(value: (int)System.Math.Round(step.Length));
            }
            _trail.Note.Write(text: " from leaf ");
            _trail.Note.Put(value: from);
            _trail.Note.Write(text: " to leaf ");
            _trail.Note.Put(value: to);
        }

        /// <summary>The direction of the climb of the way (0, 90, 180 or -90 degrees), from the leaf before it to the leaf of the top, and a place on the top (13.58).</summary>
        void blockOf(int at, out float aim, out float block_x, out float block_z) {
            _tree.Middle(leaf: at == 0 ? _way_from : _way[at - 1].Leaf, x: out float from_x, z: out float from_z);
            _tree.Middle(leaf: _way[at].Leaf, x: out block_x, z: out block_z);
            float across = block_x - from_x, ahead = block_z - from_z;
            aim = System.Math.Abs(across) > System.Math.Abs(ahead) ? (across > 0f ? 90f : -90f) : ahead > 0f ? 0f : 180f;
        }

        /// <summary>The place before the block of the climb of the way that a run is to end at (13.58 rule 8): false when the step is no climb, or there is no such place on the floor.</summary>
        bool placeBefore(int at, float from_x, float from_z, out float to_x, out float to_z) {
            to_x = from_x;
            to_z = from_z;
            if (at >= _way.Count || _way[at].Move != CellMove.Climb) {
                return false;
            }
            int before = _way[at - 1].Leaf;
            float feet = _tree.LowUp(leaf: before);
            blockOf(at: at, aim: out float aim, block_x: out float block_x, block_z: out float block_z);
            return _tree.Stand(leaf: before, x: out float x, z: out float z)
                && _climb.Place(x: x, z: z, feet: feet, aim: aim, block_x: block_x, block_z: block_z, to_x: out to_x, to_z: out to_z)
                && _ways.FloorLine(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z, feet: feet);
        }

        /// <summary>Begins the climb that is the step of the way now (13.58): Climb makes it, till it ends.</summary>
        WalkButtons beginClimb(int leaf, float x, float y, float z, float heading, bool grounded, double time) {
            Step step = _way[_at];
            blockOf(at: _at, aim: out float aim, block_x: out float block_x, block_z: out float block_z);
            _climb.Begin(x: x, z: z, feet: y - FEET, aim: aim, top: _tree.LowUp(leaf: step.Leaf), block_x: block_x, block_z: block_z, time: time);
            _want = step.Leaf;
            _at++;
            _step_move = CellMove.Climb;
            _step_time = time;
            noteStep(step: step, from: leaf, to: step.Leaf);
            _climb.Next(x: x, y: y, z: z, heading: heading, grounded: grounded, time: time, held: out WalkButtons held);
            return because(code: WHY_CLIMB, value: _climb.Top, held: held);
        }

        /// <summary>The climb has ended: the mind is told, and a climb that was given up leaves its top out from now on (13.58 rules 11 and 12).</summary>
        void endClimb(StubMind? mind, double time) {
            if (mind is not null) {
                MindReport.Apply(mind: mind, move: CellMove.Climb, failed: !_climb.Done, seconds: (float)(time - _step_time));
            }
            _trail.Note.Write(text: _climb.Done ? "done; " : "failed; ");
            _after_climb = _climb.Done;
            if (!_climb.Done) {
                _have_way = false;
                _tops.Fail();
                _trail.FailedTops.Set(key: _tree.TopKey(leaf: _want));
            }
        }

        /// <summary>
        /// After a climb the body is on the top in another leaf than the one of the step (13.58 rule 11). When the leaf is on the runs that
        /// follow, the way goes on from it. On a block the step is made a run to the last leaf of the way on that top. Any other place gets a new plan.
        /// </summary>
        void goOnFrom(int leaf) {
            int at = _at;
            while (at < _way.Count && _way[at].Move == CellMove.Run) {
                if (_way[at].Leaf == leaf) {
                    _at = at + 1;
                    _want = leaf;
                    return;
                }
                at++;
            }
            int key = _tree.TopKey(leaf: leaf);
            if (_at >= _way.Count || key != _tree.TopKey(leaf: _want) || !_tree.SmallTop(leaf: leaf, most: Ways.BLOCK_WIDE)) {
                return;
            }
            while (_at < _way.Count && _way[_at].Move == CellMove.Run && _tree.TopKey(leaf: _way[_at].Leaf) == key) {
                _at++;
            }
            _at--;
            _way[_at] = new Step(move: CellMove.Run, leaf: _way[_at].Leaf, length: _way[_at].Length);
            _want = leaf;
        }

        /// <summary>
        /// With a way to Home: for the Goal ways 1 and 2 the body may go to an edge first (rule G). The way of the edge takes the place of the
        /// way to Home when the habit says so; at most GoalWay.MOST_TRIPS times in a run.
        /// </summary>
        void tripToEdge(int leaf) {
            if (_use.GoalWay == 0 || _trips >= Modio.Core.GoalWay.MOST_TRIPS || _edges.PickTrip(leaf: leaf) != Edges.Pick.Edge) {
                return;
            }
            List<Step> view_way = _trail.ViewWay;
            if (!_tree.Stand(leaf: _edges.SeekLeaf, x: out float edge_x, z: out float edge_z) || !_search.Find(leaf: leaf, goal_x: edge_x, goal_z: edge_z, way: view_way) || view_way.Count == 0) {
                return;
            }
            int jumps = 0;
            for (int at = 0; at < _way.Count; at++) {
                if (_way[at].Move == CellMove.Jump) {
                    jumps++;
                }
            }
            if (!Modio.Core.GoalWay.TakesTrip(way: _use.GoalWay, home_steps: _way.Count, home_jumps: jumps, edge_steps: view_way.Count, trips: _trips)) {
                return;
            }
            _trips++;
            _trail.TakeView(way: _way);
            _tops.PutTop();
            _trail.Note.Write(text: "trip; ");
        }

        /// <summary>Keeps the code of the place where Next returns (docs/npc_log_spec.md 5.1), and gives the buttons held back.</summary>
        WalkButtons because(int code, float value, WalkButtons held) {
            _why = code;
            _why_value = value;
            return held;
        }

        /// <summary>The wish of the way that is planned now (13.22 step 3): the code, the steps in the way and its cost in seconds.</summary>
        void wishOf(int code, float cost) {
            _wish = code;
            _wish_first = code == WISH_NONE ? 0f : _way.Count;
            _wish_second = cost;
        }

        /// <summary>The guide ends with no way: the note says so and holds the counts, so that the cause can be read.</summary>
        WalkButtons endNoWay(int leaf) {
            Ended = true;
            wishOf(code: WISH_NONE, cost: 0f);
            _trail.Note.Write(text: "no way from leaf ");
            _trail.Note.Put(value: leaf);
            _edges.PutEnd();
            return because(code: WHY_NO_WAY, value: 0f, held: WalkButtons.None);
        }

        /// <summary>
        /// With a mind: what it gives goes to the habit (MindUse), the doors and the seed go to the search, and the look and the tops
        /// are given the way of the habit.
        /// </summary>
        void useMind(StubMind mind, double time) {
            _use.Take(mind: mind, time: time, note: _trail.Note);
            _search.Doors = mind.Doors;
            _search.Seed = mind.Seed;
            _edges.Look.LeftOnTie = _use.LookWay == 1;
            _tops.Wants = _use.WantsTop;
        }
    }
}
