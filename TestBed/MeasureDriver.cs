// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
using Germio;
using Germio.Core;
using Germio.Players;
using Modio.TestBed.Core;

namespace Modio.TestBed {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Plays the steps of a game by itself: it makes the level new, puts the body at a place, and presses the
    /// buttons. In each frame it tells the profiler of Unity which step is measured, and if a button was pressed
    /// or let go. MemoryCheck reads that. How the body went is kept as numbers, and nothing is made in memory for it.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [DefaultExecutionOrder(-1000)]
    public class MeasureDriver : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// How long the level has to begin.
        /// </summary>
        const float BEGIN_SECONDS = 1f;

        /// <summary>
        /// How long the body has to come to rest at its place, before it is measured.
        /// </summary>
        const float REST_SECONDS = 0.5f;

        /// <summary>
        /// For how many frames after a change of the buttons a frame is one with a press.
        /// </summary>
        const int PRESS_FRAMES = 2;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>
        /// The number of the step for the profiler, and 1 when a button was pressed. The step is -1 when nothing is measured.
        /// </summary>
        readonly int[] _told = { -1, 0 };

        /// <summary>
        /// What was to be done and was not.
        /// </summary>
        readonly StringBuilder _missing = new();

        /// <summary>
        /// The numbers of all steps.
        /// </summary>
        readonly StringBuilder _numbers = new();

        /// <summary>
        /// How the body goes in this step.
        /// </summary>
        readonly MoveFacts _facts = new();

        /// <summary>
        /// The game.
        /// </summary>
        IGameFacing _game = null!;

        /// <summary>
        /// The steps.
        /// </summary>
        MeasureStep[] _steps = Array.Empty<MeasureStep>();

        /// <summary>
        /// Which steps were good.
        /// </summary>
        RoundMarks _marks = new(names: Array.Empty<string>());

        /// <summary>
        /// The buttons that are pressed.
        /// </summary>
        ButtonSet _set = null!;

        /// <summary>
        /// The body.
        /// </summary>
        Rigidbody? _body;

        /// <summary>
        /// The camera.
        /// </summary>
        Transform? _camera;

        /// <summary>
        /// How many times all steps are played.
        /// </summary>
        int _rounds = 1;

        /// <summary>
        /// The round.
        /// </summary>
        int _round;

        /// <summary>
        /// The step.
        /// </summary>
        int _step = -1;

        /// <summary>
        /// The time in this part of the step.
        /// </summary>
        float _time;

        /// <summary>
        /// What was done in this step, one bit for each event of the game.
        /// </summary>
        int _done;

        /// <summary>
        /// The time of the frame of this step that took longest, in seconds.
        /// </summary>
        float _slowest;

        /// <summary>
        /// The buttons that were down in the last frame, one bit for each.
        /// </summary>
        int _held;

        /// <summary>
        /// How many frames there still are with a press.
        /// </summary>
        int _press;

        /// <summary>
        /// A value indicating whether the level is there.
        /// </summary>
        bool _loaded;

        /// <summary>
        /// A value indicating whether the body is at its place.
        /// </summary>
        bool _placed;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Fields

        /// <summary>
        /// The mark under which the profiler keeps the number of the step.
        /// </summary>
        public static readonly Guid MARK = new(g: "5b0c7a52-5d4e-4c43-9a55-0f6b0a2f9e31");

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Events [verb, verb phrase]

        /// <summary>
        /// Is told at the end of a step, while the level is still there: its number and its name.
        /// </summary>
        public event Action<int, string>? StepEnded;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>
        /// Gets a value indicating whether all rounds were played.
        /// </summary>
        public bool Done { get => _round >= _rounds || _steps.Length == 0; }

        /// <summary>
        /// Gets the names of the steps.
        /// </summary>
        public string[] Names { get => Array.ConvertAll(array: _steps, converter: x => x.Name); }

