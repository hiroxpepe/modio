// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

#if UNITY_EDITOR

using UnityEngine;
using Germio;
using Germio.Core;
using Germio.Systems;
using Modio.Core;

namespace Modio.Runtime {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The watch run of the menu choice NPC play (docs/modio_spec.md 13.39). At the start of a play, after the scene is loaded,
    /// it asks <see cref="WatchPlan"/>; when the play is a watch run it puts <see cref="CellWalkEdge"/> on Human, sets no limit of
    /// seconds, and shows the panels. When the run has ended, or the tick of NPC play is taken off, it gives the buttons back to the
    /// human, takes off the parts that it put on, and puts the limit back. A tool run (the part was on Human before) is not touched.
    /// It is made by code, so no scene changes. For the editor only.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class WatchRun : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The name of the body that the NPC part is put on.</summary>
        const string HUMAN = "Human";

        /// <summary>The tick of NPC play is read again once in this number of frames.</summary>
        const int READ_EVERY = 15;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The limit of seconds before the mode took it away; valid when <see cref="_limit_taken"/> is true.</summary>
        float _limit_before;

        /// <summary>True when the mode set the limit to 0 and has not put it back.</summary>
        bool _limit_taken;

        /// <summary>The NPC part that the mode put on, and the two parts that it put on only because they were not there.</summary>
        CellWalkEdge? _edge;
        ContactEdge? _contact;
        Sight? _sight;

        /// <summary>True when the watch run is over.</summary>
        bool _over;

        /// <summary>The time (the clock that time scale does not touch) when the clear was first seen; -1 before.</summary>
        float _clear_at = -1f;

        /// <summary>The frames since the start.</summary>
        int _frame;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        // The start of a play, after the scene is loaded: the plan is made, and a watch run gets its part.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() {
            GameObject? human = GameObject.Find(HUMAN);
            if (human == null) {
                WatchSetting.Clear();
                if (WatchSetting.Play) {
                    Debug.LogWarning("[Modio Watch] NPC play is on, but the scene has no body named " + HUMAN + ". Nothing is put on.");
                }
                return;
            }
            WatchPlan plan = WatchSetting.Decide(present: human.GetComponent<CellWalkEdge>() != null);
            if (!plan.Watch) {
                return;
            }
            GameObject go = new GameObject("WatchRun");
            go.hideFlags = HideFlags.HideAndDontSave;
            go.AddComponent<WatchRun>().begin(human: human, plan: plan);
        }

        void Update() {
            if (_over) {
                return;
            }
            _frame++;
            bool ended = RunMark.Ended;
            bool play = true;
            if (!ended && _frame % READ_EVERY == 0) {
                play = WatchSetting.Play;
            }
            float waited = 0f;
            if (ended) {
                if (_clear_at < 0f) {
                    _clear_at = Time.unscaledTime;
                }
                waited = Time.unscaledTime - _clear_at;
            }
            bool part_gone = _edge == null;
            if (WatchPlan.Over(ended: ended, end: RunMark.End, play: play, part_gone: part_gone, waited: waited)) {
                finish(ended: ended, tick_off: !play);
            }
        }

        void OnDestroy() {
            putBack();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // Puts the parts on Human, and takes the limit away, and shows the panels.
        void begin(GameObject human, WatchPlan plan) {
            if (plan.NoLimit) {
                _limit_before = RunMark.Limit;
                _limit_taken = true;
                RunMark.Limit = 0f;
            }
            bool had_contact = human.GetComponent<ContactEdge>() != null;
            bool had_sight = human.GetComponent<Sight>() != null;
            _edge = human.AddComponent<CellWalkEdge>();
            if (!had_contact) {
                _contact = human.GetComponent<ContactEdge>();
            }
            if (!had_sight) {
                _sight = human.GetComponent<Sight>();
            }
            if (plan.Panels && FindFirstObjectByType<UnseenTint>() == null) {
                human.AddComponent<UnseenTint>();
            }
            Debug.Log("[Modio Watch] watch run begins: NPC part on " + HUMAN + ", no limit of seconds=" + plan.NoLimit + ", log to the repository=" + plan.LogToRepository);
        }

        // The end of the watch run: the buttons go back to the human first, then the parts that the mode put on are taken off.
        // The log of the run is written when the NPC part is switched off.
        void finish(bool ended, bool tick_off) {
            _over = true;
            WatchSetting.TickOff = tick_off && !ended;
            foreach (InputMapper mapper in FindObjectsByType<InputMapper>(FindObjectsSortMode.None)) {
                mapper.UseButtonSet(set: null);
            }
            if (_edge != null) {
                Destroy(_edge);
            }
            if (_contact != null) {
                Destroy(_contact);
            }
            if (_sight != null) {
                Destroy(_sight);
            }
            putBack();
            Debug.Log("[Modio Watch] watch run over (" + (ended ? "the run ended: " + RunWord.Of(end: RunMark.End, tick_off: false) : tick_off ? "the tick of NPC play is off" : "the NPC part is gone") + "): the buttons are given back to the human");
        }

        // Puts the limit of seconds back, when the mode took it away and nobody has set it since.
        void putBack() {
            if (!_limit_taken) {
                return;
            }
            _limit_taken = false;
            if (RunMark.Limit <= 0f) {
                RunMark.Limit = _limit_before;
            }
        }
    }
}

#endif
