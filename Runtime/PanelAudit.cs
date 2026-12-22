// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.
#nullable enable
#if UNITY_5_3_OR_NEWER && (UNITY_EDITOR || DEVELOPMENT_BUILD)
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using Modio.Core;
using Vector3 = UnityEngine.Vector3;

namespace Modio.Runtime {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The reading of the boxes of the scene and of the panels of UnseenTint, in numbers (docs/modio_spec.md 12.4; TASK-105).
    /// Once it reads the boxes (the steps of 12.2). Then every few seconds it reads the panels (the cover of 12.3) and the
    /// frames, and puts the lines that start with [Audit] in the log. It reads only and changes nothing. For the editor and
    /// a development build only. Put it on the Human.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class PanelAudit : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The start of each line.</summary>
        const string MARK = "[Audit] ";

        /// <summary>The seconds between two readings.</summary>
        const float EVERY = 6f;

        /// <summary>The gap that a face may have from a step (12.2), how near a panel is to the plane of a face, and when two heights are one.</summary>
        const float ALLOWED = 0.05f, NEAR = 0.1f, LEVEL = 0.001f;

        /// <summary>The kinds of face that a panel can be on, and how many of them a box has (low across, high across, top, low ahead, high ahead).</summary>
        const int LOW_ACROSS = 0, HIGH_ACROSS = 1, TOP = 2, LOW_AHEAD = 3, HIGH_AHEAD = 4, KINDS = 5;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The boxes, in the rows of the known tree.</summary>
        float[,] _boxes = new float[0, 6];

        /// <summary>When the next reading is, and what the frames since the last one add up to.</summary>
        float _next;
        float _frame_sum, _frame_biggest;
        int _frames;

        /// <summary>For each face of each box: the area that the panels cover, and the area of the face.</summary>
        float[] _covered = new float[0], _area = new float[0];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Methods [verb]

        void Start() {
            var rows = new List<float[]>();
            foreach (Collider collider in FindObjectsByType<Collider>(FindObjectsSortMode.None)) {
                string name = collider.gameObject.name;
                if (collider.isTrigger || !(name.StartsWith("Ground") || name.StartsWith("Block"))) {
                    continue;
                }
                Vector3 low = collider.bounds.min;
                Vector3 high = collider.bounds.max;
                rows.Add(new[] { (low.x + high.x) / 2f, low.y, (low.z + high.z) / 2f, high.x - low.x, high.y - low.y, high.z - low.z });
            }
            _boxes = new float[rows.Count, 6];
            for (int n = 0; n < rows.Count; n++) {
                for (int part = 0; part < 6; part++) {
                    _boxes[n, part] = rows[n][part];
                }
            }
            readBoxes();
            _next = Time.unscaledTime + EVERY;
        }

