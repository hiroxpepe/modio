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
    /// each seen cell that can be stood on: bright when the cell is in view now, pale when it is only
    /// remembered (TASK-101, §11.7.15). It only reads the map of CellWalkEdge and only gives colour:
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
        const int LOOK_EVERY = 6, MARKS_EVERY = 6;

        /// <summary>The most marks that are drawn.</summary>
        const int MARKS_MOST = 6000;

        /// <summary>How far above the top of a cell a mark is put, and the side of a mark.</summary>
        const float MARK_LIFT = 0.02f, VIEW_LIFT = 0.03f, MARK_SIDE = 0.9f;

        /// <summary>How far in from the top and the bottom of a wall cell a panel on its side is drawn (11.7.17, row 9).</summary>
        const float FACE_MARGIN = 0.05f;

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
        readonly List<Vector3> _view_vertices = new List<Vector3>();
        readonly List<int> _view_triangles = new List<int>();

        /// <summary>The 12 numbers of the corners of one panel on the side face of a wall (11.7.17).</summary>
        readonly float[] _corners = new float[12];

        /// <summary>The four straight ways (across, ahead) from a cell to the next one.</summary>
        static readonly int[] STEP_I = { 0, 1, 0, -1 }, STEP_J = { 1, 0, -1, 0 };

        /// <summary>The colour that is put on a renderer.</summary>
        MaterialPropertyBlock? _block;

        /// <summary>The object, the mesh and the material of the marks.</summary>
        GameObject? _marks;
        Mesh? _mesh;
        Material? _material;

        /// <summary>The object, the mesh and the material of the marks of the cells in view now.</summary>
        GameObject? _view_marks;
        Mesh? _view_mesh;
        Material? _view_material;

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
                if (_edge != null) {
                    _edge.RefreshView();
                }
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

        // Builds two meshes with a thin square over each seen cell that can be stood on: the cells in view now in one, and the other seen cells in the other.
        void buildMarks(CellMap map) {
            List<Vector3> vertices = _vertices;
            List<int> triangles = _triangles;
            List<Vector3> view_vertices = _view_vertices;
            List<int> view_triangles = _view_triangles;
            vertices.Clear();
            triangles.Clear();
            view_vertices.Clear();
            view_triangles.Clear();
            float half = MARK_SIDE / 2f;
            for (int i = map.LowAcross; i <= map.HighAcross; i++) {
                for (int k = map.LowUp; k <= map.HighUp; k++) {
                    for (int j = map.LowAhead; j <= map.HighAhead; j++) {
                        if (!map.IsSeen(i: i, k: k, j: j)) {
                            continue;
                        }
                        float? stand = map.StandHeight(i: i, k: k, j: j);
                        if (stand == null) {
                            continue;
                        }
                        bool in_view = map.IsInView(i: i, k: k, j: j);
                        List<Vector3> into = in_view ? view_vertices : vertices;
                        List<int> into_triangles = in_view ? view_triangles : triangles;
                        if (into.Count >= MARKS_MOST * 4) {
                            continue;
                        }
                        int at = into.Count;
                        float y = stand.Value + (in_view ? VIEW_LIFT : MARK_LIFT);
                        into.Add(new Vector3(i + 0.5f - half, y, j + 0.5f - half));
                        into.Add(new Vector3(i + 0.5f - half, y, j + 0.5f + half));
                        into.Add(new Vector3(i + 0.5f + half, y, j + 0.5f + half));
                        into.Add(new Vector3(i + 0.5f + half, y, j + 0.5f - half));
                        into_triangles.Add(at); into_triangles.Add(at + 1); into_triangles.Add(at + 2);
                        into_triangles.Add(at); into_triangles.Add(at + 2); into_triangles.Add(at + 3);
                        for (int way = 0; way < 4; way++) {
                            int next_i = i + STEP_I[way], next_j = j + STEP_J[way];
                            if (!CellWay.Climbs(map: map, i: i, k: k, j: j, next_i: next_i, next_j: next_j, height: stand.Value, top_k: out int top_k, rise: out float rise)) {
                                continue;
                            }
                            for (int wall = k; wall < top_k; wall++) {
                                if (!map.IsSeen(i: next_i, k: wall, j: next_j)) {
                                    continue;
                                }
                                bool wall_in_view = map.IsInView(i: next_i, k: wall, j: next_j);
                                List<Vector3> face_into = wall_in_view ? view_vertices : vertices;
                                List<int> face_triangles = wall_in_view ? view_triangles : triangles;
                                if (face_into.Count >= MARKS_MOST * 4) {
                                    continue;
                                }
                                if (!map.Face(i: next_i, k: wall, j: next_j, from_i: i, from_j: j, half: half, margin: FACE_MARGIN, plane: out float plane, low_along: out float low_along, high_along: out float high_along, low_up: out float low_up, high_up: out float high_up)) {
                                    continue;
                                }
                                WallFace.Corners(i: next_i, j: next_j, from_i: i, from_j: j, plane: plane, low_along: low_along, high_along: high_along, low_up: low_up, high_up: high_up, lift: wall_in_view ? VIEW_LIFT : MARK_LIFT, corners: _corners);
                                int face_at = face_into.Count;
                                for (int corner = 0; corner < 12; corner += 3) {
                                    face_into.Add(new Vector3(_corners[corner], _corners[corner + 1], _corners[corner + 2]));
                                }
                                face_triangles.Add(face_at); face_triangles.Add(face_at + 1); face_triangles.Add(face_at + 2);
                                face_triangles.Add(face_at); face_triangles.Add(face_at + 2); face_triangles.Add(face_at + 3);
                            }
                        }
                    }
                }
            }
            if (_marks == null) {
                _marks = makeMarks(name: "UnseenTintMarks", alpha: 0.18f, mesh: out _mesh, material: out _material);
            }
            if (_view_marks == null) {
                _view_marks = makeMarks(name: "UnseenTintView", alpha: 0.5f, mesh: out _view_mesh, material: out _view_material);
            }
            fill(mesh: _mesh, vertices: vertices, triangles: triangles);
            fill(mesh: _view_mesh, vertices: view_vertices, triangles: view_triangles);
        }

        // Makes an object with a mesh and a material of the yellow, with the fourth number given.
        static GameObject makeMarks(string name, float alpha, out Mesh mesh, out Material material) {
            var marks = new GameObject(name);
            mesh = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            material = new Material(Shader.Find("Sprites/Default")) { color = new Color(1f, 0.9f, 0.2f, alpha) };
            marks.AddComponent<MeshFilter>().sharedMesh = mesh;
            marks.AddComponent<MeshRenderer>().sharedMaterial = material;
            return marks;
        }

        // Gives the squares to a mesh.
        static void fill(Mesh? mesh, List<Vector3> vertices, List<int> triangles) {
            if (mesh == null) {
                return;
            }
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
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
            if (_view_marks != null) {
                Destroy(_view_marks);
                _view_marks = null;
            }
            if (_view_mesh != null) {
                Destroy(_view_mesh);
                _view_mesh = null;
            }
            if (_view_material != null) {
                Destroy(_view_material);
                _view_material = null;
            }
        }
    }
}
#endif
