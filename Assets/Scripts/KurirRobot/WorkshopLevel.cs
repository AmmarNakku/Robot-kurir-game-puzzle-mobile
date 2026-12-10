using System.Collections.Generic;
using UnityEngine;

namespace KurirRobot
{
    internal sealed class WorkshopLevel
    {
        private static readonly WorkshopLevel[] Levels =
        {
            new("Sakelar Darurat", 8, "R..#.", ".PSG.", "...#.", "...#.", "...#F"),
            new("Putar Balik", 9, "R.#..", ".P#.F", "..G..", ".S#..", "..#.."),
            new("Suku Cadang Terakhir", 12, "R.G.F", ".##..", "S.#..", "..#..", "P.#.."),
            new("Jalan Buntu", 9, ".S..R", ".P...", "###G#", ".#F.#", "...#."),
            new("Sakelar Dulu", 10, ".S...", "R....", "#..P#", "##G##", ".F..."),
            new("Lorong Samping", 9, "..#.R", "S.P..", "#G###", "#...#", ".F..."),
            new("Jalur Memutar", 11, "#P...", "S.##R", "#G###", ".....", "..F#."),
            new("Kartu Terbatas", 9, ".....", "S#...", "..PR.", "##G##", "..F.."),
            new("Paket di Sudut", 12, "P.R#.", "...G.", "...#F", "S..#.", "...#."),
            new("Pengiriman Terakhir", 12, "P.#.R", "....S", "##G##", ".....", "..F#.")
        };

        internal static int Count => Levels.Length;
        internal static WorkshopLevel Get(int index) => Levels[index];

        internal string Title { get; }
        internal int Capacity { get; }
        internal Vector2Int Start { get; }
        internal Vector2Int Parcel { get; }
        internal Vector2Int Goal { get; }
        internal Vector2Int Switch { get; }
        internal Vector2Int Gate { get; }
        internal Vector2Int[] Walls { get; }

        private WorkshopLevel(string title, int capacity, params string[] rows)
        {
            Title = title;
            Capacity = capacity;
            var walls = new List<Vector2Int>();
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
                        case 'S': Switch = square; break;
                        case 'G': Gate = square; break;
                        case '#': walls.Add(square); break;
                    }
                }
            }
            Walls = walls.ToArray();
        }
    }
}
