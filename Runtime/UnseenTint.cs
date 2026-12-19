// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.
#nullable enable
#if UNITY_5_3_OR_NEWER && (UNITY_EDITOR || DEVELOPMENT_BUILD)
using System.Collections.Generic;
using UnityEngine;
using Modio.Core;
using Modio.Core.World;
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

        /// <summary>The place of the marks in the order of drawing: after the transparent boxes, so that no box paints over a mark; the marks in view come last.</summary>
        const int QUEUE_MARKS = 3500, QUEUE_VIEW = 3501, QUEUE_WAY = 3502;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The dark grey.</summary>
        static readonly Color GREY = new Color(0.12f, 0.12f, 0.12f, 1f);

        /// <summary>The yellow of a seen panel, and the orange of a panel under the way that was taken (docs/modio_spec.md 13.36).</summary>
        static readonly Color YELLOW = new Color(1f, 0.9f, 0.2f, 1f), ORANGE = new Color(1f, 0.45f, 0f, 1f);

        /// <summary>The part that holds the map.</summary>
        CellWalkEdge? _edge;

        /// <summary>The things drawn in the scene, and whether each has the grey now.</summary>
        readonly List<Renderer> _renderers = new List<Renderer>();
        readonly List<bool> _grey = new List<bool>();
        readonly List<Vector3> _vertices = new List<Vector3>();
        readonly List<int> _triangles = new List<int>();
        readonly List<Vector3> _view_vertices = new List<Vector3>();
        readonly List<int> _view_triangles = new List<int>();
        readonly List<Vector3> _way_vertices = new List<Vector3>();
        readonly List<int> _way_triangles = new List<int>();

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

        /// <summary>The object, the mesh and the material of the marks of the panels under the way.</summary>
        GameObject? _way_marks;
        Mesh? _way_mesh;
        Material? _way_material;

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
            LeafWorld? world = _edge != null ? _edge.World : null;
            if (world == null) {
                return;
            }
            _frame++;
            if (_frame % LOOK_EVERY == 0) {
                for (int n = 0; n < _renderers.Count; n++) {
                    Renderer renderer = _renderers[n];
                    if (renderer == null) {
                        continue;
                    }
                    Bounds bounds = renderer.bounds;
                    bool seen = world.SeesBounds(min_x: bounds.min.x, min_y: bounds.min.y, min_z: bounds.min.z, max_x: bounds.max.x, max_y: bounds.max.y, max_z: bounds.max.z);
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
                    _edge.RefreshWay();
                }
                buildMarks(panels: world.Panels);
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

        // Builds three meshes with the squares of the panels (docs/modio_spec.md 13.12, 13.36): the squares under the way in one, the other squares in view now in one, and the rest in the last.
        void buildMarks(Panels panels) {
            List<Vector3> vertices = _vertices;
            List<int> triangles = _triangles;
            List<Vector3> view_vertices = _view_vertices;
            List<int> view_triangles = _view_triangles;
            vertices.Clear();
            triangles.Clear();
            view_vertices.Clear();
            view_triangles.Clear();
            _way_vertices.Clear();
            _way_triangles.Clear();
            float[] corners = panels.Corners;
            for (int square = 0; square < panels.Count; square++) {
                bool in_view = panels.InView(square: square);
                bool on_way = panels.OnWay(square: square);
                List<Vector3> into = on_way ? _way_vertices : in_view ? view_vertices : vertices;
                List<int> into_triangles = on_way ? _way_triangles : in_view ? view_triangles : triangles;
                if (into.Count >= MARKS_MOST * 4) {
                    continue;
                }
                int at = into.Count;
                int first = square * Panels.NUMBERS;
                for (int corner = 0; corner < Panels.NUMBERS; corner += 3) {
                    into.Add(new Vector3(corners[first + corner], corners[first + corner + 1], corners[first + corner + 2]));
                }
                into_triangles.Add(at); into_triangles.Add(at + 1); into_triangles.Add(at + 2);
                into_triangles.Add(at); into_triangles.Add(at + 2); into_triangles.Add(at + 3);
            }
            if (_marks == null) {
                _marks = makeMarks(name: "UnseenTintMarks", colour: YELLOW, alpha: 0.18f, queue: QUEUE_MARKS, mesh: out _mesh, material: out _material);
            }
            if (_view_marks == null) {
                _view_marks = makeMarks(name: "UnseenTintView", colour: YELLOW, alpha: 0.5f, queue: QUEUE_VIEW, mesh: out _view_mesh, material: out _view_material);
            }
            if (_way_marks == null) {
                _way_marks = makeMarks(name: "UnseenTintWay", colour: ORANGE, alpha: 0.75f, queue: QUEUE_WAY, mesh: out _way_mesh, material: out _way_material);
            }
            fill(mesh: _mesh, vertices: vertices, triangles: triangles);
            fill(mesh: _view_mesh, vertices: view_vertices, triangles: view_triangles);
            fill(mesh: _way_mesh, vertices: _way_vertices, triangles: _way_triangles);
        }

        // Makes an object with a mesh and a material of the colour given, with the fourth number given.
        static GameObject makeMarks(string name, Color colour, float alpha, int queue, out Mesh mesh, out Material material) {
            var marks = new GameObject(name);
            mesh = new Mesh { name = name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            material = new Material(Shader.Find("Sprites/Default")) { color = new Color(colour.r, colour.g, colour.b, alpha) };
            material.renderQueue = queue;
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
            if (_way_marks != null) {
                Destroy(_way_marks);
                _way_marks = null;
            }
            if (_way_mesh != null) {
                Destroy(_way_mesh);
                _way_mesh = null;
            }
            if (_way_material != null) {
                Destroy(_way_material);
                _way_material = null;
            }
        }
    }
}
#endif
