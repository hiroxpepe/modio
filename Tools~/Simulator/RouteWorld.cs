// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.Route;
using Modio.Core.World;

namespace Modio.Simulator {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// What all the runs of a level read and none of them changes (docs/route_sim_spec.md 3): the boxes, the tree, the table of the steps, the
    /// panels, the place of the start and the goal.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class RouteWorld {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the world of a level, with the table of its steps.</summary>
        public RouteWorld(float[,] boxes, float x, float feet, float z, float heading, IRouteGoal goal) {
            var world = new LeafWorld(boxes: boxes);
            Boxes = boxes;
            Tree = world.Know.Truth;
            Table = world.Table;
            Joins = new Joins(tree: Tree);
            Ways = new Ways(tree: Tree, joins: Joins);
            Cells = new PlaneCells(boxes: boxes);
            Goal = goal;
            X = x;
            Feet = feet;
            Z = z;
            Heading = heading;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The boxes of the level.</summary>
        public float[,] Boxes { get; }

        /// <summary>The one true tree.</summary>
        public Tree Tree { get; }

        /// <summary>The steps of every floor leaf.</summary>
        public StepTable Table { get; }

        /// <summary>The joins of the leaves.</summary>
        public Joins Joins { get; }

        /// <summary>The ways of the body.</summary>
        public Ways Ways { get; }

        /// <summary>The panels.</summary>
        public PlaneCells Cells { get; }

        /// <summary>What the runs are for.</summary>
        public IRouteGoal Goal { get; }

        /// <summary>The start, across.</summary>
        public float X { get; }

        /// <summary>The height of the feet at the start.</summary>
        public float Feet { get; }

        /// <summary>The start, ahead.</summary>
        public float Z { get; }

        /// <summary>The heading at the start, in degrees.</summary>
        public float Heading { get; }
    }
}
