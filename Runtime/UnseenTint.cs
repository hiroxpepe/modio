// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.
#nullable enable
#if UNITY_5_3_OR_NEWER && (UNITY_EDITOR || DEVELOPMENT_BUILD)
using System.Collections.Generic;
using UnityEngine;
using Modio.Core;
using Vector3 = UnityEngine.Vector3;

namespace Modio.Runtime {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// A view of what the NPC has not seen, for the one who looks (TASK-074, §11.7.8). For the editor
    /// and a development build only. It gives a dark grey to each thing drawn in the scene that has
    /// no cell seen by the NPC, takes it off when a cell of it is seen, and puts a thin mark of 1 m on
    /// each seen cell that can be stood on. It only reads the map of CellWalkEdge and only gives colour:
    /// what it reads never goes to the NPC. It changes no shared material and no file, and it puts
    /// everything back when play stops or the part is taken away. Put it on any object of the scene.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class UnseenTint : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The names of the two colours of a material, so that both kinds of shader are met.</summary>
        const string COLOR = "_Color", BASE_COLOR = "_BaseColor";

        /// <summary>The frames between two looks at what is seen, and between two builds of the marks.</summary>
        const int LOOK_EVERY = 6, MARKS_EVERY = 30;

        /// <summary>The most marks that are drawn.</summary>
        const int MARKS_MOST = 6000;

        /// <summary>How far above the top of a cell a mark is put, and the side of a mark.</summary>
        const float MARK_LIFT = 0.02f, MARK_SIDE = 0.9f;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The dark grey.</summary>
        static readonly Color GREY = new Color(0.12f, 0.12f, 0.12f, 1f);

        /// <summary>The part that holds the map.</summary>
        CellWalkEdge? _edge;

        /// <summary>The things drawn in the scene, and whether each has the grey now.</summary>
        readonly List<Renderer> _renderers = new List<Renderer>();
        readonly List<bool> _grey = new List<bool>();
        readonly List<Vector3> _vertices = new List<Vector3>();
        readonly List<int> _triangles = new List<int>();

        /// <summary>The colour that is put on a renderer.</summary>
        MaterialPropertyBlock? _block;

        /// <summary>The object, the mesh and the material of the marks.</summary>
        GameObject? _marks;
        Mesh? _mesh;
        Material? _material;

        /// <summary>The frames counted.</summary>
        int _frame;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        void Start() {
            _edge = FindFirstObjectByType<CellWalkEdge>();
            _block = new MaterialPropertyBlock();
            foreach (Renderer renderer in FindObjectsByType<Renderer>(FindObjectsSortMode.None)) {
                if ((_edge != null && renderer.transform.IsChildOf(_edge.transform)) || renderer.GetComponentInParent<Canvas>() != null) {
                    continue;
                }
                _renderers.Add(renderer);
                _grey.Add(false);
            }
            Debug.Log("[Modio Cells] tint start things=" + _renderers.Count + " edge=" + (_edge != null));
        }

        void Update() {
            CellMap? map = _edge != null ? _edge.SeenMap : null;
            if (map == null) {
                return;
            }
            _frame++;
            if (_frame % LOOK_EVERY == 0) {
                for (int n = 0; n < _renderers.Count; n++) {
                    Renderer renderer = _renderers[n];
                    if (renderer == null) {
                        continue;
                    }
                    bool seen = anySeen(map: map, bounds: renderer.bounds);
                    if (!seen && !_grey[n]) {
                        paint(renderer: renderer, grey: true);
                        _grey[n] = true;
                    } else if (seen && _grey[n]) {
                        paint(renderer: renderer, grey: false);
                        _grey[n] = false;
                    }
                }
            }
            if (_frame % MARKS_EVERY == 0) {
                buildMarks(map: map);
            }
        }

        void OnDisable() {
            putBack();
        }

