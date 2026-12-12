// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

#if UNITY_5_3_OR_NEWER
using System.Collections.Generic;
using UnityEngine;
using Germio;
using Germio.Core;
using Modio.Core;
using Vector3 = UnityEngine.Vector3;

namespace Modio.Runtime {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Walks the body over the cells of 1 m to Home (TASK-059, §11.4). Put it on the Human. It makes
    /// the map from the ground and the blocks of the scene, finds the way, and gives the buttons of
    /// each step to every InputMapper of the scene through a ButtonSet. After each step, it finds the
    /// way again from where the body is.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [DefaultExecutionOrder(-1000)]
    public class CellWalkEdge : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The start of each line in the console.</summary>
        const string MARK = "[Modio Cells] ";

        /// <summary>How far under the place of the body its feet are taken to be, to find its cell.</summary>
        const float FEET_ROOM = 0.1f;

        /// <summary>The speed under which the body is still.</summary>
        const float STILL = 0.05f;

        /// <summary>How many times the map is made again when no way is found, one second apart.</summary>
        const int TRIES = 5;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The buttons given to the InputMappers.</summary>
        readonly ButtonSet _set = new ButtonSet();

        /// <summary>The walk of the step now.</summary>
        readonly CellWalk _walk = new CellWalk();

        /// <summary>The map of the cells.</summary>
        CellMap? _map;

        /// <summary>The touch of the body, for the ground under it.</summary>
        ContactEdge? _contact;

        /// <summary>The body, for its speed.</summary>
        Rigidbody? _body;

        /// <summary>The cell of Home, across and ahead.</summary>
        int _goal_i, _goal_j;

        /// <summary>The place of Home, across and ahead.</summary>
        float _home_x, _home_z;

        /// <summary>True once the last walk to the place of Home is begun.</summary>
        bool _touching;

        /// <summary>How many times the way was not found, and the time to wait for before the next try.</summary>
        int _tries;
        float _wait_until;

        /// <summary>True while a step is being walked.</summary>
        bool _walking;

        /// <summary>True once the body is at Home, or there is no way.</summary>
        bool _ended;

