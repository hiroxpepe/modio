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
    /// Takes the body over the cells of 1 m to Home (TASK-059, TASK-064, §11.6). Put it on the Human.
    /// It reads the ground and the blocks of the scene and the place of Home once, gives them to a
    /// CellGuide, and each frame gives the body's place and speed to it and its buttons to every
    /// InputMapper of the scene through a ButtonSet.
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

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        void Awake() {
            _contact = GetComponent<ContactEdge>();
            if (_contact == null) {
                _contact = gameObject.AddComponent<ContactEdge>();
            }
            _body = GetComponent<Rigidbody>();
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
            Debug.Log(MARK + "start boxes=" + boxes.Count + " home=" + (home != null ? home.transform.position.ToString("F2") : "none"));
            if (home != null) {
                _guide = new CellGuide(boxes: table, home_x: home.transform.position.x, home_z: home.transform.position.z);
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
            WalkButtons buttons = _guide.Next(x: place.x, y: place.y, z: place.z, heading: transform.eulerAngles.y, speed: new Vector2(speed.x, speed.z).magnitude, speed_up: speed.y, grounded: grounded, time: Time.time);
            if (_guide.Note.Length > 0) {
                Debug.Log(MARK + _guide.Note + " at " + place.ToString("F2") + " speed=" + new Vector2(speed.x, speed.z).magnitude.ToString("F2"));
            }
            if (_guide.Ended && !_told) {
                _told = true;
                Debug.Log(MARK + "ended at " + place.ToString("F2"));
            }
            if (_game == null) {
                GameObject? system = GameObject.Find(GAME_SYSTEM);
                _game = system != null ? system.GetComponent<GameSystem>() : null;
            }
            int held = heldOf(buttons: buttons);
            if (!_start_given && _game != null && StartPress.Due(atHome: _guide.ReachedHome, beaten: _game.Beat)) {
                _start_given = true;
                _start_frames = START_HOLD;
                Debug.Log(MARK + "press start at " + place.ToString("F2"));
            }
            if (_start_frames > 0) {
                held |= 1 << ButtonSet.IndexOf(name: "start");
                _start_frames--;
            }
            _set.Tick(held: held);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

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
