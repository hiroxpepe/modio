// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

#if UNITY_5_3_OR_NEWER
using System;
using UnityEngine;
using Germio;
using Germio.Core;
using Modio.Core;
using Vector3 = UnityEngine.Vector3;

namespace Modio.Runtime {
    /// <summary>
    /// The thin Unity edge of crossing (TASK-047): put on a body (Human) in
    /// place of the player, it looks at the ground ahead with lines cast in
    /// the scene, asks CrossingDeed for the motion each 4 frames, and gives
    /// the buttons of that motion to every InputMapper of the scene through a
    /// ButtonSet. No choice of its own stands here. See docs/modio_spec.md 5.7.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [DefaultExecutionOrder(-1000)]
    public class CrossingEdge : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far under the place of the body its feet are (the base of the collider of Pete.prefab).</summary>
        const float FEET_BELOW = 0.055f;

        /// <summary>How far over the feet the lines that look at the ground start.</summary>
        const float SEEN_OVER = 2f;

        /// <summary>How far a line that looks goes.</summary>
        const float CAST_FAR = 10f;

        /// <summary>The frames between two steps of the deed.</summary>
        const int STEP_FRAMES = 4;

        /// <summary>How far under the feet ground may be for the body to stand on it.</summary>
        const float GROUND_NEAR = 0.15f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The buttons given to every InputMapper of the scene.</summary>
        readonly ButtonSet _set = new ButtonSet();

        /// <summary>Turns a motion into the buttons held.</summary>
        readonly MotionButtons _buttons = new MotionButtons();

        /// <summary>The crossing of this body.</summary>
        readonly CrossingDeed _deed = new CrossingDeed();

        /// <summary>The hits of one cast line.</summary>
        readonly RaycastHit[] _hits = new RaycastHit[16];

        /// <summary>The colliders of this body, passed over by every line.</summary>
        Collider[] _own = Array.Empty<Collider>();

        /// <summary>The body.</summary>
        Rigidbody? _body;

        /// <summary>Home.</summary>
        Transform? _home;

        /// <summary>Under this height, the body is taken away (the place of Despawn).</summary>
        float _fall_away = float.MinValue;

        /// <summary>The height of the feet, for the looks of this step.</summary>
        float _feet;

        /// <summary>The ground under a place, for GroundProbe.</summary>
        Func<float, float, float?>? _ground_y;

        /// <summary>What is over a place, for GroundProbe.</summary>
        Func<float, float, float?>? _over_y;

        /// <summary>The motion of the last step.</summary>
        CrossingMotion _motion = CrossingMotion.Idle;

        /// <summary>The name of the last motion on the ground.</summary>
        string _last = "idle";

        /// <summary>The way the body is turning to, in degrees.</summary>
        float _want;

        /// <summary>The frames gone by.</summary>
        int _frame;

        /// <summary>True when Home is met.</summary>
        bool _done;

        /// <summary>True when the body went under the height that takes it away.</summary>
        bool _fell;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Methods [verb]

        void Start() {
            _body = GetComponent<Rigidbody>();
            _own = GetComponentsInChildren<Collider>();
            _home = GameObject.Find("Home")?.transform;
            GameObject? despawn = GameObject.Find("Despawn");
            if (despawn != null) {
                _fall_away = despawn.transform.position.y;
            }
            _ground_y = groundAt;
            _over_y = overAt;
            foreach (InputMapper mapper in FindObjectsByType<InputMapper>(FindObjectsSortMode.None)) {
                mapper.UseButtonSet(set: _set);
            }
            _want = Crossing.Turned(degrees: transform.eulerAngles.y);
            Debug.Log("[Modio Crossing] start home=" + (_home != null ? _home.position.ToString() : "none") + " fall_away=" + _fall_away);
        }

