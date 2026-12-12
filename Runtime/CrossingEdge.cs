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
    /// The thin Unity edge of the crossing by pieces (TASK-055): put on a
    /// body (Human) in place of the player. Each 4 frames, it gives the
    /// pieces in sight (BroadPhaseEdge, RayEdge, the Sight of germio) and the
    /// piece stood on (ContactEdge) to its PieceMap, and asks PieceCrossing
    /// for the motion; each frame, it gives the buttons of that motion to
    /// every InputMapper of the scene through a ButtonSet. No choice of its
    /// own stands here. See docs/modio_spec.md 5.7.1.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [DefaultExecutionOrder(-1000)]
    public class CrossingEdge : MonoBehaviour, INameSource {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How far under the place of the body its feet are (the base of the collider of Pete.prefab).</summary>
        const float FEET_BELOW = 0.055f;

        /// <summary>How far over the feet the eye is.</summary>
        const float EYE = 0.8f;

        /// <summary>The radius of the body (the collider of Pete.prefab).</summary>
        const float BODY_RADIUS = 0.15f;

        /// <summary>The frames between two steps.</summary>
        const int STEP_FRAMES = 4;

        /// <summary>How near Home the body must be across to meet it.</summary>
        const float HOME_NEAR = 0.4f;

        /// <summary>How far over the place of Home the crystal is seen.</summary>
        const float CRYSTAL_UP = 0.5f;

        /// <summary>How near Home the feet must be up or down to meet it.</summary>
        const float HOME_UP = 1f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The buttons given to every InputMapper of the scene.</summary>
        readonly ButtonSet _set = new ButtonSet();

        /// <summary>Turns a motion into the buttons held.</summary>
        readonly MotionButtons _buttons = new MotionButtons();

        /// <summary>The crossing of this body.</summary>
        readonly PieceCrossing _crossing = new PieceCrossing();

        /// <summary>The pieces seen or touched.</summary>
        readonly PieceMap _map = new PieceMap();

        /// <summary>The hits of one look.</summary>
        readonly RawHit[] _hits = new RawHit[64];

        /// <summary>Each collider of the scene that is not a trigger, by the instance id of its object, with its kind.</summary>
        readonly Dictionary<int, (string Kind, Collider Collider)> _names = new Dictionary<int, (string Kind, Collider Collider)>();

        /// <summary>The parts of this body.</summary>
        Sight? _sight;
        BroadPhaseEdge? _broad;
        RayEdge? _rays;
        ContactEdge? _contact;
        Rigidbody? _body;

        /// <summary>Home.</summary>
        Transform? _home;

        /// <summary>Under this height, the body is taken away (the place of Despawn).</summary>
        float _fall_away = float.MinValue;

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

        /// <summary>The lines to the crystal: a line that meets only Home itself is not stopped.</summary>
        HomeRays? _home_rays;

        /// <summary>True once the crystal is seen (said once in the log).</summary>
        bool _home_seen;

        /// <summary>The move last said in the log, and the piece it goes to.</summary>
        LinkKind _said_move = LinkKind.None;
        int _said_to;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>The kind of the object of an instance id (INameSource): Ground, Block, Wall, or "".</summary>
        public (string Kind, string ID) NameOf(int instance_id) {
            return _names.TryGetValue(instance_id, out (string Kind, Collider Collider) named) ? (named.Kind, "") : ("", "");
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Methods [verb]

        void Awake() {
            _sight = GetComponent<Sight>();
            if (_sight == null) {
                _sight = gameObject.AddComponent<Sight>();
            }
            _broad = GetComponent<BroadPhaseEdge>();
            if (_broad == null) {
                _broad = gameObject.AddComponent<BroadPhaseEdge>();
            }
            _rays = GetComponent<RayEdge>();
            if (_rays == null) {
                _rays = gameObject.AddComponent<RayEdge>();
            }
            _contact = GetComponent<ContactEdge>();
            if (_contact == null) {
                _contact = gameObject.AddComponent<ContactEdge>();
            }
            _body = GetComponent<Rigidbody>();
        }

        void Start() {
            foreach (Collider collider in FindObjectsByType<Collider>(FindObjectsSortMode.None)) {
                if (collider.isTrigger) {
                    continue;
                }
                _names[collider.gameObject.GetInstanceID()] = (Pieces.KindOf(name: collider.gameObject.name), collider);
            }
            _home = GameObject.Find("Home")?.transform;
            if (_home != null) {
                _home_rays = new HomeRays(rays: _rays!, home_id: _home.gameObject.GetInstanceID());
            }
            GameObject? despawn = GameObject.Find("Despawn");
            if (despawn != null) {
                _fall_away = despawn.transform.position.y;
            }
            foreach (InputMapper mapper in FindObjectsByType<InputMapper>(FindObjectsSortMode.None)) {
                mapper.UseButtonSet(set: _set);
            }
            _want = Crossing.Turned(degrees: transform.eulerAngles.y);
            Debug.Log("[Modio Crossing] start home=" + (_home != null ? _home.position.ToString() : "none") + " fall_away=" + _fall_away + " colliders=" + _names.Count);
        }

        void Update() {
            if (_home == null) {
                _set.Tick(held: 0);
                return;
            }
            Vector3 place = transform.position;
            float feet = place.y - FEET_BELOW;
            float heading = Crossing.Turned(degrees: transform.eulerAngles.y);
            if (!_fell && feet < _fall_away) {
                _fell = true;
                Debug.Log("[Modio Crossing] fell frame=" + _frame + " at " + place);
            }
            if (_frame % STEP_FRAMES == 0 && !_done) {
                step(place: place, feet: feet, heading: heading);
            }
            _frame++;
            string name = Crossing.MotionName(motion: _motion, last: _last);
            bool on_ground = _contact != null && _contact.State.Standing != 0;
            if (on_ground && _motion != CrossingMotion.Jump && _motion != CrossingMotion.Keep && _motion != CrossingMotion.CutJump) {
                _last = name;
            }
            int held = _done ? 0 : _buttons.Next(motion: name, turn: Crossing.Turned(degrees: _want - heading));
            _set.Tick(held: held);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>One step: look, keep the piece stood on, and ask PieceCrossing.</summary>
        void step(Vector3 place, float feet, float heading) {
            TouchState touch = _contact!.State;
            var eye = new Modio.Core.Vector3(x: place.x, y: feet + EYE, z: place.z);
            int found = _broad!.Find(origin: eye, radius: _sight!.Reach, buffer: _hits);
            PieceEye.Take(eye: eye, heading: heading, reach: _sight.Reach, half_yaw: _sight.HalfYaw, half_pitch: _sight.HalfPitch, hits: _hits, hit_count: found, names: this, rays: _rays!, map: _map);
            if (touch.Standing != 0 && _names.TryGetValue(touch.Standing, out (string Kind, Collider Collider) stood) && Pieces.IsPiece(kind: stood.Kind)) {
                Bounds bounds = stood.Collider.bounds;
                _map.Keep(piece: new Piece(id: touch.Standing, kind: stood.Kind, min: new Modio.Core.Vector3(x: bounds.min.x, y: bounds.min.y, z: bounds.min.z), max: new Modio.Core.Vector3(x: bounds.max.x, y: bounds.max.y, z: bounds.max.z)));
            }
            Vector3 speed = _body != null ? _body.linearVelocity : Vector3.zero;
            Vector3 ahead = transform.forward;
            float ahead_speed = (speed.x * ahead.x) + (speed.z * ahead.z);
            Vector3 home = _home!.position;
            bool home_met = Mathf.Abs(place.x - home.x) <= HOME_NEAR && Mathf.Abs(place.z - home.z) <= HOME_NEAR && Mathf.Abs(feet - home.y) <= HOME_UP;
            bool home_seen = PieceEye.InSight(eye: eye, heading: heading, reach: _sight.Reach, half_yaw: _sight.HalfYaw, half_pitch: _sight.HalfPitch, point: new Modio.Core.Vector3(x: home.x, y: home.y + CRYSTAL_UP, z: home.z), rays: _home_rays!);
            if (home_seen && !_home_seen) {
                _home_seen = true;
                Debug.Log("[Modio Crossing] crystal seen frame=" + _frame + " at " + place);
            }
            CrossingStep step = _crossing.Step(x: place.x, z: place.z, y: feet, heading: heading, ahead_speed: ahead_speed, body_radius: BODY_RADIUS, touch: touch, map: _map, home_x: home.x, home_y: home.y, home_z: home.z, home_met: home_met, home_seen: home_seen, time: Time.time, fall_away: _fall_away);
            if (step.Done) {
                _done = true;
                Debug.Log("[Modio Crossing] home frame=" + _frame + " at " + place);
                return;
            }
            if (_crossing.Move != _said_move || _crossing.MoveTo != _said_to) {
                Debug.Log("[Modio Crossing] move " + _crossing.Move + " from " + touch.Standing + " to " + _crossing.MoveTo + " frame=" + _frame + " at " + place + " heading=" + heading.ToString("F0") + " pieces=" + _map.Count);
                _said_move = _crossing.Move;
                _said_to = _crossing.MoveTo;
            }
            if (step.Motion != _motion) {
                Debug.Log("[Modio Crossing] motion " + step.Motion + " frame=" + _frame + " at " + place + " heading=" + heading.ToString("F0") + " turn=" + step.Turn.ToString("F0") + " speed=" + ahead_speed.ToString("F2") + " stood=" + touch.Standing + " against=" + touch.AgainstCount);
            }
            _want = heading + step.Turn;
            _motion = step.Motion;
        }
    }

    /// <summary>
    /// The lines of RayEdge, where a line that meets only the object of
    /// Home is not stopped (the crystal is not in the way of itself).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class HomeRays : IRaySource {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        readonly IRaySource _rays;

        readonly int _home_id;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        public HomeRays(IRaySource rays, int home_id) {
            _rays = rays;
            _home_id = home_id;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        public RawRay Cast(Modio.Core.Vector3 from, Modio.Core.Vector3 direction, float reach) {
            RawRay ray = _rays.Cast(from: from, direction: direction, reach: reach);
            return ray.Hit && ray.ID == _home_id ? new RawRay(hit: false, id_value: 0) : ray;
        }
    }
}
#endif
