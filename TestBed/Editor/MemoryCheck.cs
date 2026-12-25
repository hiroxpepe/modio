// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Unity.Collections;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using Modio.Runtime;
using Modio.TestBed.Editor.Core;

namespace Modio.TestBed.Editor {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Measures a game in Unity: how the body goes, and how much memory is made while it is played, with the line of
    /// the code that does it. One press in the menu, or one command. It plays by itself, and writes Logs/measure.txt.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class MemoryCheck {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>
        /// How many rounds a true measure has. A game that goes by chance is seen in them.
        /// </summary>
        const int FULL = 3;

        /// <summary>
        /// The name under which the editor knows that a measure was begun by a command: it is closed after it. It stays when the code is read again.
        /// </summary>
        const string CLOSE = "modio_measure_close";

        /// <summary>
        /// The same, for how many rounds are played.
        /// </summary>
        const string ROUNDS = "modio_measure_rounds";

        /// <summary>
        /// After how many seconds a round is broken off.
        /// </summary>
        const double MOST_SECONDS = 300;

        /// <summary>
        /// How many times the editor goes round after the last step, so that the last frames come in.
        /// </summary>
        const int LAST_ROUNDS = 20;

        /// <summary>
        /// How many errors are written.
        /// </summary>
        const int MOST_ERRORS = 20;

        /// <summary>
        /// How wide a picture is.
        /// </summary>
        const int WIDE = 480;

        /// <summary>
        /// How high a picture is.
        /// </summary>
        const int HIGH = 270;

        /// <summary>
        /// How good a picture is, up to 100.
        /// </summary>
        const int PICTURE_GOOD = 70;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Fields

        /// <summary>
        /// What plays.
        /// </summary>
        static MeasureDriver? _driver;

        /// <summary>
        /// What is added up.
        /// </summary>
        static MemoryReport _report = new(names: new string[0]);

        /// <summary>
        /// The errors of the play.
        /// </summary>
        static readonly List<string> ERRORS = new();

        /// <summary>
        /// The names over the sample that is read now, the outermost first.
        /// </summary>
        static readonly List<string> PATH = new();

        /// <summary>
        /// For each of these names, the last sample that is under it.
        /// </summary>
        static readonly List<int> ENDS = new();

        /// <summary>
        /// The calls that led to one sample.
        /// </summary>
        static readonly List<ulong> CALLS = new();

        /// <summary>
        /// How the body went in each step.
        /// </summary>
        static string _numbers = string.Empty;

        /// <summary>
        /// The last frame that was read.
        /// </summary>
        static int _frame;

        /// <summary>
        /// How many times the editor still goes round.
        /// </summary>
        static int _rounds;

        /// <summary>
        /// When it is broken off.
        /// </summary>
        static double _limit;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Plays all steps one time, from the menu.
        /// </summary>
        [MenuItem("Tools/Modio/Measure this game")]
        public static void Measure() {
            begin(rounds: 1);
        }

        /// <summary>
        /// Plays all steps three times, from the menu, and says if they are the same each time.
        /// </summary>
        [MenuItem("Tools/Modio/Measure this game three times")]
        public static void MeasureFull() {
            begin(rounds: FULL);
        }

        /// <summary>
        /// Plays all steps one time from a command, and closes the editor at the end.
        /// </summary>
        public static void MeasureAndClose() {
            SessionState.SetBool(CLOSE, true);
            begin(rounds: 1);
        }

