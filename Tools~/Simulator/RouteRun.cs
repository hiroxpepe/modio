// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using Modio.Core;
using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;
using Modio.Measure;

namespace Modio.Simulator {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// One run of the choices of an NPC (docs/route_sim_spec.md 3): look, choose by the code of the game, and take the move as done. It has no
    /// speed, no fall and no touch of a box, and says nothing of how a body gets there. No garbage from the first look to the end.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class RouteRun {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far the heading goes in a frame, in degrees, and how long the frame is, in seconds (the logs of 2026-12-22).</summary>
        const float FRAME = 0.009f, TURN_STEP = Walk.TURN_SPEED * FRAME;

        /// <summary>The pitch of the looks and of the panels along a line, in m.</summary>
        const float LOOK_PITCH = 0.25f, PANEL_PITCH = 0.05f;

        /// <summary>The seconds that the mind is told: the speed of a run, and the time of a jump, a drop and a climb (the logs of 2026-12-22).</summary>
        const float RUN_SPEED = 4f, JUMP_TIME = 1.3f, DROP_TIME = 1.2f, CLIMB_TIME = 1.3f;

        /// <summary>How far the body is put on in one step till it is over the top of a climb, and how many steps there are.</summary>
        const float OVER_STEP = 0.05f;

        const int OVER_STEPS = 80;

        /// <summary>How many turns of a frame may come one after the other: four times all the way round.</summary>
        const int MOST_TURNS = 1400;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The most moves of a run: more is a loop.</summary>
        public const int MOST_MOVES = 300;

        /// <summary>How many classes there are of what takes a top out of a pick (docs/route_sim_spec.md 11.1).</summary>
        public const int CUTS = (int)NextMove.Cut.Picked + 1;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly RouteWorld _world;
        readonly Trail _trail;
        readonly RouteChoice _choice;
        readonly RouteEye _eye;
        readonly Climb _climb;
        readonly IRouteMind _mind;
        readonly HashSet<int> _path;

        /// <summary>How many times the body came to each panel.</summary>
        readonly int[] _comes;

        readonly RouteMove[] _moves = new RouteMove[MOST_MOVES];

        /// <summary>How many tops were in each class, over the picks.</summary>
        readonly int[] _cuts = new int[CUTS];

        /// <summary>The body: its place, its feet, its heading, and the panel under it.</summary>
        float _x, _feet, _z, _heading;

        int _cell = -1;

