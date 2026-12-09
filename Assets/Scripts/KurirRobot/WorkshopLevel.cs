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
            new("Suku Cadang Terakhir", 12, "R.G.F", ".##..", "S.#..", "..#..", "P.#..")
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
