using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace SUIF.Showcase.RetroCrane
{
    public enum ManipulatorGlyphKind : byte
    {
        ArrowUp = 0,
        ArrowDown = 1,
        ArrowLeft = 2,
        ArrowRight = 3,
        ResetClockwise = 4,
        SimulationsList = 5,
        StageViews3D = 6
    }

    public sealed class ManipulatorKeyGlyphEffect : IDisposable
    {
        private readonly VisualElement _target;
        private readonly ManipulatorGlyphKind _kind;
        private bool _disposed;

        public ManipulatorKeyGlyphEffect(VisualElement target, ManipulatorGlyphKind kind)
        {
            _target = target ?? throw new ArgumentNullException(nameof(target));
            _kind = kind;
            _target.generateVisualContent += OnGenerateVisualContent;
            _target.MarkDirtyRepaint();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _target.generateVisualContent -= OnGenerateVisualContent;
        }

        private void OnGenerateVisualContent(MeshGenerationContext mgc)
        {
            var rect = _target.contentRect;
            if (rect.width <= 1f || rect.height <= 1f)
            {
                return;
            }

            var painter = mgc.painter2D;
            var s = Mathf.Min(rect.width, rect.height) / 36f;
            var ox = (rect.width - 36f * s) * 0.5f;
            var oy = (rect.height - 36f * s) * 0.5f;

            painter.strokeColor = _target.resolvedStyle.color;
            painter.lineWidth = Mathf.Max(2.2f, 3.0f * s);
            painter.lineCap = LineCap.Round;
            painter.lineJoin = LineJoin.Round;

            switch (_kind)
            {
                case ManipulatorGlyphKind.ArrowUp:
                    DrawLine(painter, ox, oy, s, 18f, 29f, 18f, 7f);
                    DrawChevron(painter, ox, oy, s, 9f, 16f, 18f, 7f, 27f, 16f);
                    break;
                case ManipulatorGlyphKind.ArrowDown:
                    DrawLine(painter, ox, oy, s, 18f, 7f, 18f, 29f);
                    DrawChevron(painter, ox, oy, s, 9f, 20f, 18f, 29f, 27f, 20f);
                    break;
                case ManipulatorGlyphKind.ArrowLeft:
                    DrawLine(painter, ox, oy, s, 29f, 18f, 7f, 18f);
                    DrawChevron(painter, ox, oy, s, 16f, 9f, 7f, 18f, 16f, 27f);
                    break;
                case ManipulatorGlyphKind.ArrowRight:
                    DrawLine(painter, ox, oy, s, 7f, 18f, 29f, 18f);
                    DrawChevron(painter, ox, oy, s, 20f, 9f, 29f, 18f, 20f, 27f);
                    break;
                case ManipulatorGlyphKind.ResetClockwise:
                    DrawResetArc(painter, ox, oy, s);
                    break;
                case ManipulatorGlyphKind.SimulationsList:
                    DrawSimulationsList(painter, ox, oy, s);
                    break;
                case ManipulatorGlyphKind.StageViews3D:
                    DrawStageViews3D(painter, ox, oy, s);
                    break;
            }
        }

        private static void DrawLine(Painter2D p, float ox, float oy, float s, float x0, float y0, float x1, float y1)
        {
            p.BeginPath();
            p.MoveTo(new Vector2(ox + x0 * s, oy + y0 * s));
            p.LineTo(new Vector2(ox + x1 * s, oy + y1 * s));
            p.Stroke();
        }

        private static void DrawChevron(Painter2D p, float ox, float oy, float s, float x0, float y0, float x1, float y1, float x2, float y2)
        {
            p.BeginPath();
            p.MoveTo(new Vector2(ox + x0 * s, oy + y0 * s));
            p.LineTo(new Vector2(ox + x1 * s, oy + y1 * s));
            p.LineTo(new Vector2(ox + x2 * s, oy + y2 * s));
            p.Stroke();
        }

        private static void DrawResetArc(Painter2D p, float ox, float oy, float s)
        {
            var cx = ox + 18f * s;
            var cy = oy + 18f * s;
            var r = 9.5f * s;
            const int segments = 24;
            var startRad = -0.58f;
            var sweepRad = Mathf.PI * 1.68f;

            p.BeginPath();
            for (var i = 0; i <= segments; i++)
            {
                var t = (float)i / segments;
                var a = startRad + sweepRad * t;
                var pt = new Vector2(cx + Mathf.Cos(a) * r, cy + Mathf.Sin(a) * r);
                if (i == 0)
                {
                    p.MoveTo(pt);
                }
                else
                {
                    p.LineTo(pt);
                }
            }
            p.Stroke();

            DrawChevron(p, ox, oy, s, 27.5f, 8.2f, 26.8f, 14.2f, 20.8f, 14.2f);
        }

        private static void DrawSimulationsList(Painter2D p, float ox, float oy, float s)
        {
            DrawLine(p, ox, oy, s, 8f, 11f, 10f, 11f);
            DrawLine(p, ox, oy, s, 14f, 11f, 28f, 11f);
            DrawLine(p, ox, oy, s, 8f, 18f, 10f, 18f);
            DrawLine(p, ox, oy, s, 14f, 18f, 28f, 18f);
            DrawLine(p, ox, oy, s, 8f, 25f, 10f, 25f);
            DrawLine(p, ox, oy, s, 14f, 25f, 28f, 25f);
        }

        private static void DrawStageViews3D(Painter2D p, float ox, float oy, float s)
        {
            p.BeginPath();
            p.MoveTo(new Vector2(ox + 18f * s, oy + 6f * s));
            p.LineTo(new Vector2(ox + 28f * s, oy + 12f * s));
            p.LineTo(new Vector2(ox + 28f * s, oy + 24f * s));
            p.LineTo(new Vector2(ox + 18f * s, oy + 30f * s));
            p.LineTo(new Vector2(ox + 8f * s, oy + 24f * s));
            p.LineTo(new Vector2(ox + 8f * s, oy + 12f * s));
            p.ClosePath();
            p.Stroke();

            DrawChevron(p, ox, oy, s, 8f, 12f, 18f, 18f, 28f, 12f);
            DrawLine(p, ox, oy, s, 18f, 18f, 18f, 30f);
        }
    }

    public sealed class CrtScanlineEffect : IDisposable
    {
        private readonly VisualElement _target;
        private bool _disposed;

        public CrtScanlineEffect(VisualElement target)
        {
            _target = target ?? throw new ArgumentNullException(nameof(target));
            _target.generateVisualContent += OnGenerateVisualContent;
            _target.MarkDirtyRepaint();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _target.generateVisualContent -= OnGenerateVisualContent;
        }

        private void OnGenerateVisualContent(MeshGenerationContext mgc)
        {
            var rect = _target.contentRect;
            if (rect.width <= 4f || rect.height <= 4f)
            {
                return;
            }

            const float step = 4f;
            const float stripeHeight = 1.6f;
            var count = Mathf.Min(96, Mathf.FloorToInt(rect.height / step));
            if (count <= 0)
            {
                return;
            }

            var mesh = mgc.Allocate(count * 4, count * 6);
            var tint = new Color32(0, 0, 0, 68);
            var uv = Vector2.zero;

            for (var i = 0; i < count; i++)
            {
                var y0 = rect.yMin + i * step + 2f;
                var y1 = Mathf.Min(rect.yMax, y0 + stripeHeight);
                var vBase = i * 4;

                mesh.SetNextVertex(new Vertex { position = new Vector3(rect.xMin, y0, Vertex.nearZ), tint = tint, uv = uv });
                mesh.SetNextVertex(new Vertex { position = new Vector3(rect.xMax, y0, Vertex.nearZ), tint = tint, uv = uv });
                mesh.SetNextVertex(new Vertex { position = new Vector3(rect.xMax, y1, Vertex.nearZ), tint = tint, uv = uv });
                mesh.SetNextVertex(new Vertex { position = new Vector3(rect.xMin, y1, Vertex.nearZ), tint = tint, uv = uv });

                mesh.SetNextIndex((ushort)vBase);
                mesh.SetNextIndex((ushort)(vBase + 1));
                mesh.SetNextIndex((ushort)(vBase + 2));
                mesh.SetNextIndex((ushort)vBase);
                mesh.SetNextIndex((ushort)(vBase + 2));
                mesh.SetNextIndex((ushort)(vBase + 3));
            }
        }
    }
}
