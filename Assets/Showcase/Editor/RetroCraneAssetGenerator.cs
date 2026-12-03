using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;

namespace SUIF.Showcase.Editor
{
    public static class RetroCraneAssetGenerator
    {
        private const string MeshFolder = "Assets/Showcase/Art/Meshes";
        private const string FontFolder = "Assets/Showcase/Fonts";

        [MenuItem("SUIF/RetroCrane3D/Generate Fonts and Meshes")]
        public static void GenerateAll()
        {
            EnsureFolder(MeshFolder);
            BakeFontAtlas($"{FontFolder}/ChakraPetch-Bold.ttf", $"{FontFolder}/ChakraPetch-Bold SDF.asset");
            BakeFontAtlas($"{FontFolder}/IBMPlexMono-Regular.ttf", $"{FontFolder}/IBMPlexMono-Regular SDF.asset");

            SaveMesh(CreateCurvedScreenMesh(2.4f, 1.5f, 38f, 32, 4), $"{MeshFolder}/CurvedScreenMesh.asset");
            SaveMesh(CreateCurvedFrameMesh(2.54f, 1.64f, 0.08f, 38f, 32, 4), $"{MeshFolder}/CurvedScreenFrameMesh.asset");
            SaveMesh(CreateRoundedBoxMesh(2.08f, 1.08f, 0.07f, 0.08f, 6), $"{MeshFolder}/TabletChassisMesh.asset");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void BakeFontAtlas(string ttfPath, string assetPath)
        {
            var sourceFont = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (sourceFont == null)
            {
                throw new InvalidOperationException($"Source font not found at '{ttfPath}'.");
            }

            if (AssetDatabase.LoadAssetAtPath<FontAsset>(assetPath) != null)
            {
                AssetDatabase.DeleteAsset(assetPath);
            }

            var fontAsset = FontAsset.CreateFontAsset(
                sourceFont,
                64,
                6,
                GlyphRenderMode.SDFAA,
                1024,
                1024,
                AtlasPopulationMode.Dynamic,
                false);

            if (fontAsset == null)
            {
                throw new InvalidOperationException($"Failed to create FontAsset for '{ttfPath}'.");
            }

            fontAsset.name = Path.GetFileNameWithoutExtension(assetPath);
            fontAsset.isMultiAtlasTexturesEnabled = false;

            var charset = BuildPrepopulateCharset();
            fontAsset.TryAddCharacters(charset, out var missing);
            if (!string.IsNullOrEmpty(missing))
            {
                Debug.LogWarning($"[RetroCraneAssetGenerator] Missing glyphs for '{ttfPath}': {missing}");
            }

            AssetDatabase.CreateAsset(fontAsset, assetPath);

            var serializedFont = new SerializedObject(fontAsset);
            var clearProp = serializedFont.FindProperty("m_ClearDynamicDataOnBuild");
            if (clearProp != null)
            {
                clearProp.boolValue = false;
                serializedFont.ApplyModifiedPropertiesWithoutUndo();
            }

            if (fontAsset.atlasTexture != null)
            {
                fontAsset.atlasTexture.name = $"{fontAsset.name} Atlas";
                fontAsset.atlasTexture.Apply(false, false);
                AssetDatabase.AddObjectToAsset(fontAsset.atlasTexture, fontAsset);
            }

            if (fontAsset.material != null)
            {
                fontAsset.material.name = $"{fontAsset.name} Material";
                AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
            }

            EditorUtility.SetDirty(fontAsset);
        }

        private static string BuildPrepopulateCharset()
        {
            var sb = new StringBuilder(128);
            for (var c = 32; c <= 126; c++)
            {
                sb.Append((char)c);
            }
            sb.Append('\u00D7');
            sb.Append('\u00BB');
            sb.Append('\u203A');
            sb.Append('\u2013');
            sb.Append('\u2014');
            sb.Append('\u2022');
            sb.Append('\u00B0');
            return sb.ToString();
        }

        private static Mesh CreateCurvedScreenMesh(float width, float height, float arcDegrees, int segX, int segY)
        {
            var mesh = new Mesh { name = "CurvedScreenMesh" };
            var arcRad = arcDegrees * Mathf.Deg2Rad;
            var radius = width / arcRad;

            var cols = segX + 1;
            var rows = segY + 1;
            var vertices = new Vector3[cols * rows];
            var uvs = new Vector2[cols * rows];
            var normals = new Vector3[cols * rows];
            var triangles = new int[segX * segY * 6];

            var zOffset = radius * Mathf.Cos(arcRad * 0.5f);

            for (var y = 0; y < rows; y++)
            {
                var v = (float)y / segY;
                var py = (v - 0.5f) * height;

                for (var x = 0; x < cols; x++)
                {
                    var u = (float)x / segX;
                    var angle = (u - 0.5f) * arcRad;
                    var px = Mathf.Sin(angle) * radius;
                    var pz = Mathf.Cos(angle) * radius - zOffset;

                    var idx = y * cols + x;
                    vertices[idx] = new Vector3(px, py, pz);
                    uvs[idx] = new Vector2(u, v);
                    normals[idx] = new Vector3(-Mathf.Sin(angle), 0f, -Mathf.Cos(angle)).normalized;
                }
            }

            var t = 0;
            for (var y = 0; y < segY; y++)
            {
                for (var x = 0; x < segX; x++)
                {
                    var i0 = y * cols + x;
                    var i1 = i0 + 1;
                    var i2 = i0 + cols;
                    var i3 = i2 + 1;

                    triangles[t++] = i0;
                    triangles[t++] = i2;
                    triangles[t++] = i1;

                    triangles[t++] = i1;
                    triangles[t++] = i2;
                    triangles[t++] = i3;
                }
            }

            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.normals = normals;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh CreateCurvedFrameMesh(float width, float height, float depth, float arcDegrees, int segX, int segY)
        {
            var mesh = new Mesh { name = "CurvedScreenFrameMesh" };
            var screenArcRad = arcDegrees * Mathf.Deg2Rad;
            var radius = 2.4f / screenArcRad;
            var frameArcRad = width / radius;
            var zOffset = radius * Mathf.Cos(screenArcRad * 0.5f);

            var cols = segX + 1;
            var rows = segY + 1;
            var sliceCount = cols * rows;
            var vertices = new Vector3[sliceCount * 2];
            var triangles = new int[segX * segY * 12 + (segX + segY) * 12];

            for (var y = 0; y < rows; y++)
            {
                var v = (float)y / segY;
                var py = (v - 0.5f) * height;
                for (var x = 0; x < cols; x++)
                {
                    var u = (float)x / segX;
                    var angle = (u - 0.5f) * frameArcRad;
                    var px = Mathf.Sin(angle) * radius;
                    var pz = Mathf.Cos(angle) * radius - zOffset;
                    var idx = y * cols + x;
                    vertices[idx] = new Vector3(px, py, pz + 0.015f);
                    vertices[sliceCount + idx] = new Vector3(px, py, pz + depth);
                }
            }

            var t = 0;
            for (var y = 0; y < segY; y++)
            {
                for (var x = 0; x < segX; x++)
                {
                    var i0 = y * cols + x;
                    var i1 = i0 + 1;
                    var i2 = i0 + cols;
                    var i3 = i2 + 1;

                    triangles[t++] = i0;
                    triangles[t++] = i2;
                    triangles[t++] = i1;
                    triangles[t++] = i1;
                    triangles[t++] = i2;
                    triangles[t++] = i3;

                    var b0 = sliceCount + i0;
                    var b1 = sliceCount + i1;
                    var b2 = sliceCount + i2;
                    var b3 = sliceCount + i3;

                    triangles[t++] = b0;
                    triangles[t++] = b1;
                    triangles[t++] = b2;
                    triangles[t++] = b1;
                    triangles[t++] = b3;
                    triangles[t++] = b2;
                }
            }

            for (var x = 0; x < segX; x++)
            {
                var fb0 = x;
                var fb1 = x + 1;
                var bb0 = sliceCount + fb0;
                var bb1 = sliceCount + fb1;

                triangles[t++] = fb0;
                triangles[t++] = fb1;
                triangles[t++] = bb0;
                triangles[t++] = fb1;
                triangles[t++] = bb1;
                triangles[t++] = bb0;

                var ft0 = segY * cols + x;
                var ft1 = ft0 + 1;
                var bt0 = sliceCount + ft0;
                var bt1 = sliceCount + ft1;

                triangles[t++] = ft0;
                triangles[t++] = bt0;
                triangles[t++] = ft1;
                triangles[t++] = ft1;
                triangles[t++] = bt0;
                triangles[t++] = bt1;
            }

            for (var y = 0; y < segY; y++)
            {
                var fl0 = y * cols;
                var fl1 = (y + 1) * cols;
                var bl0 = sliceCount + fl0;
                var bl1 = sliceCount + fl1;

                triangles[t++] = fl0;
                triangles[t++] = bl0;
                triangles[t++] = fl1;
                triangles[t++] = fl1;
                triangles[t++] = bl0;
                triangles[t++] = bl1;

                var fr0 = y * cols + segX;
                var fr1 = (y + 1) * cols + segX;
                var br0 = sliceCount + fr0;
                var br1 = sliceCount + fr1;

                triangles[t++] = fr0;
                triangles[t++] = fr1;
                triangles[t++] = br0;
                triangles[t++] = fr1;
                triangles[t++] = br1;
                triangles[t++] = br0;
            }

            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh CreateRoundedBoxMesh(float width, float height, float depth, float radius, int cornerSegments)
        {
            var mesh = new Mesh { name = "TabletChassisMesh" };
            var halfW = width * 0.5f;
            var halfH = height * 0.5f;
            var r = Mathf.Min(radius, Mathf.Min(halfW, halfH) * 0.45f);
            var perimCount = (cornerSegments + 1) * 4;
            var ring = new Vector2[perimCount];
            var idx = 0;

            AppendCorner(ring, ref idx, halfW - r, halfH - r, r, 0f, Mathf.PI * 0.5f, cornerSegments);
            AppendCorner(ring, ref idx, -halfW + r, halfH - r, r, Mathf.PI * 0.5f, Mathf.PI, cornerSegments);
            AppendCorner(ring, ref idx, -halfW + r, -halfH + r, r, Mathf.PI, Mathf.PI * 1.5f, cornerSegments);
            AppendCorner(ring, ref idx, halfW - r, -halfH + r, r, Mathf.PI * 1.5f, Mathf.PI * 2f, cornerSegments);

            var vertCount = 2 + perimCount * 2;
            var vertices = new Vector3[vertCount];
            vertices[0] = new Vector3(0f, 0f, 0f);
            vertices[1] = new Vector3(0f, 0f, depth);

            for (var i = 0; i < perimCount; i++)
            {
                vertices[2 + i] = new Vector3(ring[i].x, ring[i].y, 0f);
                vertices[2 + perimCount + i] = new Vector3(ring[i].x, ring[i].y, depth);
            }

            var tris = new int[perimCount * 12];
            var t = 0;
            for (var i = 0; i < perimCount; i++)
            {
                var next = (i + 1) % perimCount;
                var f0 = 2 + i;
                var f1 = 2 + next;
                var b0 = 2 + perimCount + i;
                var b1 = 2 + perimCount + next;

                tris[t++] = 0;
                tris[t++] = f1;
                tris[t++] = f0;

                tris[t++] = 1;
                tris[t++] = b0;
                tris[t++] = b1;

                tris[t++] = f0;
                tris[t++] = f1;
                tris[t++] = b0;

                tris[t++] = f1;
                tris[t++] = b1;
                tris[t++] = b0;
            }

            mesh.vertices = vertices;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AppendCorner(
            Vector2[] buffer,
            ref int index,
            float cx,
            float cy,
            float radius,
            float startAngle,
            float endAngle,
            int segments)
        {
            for (var i = 0; i <= segments; i++)
            {
                var t = (float)i / segments;
                var angle = Mathf.Lerp(startAngle, endAngle, t);
                buffer[index++] = new Vector2(cx + Mathf.Cos(angle) * radius, cy + Mathf.Sin(angle) * radius);
            }
        }

        private static void SaveMesh(Mesh mesh, string assetPath)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(assetPath);
            if (existing != null)
            {
                AssetDatabase.DeleteAsset(assetPath);
            }
            AssetDatabase.CreateAsset(mesh, assetPath);
        }

        private static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            var parts = folderPath.Split('/');
            var current = parts[0];
            for (var i = 1; i < parts.Length; i++)
            {
                var next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, parts[i]);
                }
                current = next;
            }
        }
    }
}
