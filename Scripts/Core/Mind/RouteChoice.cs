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
    /// The choice of an NPC (docs/modio_spec.md 13.4.5): the order in which the rows are read, the look round and the line of no, with what
    /// is kept for them. It moves no body and gives no button of a walk, so the guide and the route simulator (docs/route_sim_spec.md) both
    /// call it, and there is only one of it.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class RouteChoice {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room of a way: a run and a crossing.</summary>
        const int WAY_ROOM = 8;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly Tree _tree;
        readonly Joins _joins;
        readonly Trail _trail;
        readonly NextMove _next;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the choice for a guide or for the simulator.</summary>
        public RouteChoice(Trail trail, Tree tree, StepTable table, Ways ways, Joins joins) {
            _trail = trail;
            _tree = tree;
            _joins = joins;
            _next = new NextMove(trail: trail, tree: tree, table: table, ways: ways);
            Use = new MindUse();
            Round = new LookRound(trail: trail, tree: tree, next: _next, use: Use);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Enums [noun]

        /// <summary>What a pick gave: a move in the way, a turn of the look round, or nothing to go to at all.</summary>
        public enum Answer { Move, Turn, Nothing }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The move that was picked: a run and a crossing, or one of them; empty when Home is walked to.</summary>
        public List<Step> Way { get; } = new List<Step>(WAY_ROOM);

        /// <summary>The look round.</summary>
        public LookRound Round { get; }

        /// <summary>What the mind gives.</summary>
        public MindUse Use { get; }

        /// <summary>The row of 13.4.5 that the last move was picked from.</summary>
        public int Row => _next.Row;

        /// <summary>How many tops were in that row.</summary>
        public int Tops => _next.Tops;

        /// <summary>The rules that the route simulator takes off (docs/route_sim_spec.md 11.2): none in the game.</summary>
        public NextMove.Rules Off {
            get => _next.Off;
            set {
                _next.Off = value;
                Round.Whole = (value & NextMove.Rules.Early) != 0;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>The start of each call: the sense of forward is kept, and the mind gives its doors, its seed and its want.</summary>
        public void Begin(float x, float z, float heading, IRouteMind? mind, double time) {
            _trail.Forward.Set(heading_degrees: heading);
            _trail.Forward.Reach(x: x, z: z);
            if (mind is null) {
                return;
            }
            Use.Take(mind: mind, time: time, note: _trail.Note);
            _next.Doors = mind.Doors;
            _next.Seed = mind.Seed;
            _next.Wants = Use.WantsTop;
            Round.Look.LeftOnTie = Use.LookWay == 1;
        }

        /// <summary>The body is at rest in the leaf: the leaf and its top are stood on.</summary>
        public void StandOn(int leaf) {
            _trail.Stood.Set(leaf: leaf);
            _trail.StoodTops.Set(key: _tree.TopKey(leaf: leaf));
        }

        /// <summary>The next move from the leaf, by the order of 13.4.5. With a turn, held is the button of it.</summary>
        public Answer Pick(int leaf, float heading, out WalkButtons held) {
            held = WalkButtons.None;
            if (Round.Whole && !_trail.HomeKnown && Round.Begin(leaf: leaf, heading: heading, held: out held)) {
                return Answer.Turn;
            }
            if (_next.Find(leaf: leaf, give: 0, way: Way)) {
                return Answer.Move;
            }
            if (Round.Begin(leaf: leaf, heading: heading, held: out held)) {
                return Answer.Turn;
            }
            for (int give = 0; give <= Line.MOST_GIVE; give++) {
                if ((give > 0 && _next.Find(leaf: leaf, give: give, way: Way)) || _next.FindLater(leaf: leaf, give: give, way: Way)) {
                    return Answer.Move;
                }
            }
            return Answer.Nothing;
        }

        /// <summary>Why the top of the table was not in the last pick.</summary>
        public NextMove.Cut CutOf(int top) {
            return _next.CutOf(top: top);
        }

        /// <summary>
        /// Home is seen at the place given, at the height given or on the highest top under it (docs/modio_spec.md 13.4). The tops that were used
        /// up are free again, one time in a run (13.4.5).
        /// </summary>
        public void SeeHome(float home_x, float home_z, float home_y) {
            if (!_trail.HomeKnown) {
                _trail.UsedTops.Clear();
            }
            _trail.HomeX = home_x;
            _trail.HomeZ = home_z;
            _trail.HomeKnown = true;
            float feet = _tree.TopUnder(x: home_x, z: home_z, low: float.MinValue, high: home_y);
            _trail.HomeLeaf = float.IsNegativeInfinity(feet) ? Tree.NO_LEAF : _joins.NearFloor(x: home_x, feet: feet, z: home_z);
        }
    }
}
