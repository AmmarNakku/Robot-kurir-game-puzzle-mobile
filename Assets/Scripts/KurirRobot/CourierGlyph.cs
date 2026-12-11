using UnityEngine;
using UnityEngine.UI;

namespace KurirRobot
{
    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class CourierGlyph : MaskableGraphic
    {
        internal enum Shape
        {
            Arrow, Play, Pause, Reset, Hint, Envelope, SpeechTail, Apple, Bread, Check, RaisedStones, SeedTray, GardenBench
        }

        private static readonly Color Ink = new Color32(25, 44, 64, 255);
        private static readonly Color Cream = new Color32(255, 245, 215, 255);
        private static readonly Color Honey = new Color32(249, 207, 92, 255);
        private Shape shape;

        internal void SetShape(Shape value)
        {
            shape = value;
            raycastTarget = false;
            SetVerticesDirty();
        }

        internal void Face(Direction direction)
        {
            rectTransform.localRotation = Quaternion.Euler(0f, 0f, -(int)direction * 90f);
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            switch (shape)
            {
                case Shape.Arrow:
                    Polygon(mesh, color, 0.075f, new(-0.48f, 0.04f), new(0, 0.49f),
                        new(0.48f, 0.04f), new(0.16f, 0.04f), new(0.16f, -0.46f),
                        new(-0.16f, -0.46f), new(-0.16f, 0.04f));
                    break;
                case Shape.Play:
                    Polygon(mesh, color, 0.13f, new(-0.38f, -0.45f), new(-0.38f, 0.45f), new(0.48f, 0));
                    Polygon(mesh, Cream, 0.09f, new(-0.29f, -0.32f), new(-0.29f, 0.32f), new(0.31f, 0));
                    break;
                case Shape.Pause:
                    Box(mesh, color, -0.31f, -0.39f, -0.08f, 0.39f, 0.09f);
                    Box(mesh, color, 0.08f, -0.39f, 0.31f, 0.39f, 0.09f);
                    break;
                case Shape.Reset:
                    var previous = new Vector2(0, 0.35f);
                    for (var index = 1; index <= 23; index++)
                    {
                        var angle = Mathf.Lerp(90f, 383f, index / 23f) * Mathf.Deg2Rad;
                        var next = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 0.35f;
                        Line(mesh, color, previous, next, 0.12f);
                        previous = next;
                    }
                    Polygon(mesh, color, 0.041f, new(0.49f, 0.13f), new(0.33f, 0.47f), new(0.17f, 0.13f));
                    break;
                case Shape.Hint:
                    Bulb(mesh);
                    break;
                case Shape.Envelope:
                    Box(mesh, Ink, -0.49f, -0.33f, 0.49f, 0.33f, 0.09f);
                    Box(mesh, Cream, -0.435f, -0.275f, 0.435f, 0.275f, 0.068f);
                    Line(mesh, Ink, new(-0.4f, 0.22f), new(0, -0.055f), 0.058f);
                    Line(mesh, Ink, new(0, -0.055f), new(0.4f, 0.22f), 0.058f);
                    Line(mesh, Ink, new(-0.39f, -0.23f), new(-0.19f, -0.002f), 0.042f);
                    Line(mesh, Ink, new(0.39f, -0.23f), new(0.19f, -0.002f), 0.042f);
                    break;
                case Shape.SpeechTail:
                    Polygon(mesh, Ink, 0.02f, new(-0.49f, -0.49f), new(0.07f, 0.49f), new(0.44f, -0.49f));
                    Polygon(mesh, color, 0.02f, new(-0.39f, -0.49f), new(0.06f, 0.34f), new(0.35f, -0.49f));
                    break;
                case Shape.Apple:
                    Apple(mesh);
                    break;
                case Shape.Bread:
                    Bread(mesh);
                    break;
                case Shape.Check:
                    Line(mesh, color, new(-0.31f, 0f), new(-0.09f, -0.23f), 0.14f);
                    Line(mesh, color, new(-0.09f, -0.23f), new(0.34f, 0.25f), 0.14f);
                    break;
                case Shape.RaisedStones:
                    RaisedStones(mesh);
                    break;
                case Shape.SeedTray:
                    SeedTray(mesh);
                    break;
                case Shape.GardenBench:
                    GardenBench(mesh);
                    break;
            }
        }

        private void RaisedStones(VertexHelper mesh)
        {
            Polygon(mesh, Ink, 0.07f, new(-0.49f, -0.23f), new(-0.4f, 0.08f), new(-0.18f, 0.13f),
                new(-0.09f, 0.35f), new(0.23f, 0.35f), new(0.34f, 0.15f), new(0.47f, 0.07f), new(0.49f, -0.23f));
            Polygon(mesh, new Color32(125, 123, 117, 255), 0.045f, new(-0.39f, -0.15f), new(-0.32f, 0.0f),
                new(-0.12f, 0.04f), new(-0.03f, 0.26f), new(0.19f, 0.26f), new(0.27f, 0.08f), new(0.4f, 0.02f),
                new(0.4f, -0.15f));
            Line(mesh, Cream, new(-0.045f, 0.16f), new(0.16f, 0.19f), 0.058f);
            Line(mesh, Ink, new(-0.17f, 0.04f), new(-0.21f, -0.19f), 0.055f);
            Line(mesh, Ink, new(0.29f, 0.07f), new(0.21f, -0.19f), 0.055f);
            Line(mesh, Ink, new(-0.45f, -0.34f), new(0.45f, -0.34f), 0.07f);
        }

        private void SeedTray(VertexHelper mesh)
        {
            var leaf = new Color32(97, 164, 76, 255);
            Line(mesh, Ink, new(-0.19f, 0.02f), new(-0.22f, 0.39f), 0.07f);
            Line(mesh, Ink, new(0.17f, 0.02f), new(0.22f, 0.41f), 0.07f);
            Polygon(mesh, Ink, 0.12f, new(-0.43f, 0.38f), new(-0.21f, 0.4f), new(-0.13f, 0.21f), new(-0.34f, 0.22f));
            Polygon(mesh, leaf, 0.07f, new(-0.36f, 0.34f), new(-0.23f, 0.34f), new(-0.21f, 0.26f), new(-0.32f, 0.27f));
            Polygon(mesh, Ink, 0.1f, new(0.15f, 0.21f), new(0.23f, 0.43f), new(0.43f, 0.4f), new(0.32f, 0.24f));
            Polygon(mesh, leaf, 0.08f, new(0.23f, 0.27f), new(0.26f, 0.37f), new(0.36f, 0.37f), new(0.31f, 0.29f));
            Polygon(mesh, Ink, 0.07f, new(-0.49f, 0.11f), new(0.49f, 0.11f), new(0.38f, -0.36f), new(-0.38f, -0.36f));
            Polygon(mesh, new Color32(195, 107, 71, 255), 0.05f,
                new(-0.39f, 0.025f), new(0.39f, 0.025f), new(0.31f, -0.27f), new(-0.31f, -0.27f));
            Line(mesh, Cream, new(-0.29f, -0.08f), new(0.29f, -0.08f), 0.055f);
        }

        private void GardenBench(VertexHelper mesh)
        {
            Box(mesh, Ink, -0.37f, -0.37f, -0.19f, 0.08f, 0.035f);
            Box(mesh, Ink, 0.19f, -0.37f, 0.37f, 0.08f, 0.035f);
            Box(mesh, Ink, -0.49f, -0.09f, 0.49f, 0.18f, 0.06f);
            Box(mesh, new Color32(219, 151, 87, 255), -0.41f, -0.02f, 0.41f, 0.11f, 0.028f);
            Polygon(mesh, Ink, 0.06f, new(-0.33f, 0.16f), new(-0.41f, 0.39f), new(-0.03f, 0.39f), new(-0.11f, 0.16f));
            Polygon(mesh, new Color32(195, 107, 71, 255), 0.03f,
                new(-0.29f, 0.21f), new(-0.33f, 0.34f), new(-0.11f, 0.34f), new(-0.15f, 0.21f));
            Polygon(mesh, Ink, 0.06f, new(0.11f, 0.16f), new(0.03f, 0.39f), new(0.41f, 0.39f), new(0.33f, 0.16f));
            Polygon(mesh, new Color32(195, 107, 71, 255), 0.03f,
                new(0.15f, 0.21f), new(0.11f, 0.34f), new(0.33f, 0.34f), new(0.29f, 0.21f));
        }

        private void Apple(VertexHelper mesh)
        {
            Line(mesh, Ink, new(0f, 0.13f), new(0.04f, 0.45f), 0.1f);
            Polygon(mesh, Ink, 0.12f, new(0.02f, 0.28f), new(0.2f, 0.49f), new(0.39f, 0.48f), new(0.26f, 0.28f));
            Polygon(mesh, new Color32(101, 170, 76, 255), 0.06f,
                new(0.12f, 0.31f), new(0.23f, 0.43f), new(0.33f, 0.44f), new(0.24f, 0.33f));
            Polygon(mesh, Ink, 0.13f, new(-0.48f, -0.01f), new(-0.29f, 0.28f), new(0f, 0.18f),
                new(0.29f, 0.28f), new(0.48f, -0.01f), new(0.3f, -0.46f), new(0f, -0.4f), new(-0.3f, -0.46f));
            Polygon(mesh, new Color32(226, 83, 68, 255), 0.13f, new(-0.39f, -0.01f), new(-0.25f, 0.19f),
                new(0f, 0.1f), new(0.25f, 0.19f), new(0.39f, -0.01f), new(0.25f, -0.37f),
                new(0f, -0.32f), new(-0.25f, -0.37f));
        }

        private void Bread(VertexHelper mesh)
        {
            Polygon(mesh, Ink, 0.19f, new(-0.49f, -0.31f), new(-0.49f, 0.11f), new(-0.24f, 0.35f),
                new(0.28f, 0.35f), new(0.49f, 0.08f), new(0.49f, -0.31f));
            Polygon(mesh, new Color32(219, 152, 73, 255), 0.15f, new(-0.4f, -0.24f), new(-0.4f, 0.07f),
                new(-0.21f, 0.26f), new(0.24f, 0.26f), new(0.4f, 0.05f), new(0.4f, -0.24f));
            Line(mesh, Cream, new(-0.23f, 0.1f), new(-0.11f, -0.08f), 0.075f);
            Line(mesh, Cream, new(0.0f, 0.1f), new(0.12f, -0.08f), 0.075f);
            Line(mesh, Cream, new(0.22f, 0.1f), new(0.34f, -0.08f), 0.075f);
        }

        private void Bulb(VertexHelper mesh)
        {
            Polygon(mesh, color, 0.14f, new(-0.15f, -0.24f), new(-0.38f, 0.03f),
                new(-0.32f, 0.36f), new(0, 0.49f), new(0.32f, 0.36f), new(0.38f, 0.03f), new(0.15f, -0.24f));
            Polygon(mesh, Honey, 0.11f, new(-0.11f, -0.16f), new(-0.29f, 0.06f),
                new(-0.24f, 0.29f), new(0, 0.4f), new(0.24f, 0.29f), new(0.29f, 0.06f), new(0.11f, -0.16f));
            Box(mesh, color, -0.15f, -0.33f, 0.15f, -0.22f, 0.035f);
            Box(mesh, color, -0.1f, -0.45f, 0.1f, -0.35f, 0.035f);
        }

        private void Box(VertexHelper mesh, Color tint, float left, float bottom, float right, float top, float round)
        {
            Polygon(mesh, tint, round, new(left, bottom), new(left, top), new(right, top), new(right, bottom));
        }

        private void Line(VertexHelper mesh, Color tint, Vector2 start, Vector2 end, float width)
        {
            var delta = (end - start).normalized * width * 0.5f;
            var normal = new Vector2(-delta.y, delta.x);
            Polygon(mesh, tint, width * 0.3f, start - delta + normal, end + delta + normal,
                end + delta - normal, start - delta - normal);
        }

        private void Polygon(VertexHelper mesh, Color tint, float radius, params Vector2[] corners)
        {
            var center = Vector2.zero;
            foreach (var corner in corners)
                center += corner;

            var first = mesh.currentVertCount;
            Vertex(center / corners.Length);
            for (var index = 0; index < corners.Length; index++)
            {
                var corner = corners[index];
                var enter = Vector2.MoveTowards(corner, corners[(index + corners.Length - 1) % corners.Length], radius);
                var leave = Vector2.MoveTowards(corner, corners[(index + 1) % corners.Length], radius);
                for (var part = 0; part <= 5; part++)
                {
                    var t = part / 5f;
                    Vertex(Vector2.Lerp(Vector2.Lerp(enter, corner, t), Vector2.Lerp(corner, leave, t), t));
                }
            }
            var last = mesh.currentVertCount - 1;
            for (var index = first + 1; index < last; index++)
                mesh.AddTriangle(first, index, index + 1);
            mesh.AddTriangle(first, last, first + 1);

            void Vertex(Vector2 point)
            {
                var rect = rectTransform.rect;
                var length = Mathf.Min(rect.width, rect.height);
                mesh.AddVert(rect.center + point * length, tint, Vector2.zero);
            }
        }
    }
}