        /// <summary>
        /// Gets what was to be done and was not, and which steps were not the same in all rounds.
        /// </summary>
        public string Missing {
            get {
                string all = _missing.ToString();
                foreach (string one in _marks.Changed()) {
                    all += $"not the same in all rounds: {one}\n";
                }
                return all;
            }
        }

        /// <summary>
        /// Gets the numbers of all steps, one line for each, and how many steps were good.
        /// </summary>
        public string Numbers { get => $"good steps\t{_marks.Good()} of {_steps.Length}, in {_rounds} rounds\n\nround\tstep\trise\tdrop\tfar\tspeed\tlook\tslowest ms\tend x y z\tdone\n{_numbers}"; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Makes a driver, and begins.
        /// </summary>
        /// <param name="game">The game.</param>
        /// <param name="rounds">How many times all steps are played.</param>
        public static MeasureDriver Make(IGameFacing game, int rounds) {
            MeasureDriver driver = new GameObject(name: "MeasureDriver").AddComponent<MeasureDriver>();
            driver._game = game;
            driver._rounds = rounds;
            driver.read();
            return driver;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>
        /// Stays when the level is made new.
        /// </summary>
        void Awake() {
            DontDestroyOnLoad(target: gameObject);
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            _set = new ButtonSet();
            SceneManager.sceneLoaded += onLoaded;
        }

        /// <summary>
        /// Begins the first step.
        /// </summary>
        void Start() {
            begin();
        }

        /// <summary>
        /// Goes on with the step.
        /// </summary>
        void Update() {
            bool measured = _placed && _time >= REST_SECONDS;
            int held = measured ? _steps[_step].Buttons.Held(time: _time - REST_SECONDS) : 0;
            _press = held != _held ? PRESS_FRAMES : Math.Max(val1: 0, val2: _press - 1);
            _held = held;
            _told[0] = measured ? _step : -1;
            _told[1] = _press > 0 ? 1 : 0;
            Profiler.EmitFrameMetaData(id: MARK, tag: 0, data: _told);
            if (Done || !_loaded) {
                return;
            }
            _time += Time.deltaTime;
            if (!_placed) {
                if (_time >= BEGIN_SECONDS) {
                    put();
                }
                return;
            }
            _set.Tick(held: held);
            _done |= _game.Done;
            watch(begun: measured);
            if (_time >= REST_SECONDS + _steps[_step].Seconds) {
                end();
            }
        }

        /// <summary>
        /// Hears no more of the scenes.
        /// </summary>
        void OnDestroy() {
            SceneManager.sceneLoaded -= onLoaded;
        }

        /// <summary>
        /// Reads the table of the game. A line that is no step is written down, and nothing is played.
        /// </summary>
        void read() {
            try {
                _steps = Array.ConvertAll(array: _game.Steps, converter: x => MeasureStep.Read(line: x, events: _game.Events, starts: _game.Starts, index: y => ButtonSet.IndexOf(name: y)));
            } catch (FormatException error) {
                _missing.Append(value: error.Message).Append(value: '\n');
            }
            _marks = new RoundMarks(names: Names);
        }

        /// <summary>
        /// Makes the level new for the next step.
        /// </summary>
        void begin() {
            _step++;
            if (_step >= _steps.Length) {
                _step = 0;
                _round++;
            }
            _placed = _loaded = false;
            _time = 0f;
            if (!Done) {
                SceneManager.LoadScene(sceneName: Path.GetFileNameWithoutExtension(path: _game.Scene));
            }
        }

        /// <summary>
        /// Is called when the level is there, before anything in it has begun.
        /// </summary>
        void onLoaded(UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode) {
            _loaded = !Done && scene.path == _game.Scene;
            if (_loaded) {
                _game.Load(start: _steps[_step].Start);
            }
        }

        /// <summary>
        /// Puts the body at its place, and takes the buttons.
        /// </summary>
        void put() {
            float[] place = _steps[_step].Place;
            _body = FindAnyObjectByType<Human>().GetComponent<Rigidbody>();
            _camera = Camera.main != null ? Camera.main.transform : null;
            foreach (InputMapper one in FindObjectsByType<InputMapper>(sortMode: FindObjectsSortMode.None)) {
                one.UseButtonSet(set: _set);
            }
            _body.transform.SetPositionAndRotation(position: new Vector3(x: place[0], y: place[1], z: place[2]), rotation: Quaternion.Euler(x: 0f, y: place[3], z: 0f));
            _body.linearVelocity = Vector3.zero;
            Physics.SyncTransforms();
            if (_round == 0 && _step == 0) {
                lookAt(body: _body);
            }
            _game.Begin(start: _steps[_step].Start);
            _game.Hear();
            _done = 0;
            _slowest = 0f;
            _placed = true;
            _time = 0f;
        }

        /// <summary>
        /// Looks if the body goes by the rules of the cat: its size, its hand, its bones and its motions.
        /// </summary>
        void lookAt(Rigidbody body) {
            CapsuleCollider shape = body.GetComponent<CapsuleCollider>();
            Transform hand = body.transform.Find(n: "RayBox");
            BoxCollider? box = hand != null ? hand.GetComponent<BoxCollider>() : null;
            Vector3 most = box != null ? hand!.localPosition + box.center + box.size * 0.5f : Vector3.zero;
            string[] bones = Array.ConvertAll(array: body.GetComponentsInChildren<Transform>(includeInactive: true), converter: x => x.name);
            _missing.Append(value: BodyRules.Misses(high: shape.height, side: shape.radius, hand_high: most.y - shape.center.y + shape.height * 0.5f, hand_out: most.z - shape.center.z, bones: bones));
            _missing.Append(value: _game.FindMissing());
        }

        /// <summary>
        /// Keeps how the body goes.
        /// </summary>
        /// <param name="begun">False while it comes to rest at its place.</param>
        void watch(bool begun) {
            if (_body == null) {
                return;
            }
            Vector3 at = _body.position;
            Vector3 way = _body.linearVelocity;
            float look = _camera != null ? _camera.eulerAngles.y : 0f;
            if (begun) {
                _slowest = Mathf.Max(a: _slowest, b: Time.unscaledDeltaTime);
                _facts.Step(x: at.x, y: at.y, z: at.z, look: look, speed: Mathf.Sqrt(f: way.x * way.x + way.z * way.z));
            } else {
                _facts.Begin(x: at.x, y: at.y, z: at.z, look: look);
            }
        }

        /// <summary>
        /// Looks if all was as it had to be, and goes on.
        /// </summary>
        void end() {
            MeasureStep step = _steps[_step];
            string left = step.Misses(done: _done, events: _game.Events);
            string misses = _body != null ? step.Moves.Misses(facts: _facts) : "the body is gone";
            bool good = left.Length == 0 && misses.Length == 0;
            _marks.Add(step: _step, good: good);
            Vector3 at = _body != null ? _body.position : Vector3.zero;
            string line = FormattableString.Invariant(formattable: $"{_round + 1}\t{step.Name}\t{_facts.Rise:0.00}\t{_facts.Drop:0.00}\t{_facts.Far:0.00}\t{_facts.Speed:0.00}\t{_facts.Look:0}\t{_slowest * 1000f:0.0}\t{at.x:0.00} {at.y:0.00} {at.z:0.00}\t{names(bits: _done)}");
            _numbers.Append(value: line).Append(value: '\n');
            Debug.Log(message: $"[Modio MeasureDriver] {line}");
            if (!good) {
                _missing.Append(value: $"round {_round + 1}, {step.Name}: {left}{misses}\n");
            }
            _set.Tick(held: 0);
            StepEnded?.Invoke(arg1: _step, arg2: step.Name);
            begin();
        }

        /// <summary>
        /// Gives the names of events.
        /// </summary>
        string names(int bits) {
            var text = new StringBuilder();
            for (int i = 0; i < _game.Events.Length; i++) {
                if ((bits & 1 << i) != 0) {
                    text.Append(value: _game.Events[i]).Append(value: ' ');
                }
            }
            return text.ToString();
        }
    }
}