        /// <summary>The step now, and the cell it is from.</summary>
        CellStep _step;
        (int i, int k, int j) _from;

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
            makeMap();
            GameObject? home = GameObject.Find("Home");
            if (home != null) {
                _home_x = home.transform.position.x;
                _home_z = home.transform.position.z;
                _goal_i = Mathf.FloorToInt(_home_x);
                _goal_j = Mathf.FloorToInt(_home_z);
            }
            foreach (InputMapper mapper in FindObjectsByType<InputMapper>(FindObjectsSortMode.None)) {
                mapper.UseButtonSet(set: _set);
            }
            Debug.Log(MARK + "start goal=(" + _goal_i + "," + _goal_j + ") home=" + (home != null));
            if (home == null) {
                _ended = true;
            }
        }

        void Update() {
            if (_map == null || _ended) {
                _set.Tick(held: 0);
                return;
            }
            Vector3 place = transform.position;
            bool grounded = _contact != null && _contact.State.Standing != 0;
            if (!_walking) {
                if (Time.time < _wait_until || !grounded) {
                    _set.Tick(held: 0);
                    return;
                }
                plan(place: place);
                if (_ended) {
                    _set.Tick(held: 0);
                    return;
                }
            }
            Vector3 speed = _body != null ? _body.linearVelocity : Vector3.zero;
            bool still = new Vector2(speed.x, speed.z).magnitude < STILL && Mathf.Abs(speed.y) < STILL;
            WalkButtons buttons = _walk.Next(x: place.x, y: place.y, z: place.z, heading: transform.eulerAngles.y, grounded: grounded, still: still, time: Time.time);
            _set.Tick(held: heldOf(buttons: buttons));
            if (_walk.Done) {
                Debug.Log(MARK + "done " + _step.Move + " from " + _from + " to (" + _step.I + "," + _step.K + "," + _step.J + ") at " + place.ToString("F2"));
                _walking = false;
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        static int heldOf(WalkButtons buttons) {
            int held = 0;
            if ((buttons & WalkButtons.Up) != 0) { held |= 1 << ButtonSet.IndexOf(name: "up"); }
            if ((buttons & WalkButtons.Left) != 0) { held |= 1 << ButtonSet.IndexOf(name: "left"); }
            if ((buttons & WalkButtons.Right) != 0) { held |= 1 << ButtonSet.IndexOf(name: "right"); }
            if ((buttons & WalkButtons.Run) != 0) { held |= 1 << ButtonSet.IndexOf(name: "y"); }
            if ((buttons & WalkButtons.Jump) != 0) { held |= 1 << ButtonSet.IndexOf(name: "b"); }
            return held;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // Makes the map from the ground and the blocks of the scene, and puts each box in the console.
        void makeMap() {
            var boxes = new List<float[]>();
            foreach (Collider collider in FindObjectsByType<Collider>(FindObjectsSortMode.None)) {
                string name = collider.gameObject.name;
                if (collider.isTrigger || !(name.StartsWith("Ground") || name.StartsWith("Block"))) {
                    continue;
                }
                Vector3 low = collider.bounds.min;
                Vector3 high = collider.bounds.max;
                boxes.Add(new[] { (low.x + high.x) / 2f, low.y, (low.z + high.z) / 2f, high.x - low.x, high.y - low.y, high.z - low.z });
                Debug.Log(MARK + "box " + name + " low=" + low.ToString("F2") + " high=" + high.ToString("F2"));
            }
            var table = new float[boxes.Count, 6];
            for (int n = 0; n < boxes.Count; n++) {
                for (int part = 0; part < 6; part++) {
                    table[n, part] = boxes[n][part];
                }
            }
            _map = new CellMap(boxes: table);
            Debug.Log(MARK + "map boxes=" + boxes.Count);
        }

        // Finds the way from the cell of the body and begins its first step.
        void plan(Vector3 place) {
            int i = Mathf.FloorToInt(place.x);
            int j = Mathf.FloorToInt(place.z);
            int k = Mathf.CeilToInt(place.y - FEET_ROOM);
            if (_map!.StandHeight(i: i, k: k, j: j) is null) {
                if (_map.StandHeight(i: i, k: k + 1, j: j) is not null) {
                    k++;
                }
                else if (_map.StandHeight(i: i, k: k - 1, j: j) is not null) {
                    k--;
                }
            }
            if (i == _goal_i && j == _goal_j) {
                Debug.Log(MARK + "at home cell=(" + i + "," + k + "," + j + ") at " + place.ToString("F2"));
                if (_touching) {
                    _ended = true;
                    return;
                }
                _touching = true;
                _walk.BeginTo(target_x: _home_x, target_z: _home_z, x: place.x, y: place.y, z: place.z, time: Time.time);
                _walking = true;
                Debug.Log(MARK + "begin Touch to (" + _home_x.ToString("F2") + "," + _home_z.ToString("F2") + ")");
                return;
            }
            IReadOnlyList<CellStep> way = CellWay.Find(map: _map, i: i, k: k, j: j, goal_i: _goal_i, goal_j: _goal_j);
            if (way.Count == 0) {
                Debug.Log(MARK + "no way from (" + i + "," + k + "," + j + ") at " + place.ToString("F2") + " try=" + _tries);
                if (_tries >= TRIES) {
                    _ended = true;
                    return;
                }
                _tries++;
                _wait_until = Time.time + 1f;
                makeMap();
                return;
            }
            _from = (i, k, j);
            _step = way[0];
            _walk.Begin(step: _step, x: place.x, y: place.y, z: place.z, time: Time.time);
            _walking = true;
            Debug.Log(MARK + "begin " + _step.Move + (_step.Move == CellMove.Jump ? " " + _step.Cells : "") + " from " + _from + " to (" + _step.I + "," + _step.K + "," + _step.J + ") way=" + way.Count);
        }
    }
}
#endif
