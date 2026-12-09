using UnityEngine;
using UnityEngine.UI;

namespace KurirRobot
{
    [RequireComponent(typeof(CanvasRenderer))]
    internal sealed class CourierGlyph : MaskableGraphic
    {
        internal enum Shape { Arrow, Play, Pause, Reset, Hint, Envelope, SpeechTail }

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
            }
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
