// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

#if UNITY_5_3_OR_NEWER
using System.Collections.Generic;
using UnityEngine;
using Germio;
using Germio.Core;
using Germio.Systems;
using Modio.Core;
using Modio.Core.Mind;
using Modio.Core.Route;
using Modio.Core.World;
using Vector3 = UnityEngine.Vector3;

namespace Modio.Runtime {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Takes the body over the cells of 1 m to Home (TASK-059, TASK-064, TASK-077, §11.6, §11.7). Put it on the Human.
    /// It reads the ground and the blocks of the scene once and gives them to a LeafWorld only; the guide
    /// knows a box when the eye has seen it, and Home when it is in sight. Each frame it gives
    /// the body's place and speed to the guide and its buttons to every InputMapper of the scene through a ButtonSet.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [DefaultExecutionOrder(-1000)]
    public class CellWalkEdge : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The start of each line in the console.</summary>
        const string MARK = "[Modio Cells] ";

        /// <summary>The name of the game system object in the scene.</summary>
        const string GAME_SYSTEM = "GameSystem";

        /// <summary>The frames the Start button is held, so the game sees one press.</summary>
        const int START_HOLD = 6;

        /// <summary>The number of the role of the NPC that seeks Home, in the log.</summary>
        const int ROLE_HOME = 1;

        /// <summary>The number of the NPC in the log: the same in every life, so that the log of the play goes on when the NPC is made again.</summary>
        const int NPC_HOME = 1;

        /// <summary>How far under the feet the leaf is that the log tells as seen or not.</summary>
        const float FEET_UNDER = 0.1f;

        /// <summary>The folder of the logs, under the folder of the project.</summary>
        const string LOG_FOLDER = "Logs";

        /// <summary>The most places of the way that the debug view marks.</summary>
        const int WAY_PLACES = 512;

        /// <summary>The most faces of the way that are marked (docs/modio_spec.md 13.46).</summary>
        const int WAY_FACES = 64;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The buttons given to the InputMappers.</summary>
        readonly ButtonSet _set = new ButtonSet();

        /// <summary>The cell world over the leaves: the trees, the guide and the panels (docs/modio_spec.md 13.12; TASK-113).</summary>
        LeafWorld? _world;

        /// <summary>The guide of the world.</summary>
        Guide? _guide;

        /// <summary>
        /// The log of the NPC (docs/npc_log_spec.md; TASK-124). It is made only in a build with the symbol MODIO_MOVE_LOG,
        /// and stays null in the others, so that the ring is not in memory.
        /// </summary>
        MoveLog? _moves;

        /// <summary>True to watch this NPC in the log (spec 13: how an NPC is set as watched is not decided; this is the first way).</summary>
        [SerializeField]
        bool _watched = true;

        /// <summary>The sight of the body, for the numbers of the eye.</summary>
        Sight? _sight;

        /// <summary>The middle of Home, read once; the guide is told of it only when the eye sees it (docs/modio_spec.md 13.60 rule 8).</summary>
        Vector3 _home;

        /// <summary>What the run says one time in its log: the table of the steps, Home, and the eye that found it.</summary>
        MoveMarks? _marks;

        /// <summary>The eye that found Home, for the marks: across, up, ahead, the heading and the reach. Made once, so that finding Home makes no garbage.</summary>
        readonly float[] _found = new float[5];

        /// <summary>True when the scene has a Home.</summary>
        bool _has_home;

        /// <summary>The touch of the body, for the ground under it.</summary>
        ContactEdge? _contact;

        /// <summary>The body, for its speed.</summary>
        Rigidbody? _body;

        /// <summary>True once the end is put in the console.</summary>
        bool _told;

        /// <summary>The name of the scene at the start, and the time of the start (the clock that time scale does not touch), for the head of the log (13.39.11).</summary>
        string _level = "none";
        float _began;

        /// <summary>The game system, for the clear flag.</summary>
        GameSystem? _game;

        /// <summary>The frames left to hold Start.</summary>
        int _start_frames;

        /// <summary>True once Start was pressed in this level.</summary>
        bool _start_given;

        /// <summary>True when the last look of the eye was with the look down, for the debug view (§11.7.15).</summary>
        bool _view_down;

        /// <summary>The boxes of the level with their ids, for the place of the body to the box under it in the log.</summary>
        MoveWorld? _under;

        /// <summary>The joins over the tree, to tell which floor leaf is near the feet in the log.</summary>
        Joins? _feet_joins;

        /// <summary>How many falls of the run the log has seen. It is static, so that a new life does not forget it.</summary>
        static int _falls_seen;

