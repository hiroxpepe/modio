// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Core.Mind {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The look round of the guide, one time at each place (docs/modio_spec.md 13.4.5 row 6): the body is turned till the eye has covered every
    /// side, or till there is a place to go to. The habit of the run (rule G) says how the look round is made.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class LookRound {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How many calls of a turn go by between two looks for a move.</summary>
        const int TURN_LOOK = 12;

        /// <summary>How near to the heading that is aimed at the body is turned (degrees).</summary>
        const float AIM_ROOM = 4f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Trail _trail;
        readonly Tree _tree;
        readonly NextMove _next;
        readonly MindUse _use;
        readonly EdgeNotes _notes;

        /// <summary>The leaf where the look round is made.</summary>
        int _look_place = Tree.NO_LEAF;

        /// <summary>The heading that the body is turned to.</summary>
        float? _aim;

        /// <summary>How many calls of the turn have gone by.</summary>
        int _turn_calls;

        bool _first_turn;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the look round for a guide.</summary>
        public LookRound(Trail trail, Tree tree, NextMove next, MindUse use) {
            _trail = trail;
            _tree = tree;
            _next = next;
            _use = use;
            _notes = new EdgeNotes(trail: trail, tree: tree);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Enums [noun]

        /// <summary>The state of a turn: no turn, a turn that goes on, or a turn that has just ended.</summary>
        public enum Aim { None, On, Done }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The look of the eye that covers the directions that are looked at.</summary>
        public Look Look { get; } = new Look();

        /// <summary>The half of the yaw of the eye, in degrees: the look round covers the directions within it.</summary>
        public float LookHalfYaw { get; set; } = 90f;

        /// <summary>True when only Home ends the turn before its end, and not a top to go to (docs/route_sim_spec.md 11.2): never in the game.</summary>
        public bool Whole { get; set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// The turn that is made at the call: On with the button of the turn, Done when the turn has just ended (the look then covers
        /// the heading that was aimed at), None when there is no turn.
        /// </summary>
        public Aim Turn(int leaf, float heading, out WalkButtons held) {
            held = WalkButtons.None;
            if (_aim is null) {
                return Aim.None;
            }
            float diff = Flat.Wrap(angle: _aim.Value - heading);
            _turn_calls++;
            bool found = _turn_calls % TURN_LOOK == 0 && (!Whole || _trail.HomeKnown) && _next.Has(leaf: leaf);
            if (System.Math.Abs(diff) > AIM_ROOM && !found) {
                held = diff > 0f ? WalkButtons.Right : WalkButtons.Left;
                return Aim.On;
            }
            Look.Cover(heading_degrees: found ? heading : _aim.Value, half_yaw: LookHalfYaw);
            _aim = null;
            return Aim.Done;
        }

        /// <summary>Begins the next turn at the place, with the button of it. False when the place is looked round.</summary>
        public bool Begin(int leaf, float heading, out WalkButtons held) {
            held = WalkButtons.None;
            if (_trail.Looked.Has(leaf: leaf)) {
                return false;
            }
            if (_look_place != leaf) {
                Look.NewPlace();
                _look_place = leaf;
                _first_turn = true;
            }
            Look.Cover(heading_degrees: heading, half_yaw: LookHalfYaw);
            float? toward = null;
            if (_first_turn && _use.LookWay == 3 && _trail.HomeKnown && _tree.Stand(leaf: leaf, x: out float place_x, z: out float place_z)) {
                toward = Flat.Bearing(from_x: place_x, from_z: place_z, to_x: _trail.HomeX, to_z: _trail.HomeZ);
            } else if (_first_turn && _use.LookWay == 2) {
                toward = heading + 180f;
            }
            _first_turn = false;
            float? turn = Look.Next(heading_degrees: heading, edge_in_view: false, home_in_view: false, toward: toward);
            if (turn is null) {
                _trail.Looked.Set(leaf: leaf);
                return false;
            }
            _aim = heading + turn.Value;
            _turn_calls = 0;
            held = turn.Value > 0f ? WalkButtons.Right : WalkButtons.Left;
            Note note = _trail.Note;
            note.Write(text: "turn ");
            note.Put(value: (int)System.Math.Round(turn.Value));
            note.Write(text: " leaf ");
            note.Put(value: leaf);
            _notes.Around(leaf: leaf);
            return true;
        }

        /// <summary>Puts in the note at the end of the guide the counts of what is known, so that the cause can be read.</summary>
        public void PutEnd() {
            _notes.End();
        }
    }
}