        void Update() {
            float frame = Time.unscaledDeltaTime;
            _frame_sum += frame;
            _frames++;
            if (frame > _frame_biggest) {
                _frame_biggest = frame;
            }
            if (Time.unscaledTime < _next) {
                return;
            }
            _next += EVERY;
            Debug.Log(MARK + "frame mean " + text(_frames > 0 ? _frame_sum / _frames : 0f) + " biggest " + text(_frame_biggest));
            _frame_sum = 0f;
            _frame_biggest = 0f;
            _frames = 0;
            readPanels();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // The steps of the boxes (12.2): the faces by class, the biggest gap, and a line for each face that is off.
        void readBoxes() {
            var counts = new int[4];
            BoxSteps.Count(boxes: _boxes, allowed: ALLOWED, counts: counts, biggest: out float biggest);
            Debug.Log(MARK + "boxes " + _boxes.GetLength(0) + " on_one " + counts[BoxSteps.ON_ONE] + " on_half " + counts[BoxSteps.ON_HALF]
                + " on_quarter " + counts[BoxSteps.ON_QUARTER] + " off " + counts[BoxSteps.OFF] + " biggest " + text(biggest));
            string[] names = { "low_across", "high_across", "low_up", "high_up", "low_ahead", "high_ahead" };
            for (int n = 0; n < _boxes.GetLength(0); n++) {
                float half_across = _boxes[n, 3] / 2f, half_ahead = _boxes[n, 5] / 2f;
                float[] values = { _boxes[n, 0] - half_across, _boxes[n, 0] + half_across, _boxes[n, 1], _boxes[n, 1] + _boxes[n, 4], _boxes[n, 2] - half_ahead, _boxes[n, 2] + half_ahead };
                for (int face = 0; face < 6; face++) {
                    if (BoxSteps.Class(value: values[face], allowed: ALLOWED) == BoxSteps.OFF) {
                        Debug.Log(MARK + "off box " + n + " face " + names[face] + " value " + text(values[face]) + " gap " + text(BoxSteps.Gap(value: values[face], step: 0.25f)));
                    }
                }
            }
        }

        // The panels (12.3): each 4 points of the meshes of the marks are one panel.
        void readPanels() {
            int count = _boxes.GetLength(0);
            _covered = new float[count * KINDS];
            _area = new float[count * KINDS];
            for (int n = 0; n < count; n++) {
                _area[n * KINDS + LOW_ACROSS] = PanelCover.Area(low_first: _boxes[n, 2] - _boxes[n, 5] / 2f, high_first: _boxes[n, 2] + _boxes[n, 5] / 2f, low_second: _boxes[n, 1], high_second: _boxes[n, 1] + _boxes[n, 4]);
                _area[n * KINDS + HIGH_ACROSS] = _area[n * KINDS + LOW_ACROSS];
                _area[n * KINDS + TOP] = PanelCover.Area(low_first: _boxes[n, 0] - _boxes[n, 3] / 2f, high_first: _boxes[n, 0] + _boxes[n, 3] / 2f, low_second: _boxes[n, 2] - _boxes[n, 5] / 2f, high_second: _boxes[n, 2] + _boxes[n, 5] / 2f);
                _area[n * KINDS + LOW_AHEAD] = PanelCover.Area(low_first: _boxes[n, 0] - _boxes[n, 3] / 2f, high_first: _boxes[n, 0] + _boxes[n, 3] / 2f, low_second: _boxes[n, 1], high_second: _boxes[n, 1] + _boxes[n, 4]);
                _area[n * KINDS + HIGH_AHEAD] = _area[n * KINDS + LOW_AHEAD];
            }
            // floor: panels n, over sum, over biggest, out biggest, none. side: the same.
            float[] floor = { 0f, 0f, 0f, 0f, 0f }, side = { 0f, 0f, 0f, 0f, 0f };
            foreach (string name in new[] { "UnseenTintMarks", "UnseenTintView" }) {
                GameObject? marks = GameObject.Find(name);
                MeshFilter? filter = marks != null ? marks.GetComponent<MeshFilter>() : null;
                if (filter == null || filter.sharedMesh == null) {
                    continue;
                }
                Vector3[] points = filter.sharedMesh.vertices;
                for (int q = 0; q + 3 < points.Length; q += 4) {
                    readPanel(points: points, first: q, floor: floor, side: side);
                }
            }
            Debug.Log(MARK + "floor panels " + (int)floor[0] + " over_mean " + text(floor[0] > 0f ? floor[1] / floor[0] : 0f) + " over_biggest " + text(floor[2])
                + " out_biggest " + text(floor[3]) + " none " + (int)floor[4]);
            Debug.Log(MARK + "side panels " + (int)side[0] + " over_mean " + text(side[0] > 0f ? side[1] / side[0] : 0f) + " over_biggest " + text(side[2])
                + " out_biggest " + text(side[3]) + " none " + (int)side[4]);
            sumUp(label: "tops", from_kind: TOP, to_kind: TOP);
            sumUp(label: "sides", from_kind: LOW_ACROSS, to_kind: HIGH_AHEAD, skip_kind: TOP);
        }

        // Reads one panel: finds the face of a box it is on, and adds it to the sums.
        void readPanel(Vector3[] points, int first, float[] floor, float[] side) {
            Vector3 low = points[first], high = points[first];
            for (int p = first + 1; p < first + 4; p++) {
                low = Vector3.Min(low, points[p]);
                high = Vector3.Max(high, points[p]);
            }
            float panel_area;
            int best_box = -1, best_kind = -1;
            float best_common = 0f, best_out = 0f;
            bool is_floor = high.y - low.y < LEVEL;
            bool across = !is_floor && high.x - low.x < LEVEL, ahead = !is_floor && !across && high.z - low.z < LEVEL;
            if (!is_floor && !across && !ahead) {
                side[4] += 1f;
                return;
            }
            // The panel as two ranges, and the plane it is in.
            float panel_low_first = is_floor ? low.x : across ? low.z : low.x, panel_high_first = is_floor ? high.x : across ? high.z : high.x;
            float panel_low_second = is_floor ? low.z : low.y, panel_high_second = is_floor ? high.z : high.y;
            float plane = is_floor ? low.y : across ? low.x : low.z;
            panel_area = PanelCover.Area(low_first: panel_low_first, high_first: panel_high_first, low_second: panel_low_second, high_second: panel_high_second);
            for (int n = 0; n < _boxes.GetLength(0); n++) {
                float half_across = _boxes[n, 3] / 2f, half_ahead = _boxes[n, 5] / 2f;
                float low_across = _boxes[n, 0] - half_across, high_across = _boxes[n, 0] + half_across;
                float low_up = _boxes[n, 1], high_up = _boxes[n, 1] + _boxes[n, 4];
                float low_ahead = _boxes[n, 2] - half_ahead, high_ahead = _boxes[n, 2] + half_ahead;
                for (int kind = 0; kind < KINDS; kind++) {
                    if (is_floor != (kind == TOP)) {
                        continue;
                    }
                    if ((across && kind != LOW_ACROSS && kind != HIGH_ACROSS) || (ahead && kind != LOW_AHEAD && kind != HIGH_AHEAD)) {
                        continue;
                    }
                    float face_plane = kind == TOP ? high_up : kind == LOW_ACROSS ? low_across : kind == HIGH_ACROSS ? high_across : kind == LOW_AHEAD ? low_ahead : high_ahead;
                    if (Mathf.Abs(plane - face_plane) > NEAR) {
                        continue;
                    }
                    float face_low_first = kind == TOP ? low_across : (kind == LOW_ACROSS || kind == HIGH_ACROSS) ? low_ahead : low_across;
                    float face_high_first = kind == TOP ? high_across : (kind == LOW_ACROSS || kind == HIGH_ACROSS) ? high_ahead : high_across;
                    float face_low_second = kind == TOP ? low_ahead : low_up, face_high_second = kind == TOP ? high_ahead : high_up;
                    float common = PanelCover.Common(panel_low_first: panel_low_first, panel_high_first: panel_high_first, panel_low_second: panel_low_second, panel_high_second: panel_high_second, face_low_first: face_low_first, face_high_first: face_high_first, face_low_second: face_low_second, face_high_second: face_high_second);
                    if (common > best_common) {
                        best_common = common;
                        best_box = n;
                        best_kind = kind;
                        best_out = PanelCover.Out(panel_low_first: panel_low_first, panel_high_first: panel_high_first, panel_low_second: panel_low_second, panel_high_second: panel_high_second, face_low_first: face_low_first, face_high_first: face_high_first, face_low_second: face_low_second, face_high_second: face_high_second);
                    }
                }
            }
            float[] sums = is_floor ? floor : side;
            if (best_box < 0) {
                sums[4] += 1f;
                return;
            }
            float over = panel_area > 0f ? 1f - best_common / panel_area : 0f;
            sums[0] += 1f;
            sums[1] += over;
            sums[2] = Mathf.Max(sums[2], over);
            sums[3] = Mathf.Max(sums[3], best_out);
            _covered[best_box * KINDS + best_kind] += best_common;
        }

        // Puts the line for the faces of the kinds given: those that have a panel (their mean and least cover) and those that have none.
        void sumUp(string label, int from_kind, int to_kind, int skip_kind = -1) {
            int have = 0, empty = 0;
            float sum = 0f, least = 1f;
            for (int n = 0; n < _boxes.GetLength(0); n++) {
                for (int kind = from_kind; kind <= to_kind; kind++) {
                    int at = n * KINDS + kind;
                    if (kind == skip_kind || _area[at] <= 0f) {
                        continue;
                    }
                    if (_covered[at] <= 0f) {
                        empty++;
                        continue;
                    }
                    float share = Mathf.Min(_covered[at] / _area[at], 1f);
                    have++;
                    sum += share;
                    least = Mathf.Min(least, share);
                }
            }
            Debug.Log(MARK + label + " " + have + " covered_mean " + text(have > 0 ? sum / have : 0f) + " covered_least " + text(have > 0 ? least : 0f) + " empty " + empty);
        }

        // A number with 3 places, in the same form on every machine.
        static string text(float value) {
            return value.ToString("F3", CultureInfo.InvariantCulture);
        }
    }
}
#endif
