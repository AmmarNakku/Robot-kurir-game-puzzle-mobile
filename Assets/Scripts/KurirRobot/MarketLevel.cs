using System.Collections.Generic;
using UnityEngine;

namespace KurirRobot
{
    internal enum MarketStall { Fruit, Bakery }

    internal sealed class MarketLevel
    {
        internal readonly struct Delivery
        {
            internal readonly MarketStall Stall;
            internal readonly Vector2Int Parcel;
            internal readonly Vector2Int Destination;

            internal Delivery(MarketStall stall, Vector2Int parcel, Vector2Int destination)
            {
                Stall = stall;
                Parcel = parcel;
                Destination = destination;
            }

            internal string Name => Stall == MarketStall.Fruit ? "Kios Buah" : "Kios Roti";
        }

        private static readonly MarketLevel[] Levels =
        {
            new("Kiriman Pertama", 8, MarketStall.Fruit, "RAa..", "..B..", "..b..", ".....", "....."),
            new("Dua Kios", 10, MarketStall.Fruit, "R....", ".A...", "..a..", ".B...", "...b."),
            new("Paket yang Dekat", 8, MarketStall.Fruit, "RBAa.", "...b.", ".....", ".....", "....."),
            new("Belok di Lorong", 9, MarketStall.Fruit, "R#...", "A#B..", ".a...", "###b.", "....."),
            new("Roti Lebih Dulu", 11, MarketStall.Bakery, "R....", ".A.B.", "...b.", "..a..", "....."),
            new("Lewat Kios Buah", 11, MarketStall.Bakery, "Ra.B.", "###b.", "..A..", ".....", "....."),
            new("Peti di Tengah", 12, MarketStall.Fruit, "R..A.", "###a.", "..B..", ".###.", "..b.."),
            new("Jalur Belakang", 12, MarketStall.Bakery, "R#..#", "..##.", "a#.b.", "AB...", "....."),
            new("Kios Ujung Pasar", 12, MarketStall.Fruit, "R#A..", ".#.#.", "..aB.", "###..", "....b"),
            new("Pasar Buka Lagi", 12, MarketStall.Bakery, "R...#", "#.b..", "##a#.", "#.AB.", ".....")
        };

        internal static int Count => Levels.Length;
        internal const int DeliveryCount = 2;
        internal static MarketLevel Get(int index) => Levels[index];

        private readonly Delivery[] deliveries;
        internal Delivery GetDelivery(int order) => deliveries[order];
        internal string Title { get; }
        internal int Capacity { get; }
        internal Vector2Int Start { get; }
        internal Vector2Int[] Walls { get; }

        private MarketLevel(string title, int capacity, MarketStall first, params string[] rows)
        {
            Title = title;
            Capacity = capacity;
            var walls = new List<Vector2Int>();
            var tiles = new Dictionary<char, Vector2Int>();
            for (var y = 0; y < rows.Length; y++)
            {
                for (var x = 0; x < rows[y].Length; x++)
                {
                    var square = new Vector2Int(x, y);
                    var tile = rows[y][x];
                    if (tile == '#')
                        walls.Add(square);
                    else if (tile != '.')
                        tiles.Add(tile, square);
                }
            }
            Start = tiles['R'];
            Walls = walls.ToArray();
            var fruit = new Delivery(MarketStall.Fruit, tiles['A'], tiles['a']);
            var bread = new Delivery(MarketStall.Bakery, tiles['B'], tiles['b']);
            deliveries = first == MarketStall.Fruit ? new[] { fruit, bread } : new[] { bread, fruit };
        }

        internal (int Delivered, bool Carrying) Arrive(Vector2Int square, int delivered, bool carrying)
        {
            if (delivered == DeliveryCount)
                return (delivered, false);

            var current = deliveries[delivered];
            if (carrying && square == current.Destination)
                return (delivered + 1, false);
            return (delivered, carrying || square == current.Parcel);
        }
    }
}
