// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.World;

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Gives the buttons for one step over the cells (TASK-058, §11.4).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class Walk {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far the place of the body is over its feet.</summary>
        const float FEET = 0.055f;

        /// <summary>The most a turn may be off, in degrees, to go on.</summary>
        const float TURN_ROOM = 2f;

        /// <summary>The most a turn may be off, in degrees, before a jump.</summary>
        const float JUMP_TURN = 1f;

        /// <summary>How far before the target, on its line, a run that goes on is done.</summary>
        const float GO_ON_NEAR = 0.05f;

        /// <summary>How far past the target, on its line, a run that goes on turns to.</summary>
        const float LOOK_ON = 1f;

        /// <summary>Nearer the target than this, a run does not turn.</summary>
        const float TURN_NEAR = 0.4f;

        /// <summary>How near the target the buttons are let go, to stop.</summary>
        const float STOP_NEAR = 0.12f;

        /// <summary>The speed under which the body is at rest.</summary>
        const float REST_SPEED = 0.05f;

        /// <summary>How long the body may be stopped before it goes back, in seconds.</summary>
        const double STOPPED_TIME = 0.6;

        /// <summary>How long the body goes back, in seconds.</summary>
        const double BACK_TIME = 0.45;

        /// <summary>How far the body must go to be taken as moving.</summary>
        const float MOVED = 0.03f;

        /// <summary>How far under its start a drop lets go, and how far under it is done.</summary>
        const float DROP_START = 0.05f, DROP_DONE = 0.3f;

        /// <summary>How far, and how fast, the body runs before the jump button.</summary>
        const float JUMP_RUN = 0.15f, JUMP_SPEED = 3f;

        /// <summary>How far the body may run with no jump before it jumps at any speed.</summary>
        const float JUMP_LAST = 0.25f;

        /// <summary>The speed at which a long jump is started, and the run after which it is started at any speed (docs/modio_spec.md 13.31).</summary>
        const float LONG_SPEED = 4.8f, LONG_LAST = 0.7f;

        /// <summary>The hold of a long jump that is not yet set.</summary>
        const float NO_HOLD = -1f;

        /// <summary>How much longer than its flight says the body is in the air, in seconds: measured on the PC.</summary>
        const float AIR_MORE = 0.1f;

        /// <summary>How long after the jump button run is kept, so that the jump has the power of a run, before the cap lets go of it (13.24), in seconds.</summary>
        const double CAP_AFTER = 0.05;

        /// <summary>How far past the target a flight may come down before up is let go.</summary>
        const float PAST_ROOM = 0.1f;

        /// <summary>How long after the jump the ground ends it, in seconds.</summary>
        const double JUMP_LAND = 0.2;

        /// <summary>How far under the top of a climb the feet may be, to be up.</summary>
        const float CLIMB_ROOM = 0.1f;

        /// <summary>The longest time of a step, in seconds.</summary>
        const double STEP_TIME = 6;

        /// <summary>How near the place to stand at, across and ahead, a step must end to be done (11.2.1).</summary>
        const float ARRIVE_NEAR = 0.6f;

        /// <summary>How near the height to stand at, the feet of a step must end to be done (11.2.1).</summary>
        const float ARRIVE_UP = 0.3f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>A body that moves and is more than this off its way, in degrees, lets go and turns at rest (13.19). A turn of this or less is made while running.</summary>
        public const float RUN_OFF = 10f;

        /// <summary>How fast the body turns at rest, in degrees a second (11.5 row 1).</summary>
        public const float TURN_SPEED = 120f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The move of the step now.</summary>
        CellMove _move;

        /// <summary>The phase now.</summary>
        Phase _phase;

        /// <summary>The target, across and ahead, and the height stood at there.</summary>
        float _target_x, _target_z, _stand;

        /// <summary>The place at Begin.</summary>
        float _from_x, _from_y, _from_z;

        /// <summary>The start of the line of the step: the place to stand at in the cell the step is from.</summary>
        float _line_x, _line_z;

        /// <summary>The last place the body was seen to move from.</summary>
        float _mark_x, _mark_y, _mark_z;

        /// <summary>The time the body was at that place.</summary>
        double _mark_time;

        /// <summary>The time of Begin, the time the phase began, and the time b was let go.</summary>
        double _begun, _phase_time, _let_go_time;

        /// <summary>True when the step does not stop at its end.</summary>
        bool _go_on;

        /// <summary>The way the body faces, at this frame.</summary>
        float _heading;

        /// <summary>The cap of the speed at the landing of a jump (13.24); the walk goes by it only under HIGH_SPEED.</summary>
        float _cap = float.PositiveInfinity;

        /// <summary>True when the jump of this step is a long one (docs/modio_spec.md 13.31).</summary>
        bool _long;

        /// <summary>The time that the button of a long jump is held, in seconds, set when the body goes up; NO_HOLD before.</summary>
        float _hold = NO_HOLD;

        /// <summary>True once the turn at rest has begun, and once b is let go.</summary>
        bool _turning, _let_go;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Enums [noun]

        /// <summary>The phase of a step.</summary>
        enum Phase { Turn, Go, Back, Air, Rest }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True when the step is done.</summary>
        public bool Done { get; private set; }

        /// <summary>True when the step did not end in its time.</summary>
        public bool Failed { get; private set; }

        /// <summary>The cap of the speed at the landing of the step, or PositiveInfinity for none.</summary>
        public float Cap => _cap;

        /// <summary>The target of the step, across and ahead.</summary>
        public float TargetX => _target_x;

        /// <summary>The target of the step, ahead.</summary>
        public float TargetZ => _target_z;

        /// <summary>How far the body was from the target at the last call of Next (m).</summary>
        public float Far { get; private set; }

        /// <summary>How many degrees the body must turn to face the target at the last call of Next, from -180 to 180.</summary>
        public float Off { get; private set; }

        /// <summary>How many times Next was called: the log tells a frame that the walk gave buttons in from one that it did not.</summary>
        public int Calls { get; private set; }

        /// <summary>The kind of the step: 0 none, 1 run, 2 jump, 3 climb, 4 drop.</summary>
        public int Kind { get; private set; }

        /// <summary>The phase of the step as a number: 0 turn, 1 go, 2 back, 3 air, 4 rest.</summary>
        public int State { get; private set; }

        /// <summary>The seconds since the body last moved, at the last call of Next.</summary>
        public float Stopped { get; private set; }

        /// <summary>How far the body has gone from the start of the step, at the last call of Next (m).</summary>
        public float Gone { get; private set; }

        /// <summary>The code of the place that gave the buttons at the last call of Next: 1 to 26, the W codes of docs/npc_log_spec.md 5.</summary>
        public int Why { get; private set; }

        /// <summary>The value that was read at that place.</summary>
        public float WhyValue { get; private set; }

        /// <summary>The limit that the value was set against at that place.</summary>
        public float WhyLimit { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Starts a step from the place of the body, to the place to stand at in the cell of the step.</summary>
        public void Begin(CellStep step, float line_x, float line_z, float target_x, float target_z, float stand, float x, float y, float z, double time, bool go_on) {
            Begin(move: step.Move, line_x: line_x, line_z: line_z, target_x: target_x, target_z: target_z, stand: stand, x: x, y: y, z: z, time: time, go_on: go_on);
        }

        /// <summary>Starts a step of a kind of move (the step of a leaf has no cell), as the step of a cell does, with no cap of the speed.</summary>
        public void Begin(CellMove move, float line_x, float line_z, float target_x, float target_z, float stand, float x, float y, float z, double time, bool go_on) {
            Begin(move: move, line_x: line_x, line_z: line_z, target_x: target_x, target_z: target_z, stand: stand, x: x, y: y, z: z, time: time, go_on: go_on, cap: float.PositiveInfinity);
        }

        /// <summary>Starts a step of a kind of move with a cap of the speed at the landing of a jump (docs/modio_spec.md 13.24).</summary>
        public void Begin(CellMove move, float line_x, float line_z, float target_x, float target_z, float stand, float x, float y, float z, double time, bool go_on, float cap) {
            _move = move;
            _cap = cap;
            _target_x = target_x;
            _target_z = target_z;
            _stand = stand;
            _long = move == CellMove.Jump && Ways.Fast(length: Flat.Distance(from_x: line_x, from_z: line_z, to_x: target_x, to_z: target_z), rise: stand - (y - FEET));
            _hold = NO_HOLD;
            _go_on = go_on && move == CellMove.Run;
            start(x: x, y: y, z: z, time: time);
            _line_x = line_x;
            _line_z = line_z;
        }

        /// <summary>Starts a run from the place of the body to a place, with a stop.</summary>
        public void BeginTo(float target_x, float target_z, float x, float y, float z, double time) {
            _move = CellMove.Run;
            _target_x = target_x;
            _target_z = target_z;
            _stand = y - FEET;
            _go_on = false;
            start(x: x, y: y, z: z, time: time);
        }

        /// <summary>The buttons for now. The left and the right button are never held with a move: a turn is made only at rest (13.19).</summary>
        public WalkButtons Next(float x, float y, float z, float heading, float speed, float speed_up, bool grounded, double time) {
            Calls++;
            WalkButtons held = buttons(x: x, y: y, z: z, heading: heading, speed: speed, speed_up: speed_up, grounded: grounded, time: time);
            State = (int)_phase;
            return alone(held: held);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The number of a kind of move in the log: 1 run, 2 jump, 3 climb, 4 drop.
        static int kindOf(CellMove move) {
            switch (move) {
                case CellMove.Run: return 1;
                case CellMove.Jump: return 2;
                case CellMove.Climb: return 3;
                default: return 4;
            }
        }

        // The guard of 13.19: the left and the right button are let go when up, run or jump is held.
        static WalkButtons alone(WalkButtons held) {
            bool goes = (held & (WalkButtons.Up | WalkButtons.Run | WalkButtons.Jump)) != WalkButtons.None;
            return goes ? held & ~(WalkButtons.Left | WalkButtons.Right) : held;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // The buttons of a step, before the guard of a turn.
        WalkButtons buttons(float x, float y, float z, float heading, float speed, float speed_up, bool grounded, double time) {
            moved(x: x, y: y, z: z, time: time);
            Stopped = (float)(time - _mark_time);
            Gone = Flat.Distance(from_x: _from_x, from_z: _from_z, to_x: x, to_z: z);
            if (Done || Failed) {
                return give(code: 1, held: WalkButtons.None, value: 0f, limit: 0f);
            }
            if (time - _begun > STEP_TIME) {
                Failed = true;
                return give(code: 2, held: WalkButtons.None, value: (float)(time - _begun), limit: (float)STEP_TIME);
            }
            _heading = heading;
            float to_x = _target_x - x, to_z = _target_z - z;
            float far = Flat.Distance(from_x: x, from_z: z, to_x: _target_x, to_z: _target_z);
            bool past = ((_target_x - _line_x) * to_x) + ((_target_z - _line_z) * to_z) <= 0f;
            float turn = far > 0.01f ? Flat.Turn(from: heading, to: Flat.Bearing(from_x: x, from_z: z, to_x: _target_x, to_z: _target_z)) : 0f;
            Far = far;
            Off = turn;
            if (_phase == Phase.Rest) {
                if (speed < REST_SPEED && grounded) {
                    arrive(x: x, y: y, z: z);
                }
                return give(code: 3, held: WalkButtons.None, value: speed, limit: REST_SPEED);
            }
            if (_phase == Phase.Back) {
                if (time - _phase_time < BACK_TIME) {
                    return give(code: 4, held: WalkButtons.Down, value: (float)(time - _phase_time), limit: (float)BACK_TIME);
                }
                begin(phase: Phase.Go, time: time);
                mark(x: x, y: y, z: z, time: time);
            }
            if (_phase == Phase.Turn) {
                float room = _move == CellMove.Jump ? JUMP_TURN : speed > REST_SPEED ? RUN_OFF : TURN_ROOM;
                if (_long && speed > REST_SPEED) {
                    // A long jump starts from rest only, so that its run-up is the one of the plan (13.31).
                    return give(code: 5, held: WalkButtons.None, value: speed, limit: REST_SPEED);
                }
                if (System.Math.Abs(turn) > room && !past) {
                    _turning = true;
                    if (speed > REST_SPEED) {
                        return give(code: 5, held: WalkButtons.None, value: speed, limit: REST_SPEED);
                    }
                    return give(code: 6, held: turn > 0f ? WalkButtons.Right : WalkButtons.Left, value: turn, limit: room);
                }
                begin(phase: Phase.Go, time: time);
                mark(x: x, y: y, z: z, time: time);
            }
            switch (_move) {
                case CellMove.Run: return run(x: x, y: y, z: z, turn: turn, far: far, past: past, time: time);
                case CellMove.Climb: return climb(x: x, y: y, z: z, far: far, past: past, time: time);
                case CellMove.Drop: return drop(x: x, y: y, z: z, speed_up: speed_up, time: time);
                default: return jump(x: x, y: y, z: z, turn: turn, far: far, past: past, speed: speed, speed_up: speed_up, grounded: grounded, time: time);
            }
        }

        // Ends the step at rest: done at the target, failed anywhere else (11.2.1).
        void arrive(float x, float y, float z) {
            float across = x - _target_x, ahead = z - _target_z;
            bool near = ((across * across) + (ahead * ahead)) <= ARRIVE_NEAR * ARRIVE_NEAR && System.Math.Abs((y - FEET) - _stand) <= ARRIVE_UP;
            Done = near;
            Failed = !near;
        }

        // Sets the start of a step.
        void start(float x, float y, float z, double time) {
            _from_x = x;
            _from_y = y;
            _from_z = z;
            _line_x = x;
            _line_z = z;
            _begun = time;
            Kind = kindOf(move: _move);
            _turning = false;
            _let_go = false;
            Done = false;
            Failed = false;
            begin(phase: Phase.Turn, time: time);
            mark(x: x, y: y, z: z, time: time);
        }

        // Goes to a phase.
        void begin(Phase phase, double time) {
            _phase = phase;
            _phase_time = time;
        }

        // Keeps the place and the time, to see the body move.
        void mark(float x, float y, float z, double time) {
            _mark_x = x;
            _mark_y = y;
            _mark_z = z;
            _mark_time = time;
        }

        // Keeps the mark new while the body moves.
        void moved(float x, float y, float z, double time) {
            if (System.Math.Abs(x - _mark_x) >= MOVED || System.Math.Abs(y - _mark_y) >= MOVED || System.Math.Abs(z - _mark_z) >= MOVED) {
                mark(x: x, y: y, z: z, time: time);
            }
        }

        // True when the body has not moved for too long.
        bool stopped(double time) {
            return time - _mark_time >= STOPPED_TIME;
        }

        // Keeps the reason of the buttons that are given (docs/npc_log_spec.md 5), and gives them.
        WalkButtons give(int code, WalkButtons held, float value, float limit) {
            Why = code;
            WhyValue = value;
            WhyLimit = limit;
            return held;
        }

        // A run to the target.
        WalkButtons run(float x, float y, float z, float turn, float far, bool past, double time) {
            if (_go_on) {
                // The body keeps to the line of the step: it turns to a place past the target, on that line.
                float line_x = _target_x - _line_x, line_z = _target_z - _line_z;
                float line = Flat.Distance(from_x: _line_x, from_z: _line_z, to_x: _target_x, to_z: _target_z);
                if (line < 0.01f) {
                    Done = true;
                    return give(code: 7, held: WalkButtons.Run | WalkButtons.Up, value: line, limit: 0.01f);
                }
                float along = Flat.Along(from_x: x, from_z: z, line_x: line_x, line_z: line_z, x: _target_x, z: _target_z);
                Done = along <= GO_ON_NEAR;
                float on_x = _target_x + (line_x / line * LOOK_ON), on_z = _target_z + (line_z / line * LOOK_ON);
                float off_line = Flat.Turn(from: _heading, to: Flat.Bearing(from_x: x, from_z: z, to_x: on_x, to_z: on_z));
                if (!Done && System.Math.Abs(off_line) > RUN_OFF) {
                    _go_on = false;
                    _turning = true;
                    begin(phase: Phase.Turn, time: time);
                    return give(code: 8, held: WalkButtons.None, value: off_line, limit: RUN_OFF);
                }
                return give(code: 9, held: WalkButtons.Run | WalkButtons.Up, value: off_line, limit: RUN_OFF);
            }
            if (far <= STOP_NEAR || past) {
                begin(phase: Phase.Rest, time: time);
                return give(code: 10, held: WalkButtons.None, value: far, limit: STOP_NEAR);
            }
            if (System.Math.Abs(turn) > RUN_OFF && far > TURN_NEAR) {
                _turning = true;
                begin(phase: Phase.Turn, time: time);
                return give(code: 11, held: WalkButtons.None, value: turn, limit: RUN_OFF);
            }
            if (stopped(time: time)) {
                begin(phase: Phase.Back, time: time);
                return give(code: 12, held: WalkButtons.Down, value: Stopped, limit: (float)STOPPED_TIME);
            }
            return give(code: 13, held: WalkButtons.Run | WalkButtons.Up, value: far, limit: TURN_NEAR);
        }

        // A climb up the face ahead, by the odd way when the body is stopped.
        WalkButtons climb(float x, float y, float z, float far, bool past, double time) {
            bool up = y - FEET >= _stand - CLIMB_ROOM;
            if (up && (far <= STOP_NEAR || past)) {
                begin(phase: Phase.Rest, time: time);
                return give(code: 14, held: WalkButtons.None, value: far, limit: STOP_NEAR);
            }
            if (stopped(time: time)) {
                begin(phase: Phase.Back, time: time);
                return give(code: 15, held: WalkButtons.Down, value: Stopped, limit: (float)STOPPED_TIME);
            }
            return give(code: 16, held: WalkButtons.Run | WalkButtons.Up, value: far, limit: STOP_NEAR);
        }

        // A drop off the edge ahead: a walk, then no button, so the body comes straight down.
        WalkButtons drop(float x, float y, float z, float speed_up, double time) {
            float down = _from_y - y;
            if (_phase == Phase.Air) {
                if (y <= _from_y - DROP_DONE && System.Math.Abs(speed_up) < 0.01f) {
                    arrive(x: x, y: y, z: z);
                }
                return give(code: 17, held: WalkButtons.None, value: down, limit: DROP_DONE);
            }
            if (y <= _from_y - DROP_START) {
                begin(phase: Phase.Air, time: time);
                return give(code: 18, held: WalkButtons.None, value: down, limit: DROP_START);
            }
            return give(code: 19, held: WalkButtons.Up, value: down, limit: DROP_START);
        }

        // A jump: b is held till the body would come down at the target.
        WalkButtons jump(float x, float y, float z, float turn, float far, bool past, float speed, float speed_up, bool grounded, double time) {
            if (_phase != Phase.Air) {
                bool ready = _long ? (Gone >= JUMP_RUN && speed >= LONG_SPEED) || Gone >= LONG_LAST : (Gone >= JUMP_RUN && speed >= JUMP_SPEED) || Gone >= JUMP_LAST;
                if (grounded && ready) {
                    begin(phase: Phase.Air, time: time);
                    return give(code: 20, held: WalkButtons.Run | WalkButtons.Up | WalkButtons.Jump, value: Gone, limit: JUMP_RUN);
                }
                return give(code: 21, held: WalkButtons.Run | WalkButtons.Up, value: Gone, limit: JUMP_RUN);
            }
            if (grounded && time - _phase_time >= JUMP_LAND) {
                float landed = (float)(time - _phase_time);
                begin(phase: Phase.Rest, time: time);
                return give(code: 22, held: WalkButtons.None, value: landed, limit: (float)JUMP_LAND);
            }
            float left = past ? -far : far;
            float over = (y - FEET) - _stand;
            if (_long) {
                // A long jump (13.31): the button is held for the time of the flight that the ways made sure of, from the speed
                // and the way left when the body goes up.
                if (_hold < 0f) {
                    _hold = JumpFlight.HoldFor(air_time: left / (speed > 1f ? speed : 1f), rise: -over);
                    if (_hold < 0f) {
                        _hold = JumpFlight.FULL_HOLD;
                    }
                }
                float in_air = (float)(time - _phase_time);
                return give(code: 27, held: in_air < _hold ? WalkButtons.Run | WalkButtons.Up | WalkButtons.Jump : WalkButtons.Run | WalkButtons.Up, value: in_air, limit: _hold);
            }
            float lands = speed * (JumpFlight.TimeLeft(speed_up: speed_up, over: over, cut: true) + AIR_MORE);
            if (!_let_go) {
                if (lands >= left || (speed_up < 0f && time - _phase_time > 0.1)) {
                    _let_go = true;
                    _let_go_time = time;
                }
            }
            bool at_cap = _cap < Ways.HIGH_SPEED && speed >= _cap && time - _phase_time >= CAP_AFTER;
            if (!_let_go) {
                if (at_cap) {
                    return give(code: 26, held: WalkButtons.Up | WalkButtons.Jump, value: speed, limit: _cap);
                }
                return give(code: 23, held: WalkButtons.Run | WalkButtons.Up | WalkButtons.Jump, value: lands, limit: left);
            }
            float comes = speed * JumpFlight.TimeLeft(speed_up: speed_up, over: over, cut: false);
            if (time - _let_go_time > JumpFlight.CUT_LAG + 0.03 && comes > left + PAST_ROOM) {
                return give(code: 24, held: WalkButtons.Run, value: comes, limit: left + PAST_ROOM);
            }
            if (at_cap) {
                return give(code: 26, held: WalkButtons.Up, value: speed, limit: _cap);
            }
            return give(code: 25, held: WalkButtons.Run | WalkButtons.Up, value: comes, limit: left + PAST_ROOM);
        }
    }
}
