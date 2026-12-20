// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using Modio.Core;
using Modio.Runtime;

namespace Modio.Editor {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The window that pushes the new logs of the watch runs (docs/modio_spec.md 13.39.12). It lists the new files under the folder of
    /// the logs, takes a message, and with the button Go push adds those files, commits only those files, and pushes. It does nothing in a
    /// frame of a play; the work is done when the button is pressed. For the editor only.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class WatchPushWindow : EditorWindow {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The path of the menu item.</summary>
        const string MENU_PATH = "Tools/Modio/Push new logs...";

        /// <summary>The most milliseconds that one step of the work may take.</summary>
        const int STEP_LIMIT = 60000;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The new files under the folder of the logs, as the paths of the repository.</summary>
        List<string> _files = new List<string>();

        /// <summary>The message of the commit that the master writes.</summary>
        string _message = PushList.MESSAGE;

        /// <summary>What the steps told, shown under the buttons.</summary>
        string _output = "";

        /// <summary>The scroll place of the output.</summary>
        Vector2 _scroll;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        [MenuItem(MENU_PATH)]
        static void open() {
            GetWindow<WatchPushWindow>(title: "Push new logs").Show();
        }

        void OnEnable() {
            readAgain();
        }

        void OnGUI() {
            EditorGUILayout.LabelField("New files under " + PushList.ROOT + " (" + _files.Count + ")", EditorStyles.boldLabel);
            if (_files.Count == 0) {
                EditorGUILayout.HelpBox("There are no new files to push.", MessageType.Info);
            }
            foreach (string path in _files) {
                EditorGUILayout.LabelField(path);
            }
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Message of the commit (" + _message.Length + " characters)");
            _message = EditorGUILayout.TextField(_message);
            bool close = false;
            using (new EditorGUILayout.HorizontalScope()) {
                if (GUILayout.Button("Read again")) {
                    readAgain();
                }
                if (GUILayout.Button("Cancel")) {
                    close = true;
                }
                using (new EditorGUI.DisabledScope(_files.Count == 0 || _message.Trim().Length == 0)) {
                    if (GUILayout.Button("Go push")) {
                        push();
                    }
                }
            }
            _scroll = EditorGUILayout.BeginScrollView(_scroll);
            EditorGUILayout.TextArea(_output);
            EditorGUILayout.EndScrollView();
            if (close) {
                Close();
                GUIUtility.ExitGUI();
            }
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // Reads the new files again from the short status of the repository.
        void readAgain() {
            string? repository = WatchSetting.RepositoryFolder();
            if (repository == null) {
                _files = new List<string>();
                _output = "The folder of the repository is not found from the package of the code.";
                return;
            }
            var report = new StringBuilder();
            int code = run(repository: repository, arguments: "status --porcelain -uall -- " + PushList.ROOT.TrimEnd('/'), report: report, text: out string text);
            _files = code == 0 ? PushList.Of(status: text) : new List<string>();
            _output = report.ToString();
        }

        // The work of the button Go push: add the listed files, commit only them, push. A step that fails stops the rest.
        void push() {
            string? repository = WatchSetting.RepositoryFolder();
            if (repository == null || _files.Count == 0) {
                return;
            }
            var paths = new StringBuilder();
            foreach (string path in _files) {
                paths.Append(' ').Append(quote(text: path));
            }
            var report = new StringBuilder();
            bool done = run(repository: repository, arguments: "add --" + paths, report: report, text: out _) == 0
                && run(repository: repository, arguments: "commit -m " + quote(text: _message) + " --" + paths, report: report, text: out _) == 0
                && run(repository: repository, arguments: "push", report: report, text: out _) == 0;
            report.Append(done ? "Pushed.\n" : "Stopped. The step above did not go through; nothing after it was done. Write the message again and press Go push, or Cancel.\n");
            string told = report.ToString();
            if (done) {
                readAgain();
                told += _output;
            }
            _output = told;
        }

        // Runs git in the repository, tells the command and its answer into the report, and gives the exit code (-1 when it did not start or took too long).
        static int run(string repository, string arguments, StringBuilder report, out string text) {
            report.Append("> git ").Append(arguments).Append('\n');
            var info = new System.Diagnostics.ProcessStartInfo("git", arguments) {
                WorkingDirectory = repository,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            info.EnvironmentVariables["GIT_TERMINAL_PROMPT"] = "0";
            var answer = new StringBuilder();
            try {
                using System.Diagnostics.Process? process = System.Diagnostics.Process.Start(info);
                if (process == null) {
                    text = "";
                    report.Append("git did not start.\n");
                    return -1;
                }
                process.OutputDataReceived += (_, data) => { if (data.Data != null) { lock (answer) { answer.Append(data.Data).Append('\n'); } } };
                process.ErrorDataReceived += (_, data) => { if (data.Data != null) { lock (answer) { answer.Append(data.Data).Append('\n'); } } };
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();
                if (!process.WaitForExit(STEP_LIMIT)) {
                    process.Kill();
                    text = "";
                    report.Append("git took more than ").Append(STEP_LIMIT / 1000).Append(" s and was stopped.\n");
                    return -1;
                }
                process.WaitForExit();
                lock (answer) {
                    text = answer.ToString();
                }
                report.Append(text);
                if (process.ExitCode != 0) {
                    report.Append("(exit code ").Append(process.ExitCode).Append(")\n");
                }
                return process.ExitCode;
            } catch (System.Exception exception) {
                text = "";
                report.Append("git could not be run: ").Append(exception.Message).Append('\n');
                return -1;
            }
        }

        // The text in quotes for the line of the command.
        static string quote(string text) {
            return "\"" + text.Replace("\"", "\\\"") + "\"";
        }
    }
}