        /// <summary>The places of the way for the debug view: 3 numbers for each, made once.</summary>
        readonly float[] _way_places = new float[WAY_PLACES * 3];

        /// <summary>The faces of the way for the debug view: 6 numbers for each, made once (docs/modio_spec.md 13.46).</summary>
        readonly float[] _way_faces = new float[WAY_FACES * Panels.FACE_NUMBERS];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The cell world, for the view of what is not seen (UnseenTint). Null before the start.</summary>
        public LeafWorld? World => _world;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Makes the set of the cells in view now, from the eye of now (§11.7.15). It is for the debug
        /// view only: the guide never reads the set, and nothing in the frame of the body calls it.
        /// </summary>
        public void RefreshView() {
            if (_world == null || _sight == null || _guide == null) {
                return;
            }
            Vector3 place = transform.position;
            _world.View(eye_x: place.x, eye_y: place.y + _sight.EyeHeight, eye_z: place.z, heading_degrees: transform.eulerAngles.y, reach: _guide.Mind != null ? SightLimit.Reach(reach: _sight.Reach, fear: _guide.Mind.Doors.Fear) : _sight.Reach, half_yaw: _sight.HalfYaw, half_pitch: _sight.HalfPitch, look_down: _view_down);
            if (_world.FullToTell()) {
                log(text: MARK + LeafWorld.FULL_NOTE);
            }
        }

