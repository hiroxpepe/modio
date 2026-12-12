// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Enums [noun]

    /// <summary>The buttons a walk gives (TASK-058): Run is y, Jump is b.</summary>
    [System.Flags]
    public enum WalkButtons { None = 0, Up = 1, Left = 2, Right = 4, Run = 8, Jump = 16, Down = 32 }

    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Gives the buttons for one step over the cells (TASK-058, §11.4).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class CellWalk {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The most a turn may be off, in degrees, to go on.</summary>
        const float TURN_ROOM = 1f;

        /// <summary>How far a climb must go up to be up.</summary>
        const float CLIMB_UP = 0.8f;

        /// <summary>The longest time of a climb, in seconds.</summary>
        const double CLIMB_TIME = 6;

        /// <summary>How far the body runs before the jump button.</summary>
        const float JUMP_RUN = 0.45f;

        /// <summary>How long the jump button is held, in seconds.</summary>
        const double JUMP_HOLD = 0.35;

        /// <summary>How near the target the body lets go in the air.</summary>
        const float LET_GO = 0.2f;

        /// <summary>How long after the jump the ground ends it, in seconds.</summary>
        const double JUMP_LAND = 0.5;

        /// <summary>The longest time of a jump, in seconds.</summary>
        const double JUMP_TIME = 3;

        /// <summary>The longest rest, in seconds.</summary>
        const double REST_TIME = 2;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The step now.</summary>
        CellStep _step;

        /// <summary>The phase now.</summary>
        Phase _phase;

        /// <summary>The target, across and ahead.</summary>
        float _target_x, _target_z;

        /// <summary>The place at the end of the turn.</summary>
        float _from_x, _from_y, _from_z;

        /// <summary>The way taken at the end of the turn, across and ahead (of length 1).</summary>
        float _way_x, _way_z;

        /// <summary>The time of Begin, and the time the phase began.</summary>
        double _begun, _phase_time;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Enums [noun]

        /// <summary>The phase of a step.</summary>
        enum Phase { Turn, Go, Jump, Air, Rest }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>True when the step is done.</summary>
        public bool Done { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Starts a step from the place of the body.</summary>
        public void Begin(CellStep step, float x, float y, float z, double time) {
            _step = step;
            _phase = Phase.Turn;
            _target_x = step.I + 0.5f;
            _target_z = step.J + 0.5f;
            _begun = time;
            _phase_time = time;
            Done = false;
            takeWay(x: x, y: y, z: z);
        }

        /// <summary>Starts a walk from the place of the body to the place (target_x, target_z), not to the middle of a cell.</summary>
        public void BeginTo(float target_x, float target_z, float x, float y, float z, double time) {
            int i = (int)System.Math.Floor(target_x);
            int j = (int)System.Math.Floor(target_z);
            Begin(step: new CellStep(move: CellMove.Walk, i: i, k: (int)System.Math.Ceiling(y), j: j, cells: 1), x: x, y: y, z: z, time: time);
            _target_x = target_x;
            _target_z = target_z;
            takeWay(x: x, y: y, z: z);
        }

        /// <summary>The buttons for now.</summary>
        public WalkButtons Next(float x, float y, float z, float heading, bool grounded, bool still, double time) {
            if (Done) {
                return WalkButtons.None;
            }
            if (_phase == Phase.Turn) {
                float way = (float)(System.Math.Atan2(_target_x - x, _target_z - z) * 180.0 / System.Math.PI);
                float turn = turnOf(from: heading, to: way);
                if (turn > TURN_ROOM) {
                    return WalkButtons.Right;
                }
                if (turn < -TURN_ROOM) {
                    return WalkButtons.Left;
                }
                takeWay(x: x, y: y, z: z);
                begin(phase: Phase.Go, time: time);
            }
            float left = ((_target_x - x) * _way_x) + ((_target_z - z) * _way_z);
            float gone = ((x - _from_x) * _way_x) + ((z - _from_z) * _way_z);
            switch (_phase) {
                case Phase.Go:
                    switch (_step.Move) {
                        case CellMove.Climb:
                            if ((y > _from_y + CLIMB_UP && left <= 0f) || time - _begun > CLIMB_TIME) {
                                begin(phase: Phase.Rest, time: time);
                                return WalkButtons.None;
                            }
                            return WalkButtons.Run | WalkButtons.Up;
                        case CellMove.Jump:
                            if (gone >= JUMP_RUN) {
                                begin(phase: Phase.Jump, time: time);
                                return WalkButtons.Run | WalkButtons.Up | WalkButtons.Jump;
                            }
                            return WalkButtons.Run | WalkButtons.Up;
                        default:
                            if (left <= 0f) {
                                begin(phase: Phase.Rest, time: time);
                                return WalkButtons.None;
                            }
                            return WalkButtons.Up;
                    }
                case Phase.Jump:
                    if (time - _phase_time < JUMP_HOLD) {
                        return WalkButtons.Run | WalkButtons.Up | WalkButtons.Jump;
                    }
                    _phase = Phase.Air;
                    return air(left: left, grounded: grounded, time: time);
                case Phase.Air:
                    return air(left: left, grounded: grounded, time: time);
                default:
                    if ((grounded && still) || time - _phase_time > REST_TIME) {
                        Done = true;
                    }
                    return WalkButtons.None;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // The turn from one way to another, from -180 to 180 degrees.
        static float turnOf(float from, float to) {
            float turn = (to - from) % 360f;
            if (turn > 180f) {
                turn -= 360f;
            }
            if (turn < -180f) {
                turn += 360f;
            }
            return turn;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        void begin(Phase phase, double time) {
            _phase = phase;
            _phase_time = time;
        }

        void takeWay(float x, float y, float z) {
            _from_x = x;
            _from_y = y;
            _from_z = z;
            float across = _target_x - x;
            float ahead = _target_z - z;
            float length = (float)System.Math.Sqrt((across * across) + (ahead * ahead));
            _way_x = length > 0.0001f ? across / length : 0f;
            _way_z = length > 0.0001f ? ahead / length : 1f;
        }

        WalkButtons air(float left, bool grounded, double time) {
            double since = time - _phase_time;
            if ((grounded && since > JUMP_LAND) || since > JUMP_TIME) {
                begin(phase: Phase.Rest, time: time);
                return WalkButtons.None;
            }
            return left > LET_GO ? WalkButtons.Run | WalkButtons.Up : WalkButtons.None;
        }
    }
}