        void OnDestroy() {
            putBack();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // True when a cell in or next to the bounds is marked as seen in the map.
        static bool anySeen(CellMap map, Bounds bounds) {
            int low_i = Mathf.Max(Mathf.FloorToInt(bounds.min.x - 0.5f), map.LowAcross);
            int high_i = Mathf.Min(Mathf.FloorToInt(bounds.max.x + 0.5f), map.HighAcross);
            int low_k = Mathf.Max(Mathf.FloorToInt(bounds.min.y - 0.5f), map.LowUp);
            int high_k = Mathf.Min(Mathf.FloorToInt(bounds.max.y + 0.5f), map.HighUp);
            int low_j = Mathf.Max(Mathf.FloorToInt(bounds.min.z - 0.5f), map.LowAhead);
            int high_j = Mathf.Min(Mathf.FloorToInt(bounds.max.z + 0.5f), map.HighAhead);
            for (int i = low_i; i <= high_i; i++) {
                for (int k = low_k; k <= high_k; k++) {
                    for (int j = low_j; j <= high_j; j++) {
                        if (map.IsSeen(i: i, k: k, j: j)) {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // Gives the grey to one renderer with a property block, or takes it off.
        void paint(Renderer renderer, bool grey) {
            if (!grey) {
                renderer.SetPropertyBlock(null);
                return;
            }
            if (_block == null) {
                return;
            }
            _block.Clear();
            _block.SetColor(COLOR, GREY);
            _block.SetColor(BASE_COLOR, GREY);
            renderer.SetPropertyBlock(_block);
        }

        // Builds one mesh with a thin square over each seen cell that can be stood on.
        void buildMarks(CellMap map) {
            List<Vector3> vertices = _vertices;
            List<int> triangles = _triangles;
            vertices.Clear();
            triangles.Clear();
            float half = MARK_SIDE / 2f;
            for (int i = map.LowAcross; i <= map.HighAcross && vertices.Count < MARKS_MOST * 4; i++) {
                for (int k = map.LowUp; k <= map.HighUp; k++) {
                    for (int j = map.LowAhead; j <= map.HighAhead; j++) {
                        if (!map.IsSeen(i: i, k: k, j: j)) {
                            continue;
                        }
                        float? stand = map.StandHeight(i: i, k: k, j: j);
                        if (stand == null || vertices.Count >= MARKS_MOST * 4) {
                            continue;
                        }
                        int at = vertices.Count;
                        float y = stand.Value + MARK_LIFT;
                        vertices.Add(new Vector3(i + 0.5f - half, y, j + 0.5f - half));
                        vertices.Add(new Vector3(i + 0.5f - half, y, j + 0.5f + half));
                        vertices.Add(new Vector3(i + 0.5f + half, y, j + 0.5f + half));
                        vertices.Add(new Vector3(i + 0.5f + half, y, j + 0.5f - half));
                        triangles.Add(at); triangles.Add(at + 1); triangles.Add(at + 2);
                        triangles.Add(at); triangles.Add(at + 2); triangles.Add(at + 3);
                    }
                }
            }
            if (_marks == null) {
                _marks = new GameObject("UnseenTintMarks");
                _mesh = new Mesh { name = "UnseenTintMarks", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
                _material = new Material(Shader.Find("Sprites/Default")) { color = new Color(1f, 0.9f, 0.2f, 0.5f) };
                _marks.AddComponent<MeshFilter>().sharedMesh = _mesh;
                _marks.AddComponent<MeshRenderer>().sharedMaterial = _material;
            }
            if (_mesh != null) {
                _mesh.Clear();
                _mesh.SetVertices(vertices);
                _mesh.SetTriangles(triangles, 0);
                _mesh.RecalculateBounds();
            }
        }

        // Takes off every colour and every mark.
        void putBack() {
            for (int n = 0; n < _renderers.Count; n++) {
                if (_renderers[n] != null && _grey[n]) {
                    _renderers[n].SetPropertyBlock(null);
                }
                _grey[n] = false;
            }
            if (_marks != null) {
                Destroy(_marks);
                _marks = null;
            }
            if (_mesh != null) {
                Destroy(_mesh);
                _mesh = null;
            }
            if (_material != null) {
                Destroy(_material);
                _material = null;
            }
        }
    }
}
#endif
