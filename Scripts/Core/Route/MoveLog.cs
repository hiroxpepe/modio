// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The log of the NPCs: every frame of every watched NPC, as numbers in a ring that is made once (docs/npc_log_spec.md; TASK-124).
    /// No goal is known here. The text is made only when it is asked for, never in the run. No Unity.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class MoveLog {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The text between two records of a line.</summary>
        const string JOIN = " ; ";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The symbol of the build that takes the log off (spec 8).</summary>
        public const string SYMBOL = "MODIO_MOVE_LOG";

        /// <summary>How many records the ring holds.</summary>
        public const int RING = 12000;

        /// <summary>The most lines of the body of the file, so that the whole file is under 380 lines with the head and the end.</summary>
        public const int BODY_LINES = 378;

        /// <summary>How many NPCs may be watched at one time.</summary>
        public const int WATCHED = 16;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The ring of records.</summary>
        readonly MoveRecord[] _ring;

        /// <summary>The numbers of the NPCs that are watched, and their roles.</summary>
        readonly int[] _watched_npc = new int[WATCHED], _watched_role = new int[WATCHED];

        /// <summary>How many NPCs are watched.</summary>
        int _watched;

        /// <summary>The place in the ring for the next record.</summary>
        int _next;

        /// <summary>How many records the ring holds now.</summary>
        int _count;

        /// <summary>How many records were taken since the start.</summary>
        int _total;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes a log with a ring of the size of the spec.</summary>
        public MoveLog() : this(size: RING) {
        }

        /// <summary>Makes a log with a ring of a size.</summary>
        public MoveLog(int size) {
            _ring = new MoveRecord[size < 1 ? 1 : size];
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many records the ring holds now.</summary>
        public int Count => _count;

        /// <summary>How many records were taken since the start, with the ones that were lost.</summary>
        public int Total => _total;

        /// <summary>How many records the ring can hold.</summary>
        public int Size => _ring.Length;

        /// <summary>How many NPCs are watched.</summary>
        public int Watching => _watched;

        /// <summary>The boxes of the level, put in the head of the file; null when none.</summary>
        public MoveWorld? World { get; set; }

        /// <summary>What the run says one time, for the line after the head; null when not set, and then there is no such line.</summary>
        public MoveMarks? Marks { get; set; }

        /// <summary>The name of the scene, for the head of the file (13.39.11); null when not set.</summary>
        public string? Level { get; set; }

        /// <summary>The word for the way the run ended (<c>RunWord</c>), for the head of the file; null when not set, and then the head has no end words.</summary>
        public string? Result { get; set; }

        /// <summary>The seconds of the run, for the head of the file.</summary>
        public float Seconds { get; set; }

        /// <summary>The falls of the run, for the head of the file.</summary>
        public int Falls { get; set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>Sets an NPC as watched, with its role. An NPC that is set twice stays once; the most that can be watched is <see cref="WATCHED"/>.</summary>
        public void Watch(int npc, int role) {
            if (Watched(npc: npc) || _watched >= WATCHED) {
                return;
            }
            _watched_npc[_watched] = npc;
            _watched_role[_watched] = role;
            _watched++;
        }

        /// <summary>True when an NPC is watched.</summary>
        public bool Watched(int npc) {
            for (int at = 0; at < _watched; at++) {
                if (_watched_npc[at] == npc) {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Takes a record, if its NPC is watched. When the ring is full the oldest record is lost. No garbage.</summary>
        public void Add(in MoveRecord record) {
            if (!Watched(npc: record.Npc)) {
                return;
            }
            _ring[_next] = record;
            _next = (_next + 1) % _ring.Length;
            if (_count < _ring.Length) {
                _count++;
            }
            _total++;
        }

        /// <summary>
        /// The call of the run: it takes a record as Add does. It is in the build only when the symbol <see cref="SYMBOL"/> is set;
        /// with no symbol the call and its arguments are not in the code at all.
        /// </summary>
        [System.Diagnostics.Conditional(SYMBOL)]
        public void Put(in MoveRecord record) {
            Add(record: record);
        }

        /// <summary>The record at a place, the oldest first.</summary>
        public MoveRecord At(int index) {
            int start = _count < _ring.Length ? 0 : _next;
            return _ring[(start + index) % _ring.Length];
        }

        /// <summary>Forgets the records. The watched NPCs stay.</summary>
        public void Clear() {
            _next = 0;
            _count = 0;
            _total = 0;
        }

        /// <summary>
        /// The text of the file (spec 7): the head, the body with records joined by a semicolon, and the end. It makes garbage and is for the end of a run.
        /// The caller says whether its build has the symbol of the log, for the head.
        /// </summary>
        public string ToText(bool symbol) {
            bool boxes = World != null && World.Count > 0;
            int room = BODY_LINES - (boxes ? 1 : 0) - (Marks != null ? 1 : 0);
            int per = (_count + room - 1) / room;
            if (per < 1) {
                per = 1;
            }
            var text = new System.Text.StringBuilder(_count * 220 + 256);
            text.Append("head records=").Append(_count).Append(" total=").Append(_total).Append(" ring=").Append(_ring.Length);
            text.Append(" npcs=").Append(_watched).Append(" roles=");
            for (int at = 0; at < _watched; at++) {
                if (at > 0) {
                    text.Append(',');
                }
                text.Append(_watched_role[at]);
            }
            text.Append(" symbol=").Append(symbol ? "on" : "off");
            if (Result != null) {
                text.Append(" level=").Append(Level ?? "none").Append(" result=").Append(Result).Append(" seconds=");
                number(text: text, value: Seconds, places: 1);
                text.Append(" falls=").Append(Falls);
            }
            text.Append('\n');
            if (Marks != null) {
                marks(text: text, given: Marks);
            }
            if (boxes) {
                text.Append("boxes ").Append(World!.Count);
                for (int at = 0; at < World.Count; at++) {
                    text.Append(JOIN).Append(World.IDAt(index: at)).Append(':');
                    for (int part = 0; part < 6; part++) {
                        if (part > 0) {
                            text.Append(',');
                        }
                        number(text: text, value: World.NumberAt(index: at, part: part), places: 3);
                    }
                }
                text.Append('\n');
            }
            int lines = 0;
            for (int index = 0; index < _count; index++) {
                if (index % per == 0) {
                    if (index > 0) {
                        text.Append('\n');
                    }
                    lines++;
                } else {
                    text.Append(JOIN);
                }
                put(text: text, record: At(index: index));
            }
            if (_count > 0) {
                text.Append('\n');
            }
            text.Append("end records ").Append(_count).Append(" lines ").Append(lines).Append('\n');
            return text.ToString();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // Puts the line of marks: the table of the steps, Home, the eye that found it, the seed and the mind.
        static void marks(System.Text.StringBuilder text, MoveMarks given) {
            text.Append("marks leaves=").Append(given.Leaves).Append(" seconds=");
            number(text: text, value: given.Seconds, places: 3);
            text.Append(" home=");
            numbers(text: text, values: given.Home);
            text.Append(" found=");
            numbers(text: text, values: given.Found);
            text.Append(" seed=");
            if (given.Seed is null) {
                text.Append("none");
            } else {
                text.Append(given.Seed.Value);
            }
            text.Append(" mind=");
            if (given.Mind is null) {
                text.Append("none");
            } else {
                whole(text: text, value: given.Mind.Value.Fear);
                text.Append(',');
                whole(text: text, value: given.Mind.Value.Fatigue);
                text.Append(',');
                whole(text: text, value: given.Mind.Value.Curiosity);
            }
            text.Append('\n');
        }

        // Puts a number with no part lost, so that a pick can be made again from it.
        static void whole(System.Text.StringBuilder text, float value) {
            text.Append(value.ToString("G9", System.Globalization.CultureInfo.InvariantCulture));
        }

        // Puts numbers with commas between them, or the word none.
        static void numbers(System.Text.StringBuilder text, float[]? values) {
            if (values == null) {
                text.Append("none");
                return;
            }
            for (int at = 0; at < values.Length; at++) {
                if (at > 0) {
                    text.Append(',');
                }
                number(text: text, value: values[at], places: 3);
            }
        }

        // Puts one record: numbers and codes only.
        static void put(System.Text.StringBuilder text, in MoveRecord record) {
            text.Append('n').Append(record.Npc).Append(" f").Append(record.Frame).Append(" r").Append(record.Role);
            text.Append(" dt"); number(text: text, value: record.Seconds, places: 4);
            text.Append(" p"); number(text: text, value: record.X, places: 3); text.Append(','); number(text: text, value: record.Y, places: 3); text.Append(','); number(text: text, value: record.Z, places: 3);
            text.Append(" h"); number(text: text, value: record.Heading, places: 3);
            text.Append(" v"); number(text: text, value: record.Speed, places: 3);
            text.Append(" u"); number(text: text, value: record.SpeedUp, places: 3);
            text.Append(" g").Append(record.Ground);
            text.Append(" b"); buttons(text: text, held: record.Given); text.Append('/'); buttons(text: text, held: record.Taken);
            text.Append(' ').Append(record.Part == 0 ? '-' : record.Part).Append(record.Code < 10 ? "0" : "").Append(record.Code);
            text.Append(" s").Append(record.State);
            text.Append(" a"); number(text: text, value: record.Value, places: 3);
            text.Append(" l"); number(text: text, value: record.Limit, places: 3);
            text.Append(" k").Append(record.Kind).Append(" i").Append(record.StepAt).Append('/').Append(record.StepCount);
            text.Append(" c"); number(text: text, value: record.Stopped, places: 3);
            text.Append(" w"); number(text: text, value: record.Gone, places: 3);
            text.Append(" t"); text.Append(record.NoTarget).Append(',');
            number(text: text, value: record.TargetX, places: 3); text.Append(','); number(text: text, value: record.TargetZ, places: 3);
            text.Append(" e").Append(record.Leaf);
            text.Append(" d"); number(text: text, value: record.Far, places: 3);
            text.Append(" o"); number(text: text, value: record.Turn, places: 3);
            text.Append(" x").Append(record.Wish).Append(',');
            number(text: text, value: record.WishFirst, places: 3); text.Append(','); number(text: text, value: record.WishSecond, places: 3);
            text.Append(" y"); number(text: text, value: record.SpeedAcross, places: 3); text.Append(','); number(text: text, value: record.SpeedAhead, places: 3);
            text.Append(" z").Append(record.Standing).Append(',').Append(record.Against);
            text.Append(" j").Append(record.Event);
            text.Append(" q").Append(record.UnderID).Append(','); number(text: text, value: record.UnderGap, places: 3);
            text.Append(" m"); number(text: text, value: record.EdgeLowAcross, places: 3); text.Append(','); number(text: text, value: record.EdgeHighAcross, places: 3); text.Append(',');
            number(text: text, value: record.EdgeLowAhead, places: 3); text.Append(','); number(text: text, value: record.EdgeHighAhead, places: 3); text.Append(','); number(text: text, value: record.EdgeAlong, places: 3);
            text.Append(" K").Append(record.SeenLeaves);
            text.Append(" L").Append(record.FeetLeaf).Append(',').Append(record.FeetSeen);
            text.Append(" P"); number(text: text, value: record.Cap, places: 3);
            text.Append(" D"); number(text: text, value: record.RealSeconds, places: 4);
        }

        // Puts a number with a number of places after the point; a number that is not a number is put as nan.
        static void number(System.Text.StringBuilder text, double value, int places) {
            if (double.IsNaN(value) || double.IsInfinity(value)) {
                text.Append("nan");
                return;
            }
            double unit = 1.0;
            for (int at = 0; at < places; at++) {
                unit *= 10.0;
            }
            long scaled = (long)System.Math.Round(System.Math.Abs(value) * unit);
            if (value < 0.0 && scaled > 0) {
                text.Append('-');
            }
            long whole = scaled / (long)unit;
            long part = scaled % (long)unit;
            text.Append(whole).Append('.');
            long place = (long)unit / 10;
            while (place > 0) {
                text.Append((char)('0' + (int)((part / place) % 10)));
                place /= 10;
            }
        }

        // Puts the names of the buttons that are held, joined with a plus, or none.
        static void buttons(System.Text.StringBuilder text, WalkButtons held) {
            if (held == WalkButtons.None) {
                text.Append("none");
                return;
            }
            bool first = true;
            first = name(text: text, held: held, button: WalkButtons.Up, name: "up", first: first);
            first = name(text: text, held: held, button: WalkButtons.Down, name: "down", first: first);
            first = name(text: text, held: held, button: WalkButtons.Left, name: "left", first: first);
            first = name(text: text, held: held, button: WalkButtons.Right, name: "right", first: first);
            first = name(text: text, held: held, button: WalkButtons.Run, name: "run", first: first);
            name(text: text, held: held, button: WalkButtons.Jump, name: "jump", first: first);
        }

        // Puts the name of a button if it is held; gives false when a name was put, or the old value of first.
        static bool name(System.Text.StringBuilder text, WalkButtons held, WalkButtons button, string name, bool first) {
            if ((held & button) == 0) {
                return first;
            }
            if (!first) {
                text.Append('+');
            }
            text.Append(name);
            return false;
        }
    }
}
