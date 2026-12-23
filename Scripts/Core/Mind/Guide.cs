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
    /// The guide of the NPC over the leaves of a cell tree (docs/modio_spec.md 13.4 and 13.5; TASK-156). It finds the leaf the body is in, takes the
    /// next place that can be gone to from there in one move (NextMove), gives the buttons of the walk or of the climb till the move is done, and
    /// begins again. With nothing to go to it looks round (LookRound). No way to Home is made at any time.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Guide {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room of a way: a run and a crossing.</summary>
        const int WAY_ROOM = 8;

        /// <summary>How near the leaf of a step the body may end in the leaf beside it and still go on, in m (seen on the PC: a run ends 0.12 or less from its target).</summary>
        const float BESIDE = 0.25f;

        /// <summary>The pitch of the places of a run for the view, in m.</summary>
        const float WAY_PITCH = 0.5f;

        /// <summary>How many times Home may be walked to and not got to before the guide ends.</summary>
        const int MOST_TOUCHES = 3;

        /// <summary>The codes of the places where Next returns with no step walked (docs/npc_log_spec.md 5.1, the letter G).</summary>
        const int WHY_ENDED = 1, WHY_AT_HOME = 2, WHY_IN_AIR = 3, WHY_NO_FLOOR = 4, WHY_LOOK = 5, WHY_NO_WAY = 6, WHY_LOOK_ROUND = 7, WHY_CLIMB = 12;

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
        readonly Ways _ways;
        readonly Walk _walk = new Walk();
        readonly List<Step> _way = new List<Step>(WAY_ROOM);
        readonly Trail _trail;
        readonly MindUse _use;
        readonly Climb _climb;
        readonly NextMove _next;
        readonly LookRound _look_round;

        /// <summary>The place in the way that is next, and the leaf the step that is walked goes to.</summary>
        int _at, _want = Tree.NO_LEAF;

        /// <summary>True when the run that was walked last ended at the place before a block: the leaf of that place may be another than the one of the step (13.58).</summary>
        bool _before_block;

        /// <summary>The leaf the body was on when the way that is taken was planned.</summary>
        int _way_from = Tree.NO_LEAF;

        bool _have_way, _walking, _touching;

        /// <summary>How many times Home was walked to and not got to.</summary>
        int _touches;

        CellMove _step_move;
        double _step_time;

        /// <summary>How many calls of the walk there were when the last call of Next began.</summary>
        int _calls_before;

        /// <summary>The wish (docs/npc_log_spec.md 4): the row that the last move was picked from, how many tops were in it, and the leaf that the move comes to.</summary>
        int _wish;

        float _wish_first, _wish_second;

        /// <summary>The code of the place where the last call of Next returned (0 when the walk gave the buttons or there was no call), and its value.</summary>
        int _why;

        float _why_value;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the guide over a tree, with Home known.</summary>
        public Guide(Tree tree, float home_x, float home_z) : this(tree: tree, known: null, table: tableOf(tree: tree)) {
            SeeHome(home_x: home_x, home_z: home_z);
        }

        /// <summary>Makes the guide over what the NPC knows, with Home not known until it is seen (SeeHome).</summary>
        public Guide(Known known) : this(known: known, table: tableOf(tree: known.Truth)) {
        }

        /// <summary>The same, with a table of the steps that was made before, so that more than one NPC can read it (13.60).</summary>
        public Guide(Known known, StepTable table) : this(tree: known.Truth, known: known, table: table) {
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the guide over a tree, with what is known or none.</summary>
        Guide(Tree tree, Known? known, StepTable table) {
            _tree = tree;
            _joins = new Joins(tree: tree);
            _ways = new Ways(tree: tree, joins: _joins);
            _trail = new Trail(tree: tree, known: known);
            _use = new MindUse();
            _climb = new Climb(ways: _ways);
            _next = new NextMove(trail: _trail, tree: tree, table: table, ways: _ways);
            _look_round = new LookRound(trail: _trail, tree: tree, next: _next, use: _use);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True once Home is known: from the start for the guide made with Home, and after SeeHome for the other.</summary>
        public bool HomeKnown => _trail.HomeKnown;

        /// <summary>The half of the yaw of the eye, in degrees: the look round covers the directions within it.</summary>
        public float LookHalfYaw {
            get => _look_round.LookHalfYaw;
            set => _look_round.LookHalfYaw = value;
        }

        /// <summary>The target of the step now, across (docs/modio_spec.md 13.17).</summary>
        public float TargetX => _walk.TargetX;

        /// <summary>The target of the step now, ahead.</summary>
        public float TargetZ => _walk.TargetZ;

        /// <summary>How far the body was from that target at the last call of Next (m).</summary>
        public float TargetFar => _walk.Far;

        /// <summary>How many degrees the body must turn to face that target at the last call of Next.</summary>
        public float TargetOff => _walk.Off;

        /// <summary>True when the guide has ended: at Home, or with no way.</summary>
        public bool Ended { get; private set; }

        /// <summary>True when the body has got to Home.</summary>
        public bool ReachedHome { get; private set; }

        /// <summary>The note of the last call of Next: what the guide did.</summary>
        public string Note => _trail.Note.ToString();

        /// <summary>How long the note of the last call is.</summary>
        public int NoteLength => _trail.Note.Length;

        /// <summary>The mind of the NPC: its doors and its seed go to the pick (docs/modio_spec.md 13.4.6.1). It may be null.</summary>
        public IRouteMind? Mind { get; set; }

        /// <summary>The sense of forward of the run, kept at the first call (docs/modio_spec.md 13.40).</summary>
        public Forward Forward => _trail.Forward;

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
        /// Puts the places of the move that was picked last into the array given (3 numbers for each: across, the height of the floor, ahead):
        /// along each run at the pitch WAY_PITCH, and the leaf that each step comes to; gives how many. For the view of the panels only
        /// (docs/modio_spec.md 13.36). No memory is taken.
        /// </summary>
        public int WayPlaces(float[] into) {
            if (!_have_way) {
                return 0;
            }
            int count = 0;
            // With no step in the way Home is walked to: that line is given.
            for (int n = 0; n < (_way.Count == 0 && _trail.HomeLeaf != Tree.NO_LEAF ? 1 : _way.Count); n++) {
                int start = n == 0 ? _way_from : _way[n - 1].Leaf, end = _way.Count == 0 ? _trail.HomeLeaf : _way[n].Leaf;
                _tree.Middle(leaf: start, x: out float from_x, z: out float from_z);
                _tree.Middle(leaf: end, x: out float to_x, z: out float to_z);
                int parts = _way.Count == 0 || _way[n].Move == CellMove.Run ? (int)(Flat.Distance(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z) / WAY_PITCH) + 1 : 1;
                for (int part = 1; part <= parts && (count + 1) * 3 <= into.Length; part++) {
                    into[count * 3] = from_x + ((to_x - from_x) * part / parts);
                    into[(count * 3) + 1] = _tree.LowUp(leaf: end);
                    into[(count * 3) + 2] = from_z + ((to_z - from_z) * part / parts);
                    count++;
                }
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

        /// <summary>
        /// Home is seen at the place given, at the height given or on the highest top under it (docs/modio_spec.md 13.4). The move that is made now is
        /// ended first. The tops that were used up are free again, one time in a run (13.4.5).
        /// </summary>
        public void SeeHome(float home_x, float home_z, float home_y = float.MaxValue) {
            if (!_trail.HomeKnown) {
                _trail.UsedTops.Clear();
            }
            _trail.HomeX = home_x;
            _trail.HomeZ = home_z;
            _trail.HomeKnown = true;
            float feet = _tree.TopUnder(x: home_x, z: home_z, low: float.MinValue, high: home_y);
            _trail.HomeLeaf = float.IsNegativeInfinity(feet) ? Tree.NO_LEAF : _joins.NearFloor(x: home_x, feet: feet, z: home_z);
        }

        /// <summary>
        /// Puts what the last call of Next did into a record of the log (docs/npc_log_spec.md 3): the walk, the step and the target.
        /// The code is 0 for a frame in which the walk gave no buttons. The wish is the pick of the move that was picked last.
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
            _trail.Note.Clear();
            _why = 0;
            _why_value = 0f;
            _trail.Forward.Set(heading_degrees: heading);
            _trail.Forward.Reach(x: x, z: z);
            IRouteMind? mind = Mind;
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
                    mind.Tell(move: _step_move, failed: _walk.Failed, seconds: (float)(time - _step_time));
                }
                _trail.Note.Write(text: "done; ");
                if (_walk.Failed) {
                    _trail.Note.Clear();
                    _trail.Note.Write(text: "failed; ");
                    leaveOut();
                }
                if (_touching && _walk.Failed && ++_touches < MOST_TOUCHES) {
                    _touching = false;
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
            LookRound.Aim aim = _look_round.Turn(leaf: leaf, heading: heading, held: out WalkButtons turned);
            if (aim == LookRound.Aim.On) {
                return because(code: WHY_LOOK, value: 0f, held: turned);
            }
            if (aim == LookRound.Aim.Done) {
                _have_way = false;
            }
            bool before_block = _before_block;
            _before_block = false;
            if (!_have_way || _at >= _way.Count || (leaf != _want && !before_block && !isBeside(x: x, z: z, leaf: leaf))) {
                _have_way = false;
                if (!_next.Find(leaf: leaf, give: 0, way: _way)) {
                    if (_look_round.Begin(leaf: leaf, heading: heading, held: out WalkButtons turn)) {
                        return because(code: WHY_LOOK_ROUND, value: 0f, held: turn);
                    }
                    if (!findAnything(leaf: leaf)) {
                        return endNoWay(leaf: leaf);
                    }
                }
                _have_way = true;
                _way_from = leaf;
                _at = 0;
                wishNow();
                if (_way.Count == 0) {
                    _touching = true;
                    _walking = true;
                    _want = leaf;
                    _walk.BeginTo(target_x: _trail.HomeX, target_z: _trail.HomeZ, x: x, y: y, z: z, time: time);
                    _trail.Note.Write(text: "touch from leaf ");
                    _trail.Note.Put(value: leaf);
                    return _walk.Next(x: x, y: y, z: z, heading: heading, speed: speed, speed_up: speed_up, grounded: grounded, time: time);
                }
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

        /// <summary>The table of the steps of a tree.</summary>
        static StepTable tableOf(Tree tree) {
            return new StepTable(tree: tree, ways: new Ways(tree: tree, joins: new Joins(tree: tree)));
        }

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
        void endClimb(IRouteMind? mind, double time) {
            if (mind is not null) {
                mind.Tell(move: CellMove.Climb, failed: !_climb.Done, seconds: (float)(time - _step_time));
            }
            _trail.Note.Write(text: _climb.Done ? "done; " : "failed; ");
            if (!_climb.Done) {
                leaveOut();
            }
        }

        /// <summary>
        /// The step has failed (13.4.7 row 3): its leaf is blocked, and the leaf that the move comes to as well; the top of a climb that was given up
        /// is left out from now on. Then another move is picked.
        /// </summary>
        void leaveOut() {
            _have_way = false;
            if (_way.Count == 0) {
                return;
            }
            Step end = _way[_way.Count - 1];
            _trail.Blocked.Set(leaf: _want);
            if (end.Move == CellMove.Climb) {
                _trail.FailedTops.Set(key: _tree.TopKey(leaf: end.Leaf));
            } else {
                _trail.Blocked.Set(leaf: end.Leaf);
            }
        }

        /// <summary>True when the body is in the leaf beside the one that the step was to end in, near enough to go on from (13.4.4).</summary>
        bool isBeside(float x, float z, int leaf) {
            if (_want == Tree.NO_LEAF || _tree.TopKey(leaf: leaf) != _tree.TopKey(leaf: _want)) {
                return false;
            }
            _tree.Middle(leaf: _want, x: out float want_x, z: out float want_z);
            return Flat.Distance(from_x: x, from_z: z, to_x: want_x, to_z: want_z) <= BESIDE;
        }

        /// <summary>The rows 7 to 10, and then every row again with the line of no moved back, a step at a time (13.4.5 row 11). False when there is nothing at all.</summary>
        bool findAnything(int leaf) {
            for (int give = 0; give <= Line.MOST_GIVE; give++) {
                if ((give > 0 && _next.Find(leaf: leaf, give: give, way: _way)) || _next.FindLater(leaf: leaf, give: give, way: _way)) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Keeps the code of the place where Next returns (docs/npc_log_spec.md 5.1), and gives the buttons held back.</summary>
        WalkButtons because(int code, float value, WalkButtons held) {
            _why = code;
            _why_value = value;
            return held;
        }

        /// <summary>Keeps the wish of the move that is picked now, and says it in the note.</summary>
        void wishNow() {
            _wish = _next.Row;
            _wish_first = _next.Tops;
            _wish_second = _way.Count == 0 ? _trail.HomeLeaf : _way[_way.Count - 1].Leaf;
            _trail.Note.Write(text: "row ");
            _trail.Note.Put(value: _wish);
            _trail.Note.Write(text: " tops ");
            _trail.Note.Put(value: _next.Tops);
            _trail.Note.Write(text: "; ");
        }

        /// <summary>The guide ends with no way: the note says so and holds the counts, so that the cause can be read.</summary>
        WalkButtons endNoWay(int leaf) {
            Ended = true;
            _wish = NextMove.NOTHING;
            _wish_first = 0f;
            _wish_second = 0f;
            _trail.Note.Write(text: "no way from leaf ");
            _trail.Note.Put(value: leaf);
            _look_round.PutEnd();
            return because(code: WHY_NO_WAY, value: 0f, held: WalkButtons.None);
        }

        /// <summary>
        /// With a mind: what it gives goes to the habit (MindUse), the doors and the seed go to the pick, and the look
        /// is given the way of the habit.
        /// </summary>
        void useMind(IRouteMind mind, double time) {
            _use.Take(mind: mind, time: time, note: _trail.Note);
            _next.Doors = mind.Doors;
            _next.Seed = mind.Seed;
            _look_round.Look.LeftOnTie = _use.LookWay == 1;
            _next.Wants = _use.WantsTop;
        }
    }
}
