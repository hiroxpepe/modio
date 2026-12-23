// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using Modio.Core.World;

namespace Modio.Core.Route {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// The steps of every floor leaf of a tree, made by the ways one time, when the level starts (docs/modio_spec.md 13.60). The world does
    /// not move, so they are never made again. It holds nothing of an NPC: each one gives the flags of the leaves that it has seen, and gets the
    /// steps that it can use, so many can read one table. No garbage after the start.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public sealed class StepTable {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>The room for the rows, for the steps and for the tops at the start; it grows while the table is made.</summary>
        const int ROWS_ROOM = 1024, STEPS_ROOM = 16384, TOPS_ROOM = 64;

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Fields

        /// <summary>For each leaf number: its row and one, or 0 when it is no floor leaf.</summary>
        readonly int[] _row;

        /// <summary>For each row: its leaf, where its steps start, and the number of its top, from 0. The start of the row after the last one is kept too.</summary>
        int[] _leaf = new int[ROWS_ROOM], _from = new int[ROWS_ROOM + 1], _top = new int[ROWS_ROOM];

        /// <summary>For each top: its key (Tree.TopKey), and its first and last row; and for each row the next row of the same top, or -1.</summary>
        int[] _key = new int[TOPS_ROOM], _first = new int[TOPS_ROOM], _last = new int[TOPS_ROOM], _next = new int[ROWS_ROOM];

        /// <summary>The steps, one row after the other, with the mark of room and the number of the top of their targets.</summary>
        Step[] _steps = new Step[STEPS_ROOM];

        bool[] _rooms = new bool[STEPS_ROOM];
        int[] _tops = new int[STEPS_ROOM];

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Constructor

        /// <summary>Makes the steps of every floor leaf of the tree. All the memory of the table is made here.</summary>
        public StepTable(Tree tree, Ways ways) {
            _row = new int[tree.LeafRoom];
            findFloors(tree: tree);
            var steps = new Step[Ways.MOST_STEPS];
            var rooms = new bool[Ways.MOST_STEPS];
            int used = 0;
            for (int row = 0; row < Leaves; row++) {
                int count = ways.Steps(leaf: _leaf[row], steps: steps, rooms: rooms);
                MostSteps = count > MostSteps ? count : MostSteps;
                if (used + count > _steps.Length) {
                    int room = _steps.Length * 2;
                    System.Array.Resize(array: ref _steps, newSize: room);
                    System.Array.Resize(array: ref _rooms, newSize: room);
                    System.Array.Resize(array: ref _tops, newSize: room);
                }
                _from[row] = used;
                for (int at = 0; at < count; at++) {
                    _steps[used + at] = steps[at];
                    _rooms[used + at] = rooms[at];
                    _tops[used + at] = _top[_row[steps[at].Leaf] - 1];
                }
                used += count;
            }
            _from[Leaves] = used;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Properties [noun, adjective]

        /// <summary>How many floor leaves have their steps in the table.</summary>
        public int Leaves { get; private set; }

        /// <summary>How many tops have a floor leaf.</summary>
        public int Tops { get; private set; }

        /// <summary>The most steps that a leaf has.</summary>
        public int MostSteps { get; private set; }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public Methods [verb]

        /// <summary>The row of a floor leaf, or -1 when the leaf is no floor leaf.</summary>
        public int RowOf(int leaf) {
            return leaf < 0 || leaf >= _row.Length ? -1 : _row[leaf] - 1;
        }

        /// <summary>The leaf of a row.</summary>
        public int LeafOfRow(int row) {
            return _leaf[row];
        }

        /// <summary>The number of the top of a row.</summary>
        public int TopOfRow(int row) {
            return _top[row];
        }

        /// <summary>Where the steps of a row start; those of the row after it start where they end.</summary>
        public int From(int row) {
            return _from[row];
        }

        /// <summary>The step at a place.</summary>
        public Step StepAt(int at) {
            return _steps[at];
        }

        /// <summary>True when the step at a place has room (docs/modio_spec.md 13.4.4 row 5).</summary>
        public bool RoomAt(int at) {
            return _rooms[at];
        }

        /// <summary>The number of the top that the step at a place comes to.</summary>
        public int TopAt(int at) {
            return _tops[at];
        }

        /// <summary>The key of a top, as Tree.TopKey gives it.</summary>
        public int KeyOf(int top) {
            return _key[top];
        }

        /// <summary>The number of the top with the key, or -1.</summary>
        public int TopIndex(int key) {
            return System.Array.IndexOf(_key, key, 0, Tops);
        }

        /// <summary>The first row of a top.</summary>
        public int FirstRow(int top) {
            return _first[top];
        }

        /// <summary>The next row of the same top, or -1.</summary>
        public int NextRow(int row) {
            return _next[row];
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private Methods [verb]

        /// <summary>Gives a row to every floor leaf of the tree, with its top.</summary>
        void findFloors(Tree tree) {
            var room = new int[Tree.LEAVES_IN_ROOT];
            for (int across = tree.FirstAcross; across < tree.FirstAcross + tree.RootsAcross; across++) {
                for (int up = tree.FirstUp; up < tree.FirstUp + tree.RootsUp; up++) {
                    for (int ahead = tree.FirstAhead; ahead < tree.FirstAhead + tree.RootsAhead; ahead++) {
                        int count = tree.LeavesIn(across: across, up: up, ahead: ahead, leaves: room);
                        for (int at = 0; at < count; at++) {
                            if (tree.Floor(leaf: room[at])) {
                                addRow(leaf: room[at], key: tree.TopKey(leaf: room[at]));
                            }
                        }
                    }
                }
            }
        }

        /// <summary>Puts one top at the end, and gives its number.</summary>
        int addTop(int key) {
            if (Tops == _key.Length) {
                System.Array.Resize(array: ref _key, newSize: Tops * 2);
                System.Array.Resize(array: ref _first, newSize: Tops * 2);
                System.Array.Resize(array: ref _last, newSize: Tops * 2);
            }
            _key[Tops] = key;
            _first[Tops] = -1;
            return Tops++;
        }

        /// <summary>Puts one row at the end.</summary>
        void addRow(int leaf, int key) {
            if (Leaves == _leaf.Length) {
                int room = Leaves * 2;
                System.Array.Resize(array: ref _leaf, newSize: room);
                System.Array.Resize(array: ref _from, newSize: room + 1);
                System.Array.Resize(array: ref _top, newSize: room);
                System.Array.Resize(array: ref _next, newSize: room);
            }
            int top = TopIndex(key: key);
            if (top < 0) {
                top = addTop(key: key);
            }
            _leaf[Leaves] = leaf;
            _top[Leaves] = top;
            _next[Leaves] = -1;
            if (_first[top] < 0) {
                _first[top] = Leaves;
            } else {
                _next[_last[top]] = Leaves;
            }
            _last[top] = Leaves;
            Leaves++;
            _row[leaf] = Leaves;
        }
    }
}
