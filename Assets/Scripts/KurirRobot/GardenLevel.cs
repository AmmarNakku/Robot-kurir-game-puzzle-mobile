using System.Collections.Generic;
using UnityEngine;

namespace KurirRobot
{
    internal sealed class GardenLevel
    {
        private static readonly GardenLevel[] Levels =
        {
            new("Jalur Rata", 8, "R.P..", "..~F.", ".....", ".....", "....."),
            new("Batu Terangkat", 8, "R~P..", "..#~F", ".....", ".....", "....."),
            new("Jalan Pintas", 8, ".#~.#", ".~#.F", "#...~", "R~..P", "#..~."),
            new("Tepi Petak Bunga", 8, "##...", "R~F~P", "#..~#", ".....", ".#..."),
            new("Lorong Berbatu", 9, "....R", "..~.F", "..P#.", ".#...", "..#~."),
            new("Jalur Sisi Kolam", 9, "R##~~", ".~F.#", "..~..", "#.P.#", "#~#.."),
            new("Keliling Taman", 10, "~###.", "~..#.", "#.F~P", ".....", "R~.#~"),
            new("Jalan di Balik Pagar", 11, "#R...", "~#.#.", "P~F..", ".#.~.", "...~."),
            new("Baki di Sudut", 11, ".~~#.", "P....", "~##..", "R#...", "F...#"),
            new("Benih Terakhir", 12, "R~...", "#...#", "~.#.P", "#F~.#", ".#..#")
        };

        internal static int Count => Levels.Length;
        internal static GardenLevel Get(int index) => Levels[index];

        internal string Title { get; }
        internal int Capacity { get; }
        internal Vector2Int Start { get; }
        internal Vector2Int Parcel { get; }
        internal Vector2Int Goal { get; }
        internal Vector2Int[] Walls { get; }
        private readonly Vector2Int[] roughTiles;
        internal IReadOnlyList<Vector2Int> RoughTiles => roughTiles;

        private GardenLevel(string title, int capacity, params string[] rows)
        {
            Title = title;
            Capacity = capacity;
            var walls = new List<Vector2Int>();
            var rough = new List<Vector2Int>();
            for (var y = 0; y < rows.Length; y++)
            {
                for (var x = 0; x < rows[y].Length; x++)
                {
                    var square = new Vector2Int(x, y);
                    switch (rows[y][x])
                    {
                        case 'R': Start = square; break;
                        case 'P': Parcel = square; break;
                        case 'F': Goal = square; break;
                        case '#': walls.Add(square); break;
                        case '~': rough.Add(square); break;
                    }
                }
            }
            Walls = walls.ToArray();
            roughTiles = rough.ToArray();
        }

        internal bool IsRough(Vector2Int square) => System.Array.IndexOf(roughTiles, square) >= 0;
    }
}