        /// <summary>
        /// Marks the panels that are under the way that the guide took last (docs/modio_spec.md 13.36). It is for the debug view
        /// only, and is called after RefreshView: the guide never reads the marks.
        /// </summary>
        public void RefreshWay() {
            if (_world == null || _guide == null) {
                return;
            }
            int places = _guide.WayPlaces(into: _way_places);
            _world.Panels.MarkWay(places: _way_places, count: places, faces: _way_faces, face_count: _guide.WayFaces(into: _way_faces));
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        // The start of a play: the log of the play before is forgotten (also when the domain is not loaded again).
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void beginPlay() {
            MoveLogs.Forget();
            _falls_seen = 0;
        }

        void Awake() {
            _contact = GetComponent<ContactEdge>();
            if (_contact == null) {
                _contact = gameObject.AddComponent<ContactEdge>();
            }
            _body = GetComponent<Rigidbody>();
            _sight = GetComponent<Sight>();
            if (_sight == null) {
                _sight = gameObject.AddComponent<Sight>();
            }
            startLog();
            _level = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            _began = Time.unscaledTime;
        }

        void OnDisable() {
            writeLog();
        }

        void Start() {
            var boxes = new List<float[]>();
            var ids = new List<int>();
            foreach (Collider collider in FindObjectsByType<Collider>(FindObjectsSortMode.None)) {
                string name = collider.gameObject.name;
                if (collider.isTrigger || !(name.StartsWith("Ground") || name.StartsWith("Block"))) {
                    continue;
                }
                Vector3 low = collider.bounds.min;
                Vector3 high = collider.bounds.max;
                boxes.Add(new[] { (low.x + high.x) / 2f, low.y, (low.z + high.z) / 2f, high.x - low.x, high.y - low.y, high.z - low.z });
                ids.Add(collider.gameObject.GetInstanceID());
            }
            var table = new float[boxes.Count, 6];
            for (int n = 0; n < boxes.Count; n++) {
                for (int part = 0; part < 6; part++) {
                    table[n, part] = boxes[n][part];
                }
            }
            GameObject? home = GameObject.Find("Home");
            foreach (InputMapper mapper in FindObjectsByType<InputMapper>(FindObjectsSortMode.None)) {
                mapper.UseButtonSet(set: _set);
            }
            log(text: MARK + "start boxes in the scene=" + boxes.Count + " home=" + (home != null ? home.transform.position.ToString("F2") : "none"));
            _has_home = home != null;
            if (home != null) {
                Collider? volume = home.GetComponent<Collider>();
                _home = volume != null ? volume.bounds.center : home.transform.position;
            }
            float from = Time.realtimeSinceStartup;
            _world = new LeafWorld(boxes: table);
            _marks = new MoveMarks { Leaves = _world.Table.Leaves, Seconds = Time.realtimeSinceStartup - from, Home = _has_home ? new[] { _home.x, _home.y, _home.z } : null };
            log(text: MARK + "steps of " + _marks.Leaves + " leaves in " + _marks.Seconds.ToString("F3") + " s");
            _guide = _world.Guide;
            StubMind mind = SharedMind.Begin(clock: System.DateTime.UtcNow.Ticks);
            _guide.Mind = mind;
            _marks.Seed = mind.Seed;
            _marks.Mind = mind.Doors;
            _feet_joins = new Joins(tree: _world.Know.Truth);
            _under = new MoveWorld(boxes: table, ids: ids.ToArray());
            if (_moves != null) {
                _moves.World = _under;
                _moves.Marks = _marks;
            }
        }

        void Update() {
            if (_guide == null) {
                _set.Tick(held: 0);
                return;
            }
            Vector3 place = transform.position;
            Vector3 speed = _body != null ? _body.linearVelocity : Vector3.zero;
            bool grounded = _contact != null && _contact.State.Standing != 0;
            if (_world != null && _sight != null) {
                bool look_down = _world.FeetNeeded(x: place.x, feet: place.y - Guide.FEET, z: place.z, grounded: grounded);
                _view_down = look_down;
                if (look_down) {
                    log(text: MARK + LeafWorld.FEET_NOTE + " at " + place.ToString("F2"));
                }
                float reach = _guide.Mind != null ? SightLimit.Reach(reach: _sight.Reach, fear: _guide.Mind.Doors.Fear) : _sight.Reach;
                _world.Know.Look(eye_x: place.x, eye_y: place.y + _sight.EyeHeight, eye_z: place.z, heading_degrees: transform.eulerAngles.y, reach: reach, half_yaw: _sight.HalfYaw, half_pitch: _sight.HalfPitch, look_down: look_down);
                if (!_guide.HomeKnown && _has_home && _world.Know.SeesPlace(eye_x: place.x, eye_y: place.y + _sight.EyeHeight, eye_z: place.z, heading_degrees: transform.eulerAngles.y, reach: reach, half_yaw: _sight.HalfYaw, half_pitch: _sight.HalfPitch, x: _home.x, y: _home.y, z: _home.z)) {
                    _guide.SeeHome(home_x: _home.x, home_z: _home.z, home_y: _home.y);
                    if (_marks != null) {
                        (_found[0], _found[1], _found[2], _found[3], _found[4]) = (place.x, place.y + _sight.EyeHeight, place.z, transform.eulerAngles.y, reach);
                        _marks.Found = _found;
                    }
                    log(text: MARK + "home seen at " + place.ToString("F2"));
                }
            }
            WalkButtons buttons = _guide.Next(x: place.x, y: place.y, z: place.z, heading: transform.eulerAngles.y, speed: new Vector2(speed.x, speed.z).magnitude, speed_up: speed.y, grounded: grounded, time: Time.time);
            if (_guide.NoteLength > 0) {
                log(text: MARK + _guide.Note + " at " + place.ToString("F2") + " speed=" + new Vector2(speed.x, speed.z).magnitude.ToString("F2"));
            }
            if (_moves != null) {
                _moves.Put(record: recordOf(place: place, speed: speed, grounded: grounded, given: buttons));
            }
            if (_guide.Ended && !_told) {
                _told = true;
                log(text: MARK + "ended at " + place.ToString("F2"));
                writeLog();
            }
            if (_game == null) {
                GameObject? system = GameObject.Find(GAME_SYSTEM);
                _game = system != null ? system.GetComponent<GameSystem>() : null;
            }
            int held = heldOf(buttons: buttons);
            if (!_start_given && _game != null && StartPress.Due(at_home: _game.Home, beaten: _game.Beat)) {
                _start_given = true;
                _start_frames = START_HOLD;
                log(text: MARK + "press start at " + place.ToString("F2"));
            }
            if (_start_frames > 0) {
                held |= 1 << ButtonSet.IndexOf(name: "start");
                _start_frames--;
            }
            _set.Tick(held: held);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        // Writes a line to the console, only in the editor or in a development build. In a player of the game the call is
        // not made, and the text that is its argument is not made either (TASK-078).
        [System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
        static void log(string text) {
            Debug.Log(text);
        }

        // The buttons that the body took: the state of the buttons set, as it was before this frame's Tick.
        WalkButtons takenOf() {
            WalkButtons taken = WalkButtons.None;
            taken |= pressed(name: "up", button: WalkButtons.Up);
            taken |= pressed(name: "down", button: WalkButtons.Down);
            taken |= pressed(name: "left", button: WalkButtons.Left);
            taken |= pressed(name: "right", button: WalkButtons.Right);
            taken |= pressed(name: "y", button: WalkButtons.Run);
            taken |= pressed(name: "b", button: WalkButtons.Jump);
            return taken;
        }

        // The button, when it is held in the set; none when it is not.
        WalkButtons pressed(string name, WalkButtons button) {
            return _set.Of(index: ButtonSet.IndexOf(name: name)).isPressed ? button : WalkButtons.None;
        }

        // The record of this frame (docs/npc_log_spec.md 3): the body, the buttons, and what the guide did.
        MoveRecord recordOf(Vector3 place, Vector3 speed, bool grounded, WalkButtons given) {
            var record = new MoveRecord {
                Npc = NPC_HOME, Role = ROLE_HOME, Frame = Time.frameCount, Seconds = Time.deltaTime, RealSeconds = Time.unscaledDeltaTime,
                X = place.x, Y = place.y, Z = place.z, Heading = transform.eulerAngles.y,
                Speed = new Vector2(speed.x, speed.z).magnitude, SpeedUp = speed.y, Ground = grounded ? 1 : 0,
                SpeedAcross = speed.x, SpeedAhead = speed.z,
                Standing = _contact != null ? _contact.State.Standing : 0, Against = _contact != null ? _contact.State.AgainstCount : 0,
                Event = fellNow() ? MoveRecord.EVENT_FELL : 0,
                Given = given, Taken = takenOf()
            };
            float feet = place.y - Guide.FEET;
            _under?.Fill(record: ref record, standing: record.Standing, x: place.x, feet: feet, z: place.z, across_speed: speed.x, ahead_speed: speed.z);
            if (_world != null && _feet_joins != null) {
                int leaf = _feet_joins.NearFloor(x: place.x, feet: feet, z: place.z);
                record.SeenLeaves = _world.Know.Seen.Count;
                record.FeetLeaf = leaf == Modio.Core.World.Tree.NO_LEAF ? -1 : leaf;
                record.FeetSeen = _world.Know.Seen.IsSeen(leaf: _world.Know.Truth.Find(x: place.x, y: feet - FEET_UNDER, z: place.z)) ? 1 : 0;
            }
            _guide!.Fill(record: ref record);
            return record;
        }

        // True once for each fall that the run counted.
        static bool fellNow() {
            if (RunMark.Falls < _falls_seen) {
                _falls_seen = RunMark.Falls;
            }
            if (RunMark.Falls <= _falls_seen) {
                return false;
            }
            _falls_seen = RunMark.Falls;
            return true;
        }

        // Makes the log, when the NPC is watched. In a build with no symbol this call is not made.
        [System.Diagnostics.Conditional(MoveLog.SYMBOL)]
        void startLog() {
            if (!_watched) {
                return;
            }
            _moves = MoveLogs.Take(clock: System.DateTime.UtcNow.Ticks);
            _moves.Watch(npc: NPC_HOME, role: ROLE_HOME);
        }

        // Writes the text of the log to its file, and tells the console one line. In a build with no symbol this call is not made.
        [System.Diagnostics.Conditional(MoveLog.SYMBOL)]
        void writeLog() {
            if (_moves == null || _moves.Count == 0) {
                return;
            }
            string folder = System.IO.Path.Combine(System.IO.Directory.GetParent(Application.dataPath)!.FullName, LOG_FOLDER);
#if UNITY_EDITOR
            folder = WatchSetting.LogFolder(project_folder: folder);
#endif
            _moves.Level = _level;
            _moves.Result = RunWord.Of(end: RunMark.End, tick_off: tickOff());
            _moves.Seconds = RunMark.End != 0 ? RunMark.Seconds : Time.unscaledTime - _began;
            _moves.Falls = RunMark.Falls;
            string path = System.IO.Path.Combine(folder, MoveLogs.FileName);
            System.IO.Directory.CreateDirectory(folder);
            System.IO.File.WriteAllText(path, _moves.ToText(symbol: true));
            log(text: MARK + "move log " + _moves.Count + " records in " + path);
        }

        // True when the watch run was ended by the tick of NPC play (13.39.11). In a build there is no tick.
        static bool tickOff() {
#if UNITY_EDITOR
            return WatchSetting.TickOff;
#else
            return false;
#endif
        }

        static int heldOf(WalkButtons buttons) {
            int held = 0;
            if ((buttons & WalkButtons.Up) != 0) { held |= 1 << ButtonSet.IndexOf(name: "up"); }
            if ((buttons & WalkButtons.Down) != 0) { held |= 1 << ButtonSet.IndexOf(name: "down"); }
            if ((buttons & WalkButtons.Left) != 0) { held |= 1 << ButtonSet.IndexOf(name: "left"); }
            if ((buttons & WalkButtons.Right) != 0) { held |= 1 << ButtonSet.IndexOf(name: "right"); }
            if ((buttons & WalkButtons.Run) != 0) { held |= 1 << ButtonSet.IndexOf(name: "y"); }
            if ((buttons & WalkButtons.Jump) != 0) { held |= 1 << ButtonSet.IndexOf(name: "b"); }
            return held;
        }
    }
}
#endif