        void Update() {
            if (_home == null) {
                _set.Tick(held: 0);
                return;
            }
            Vector3 place = transform.position;
            _feet = place.y - FEET_BELOW;
            float heading = Crossing.Turned(degrees: transform.eulerAngles.y);
            bool on_ground = grounded(place: place);
            if (!_fell && _feet < _fall_away) {
                _fell = true;
                Debug.Log("[Modio Crossing] fell frame=" + _frame + " at " + place);
            }
            if (_frame % STEP_FRAMES == 0 && !_done) {
                step(place: place, heading: heading, on_ground: on_ground);
            }
            _frame++;
            string name = Crossing.MotionName(motion: _motion, last: _last);
            if (on_ground && _motion != CrossingMotion.Jump && _motion != CrossingMotion.Keep && _motion != CrossingMotion.CutJump) {
                _last = name;
            }
            int held = _done ? 0 : _buttons.Next(motion: name, turn: Crossing.Turned(degrees: _want - heading));
            _set.Tick(held: held);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>One step of the deed.</summary>
        void step(Vector3 place, float heading, bool on_ground) {
            Vector3 home = _home!.position;
            float home_way = Crossing.WayOf(x: home.x - place.x, z: home.z - place.z);
            Ahead facing = look(place: place, way: heading);
            Ahead to_home = Mathf.Abs(Crossing.Turned(degrees: home_way - heading)) < 0.5f ? facing : look(place: place, way: home_way);
            Vector3 speed = _body != null ? _body.linearVelocity : Vector3.zero;
            float ahead_speed = Mathf.Sqrt((speed.x * speed.x) + (speed.z * speed.z));
            bool home_met = Mathf.Abs(place.x - home.x) <= 0.4f && Mathf.Abs(place.z - home.z) <= 0.4f && Mathf.Abs(_feet - home.y) <= 1f;
            CrossingStep step = _deed.Step(x: place.x, z: place.z, heading: heading, y: _feet, ahead_speed: ahead_speed, home_x: home.x, home_z: home.z, on_ground: on_ground, home_met: home_met, facing: facing, to_home: to_home);
            if (step.Done) {
                _done = true;
                Debug.Log("[Modio Crossing] home frame=" + _frame + " at " + place);
                return;
            }
            _want = heading + step.Turn;
            if (step.Motion == CrossingMotion.Jump && _motion != CrossingMotion.Jump) {
                Debug.Log("[Modio Crossing] jump frame=" + _frame + " at " + place + " edge=" + facing.EdgeDistance + " gap=" + facing.GapLength + " next=" + facing.NextHeight + " length=" + facing.NextLength + " rise=" + facing.RiseHeight + " room=" + facing.HeadRoom);
            }
            if (step.Motion == CrossingMotion.Stop && _motion != CrossingMotion.Stop) {
                Debug.Log("[Modio Crossing] stop frame=" + _frame + " at " + place + " heading=" + heading);
            }
            _motion = step.Motion;
        }

        /// <summary>The ground ahead, the way of <paramref name="way"/> degrees, as plain numbers.</summary>
        Ahead look(Vector3 place, float way) {
            float turned = way * Mathf.Deg2Rad;
            GroundLook seen = GroundProbe.Look(x: place.x, z: place.z, dir_x: Mathf.Sin(turned), dir_z: Mathf.Cos(turned), foot_y: _feet, ground_y: _ground_y!, over_y: _over_y);
            return new Ahead(edge_distance: seen.EdgeDistance, gap_length: seen.GapLength, next_height: seen.NextHeight, rise_distance: seen.RiseDistance, rise_height: seen.RiseHeight, drop_height: seen.DropHeight, next_length: seen.NextLength, head_room: seen.HeadRoom);
        }

        /// <summary>The ground under a place: a line cast down from SEEN_OVER over the feet.</summary>
        float? groundAt(float x, float z) {
            return nearestHit(from: new Vector3(x, _feet + SEEN_OVER, z), way: Vector3.down);
        }

        /// <summary>What is over a place: a line cast up from SEEN_OVER over the feet.</summary>
        float? overAt(float x, float z) {
            return nearestHit(from: new Vector3(x, _feet + SEEN_OVER, z), way: Vector3.up);
        }

        /// <summary>The height of the nearest hit of a line, passing over this body and over triggers; null when none.</summary>
        float? nearestHit(Vector3 from, Vector3 way) {
            int count = Physics.RaycastNonAlloc(from, way, _hits, CAST_FAR + SEEN_OVER, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            float? height = null;
            for (int i = 0; i < count; i++) {
                if (own(collider: _hits[i].collider) || _hits[i].distance >= best) {
                    continue;
                }
                best = _hits[i].distance;
                height = _hits[i].point.y;
            }
            return height;
        }

        /// <summary>True when ground is no more than GROUND_NEAR under the feet.</summary>
        bool grounded(Vector3 place) {
            float? ground = nearestHit(from: new Vector3(place.x, _feet + 0.1f, place.z), way: Vector3.down);
            return ground.HasValue && _feet - ground.Value <= GROUND_NEAR;
        }

        /// <summary>True when the collider is one of this body.</summary>
        bool own(Collider collider) {
            foreach (Collider one in _own) {
                if (one == collider) {
                    return true;
                }
            }
            return false;
        }
    }
}
#endif
