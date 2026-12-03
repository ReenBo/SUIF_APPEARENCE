using System;
using System.Collections.Generic;
using System.IO;
using SUIF.Showcase.Contracts;
using SUIF.Showcase.Data;
using SUIF.Showcase.RetroCrane;
using SUIF.ViewSystems;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace SUIF.Showcase.Editor
{
    public static class RetroCraneSceneBuilder
    {
        private const string MaterialsFolder = "Assets/Showcase/Art/Materials";
        private const string SettingsFolder = "Assets/Settings";
        private const string ScenePath = "Assets/Scenes/RetroCrane3D.unity";
        private const string UiGroupName = "UI";
        private const string ScenesGroupName = "UI_Scenes";

        [MenuItem("SUIF/RetroCrane3D/Build Scene And Assets")]
        public static void BuildAll()
        {
            EnsureFolder(MaterialsFolder);
            EnsureFolder("Assets/Scenes");

            ShowcaseAddressablesDataTool.SeedAndRegisterAll();

            var basePanelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>($"{SettingsFolder}/ShowcasePanelSettings.asset");
            var baseTextSettings = AssetDatabase.LoadAssetAtPath<PanelTextSettings>($"{SettingsFolder}/ShowcasePanelTextSettings.asset");

            var manipulatorPanel = CreateOrUpdatePanelSettings(
                $"{SettingsFolder}/ManipulatorPanelSettings.asset",
                basePanelSettings,
                baseTextSettings,
                PanelRenderMode.WorldSpace,
                480f,
                new Vector2Int(960, 480),
                null,
                false,
                Color.clear);

            var stagePanel = CreateOrUpdatePanelSettings(
                $"{SettingsFolder}/Stage3DPanelSettings.asset",
                basePanelSettings,
                baseTextSettings,
                PanelRenderMode.WorldSpace,
                460f,
                new Vector2Int(1008, 710),
                null,
                false,
                Color.clear);

            var steelMat = CreateOrUpdateLitMaterial($"{MaterialsFolder}/CraneSteelMat.mat", new Color(0.16f, 0.17f, 0.19f), 0.55f, 0.35f);
            var beamMat = CreateOrUpdateLitMaterial($"{MaterialsFolder}/CraneBeamAccentMat.mat", new Color(0.26f, 0.24f, 0.21f), 0.45f, 0.4f);
            var cubeMat = CreateOrUpdateLitMaterial($"{MaterialsFolder}/CraneCubeMat.mat", new Color(1.0f, 0.47f, 0.13f), 0.25f, 0.5f);
            var chassisMat = CreateOrUpdateLitMaterial($"{MaterialsFolder}/TabletChassisMat.mat", new Color(0.87f, 0.84f, 0.78f), 0.1f, 0.45f);
            var frameMat = CreateOrUpdateLitMaterial($"{MaterialsFolder}/CurvedFrameMat.mat", new Color(0.10f, 0.11f, 0.13f), 0.35f, 0.4f);

            BuildRetroCraneScene(
                manipulatorPanel,
                stagePanel,
                steelMat,
                beamMat,
                cubeMat,
                chassisMat,
                frameMat);

            RegisterAddressablesEntries();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[RetroCraneSceneBuilder] Built RetroCrane3D scene, PanelSettings, Materials, and Addressables.");
        }

        private static void BuildRetroCraneScene(
            PanelSettings manipulatorPanel,
            PanelSettings stagePanel,
            Material steelMat,
            Material beamMat,
            Material cubeMat,
            Material chassisMat,
            Material frameMat)
        {
            var previousScenePath = SceneManager.GetActiveScene().path;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);

            try
            {
                var scopeGo = new GameObject("RetroCraneSceneScope");
                var scope = scopeGo.AddComponent<RetroCraneSceneScope>();

                var camGo = new GameObject("Main Camera 3D");
                camGo.transform.SetParent(scopeGo.transform, false);
                camGo.tag = "MainCamera";
                camGo.transform.position = new Vector3(0f, 1.95f, -7.45f);
                camGo.transform.rotation = Quaternion.Euler(10.5f, 0f, 0f);
                var cam = camGo.AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.078f, 0.075f, 0.067f, 1f);
                cam.fieldOfView = 50f;
                cam.nearClipPlane = 0.1f;
                cam.farClipPlane = 50f;
                var urpCam = camGo.AddComponent<UniversalAdditionalCameraData>();
                urpCam.renderShadows = false;
                urpCam.requiresDepthOption = CameraOverrideOption.Off;
                urpCam.requiresColorOption = CameraOverrideOption.Off;
                urpCam.renderPostProcessing = false;

                var inputCfg = scopeGo.AddComponent<PanelInputConfiguration>();
                inputCfg.processWorldSpaceInput = true;
                inputCfg.defaultEventCameraIsMainCamera = true;
                inputCfg.eventCameras = new[] { cam };
                inputCfg.maxInteractionDistance = 100f;
                inputCfg.autoCreatePanelComponents = true;

                var lightGo = new GameObject("Key Directional Light");
                lightGo.transform.SetParent(scopeGo.transform, false);
                lightGo.transform.rotation = Quaternion.Euler(42f, -28f, 0f);
                var dirLight = lightGo.AddComponent<Light>();
                dirLight.type = LightType.Directional;
                dirLight.color = new Color(1f, 0.96f, 0.90f);
                dirLight.intensity = 1.35f;
                dirLight.shadows = LightShadows.None;

                var fillLightGo = new GameObject("Rim Directional Light");
                fillLightGo.transform.SetParent(scopeGo.transform, false);
                fillLightGo.transform.rotation = Quaternion.Euler(20f, 145f, 0f);
                var fillLight = fillLightGo.AddComponent<Light>();
                fillLight.type = LightType.Directional;
                fillLight.color = new Color(0.55f, 0.72f, 0.92f);
                fillLight.intensity = 0.45f;
                fillLight.shadows = LightShadows.None;

                var eventSysGo = new GameObject("EventSystem");
                eventSysGo.transform.SetParent(scopeGo.transform, false);
                eventSysGo.AddComponent<EventSystem>();
                eventSysGo.AddComponent<InputSystemUIInputModule>();

                var craneRig = BuildCraneRig(scopeGo.transform, steelMat, beamMat, cubeMat);
                var manipulatorSurface = BuildManipulatorTablet(scopeGo.transform, cam, manipulatorPanel, chassisMat);
                var stageSurface = BuildStage3DPanel(scopeGo.transform, stagePanel, frameMat);

                var so = new SerializedObject(scope);
                so.FindProperty("_manipulatorSurface").objectReferenceValue = manipulatorSurface;
                so.FindProperty("_stage3DSurface").objectReferenceValue = stageSurface;
                so.FindProperty("_craneRig").objectReferenceValue = craneRig;
                so.ApplyModifiedPropertiesWithoutUndo();

                EditorSceneManager.SaveScene(scene, ScenePath);
            }
            finally
            {
                if (!string.IsNullOrEmpty(previousScenePath))
                {
                    var prev = SceneManager.GetSceneByPath(previousScenePath);
                    if (prev.IsValid())
                    {
                        SceneManager.SetActiveScene(prev);
                    }
                }
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        private static CraneRigController BuildCraneRig(Transform parent, Material steelMat, Material beamMat, Material cubeMat)
        {
            var root = new GameObject("CraneRig");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(0f, 0f, 0.85f);

            CreateVisualPrimitive("CraneFloorPlinth", root.transform, PrimitiveType.Cube, new Vector3(0f, -0.06f, 0f), new Vector3(4.9f, 0.12f, 1.3f), steelMat);
            CreateVisualPrimitive("LeftPillar", root.transform, PrimitiveType.Cube, new Vector3(-2.15f, 1.9f, 0f), new Vector3(0.22f, 3.8f, 0.22f), steelMat);
            CreateVisualPrimitive("RightPillar", root.transform, PrimitiveType.Cube, new Vector3(2.15f, 1.9f, 0f), new Vector3(0.22f, 3.8f, 0.22f), steelMat);
            CreateVisualPrimitive("TopCrossbeam", root.transform, PrimitiveType.Cube, new Vector3(0f, 3.82f, 0f), new Vector3(4.7f, 0.24f, 0.26f), beamMat);

            var carriageGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            carriageGo.name = "CraneCarriage";
            carriageGo.transform.SetParent(root.transform, false);
            carriageGo.transform.position = new Vector3(0f, 3.60f, 0.85f);
            carriageGo.transform.rotation = Quaternion.Euler(0f, 0f, 45f);
            carriageGo.transform.localScale = new Vector3(0.26f, 0.26f, 0.28f);
            UnityEngine.Object.DestroyImmediate(carriageGo.GetComponent<Collider>());
            carriageGo.GetComponent<MeshRenderer>().sharedMaterial = cubeMat;

            var carriageRb = carriageGo.AddComponent<Rigidbody>();
            carriageRb.isKinematic = true;
            carriageRb.interpolation = RigidbodyInterpolation.Interpolate;

            const int linkCount = 6;
            const float initialCableLength = 1.35f;
            var segLen = initialCableLength / linkCount;
            var chainJoints = new ConfigurableJoint[linkCount];
            var linkVisuals = new Transform[linkCount];

            Rigidbody prevBody = carriageRb;
            var curY = 3.60f - 0.14f - segLen * 0.5f;

            for (var i = 0; i < linkCount; i++)
            {
                var linkGo = new GameObject($"ChainLink_{i}");
                linkGo.transform.SetParent(root.transform, false);
                linkGo.transform.position = new Vector3(0f, curY, 0.85f);

                var visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                visual.name = "Visual";
                visual.transform.SetParent(linkGo.transform, false);
                visual.transform.localPosition = Vector3.zero;
                visual.transform.localScale = new Vector3(0.045f, segLen * 0.52f, 0.045f);
                UnityEngine.Object.DestroyImmediate(visual.GetComponent<Collider>());
                visual.GetComponent<MeshRenderer>().sharedMaterial = beamMat;
                linkVisuals[i] = visual.transform;

                var rb = linkGo.AddComponent<Rigidbody>();
                rb.mass = 0.4f;
                rb.linearDamping = 0.35f;
                rb.angularDamping = 0.85f;
                rb.interpolation = RigidbodyInterpolation.Interpolate;

                var joint = ConfigureChainJoint(linkGo, prevBody, new Vector3(0f, segLen * 0.5f, 0f),
                    i == 0 ? new Vector3(0f, -0.14f, 0f) : new Vector3(0f, -segLen * 0.5f, 0f));

                chainJoints[i] = joint;
                prevBody = rb;
                curY -= segLen;
            }

            const float cubeSize = 0.56f;
            var cubeGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cubeGo.name = "SuspendedCube";
            cubeGo.transform.SetParent(root.transform, false);
            cubeGo.transform.position = new Vector3(0f, curY + segLen * 0.5f - cubeSize * 0.5f, 0.85f);
            cubeGo.transform.localScale = new Vector3(cubeSize, cubeSize, cubeSize);
            cubeGo.GetComponent<MeshRenderer>().sharedMaterial = cubeMat;

            var cubeRb = cubeGo.AddComponent<Rigidbody>();
            cubeRb.mass = 2.6f;
            cubeRb.linearDamping = 0.25f;
            cubeRb.angularDamping = 0.6f;
            cubeRb.interpolation = RigidbodyInterpolation.Interpolate;

            var cubeJoint = ConfigureChainJoint(
                cubeGo,
                prevBody,
                new Vector3(0f, cubeSize * 0.5f, 0f),
                new Vector3(0f, -segLen * 0.5f, 0f));

            var controller = root.AddComponent<CraneRigController>();
            var cso = new SerializedObject(controller);
            cso.FindProperty("_carriageBody").objectReferenceValue = carriageRb;
            cso.FindProperty("_cubeBody").objectReferenceValue = cubeRb;
            cso.FindProperty("_cubeJoint").objectReferenceValue = cubeJoint;

            var jointsProp = cso.FindProperty("_chainJoints");
            jointsProp.arraySize = linkCount;
            var visualsProp = cso.FindProperty("_linkVisuals");
            visualsProp.arraySize = linkCount;
            for (var i = 0; i < linkCount; i++)
            {
                jointsProp.GetArrayElementAtIndex(i).objectReferenceValue = chainJoints[i];
                visualsProp.GetArrayElementAtIndex(i).objectReferenceValue = linkVisuals[i];
            }
            cso.ApplyModifiedPropertiesWithoutUndo();

            return controller;
        }

        private static ConfigurableJoint ConfigureChainJoint(
            GameObject target,
            Rigidbody connectedBody,
            Vector3 anchor,
            Vector3 connectedAnchor)
        {
            var joint = target.AddComponent<ConfigurableJoint>();
            joint.connectedBody = connectedBody;
            joint.autoConfigureConnectedAnchor = false;
            joint.anchor = anchor;
            joint.connectedAnchor = connectedAnchor;

            joint.xMotion = ConfigurableJointMotion.Locked;
            joint.yMotion = ConfigurableJointMotion.Locked;
            joint.zMotion = ConfigurableJointMotion.Locked;

            joint.angularXMotion = ConfigurableJointMotion.Limited;
            joint.angularYMotion = ConfigurableJointMotion.Limited;
            joint.angularZMotion = ConfigurableJointMotion.Limited;

            var limit = new SoftJointLimit { limit = 42f };
            joint.lowAngularXLimit = new SoftJointLimit { limit = -42f };
            joint.highAngularXLimit = limit;
            joint.angularYLimit = new SoftJointLimit { limit = 20f };
            joint.angularZLimit = limit;

            var drive = new JointDrive { positionDamper = 0.6f, maximumForce = 100f };
            joint.angularXDrive = drive;
            joint.angularYZDrive = drive;
            return joint;
        }

        private static WorldSpaceUISurface BuildManipulatorTablet(
            Transform parent,
            Camera cam,
            PanelSettings panelSettings,
            Material chassisMat)
        {
            var rig = new GameObject("ManipulatorRig");
            rig.transform.SetParent(parent, false);
            rig.transform.position = new Vector3(0f, 0.56f, -3.95f);
            rig.transform.rotation = Quaternion.Euler(13f, 0f, 0f);
            var tilt = rig.AddComponent<CursorTiltRig>();
            tilt.ConfigureBaseEuler(new Vector3(13f, 0f, 0f));

            var chassisMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Showcase/Art/Meshes/TabletChassisMesh.asset");
            var chassisGo = new GameObject("TabletChassis");
            chassisGo.transform.SetParent(rig.transform, false);
            chassisGo.AddComponent<MeshFilter>().sharedMesh = chassisMesh;
            chassisGo.AddComponent<MeshRenderer>().sharedMaterial = chassisMat;

            var surfaceGo = new GameObject("ManipulatorSurface");
            surfaceGo.transform.SetParent(rig.transform, false);
            surfaceGo.transform.localPosition = new Vector3(0f, 0f, -0.004f);

            var doc = surfaceGo.AddComponent<UIDocument>();
            doc.panelSettings = panelSettings;
            doc.worldSpaceSizeMode = WorldSpaceSizeMode.Fixed;
            doc.worldSpaceSize = new Vector2(960f, 480f);
            doc.pivot = Pivot.Center;

            var box = surfaceGo.AddComponent<BoxCollider>();
            box.size = new Vector3(2.0f, 1.0f, 0.04f);
            box.isTrigger = true;

            var surface = surfaceGo.AddComponent<WorldSpaceUISurface>();
            surface.SetSurfaceId("manipulator");
            surface.SetInheritGlobalTheme(false);
            return surface;
        }

        private static WorldSpaceUISurface BuildStage3DPanel(
            Transform parent,
            PanelSettings panelSettings,
            Material frameMat)
        {
            var rig = new GameObject("Stage3DRig");
            rig.transform.SetParent(parent, false);
            rig.transform.position = new Vector3(0f, 2f, -3.5f);
            rig.transform.rotation = Quaternion.Euler(4f, 0f, 0f);

            var surfaceGo = new GameObject("Stage3DSurface");
            surfaceGo.transform.SetParent(rig.transform, false);
            surfaceGo.transform.localPosition = Vector3.zero;

            CreateVisualPrimitive("StageBackplate", surfaceGo.transform, PrimitiveType.Cube, new Vector3(0f, 0f, 0.03f), new Vector3(2.26f, 1.62f, 0.04f), frameMat);

            var doc = surfaceGo.AddComponent<UIDocument>();
            doc.panelSettings = panelSettings;
            doc.worldSpaceSizeMode = WorldSpaceSizeMode.Fixed;
            doc.worldSpaceSize = new Vector2(1008f, 710f);
            doc.pivot = Pivot.Center;

            var box = surfaceGo.AddComponent<BoxCollider>();
            box.size = new Vector3(2.19f, 1.54f, 0.04f);
            box.isTrigger = true;

            var surface = surfaceGo.AddComponent<WorldSpaceUISurface>();
            surface.SetSurfaceId("stage-3d");
            surface.SetInheritGlobalTheme(true);
            return surface;
        }

        private static GameObject CreateVisualPrimitive(
            string name,
            Transform parent,
            PrimitiveType type,
            Vector3 localPos,
            Vector3 localScale,
            Material mat)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        private static PanelSettings CreateOrUpdatePanelSettings(
            string path,
            PanelSettings template,
            PanelTextSettings textSettings,
            PanelRenderMode renderMode,
            float pixelsPerUnit,
            Vector2Int referenceResolution,
            RenderTexture targetTexture,
            bool clearColor,
            Color colorClearValue)
        {
            var asset = AssetDatabase.LoadAssetAtPath<PanelSettings>(path);
            if (asset == null)
            {
                asset = template != null ? UnityEngine.Object.Instantiate(template) : ScriptableObject.CreateInstance<PanelSettings>();
                asset.name = Path.GetFileNameWithoutExtension(path);
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.renderMode = renderMode;
            asset.scaleMode = targetTexture != null ? PanelScaleMode.ScaleWithScreenSize : PanelScaleMode.ConstantPixelSize;
            asset.referenceResolution = referenceResolution;
            asset.targetTexture = targetTexture;
            asset.clearColor = clearColor;
            asset.colorClearValue = colorClearValue;
            asset.clearDepthStencil = true;
            if (textSettings != null)
            {
                asset.textSettings = textSettings;
            }
            var pso = new SerializedObject(asset);
            var ppuProp = pso.FindProperty("m_PixelsPerUnit");
            if (ppuProp != null)
            {
                ppuProp.floatValue = pixelsPerUnit;
            }
            pso.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static RenderTexture CreateOrUpdateRenderTexture(string path, int width, int height)
        {
            var rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            if (rt == null)
            {
                rt = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32)
                {
                    name = Path.GetFileNameWithoutExtension(path),
                    antiAliasing = 1,
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp
                };
                AssetDatabase.CreateAsset(rt, path);
            }
            else
            {
                rt.width = width;
                rt.height = height;
                rt.antiAliasing = 1;
                EditorUtility.SetDirty(rt);
            }
            return rt;
        }

        private static Material CreateOrUpdateLitMaterial(string path, Color baseColor, float metallic, float smoothness)
        {
            var shader = Shader.Find("Universal Render Pipeline/Simple Lit")
                ?? Shader.Find("Universal Render Pipeline/Lit")
                ?? Shader.Find("Standard");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader) { name = Path.GetFileNameWithoutExtension(path) };
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
            }

            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", baseColor);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateOrUpdateUnlitTextureMaterial(string path, Texture texture)
        {
            var shader = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Texture");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader) { name = Path.GetFileNameWithoutExtension(path) };
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
            }

            if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", texture);
            mat.mainTexture = texture;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void RegisterAddressablesEntries()
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null)
            {
                throw new InvalidOperationException("AddressableAssetSettings not found.");
            }

            var uiGroup = settings.FindGroup(UiGroupName);
            if (uiGroup == null)
            {
                throw new InvalidOperationException($"Addressables group '{UiGroupName}' not found.");
            }

            RegisterEntry(settings, uiGroup, "Assets/Showcase/UI/Views/ManipulatorView.uxml", "ManipulatorView");
            RegisterEntry(settings, uiGroup, "Assets/Showcase/UI/Views/RetroCraneHudView.uxml", "RetroCraneHudView");
            RegisterEntry(settings, uiGroup, "Assets/Showcase/UI/Views/SimulationsListView.uxml", "SimulationsListView");

            var scenesGroup = settings.FindGroup(ScenesGroupName);
            if (scenesGroup == null)
            {
                scenesGroup = settings.CreateGroup(ScenesGroupName, false, false, true, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
            }
            var schema = scenesGroup.GetSchema<BundledAssetGroupSchema>() ?? scenesGroup.AddSchema<BundledAssetGroupSchema>();
            schema.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackTogether;
            schema.IncludeInBuild = true;
            EditorUtility.SetDirty(schema);

            RegisterEntry(settings, scenesGroup, ScenePath, ShowcaseDataKeys.RetroCraneScene);
            EditorUtility.SetDirty(settings);
        }

        private static void RegisterEntry(AddressableAssetSettings settings, AddressableAssetGroup group, string assetPath, string address)
        {
            var guid = AssetDatabase.AssetPathToGUID(assetPath);
            if (string.IsNullOrEmpty(guid))
            {
                throw new InvalidOperationException($"Asset not found at '{assetPath}'.");
            }

            var entry = settings.CreateOrMoveEntry(guid, group, false, false);
            entry.address = address;
            EditorUtility.SetDirty(entry.parentGroup);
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
