// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Modio.Measure;

namespace Modio.Simulator {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The world of a level from a move log of the PC (docs/route_sim_spec.md 3 rows 1 to 3).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class RouteLog {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>The boxes, the first place on the ground, and Home from the marks of the log or the one that is given. An error names the log when one is not there.</summary>
        public static RouteWorld World(string name, string[] lines, float[]? home) {
            float[,] boxes = RunLog.Boxes(lines: lines);
            if (boxes.GetLength(0) == 0) {
                throw new InvalidDataException(name + ": no line of boxes");
            }
            float[]? place = home ?? RunLog.Marks(lines: lines)?.Home;
            if (place == null) {
                throw new InvalidDataException(name + ": no Home in the marks, and none given by --home");
            }
            List<TraceRecord> records = RunLog.Records(lines: lines);
            TraceRecord? start = records.FirstOrDefault(record => record.Grounded);
            if (start == null) {
                throw new InvalidDataException(name + ": no record on the ground");
            }
            return new RouteWorld(boxes: boxes, x: start.X, feet: start.Y - BoxOrder.FEET, z: start.Z, heading: start.Heading, goal: new HomeGoal(x: place[0], y: place[1], z: place[2]));
        }
    }
}
