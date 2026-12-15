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
using Vector3 = UnityEngine.Vector3;

namespace Modio.Runtime {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Takes the body over the cells of 1 m to Home (TASK-059, TASK-064, TASK-077, §11.6, §11.7). Put it on the Human.
    /// It reads the ground and the blocks of the scene once and gives them to a CellEye only; the map and
    /// the CellGuide know a box when the eye has seen it, and Home when it is in sight. Each frame it gives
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

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The buttons given to the InputMappers.</summary>
        readonly ButtonSet _set = new ButtonSet();

        /// <summary>The guide over the cells.</summary>
        CellGuide? _guide;

        /// <summary>The map of the cells; it holds only what the eye has given (TASK-077).</summary>
        CellMap? _map;

        /// <summary>The eye over the cells.</summary>
        CellEye? _eye;

        // Tells when the eye must look down at the feet (TASK-093).
        readonly FeetLook _feet = new FeetLook();

        /// <summary>The sight of the body, for the numbers of the eye.</summary>
        Sight? _sight;

        /// <summary>The place of Home, read once; the guide is told of it only when it is seen.</summary>
        Vector3 _home;

        /// <summary>True when the scene has a Home.</summary>
        bool _has_home;

        /// <summary>The number of boxes in the map at the last line of the console.</summary>
        int _logged;

        /// <summary>The touch of the body, for the ground under it.</summary>
        ContactEdge? _contact;

        /// <summary>The body, for its speed.</summary>
        Rigidbody? _body;

        /// <summary>True once the end is put in the console.</summary>
        bool _told;

        /// <summary>The game system, for the clear flag.</summary>
        GameSystem? _game;

        /// <summary>The frames left to hold Start.</summary>
        int _start_frames;

        /// <summary>True once Start was pressed in this level.</summary>
        bool _start_given;

        /// <summary>True when the last look of the eye was with the look down, for the debug view (§11.7.15).</summary>
        bool _view_down;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The map of the cells, for the view of what is not seen (UnseenTint). Null before the start.</summary>
        public CellMap? SeenMap => _map;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>
        /// Makes the set of the cells in view now, from the eye of now (§11.7.15). It is for the debug
        /// view only: the guide never reads the set, and nothing in the frame of the body calls it.
        /// </summary>
        public void RefreshView() {
            if (_eye == null || _sight == null || _map == null || _guide == null) {
                return;
            }
            Vector3 place = transform.position;
            _eye.View(eye_x: place.x, eye_y: place.y + _sight.EyeHeight, eye_z: place.z, heading_degrees: transform.eulerAngles.y, reach: _guide.Mind != null ? SightLimit.Reach(reach: _sight.Reach, fear: _guide.Mind.Fear) : _sight.Reach, half_yaw: _sight.HalfYaw, half_pitch: _sight.HalfPitch, look_down: _view_down);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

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
        }

        void Start() {
            var boxes = new List<float[]>();
            foreach (Collider collider in FindObjectsByType<Collider>(FindObjectsSortMode.None)) {
                string name = collider.gameObject.name;
                if (collider.isTrigger || !(name.StartsWith("Ground") || name.StartsWith("Block"))) {
                    continue;
                }
                Vector3 low = collider.bounds.min;
                Vector3 high = collider.bounds.max;
                boxes.Add(new[] { (low.x + high.x) / 2f, low.y, (low.z + high.z) / 2f, high.x - low.x, high.y - low.y, high.z - low.z });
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
                _home = home.transform.position;
            }
            _map = new CellMap(low_across: -32, high_across: 32, low_up: -16, high_up: 16, low_ahead: -16, high_ahead: 80);
            _eye = new CellEye(map: _map, world: table);
            _guide = new CellGuide(map: _map);
            _guide.Mind = SharedMind.Begin(clock: System.DateTime.UtcNow.Ticks);
        }

        void Update() {
            if (_guide == null) {
                _set.Tick(held: 0);
                return;
            }
            Vector3 place = transform.position;
            Vector3 speed = _body != null ? _body.linearVelocity : Vector3.zero;
            bool grounded = _contact != null && _contact.State.Standing != 0;
            if (_eye != null && _sight != null && _map != null) {
                bool look_down = _feet.Needed(map: _map, x: place.x, feet: place.y - CellGuide.FEET, z: place.z, grounded: grounded);
                _view_down = look_down;
                if (look_down) {
                    log(text: MARK + FeetLook.REASON + " at " + place.ToString("F2"));
                }
                _eye.Look(eye_x: place.x, eye_y: place.y + _sight.EyeHeight, eye_z: place.z, heading_degrees: transform.eulerAngles.y, reach: _guide.Mind != null ? SightLimit.Reach(reach: _sight.Reach, fear: _guide.Mind.Fear) : _sight.Reach, half_yaw: _sight.HalfYaw, half_pitch: _sight.HalfPitch, look_down: look_down);
                if (_eye.BoxCount != _logged) {
                    _logged = _eye.BoxCount;
                    log(text: MARK + "known boxes=" + _logged);
                }
                if (!_guide.HomeKnown && _has_home && _eye.SeesColumn(x: _home.x, z: _home.z)) {
                    _guide.SeeHome(home_x: _home.x, home_z: _home.z);
                    log(text: MARK + "home seen at " + place.ToString("F2"));
                }
            }
            WalkButtons buttons = _guide.Next(x: place.x, y: place.y, z: place.z, heading: transform.eulerAngles.y, speed: new Vector2(speed.x, speed.z).magnitude, speed_up: speed.y, grounded: grounded, time: Time.time);
            if (_guide.NoteLength > 0) {
                log(text: MARK + _guide.Note + " at " + place.ToString("F2") + " speed=" + new Vector2(speed.x, speed.z).magnitude.ToString("F2"));
            }
            if (_guide.Ended && !_told) {
                _told = true;
                log(text: MARK + "ended at " + place.ToString("F2"));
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