        /// <summary>
        /// Plays all steps three times from a command, and closes the editor at the end.
        /// </summary>
        public static void MeasureFullAndClose() {
            SessionState.SetBool(CLOSE, true);
            begin(rounds: FULL);
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Finds what the game says of itself. There is one such class in a game.
        /// </summary>
        static IGameFacing findGame() {
            Type? type = TypeCache.GetTypesDerivedFrom<IGameFacing>().FirstOrDefault(x => !x.IsAbstract);
            if (type == null) {
                throw new InvalidOperationException("this game has no class of the kind IGameFacing");
            }
            return (IGameFacing) Activator.CreateInstance(type);
        }

        /// <summary>
        /// Opens the level, and begins the play.
        /// </summary>
        static void begin(int rounds) {
            EditorSceneManager.OpenScene(findGame().Scene);
            SessionState.SetInt(ROUNDS, rounds);
            WatchSetting.Measured = true;
            // When the project does not read the code again at the start of a play, this is what hears of it.
            wake();
            EditorApplication.EnterPlaymode();
        }

        /// <summary>
        /// Goes on after the code was read again, which it is at the start of a play.
        /// </summary>
        [InitializeOnLoadMethod]
        static void wake() {
            if (WatchSetting.Measured) {
                EditorApplication.playModeStateChanged -= onChanged;
                EditorApplication.playModeStateChanged += onChanged;
            }
        }

        /// <summary>
        /// Begins with the play, and closes the editor after it.
        /// </summary>
        static void onChanged(PlayModeStateChange change) {
            if (change == PlayModeStateChange.EnteredPlayMode) {
                turnOn();
            }
            if (change == PlayModeStateChange.EnteredEditMode) {
                EditorApplication.playModeStateChanged -= onChanged;
                if (SessionState.GetBool(CLOSE, false)) {
                    SessionState.EraseBool(CLOSE);
                    EditorApplication.Exit(0);
                }
            }
        }

        /// <summary>
        /// Turns the profiler on, with the line of the code for each thing that is made in memory.
        /// </summary>
        static void turnOn() {
            ERRORS.Clear();
            int played = SessionState.GetInt(ROUNDS, 1);
            _driver = MeasureDriver.Make(game: findGame(), rounds: played);
            _driver.StepEnded += takePicture;
            _report = new MemoryReport(names: _driver.Names);
            _rounds = LAST_ROUNDS;
            _limit = EditorApplication.timeSinceStartup + MOST_SECONDS * played;
            ProfilerDriver.ClearAllFrames();
            ProfilerDriver.profileEditor = false;
            ProfilerDriver.memoryRecordMode = ProfilerMemoryRecordMode.GCAlloc;
            ProfilerDriver.enabled = true;
            _frame = ProfilerDriver.lastFrameIndex;
            Application.logMessageReceived += onLog;
            EditorApplication.update += step;
            Debug.Log($"[Modio MemoryCheck] the measure begins: {_driver.Names.Length} steps, {played} rounds");
        }

        /// <summary>
        /// Keeps the errors.
        /// </summary>
        static void onLog(string text, string stack, LogType type) {
            if (type is LogType.Error or LogType.Exception or LogType.Assert && ERRORS.Count < MOST_ERRORS && !MemoryReport.IsOfEditor(stack: stack)) {
                ERRORS.Add($"{type}: {text} / {MemoryReport.PlaceOf(stack: stack)}");
            }
        }

        /// <summary>
        /// Reads the frames that came in, and ends when all steps were played.
        /// </summary>
        static void step() {
            // The console of the editor may be set to stop the play at each error. The measure writes errors down and goes on.
            if (EditorApplication.isPaused) {
                EditorApplication.isPaused = false;
                Debug.Log("[Modio MemoryCheck] the editor had stopped the play; it goes on");
            }
            readFrames();
            bool late = EditorApplication.timeSinceStartup > _limit;
            bool gone = !EditorApplication.isPlaying || _driver == null;
            if (!gone && !late && (!_driver!.Done || _rounds-- > 0)) {
                return;
            }
            string missing = _driver != null ? _driver.Missing : "the play was broken off\n";
            _numbers = _driver != null ? _driver.Numbers : string.Empty;
            if (late) {
                missing += "the time was over\n";
            }
            end(missing: missing + string.Concat(ERRORS.Select(x => x + "\n")));
        }

        /// <summary>
        /// Reads all frames that were not read yet.
        /// </summary>
        static void readFrames() {
            int last = ProfilerDriver.lastFrameIndex;
            for (int i = Math.Max(_frame + 1, ProfilerDriver.firstFrameIndex); i <= last; i++) {
                readFrame(frame: i);
            }
            _frame = Math.Max(_frame, last);
        }

        /// <summary>
        /// Reads one frame of the main thread. Only what is under PlayerLoop is of the game.
        /// </summary>
        /// <param name="frame">Its number.</param>
        static void readFrame(int frame) {
            using RawFrameDataView view = ProfilerDriver.GetRawFrameDataView(frame, 0);
            if (view == null || !view.valid || view.GetFrameMetaDataCount(MeasureDriver.MARK, 0) == 0) {
                return;
            }
            using NativeArray<int> told = view.GetFrameMetaData<int>(MeasureDriver.MARK, 0);
            int measured = told[0];
            if (measured < 0) {
                return;
            }
            _report.AddFrame(step: measured);
            int made = view.GetMarkerId("GC.Alloc");
            PATH.Clear();
            ENDS.Clear();
            for (int i = 0; i < view.sampleCount; i++) {
                while (ENDS.Count > 0 && i > ENDS[ENDS.Count - 1]) {
                    ENDS.RemoveAt(ENDS.Count - 1);
                    PATH.RemoveAt(PATH.Count - 1);
                }
                if (view.GetSampleMarkerId(i) == made) {
                    if (PATH.Contains("PlayerLoop")) {
                        addMade(view: view, sample: i, frame: frame, measured: measured, pressed: told[1] > 0);
                    }
                    continue;
                }
                PATH.Add(view.GetSampleName(i));
                ENDS.Add(i + view.GetSampleChildrenCountRecursive(i));
            }
        }

        /// <summary>
        /// Takes one thing that was made in memory: how big it is, in which call of a script, and at which line of the code.
        /// </summary>
        static void addMade(RawFrameDataView view, int sample, int frame, int measured, bool pressed) {
            view.GetSampleCallstack(sample, CALLS);
            var stack = new StringBuilder();
            foreach (ulong call in CALLS) {
                FrameDataView.MethodInfo method = view.ResolveMethodInfo(call);
                if (!string.IsNullOrEmpty(method.methodName)) {
                    stack.Append($"[{method.sourceFileName}:{method.sourceFileLine}] {method.methodName}\n");
                }
            }
            string script = MemoryReport.ScriptOf(path: PATH);
            string lines = stack.ToString();
            // What measures is not a part of the game.
            if (lines.Contains("Modio.TestBed.") || script.StartsWith(nameof(MeasureDriver)) || script.StartsWith(nameof(PlayMeter))) {
                return;
            }
            _report.Add(step: measured, frame: frame, place: $"{script} | {MemoryReport.PlaceOf(stack: lines)}", size: view.GetSampleMetadataAsLong(sample, 0), pressed: pressed);
        }

        /// <summary>
        /// Makes a small picture of the end of a step, as the camera of the game sees it.
        /// </summary>
        static void takePicture(int step, string name) {
            Camera camera = Camera.main;
            if (camera == null) {
                return;
            }
            RenderTexture before = RenderTexture.active, own = camera.targetTexture;
            RenderTexture target = RenderTexture.GetTemporary(WIDE, HIGH, 24);
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            var picture = new Texture2D(WIDE, HIGH, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0f, 0f, WIDE, HIGH), 0, 0);
            camera.targetTexture = own;
            RenderTexture.active = before;
            RenderTexture.ReleaseTemporary(target);
            Directory.CreateDirectory(findFolder(name: "measure"));
            File.WriteAllBytes(Path.Combine(findFolder(name: "measure"), $"{step + 1:00}_{name.Replace(' ', '_')}.jpg"), picture.EncodeToJPG(PICTURE_GOOD));
            UnityEngine.Object.DestroyImmediate(picture);
        }

        /// <summary>
        /// Gives a place in the folder Logs of the project.
        /// </summary>
        static string findFolder(string name) {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Logs", name));
        }

        /// <summary>
        /// Writes the report, puts the profiler back, and ends the play.
        /// </summary>
        /// <param name="missing">What was not done, and the errors.</param>
        static void end(string missing) {
            EditorApplication.update -= step;
            Application.logMessageReceived -= onLog;
            ProfilerDriver.enabled = false;
            ProfilerDriver.memoryRecordMode = ProfilerMemoryRecordMode.None;
            WatchSetting.Measured = false;
            SessionState.EraseInt(ROUNDS);
            string path = findFolder(name: "measure.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            string text = $"{_report.ToText(missing: missing)}\n{_numbers}";
            File.WriteAllText(path, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            Debug.Log($"[Modio MemoryCheck] {path}\n{text}");
            EditorApplication.ExitPlaymode();
        }
    }
}
