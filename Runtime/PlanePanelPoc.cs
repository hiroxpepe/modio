// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.
#nullable enable
#if UNITY_5_3_OR_NEWER && (UNITY_EDITOR || DEVELOPMENT_BUILD)
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Modio.Core;
using Modio.Core.World;
using Vector3 = UnityEngine.Vector3;

namespace Modio.Runtime {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// A trial that is not in the spec yet. When a scene is loaded, it makes the planes and the cells of the boxes of the scene
    /// (<see cref="PlaneCells"/>) and puts a thin square on every cell, for the one who plays the level to look at: green for a
    /// cell of 1 m, blue for 0.5 m and orange for 0.25 m. A small gap is left between the squares so that the cells can be seen.
    /// It reads the colliders and gives only squares: it changes no object of the scene and no file, and the NPC does not read it.
    /// It puts itself in the editor and in a development build, and it needs no object in the scene. It makes no squares when the scene has an
    /// <see cref="UnseenTint"/>, so the yellow and pale yellow panels of what the NPC sees and remembers are not mixed with these colours.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public class PlanePanelPoc : MonoBehaviour {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The start of the lines that are written to the log.</summary>
        const string MARK = "[Modio Plane] ";

        /// <summary>How far over the top a square is put, and how far in from the edge of its cell.</summary>
        const float LIFT = 0.04f, INSET = 0.02f;

        /// <summary>The place of the squares in the order of drawing: after the transparent boxes, so that no box paints over a square.</summary>
        const int QUEUE = 3500;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>The object, the mesh and the material of the squares.</summary>
        GameObject? _panels;
        Mesh? _mesh;
        Material? _material;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // update Methods

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Create() {
            var holder = new GameObject("PlanePanelPoc");
            DontDestroyOnLoad(holder);
            holder.AddComponent<PlanePanelPoc>();
        }

        void OnEnable() {
            SceneManager.sceneLoaded += onSceneLoaded;
            StartCoroutine(rebuildLater());
        }

        void OnDisable() {
            SceneManager.sceneLoaded -= onSceneLoaded;
            putBack();
        }

        void OnDestroy() {
            putBack();
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        // Makes the squares again when a scene has been loaded.
        void onSceneLoaded(Scene scene, LoadSceneMode mode) {
            StartCoroutine(rebuildLater());
        }

        // Waits two frames, so that the colliders of the scene are ready, and makes the squares.
        IEnumerator rebuildLater() {
            yield return null;
            yield return null;
            rebuild();
        }

        // Makes the cells of the boxes of the scene and puts a square on each cell.
        void rebuild() {
            putBack();
            if (FindFirstObjectByType<UnseenTint>() != null) {
                return;
            }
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
            if (rows.Count == 0) {
                return;
            }
            var table = new float[rows.Count, 6];
            for (int i = 0; i < rows.Count; i++) {
                for (int k = 0; k < 6; k++) {
                    table[i, k] = rows[i][k];
                }
            }
            var cells = new PlaneCells(boxes: table);
            var vertices = new List<Vector3>(cells.Count * 4);
            var colors = new List<Color>(cells.Count * 4);
            var triangles = new List<int>(cells.Count * 6);
            int ones = 0, halves = 0, quarters = 0;
            for (int cell = 0; cell < cells.Count; cell++) {
                float size = cells.Size(cell: cell);
                if (size > 0.99f) {
                    ones++;
                } else if (size > 0.49f) {
                    halves++;
                } else {
                    quarters++;
                }
                float x = cells.X(cell: cell) + INSET;
                float z = cells.Z(cell: cell) + INSET;
                float y = cells.Top(cell: cell) + LIFT;
                float side = size - 2f * INSET;
                Color color = size > 0.99f ? new Color(0.25f, 0.85f, 0.35f, 0.55f) : (size > 0.49f ? new Color(0.25f, 0.55f, 1f, 0.6f) : new Color(1f, 0.55f, 0.1f, 0.65f));
                int start = vertices.Count;
                vertices.Add(new Vector3(x, y, z));
                vertices.Add(new Vector3(x, y, z + side));
                vertices.Add(new Vector3(x + side, y, z + side));
                vertices.Add(new Vector3(x + side, y, z));
                for (int corner = 0; corner < 4; corner++) {
                    colors.Add(color);
                }
                triangles.Add(start);
                triangles.Add(start + 1);
                triangles.Add(start + 2);
                triangles.Add(start);
                triangles.Add(start + 2);
                triangles.Add(start + 3);
            }
            var walls = new WallCells(boxes: table);
            for (int cell = 0; cell < walls.Count; cell++) {
                float size = walls.Size(cell: cell);
                float along = walls.Along(cell: cell) + INSET;
                float up = walls.Up(cell: cell) + INSET;
                float side = size - 2f * INSET;
                int face = walls.Face(cell: cell);
                float place = walls.Place(cell: cell) + (face % 2 == 0 ? -LIFT : LIFT);
                Color color = size > 0.99f ? new Color(0.25f, 0.85f, 0.35f, 0.55f) : (size > 0.49f ? new Color(0.25f, 0.55f, 1f, 0.6f) : new Color(1f, 0.55f, 0.1f, 0.65f));
                int start = vertices.Count;
                bool of_x = face < 2;
                vertices.Add(of_x ? new Vector3(place, up, along) : new Vector3(along, up, place));
                vertices.Add(of_x ? new Vector3(place, up + side, along) : new Vector3(along, up + side, place));
                vertices.Add(of_x ? new Vector3(place, up + side, along + side) : new Vector3(along + side, up + side, place));
                vertices.Add(of_x ? new Vector3(place, up, along + side) : new Vector3(along + side, up, place));
                for (int corner = 0; corner < 4; corner++) {
                    colors.Add(color);
                }
                triangles.Add(start);
                triangles.Add(start + 1);
                triangles.Add(start + 2);
                triangles.Add(start);
                triangles.Add(start + 2);
                triangles.Add(start + 3);
            }
            _panels = new GameObject("PlanePanelPocSquares");
            _mesh = new Mesh { name = "PlanePanelPocSquares", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            _mesh.SetVertices(vertices);
            _mesh.SetColors(colors);
            _mesh.SetTriangles(triangles, 0);
            _mesh.RecalculateBounds();
            _material = new Material(Shader.Find("Sprites/Default"));
            _material.renderQueue = QUEUE;
            _panels.AddComponent<MeshFilter>().sharedMesh = _mesh;
            _panels.AddComponent<MeshRenderer>().sharedMaterial = _material;
            Debug.Log(MARK + "boxes=" + rows.Count + " planes=" + cells.Planes + " cells=" + cells.Count + " (1.0:" + ones + " 0.5:" + halves + " 0.25:" + quarters + ") full=" + cells.Full + " walls=" + walls.Count + " wall_full=" + walls.Full);
        }

        // Takes the squares away.
        void putBack() {
            if (_panels != null) {
                Destroy(_panels);
                _panels = null;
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
