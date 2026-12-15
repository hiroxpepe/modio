// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

#if UNITY_5_3_OR_NEWER && (UNITY_EDITOR || DEVELOPMENT_BUILD)

using System.Globalization;
using UnityEngine;
using Germio.Systems;
using Germio.Triggers;
using Modio.Core;

namespace Modio.Runtime {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Tells the end of a run to the editor tools (docs/modio_spec.md 11.7.16; TASK-102). It is made by code at
    /// the start of a play, so no scene changes. It reads Home and the falls of the game, asks
    /// <see cref="RunJudge"/> each frame, and at the end sets <see cref="RunMark"/> and writes one line. The NPC
    /// never reads it.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class RunResult : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constants

        const string GAME_SYSTEM = "GameSystem";
        const string DESPAWN = "Despawn";
        const int FIND_EVERY = 30;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        float _start;
        int _falls;
        int _frame;
        GameSystem? _game;
        Despawn? _despawn;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Methods [verb]

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() {
            GameObject go = new GameObject("RunResult");
            go.hideFlags = HideFlags.HideAndDontSave;
            go.AddComponent<RunResult>();
        }

        void OnEnable() {
            RunMark.Reset();
            _start = Time.unscaledTime;
            _falls = 0;
            _frame = 0;
        }

        void OnDisable() {
            if (_despawn != null) {
                _despawn.Despawned -= onDespawned;
                _despawn = null;
            }
        }

        void Update() {
            if (RunMark.Ended) {
                return;
            }
            if (_frame % FIND_EVERY == 0 && (_game == null || _despawn == null)) {
                findParts();
            }
            _frame++;
            float seconds = Time.unscaledTime - _start;
            RunEnd end = RunJudge.Decide(
                home_reached: _game != null && _game.Home,
                fall_count: _falls,
                seconds: seconds,
                limit: RunMark.Limit
            );
            if (end != RunEnd.Running) {
                finish(end: end, seconds: seconds);
            }
        }

        void findParts() {
            if (_game == null) {
                GameObject? system = GameObject.Find(GAME_SYSTEM);
                _game = system != null ? system.GetComponent<GameSystem>() : null;
            }
            if (_despawn == null) {
                GameObject? place = GameObject.Find(DESPAWN);
                _despawn = place != null ? place.GetComponent<Despawn>() : null;
                if (_despawn != null) {
                    _despawn.Despawned += onDespawned;
                }
            }
        }

        void onDespawned() {
            _falls++;
        }

        void finish(RunEnd end, float seconds) {
            RunMark.Seconds = seconds;
            RunMark.Falls = _falls;
            RunMark.End = (int)end;
            string word = end == RunEnd.Clear ? "clear" : end == RunEnd.Fell ? "fell" : "over";
            Debug.Log("[Modio Run] result " + word + " seconds " + seconds.ToString("F1", CultureInfo.InvariantCulture) + " falls " + _falls);
            RunMark.Ended = true;
        }
    }
}

#endif
