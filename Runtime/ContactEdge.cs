// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

#if UNITY_5_3_OR_NEWER
using UnityEngine;
using Modio.Core;
using Vector3 = UnityEngine.Vector3;

namespace Modio.Runtime {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The thin Unity edge of touch (TASK-051): put on the body, it gives
    /// its own TouchState the contacts of the body (what it stands on, and
    /// what it is against, by Touch.SideOf), and, through RayBoxRelay on the
    /// child named RayBox, what the RayBox is in. It makes no choice.
    /// See docs/modio_spec.md 5.7.1.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class ContactEdge : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The name of the child that is the RayBox.</summary>
        const string RAY_BOX = "RayBox";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The contacts of one collision, in an array made once.</summary>
        readonly ContactPoint[] _contacts = new ContactPoint[8];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>What the body feels.</summary>
        public TouchState State { get; } = new TouchState();

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Methods [verb]

        void Start() {
            Transform? ray_box = transform.Find(RAY_BOX);
            if (ray_box == null) {
                Debug.LogWarning("[Modio Crossing] no RayBox under " + name);
                return;
            }
            RayBoxRelay relay = ray_box.gameObject.GetComponent<RayBoxRelay>();
            if (relay == null) {
                relay = ray_box.gameObject.AddComponent<RayBoxRelay>();
            }
            relay.Owner = this;
        }

        void OnCollisionEnter(Collision collision) {
            touch(collision: collision);
        }

        void OnCollisionStay(Collision collision) {
            touch(collision: collision);
        }

        void OnCollisionExit(Collision collision) {
            State.Leave(piece_id: collision.gameObject.GetInstanceID());
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Gives the side of one collision: the normals of its contacts put together, from the piece to the body.</summary>
        void touch(Collision collision) {
            int count = collision.GetContacts(_contacts);
            if (count == 0) {
                return;
            }
            Vector3 normal = Vector3.zero;
            for (int i = 0; i < count && i < _contacts.Length; i++) {
                normal += _contacts[i].normal;
            }
            normal.Normalize();
            TouchSide side = Modio.Core.Touch.SideOf(normal: new Modio.Core.Vector3(x: normal.x, y: normal.y, z: normal.z));
            int id = collision.gameObject.GetInstanceID();
            if (side != TouchSide.Under && State.Standing == id) {
                State.Leave(piece_id: id);
            }
            State.Touch(piece_id: id, side: side);
        }
    }

    /// <summary>
    /// Put on the RayBox by ContactEdge: passes what the RayBox goes into,
    /// and comes out of, to the TouchState of its owner.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class RayBoxRelay : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>The ContactEdge of the body.</summary>
        public ContactEdge? Owner { get; set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Methods [verb]

        void OnTriggerEnter(Collider other) {
            Owner?.State.RayIn(piece_id: other.gameObject.GetInstanceID());
        }

        void OnTriggerExit(Collider other) {
            Owner?.State.RayOut(piece_id: other.gameObject.GetInstanceID());
        }
    }
}
#endif