        /// <summary>The seconds of the run, for the mind only.</summary>
        double _time;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the NPC of a run, with nothing seen. All the memory of the run is made here.</summary>
        public RouteRun(RouteWorld world, IRouteMind mind, NextMove.Rules off = NextMove.Rules.None) {
            _world = world;
            _mind = mind;
            Known = new Known(truth: world.Tree, world: world.Boxes);
            _trail = new Trail(tree: world.Tree, known: Known);
            _choice = new RouteChoice(trail: _trail, tree: world.Tree, table: world.Table, ways: world.Ways, joins: world.Joins);
            _choice.Round.LookHalfYaw = RouteEye.HALF_YAW;
            _choice.Off = off;
            _eye = new RouteEye(know: Known, goal: world.Goal);
            _climb = new Climb(ways: world.Ways);
            _path = new HashSet<int>(world.Cells.Count);
            _comes = new int[world.Cells.Count];
            _x = world.X;
            _feet = world.Feet;
            _z = world.Z;
            _heading = world.Heading;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>What the NPC of the run knows.</summary>
        public Known Known { get; }

        /// <summary>True when the goal was got to.</summary>
        public bool Reached { get; private set; }

        /// <summary>How many moves were made.</summary>
        public int Moves { get; private set; }

        /// <summary>How many picks from row 3 on were made.</summary>
        public int Picks { get; private set; }

        /// <summary>How many looks the eye made.</summary>
        public int Looks { get; private set; }

        /// <summary>The panels that were gone over.</summary>
        public HashSet<int> Path => _path;

        /// <summary>The last leaf that the body was at rest in.</summary>
        public int Leaf { get; private set; } = Tree.NO_LEAF;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>The move with the number, from 0.</summary>
        public RouteMove MoveAt(int index) {
            return _moves[index];
        }

        /// <summary>How many tops were in the class, over the picks from row 3 on.</summary>
        public int CountOf(NextMove.Cut cut) {
            return _cuts[(int)cut];
        }

        /// <summary>The part of the area gone over that the body came to more than one time.</summary>
        public float Again() {
            float all = 0f, again = 0f;
            for (int cell = 0; cell < _comes.Length; cell++) {
                float size = _world.Cells.Size(cell: cell);
                all += _comes[cell] > 0 ? size * size : 0f;
                again += _comes[cell] > 1 ? size * size : 0f;
            }
            return all <= 0f ? 0f : again / all;
        }

        /// <summary>Makes the run, from the start to its end.</summary>
        public void Go() {
            look(up: 0f, grounded: true);
            comeTo();
            Leaf = _world.Joins.NearFloor(x: _x, feet: _feet, z: _z);
            int turns = 0;
            while (Leaf != Tree.NO_LEAF && !Reached && Moves < MOST_MOVES && turns < MOST_TURNS) {
                _trail.Note.Clear();
                _choice.Begin(x: _x, z: _z, heading: _heading, mind: _mind, time: _time);
                _choice.StandOn(leaf: Leaf);
                bool turning = _choice.Round.Turn(leaf: Leaf, heading: _heading, held: out WalkButtons held) == LookRound.Aim.On;
                RouteChoice.Answer answer = turning ? RouteChoice.Answer.Turn : _choice.Pick(leaf: Leaf, heading: _heading, held: out held);
                if (answer == RouteChoice.Answer.Nothing) {
                    return;
                }
                if (answer == RouteChoice.Answer.Turn) {
                    turns++;
                    turn(by: held == WalkButtons.Right ? TURN_STEP : -TURN_STEP);
                    continue;
                }
                turns = 0;
                keepCuts();
                make(way: _choice.Way);
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Counts what took the tops out of the pick that was just made.</summary>
        void keepCuts() {
            if (_choice.Row < NextMove.BLOCK) {
                return;
            }
            Picks++;
            for (int top = 0; top < _world.Table.Tops; top++) {
                _cuts[(int)_choice.CutOf(top: top)]++;
            }
        }

        /// <summary>Makes the move that was picked, and keeps what it was.</summary>
        void make(List<Step> way) {
            Step end = way.Count == 0 ? new Step(move: CellMove.Run, leaf: _trail.HomeLeaf, length: 0f) : way[way.Count - 1];
            _moves[Moves++] = new RouteMove(row: _choice.Row, tops: _choice.Tops, step: end, top: _world.Tree.TopKey(leaf: end.Leaf));
            if (way.Count == 0) {
                runTo(x: _trail.HomeX, z: _trail.HomeZ);
                Reached = true;
                return;
            }
            for (int at = 0; at < way.Count && !Reached; at++) {
                step(step: way[at], before_climb: at + 1 < way.Count && way[at + 1].Move == CellMove.Climb, climb_to: end.Leaf);
            }
            int leaf = _world.Joins.NearFloor(x: _x, feet: _feet, z: _z);
            Leaf = leaf == Tree.NO_LEAF ? end.Leaf : leaf;
        }

        /// <summary>Makes one step, and tells the mind that it is done.</summary>
        void step(Step step, bool before_climb, int climb_to) {
            double begun = _time;
            _world.Tree.Middle(leaf: step.Leaf, x: out float to_x, z: out float to_z);
            switch (step.Move) {
                case CellMove.Run:
                    if (before_climb) {
                        _world.Tree.Middle(leaf: climb_to, x: out float block_x, z: out float block_z);
                        placeBefore(from_x: to_x, from_z: to_z, block_x: block_x, block_z: block_z, to_x: out to_x, to_z: out to_z);
                    }
                    runTo(x: to_x, z: to_z);
                    _feet = _world.Tree.LowUp(leaf: step.Leaf);
                    break;
                case CellMove.Climb:
                    climb(leaf: step.Leaf, block_x: to_x, block_z: to_z);
                    break;
                default:
                    cross(step: step, to_x: to_x, to_z: to_z);
                    break;
            }
            _mind.Tell(move: step.Move, failed: false, seconds: (float)(_time - begun));
            comeTo();
        }

        /// <summary>The place before the block that Climb gives for the leaf that the climb is made from; the place itself when it gives none.</summary>
        void placeBefore(float from_x, float from_z, float block_x, float block_z, out float to_x, out float to_z) {
            float aim = Climb.AimOf(from_x: from_x, from_z: from_z, block_x: block_x, block_z: block_z);
            if (!_climb.Place(x: from_x, z: from_z, feet: _feet, aim: aim, block_x: block_x, block_z: block_z, to_x: out to_x, to_z: out to_z)) {
                to_x = from_x;
                to_z = from_z;
            }
        }

        /// <summary>A straight run: the body faces the place, looks all along the line, and goes over the panels under it. It ends at the goal, when the line goes by it.</summary>
        void runTo(float x, float z) {
            float from_x = _x, from_z = _z;
            float length = Flat.Distance(from_x: from_x, from_z: from_z, to_x: x, to_z: z);
            if (length < 0.001f) {
                return;
            }
            face(heading: Flat.Bearing(from_x: from_x, from_z: from_z, to_x: x, to_z: z));
            _time += length / RUN_SPEED;
            int parts = (int)MathF.Ceiling((length / PANEL_PITCH) - 0.001f);
            float looked = 0f;
            for (int part = 1; part <= parts && !Reached; part++) {
                float gone = part == parts ? length : part * PANEL_PITCH;
                _x = from_x + ((x - from_x) * gone / length);
                _z = from_z + ((z - from_z) * gone / length);
                comeTo();
                if (gone - looked >= LOOK_PITCH - 0.001f || part == parts) {
                    looked = gone;
                    look(up: 0f, grounded: true);
                }
                Reached = _eye.Found && _world.Goal.Reached(x: _x, feet: _feet, z: _z);
            }
        }

        /// <summary>A jump or a drop: the eye looks along the line at the height that JumpFlight gives, and the body comes down at the leaf.</summary>
        void cross(Step step, float to_x, float to_z) {
            float from_x = _x, from_z = _z, up = _world.Tree.LowUp(leaf: step.Leaf), rise = up - _feet;
            float length = Flat.Distance(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z);
            face(heading: Flat.Bearing(from_x: from_x, from_z: from_z, to_x: to_x, to_z: to_z));
            bool jump = step.Move == CellMove.Jump;
            float run = Ways.Fast(length: length, rise: rise) ? Ways.FAST_RUN : Ways.JUMP_RUN;
            float hold = jump ? JumpFlight.HoldFor(air_time: (length - run) / Ways.FAST_OFF, rise: rise) : 0f;
            hold = hold < 0f ? JumpFlight.FULL_HOLD : hold;
            float air = jump ? JumpFlight.AirTime(hold: hold, rise: rise) : 0f;
            for (float gone = LOOK_PITCH; gone < length; gone += LOOK_PITCH) {
                _x = from_x + ((to_x - from_x) * gone / length);
                _z = from_z + ((to_z - from_z) * gone / length);
                float part = (gone - run) / (length - run);
                look(up: jump && part > 0f ? JumpFlight.HeightAt(hold: hold, time: part * air) : 0f, grounded: false);
            }
            _x = to_x;
            _z = to_z;
            _feet = up;
            _time += jump ? JUMP_TIME : DROP_TIME;
            look(up: 0f, grounded: true);
        }

        /// <summary>A climb: from the place before the block straight on till the middle of the body is over the top, where Climb ends.</summary>
        void climb(int leaf, float block_x, float block_z) {
            float aim = Climb.AimOf(from_x: _x, from_z: _z, block_x: block_x, block_z: block_z);
            if (_climb.Place(x: _x, z: _z, feet: _feet, aim: aim, block_x: block_x, block_z: block_z, to_x: out float place_x, to_z: out float place_z)) {
                _x = place_x;
                _z = place_z;
            }
            face(heading: aim);
            Flat.Ray(heading: aim, across: out float across, ahead: out float ahead);
            float top = _world.Tree.LowUp(leaf: leaf), x = _x, z = _z;
            for (int on = 0; on < OVER_STEPS && !_world.Ways.OverTop(x: x, z: z, top: top); on++) {
                x += across * OVER_STEP;
                z += ahead * OVER_STEP;
            }
            bool over = _world.Ways.OverTop(x: x, z: z, top: top);
            _x = over ? x : block_x;
            _z = over ? z : block_z;
            _feet = top;
            _time += CLIMB_TIME;
            look(up: 0f, grounded: true);
        }

        /// <summary>Turns the body to the heading, a frame at a time, the short way round.</summary>
        void face(float heading) {
            float left = Flat.Turn(from: _heading, to: heading);
            while (MathF.Abs(left) > TURN_STEP) {
                turn(by: left > 0f ? TURN_STEP : -TURN_STEP);
                left = Flat.Turn(from: _heading, to: heading);
            }
            _heading = heading;
            look(up: 0f, grounded: true);
        }

        /// <summary>One frame of a turn, with its look.</summary>
        void turn(float by) {
            _heading = Flat.Wrap(angle: _heading + by);
            _time += FRAME;
            look(up: 0f, grounded: true);
        }

        /// <summary>One look of the eye, with the feet up over the floor by the height. When the goal comes into sight, the choice is told.</summary>
        void look(float up, bool grounded) {
            Looks++;
            if (_eye.Look(x: _x, feet: _feet + up, z: _z, heading: _heading, fear: _mind.Doors.Fear, grounded: grounded)) {
                _choice.SeeHome(home_x: _world.Goal.X, home_z: _world.Goal.Z, home_y: _world.Goal.Y);
            }
        }

        /// <summary>The panel under the body is gone over; to come back to it is one time more.</summary>
        void comeTo() {
            int cell = PanelPath.CellAt(cells: _world.Cells, x: _x, feet: _feet, z: _z);
            if (cell < 0 || cell == _cell) {
                return;
            }
            _cell = cell;
            _comes[cell]++;
            _path.Add(cell);
        }
    }
}
