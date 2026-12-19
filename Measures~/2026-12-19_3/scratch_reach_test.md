# The test that made `reach_plans.log`

This is the trial test of 2026-12-19 as it was run. It is kept as a record only. The same measure is now in the project: the test `ReachMeasureTests` (`Tests~/CoreTests/ReachMeasureTests.cs`) and its logic in `Tools~/Measure/Reach.cs`. To make the measure again after a change: run `dotnet test Tests~/CoreTests/CoreTests.csproj --no-restore -nologo --filter "Name~Reach_Plans" --logger "console;verbosity=detailed"`, and take the lines that start with `L1`, `L2` and `L3`.

```csharp
        [TestCase(1, 0f), TestCase(2, -5f), TestCase(3, 5f)]
        public void Scratch_Reach(int number, float home_feet) {
            DeskLevel level = DeskLevel.Of(number: number);
            float[,] boxes = level.Boxes;
            var lines = new List<string>();
            for (uint run = 1u; run <= 12u; run++) {
                Known know = Make(boxes: boxes);
                var mind = new StubMind { Seed = run * SEED_STEP };
                mind.Start(entry: (int)(run % 4u));
                var guide = new Guide(known: know) { Mind = mind };
                var body = new DeskHuman(boxes: boxes, x: 0f, y: DeskHuman.FEET, z: 0f, heading: 0f, speed_x: 0f, speed_y: 0f, speed_z: 0f);
                var places = new float[512 * 3];
                float last_x = -999f, last_z = -999f; int last_count = -1; bool met = false;
                for (int frame = 0; frame < RUN_FRAMES && !met && !guide.Ended; frame++) {
                    know.Look(eye_x: body.X, eye_y: body.Y + EYE_UP, eye_z: body.Z, heading_degrees: body.Heading, reach: REACH, half_yaw: HALF_YAW, half_pitch: HALF_PITCH);
                    if (!guide.HomeKnown && know.SeesColumn(x: level.HomeX, z: level.HomeZ)) guide.SeeHome(home_x: level.HomeX, home_z: level.HomeZ);
                    WalkButtons held = guide.Next(x: body.X, y: body.Y, z: body.Z, heading: body.Heading, speed: body.Speed, speed_up: body.SpeedUp, grounded: body.Grounded, time: frame * (double)DeskHuman.FRAME);
                    body.Step(held: held);
                    int count = guide.WayPlaces(into: places);
                    if (count > 0 && body.Grounded) {
                        float ex = places[(count - 1) * 3], ez = places[((count - 1) * 3) + 2];
                        if (Math.Abs(ex - last_x) > 0.01f || Math.Abs(ez - last_z) > 0.01f) {
                            last_x = ex; last_z = ez; last_count = count;
                            double far = Math.Sqrt(Math.Pow(ex - body.X, 2) + Math.Pow(ez - body.Z, 2));
                            var onway = new HashSet<int>(); 
                            for (int n = 0; n < count; n++) { int b = boxUnder(boxes: boxes, x: places[n * 3], y: places[(n * 3) + 1], z: places[(n * 3) + 2]); if (b >= 0) onway.Add(b); }
                            int near = 0, near_used = 0; int first_box = -1;
                            for (int b = 0; b < boxes.GetLength(0); b++) {
                                float top = boxes[b, 1] + boxes[b, 4];
                                double d = Math.Sqrt(Math.Pow(boxes[b, 0] - body.X, 2) + Math.Pow(boxes[b, 2] - body.Z, 2));
                                bool floor = boxes[b, 3] >= 8f;
                                if (!floor && d <= 5.0 && top - (body.Y - DeskHuman.FEET) <= 1.5f && top - (body.Y - DeskHuman.FEET) >= -3f && Math.Abs(top - (body.Y - DeskHuman.FEET)) > 0.05f) { near++; if (onway.Contains(b)) near_used++; }
                            }
                            lines.Add("L" + number + " run " + run + " home " + (guide.HomeKnown ? 1 : 0) + " t " + (frame / 120.0).ToString("0.0") + " leaves " + count + " end_far " + far.ToString("0.0") + " boxes_on_way " + onway.Count + " near_boxes " + near + " near_used " + near_used);
                        }
                    }
                    double across = Math.Sqrt(Math.Pow(body.X - level.HomeX, 2) + Math.Pow(body.Z - level.HomeZ, 2));
                    met = across <= HOME_NEAR && Math.Abs(body.Y - DeskHuman.FEET - home_feet) <= HOME_UP;
                }
            }
            System.IO.File.AppendAllText("/tmp/reach.log", string.Join("\n", lines) + "\n");
        }

        static int boxUnder(float[,] boxes, float x, float y, float z) {
            for (int b = 0; b < boxes.GetLength(0); b++) {
                float top = boxes[b, 1] + boxes[b, 4];
                if (Math.Abs(y - top) < 0.15f && Math.Abs(x - boxes[b, 0]) <= (boxes[b, 3] / 2f) + 0.05f && Math.Abs(z - boxes[b, 2]) <= (boxes[b, 5] / 2f) + 0.05f) return b;
            }
            return -1;
        }
```
