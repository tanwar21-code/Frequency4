using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Frequency4;

namespace Frequency4.Editor
{
    public static class RelayPost9SceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/RelayPost9_Main.unity";
        private const string MaterialsFolder = "Assets/Materials";

        public static void BuildScene()
        {
            EnsureFolder("Assets/Scenes");
            EnsureFolder(MaterialsFolder);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Materials
            Material wallMat = CreateLitMaterial("Mat_DarkMetal_Wall", new Color(0.11f, 0.14f, 0.17f), 0.75f, 0.35f);
            Material deskMat = CreateLitMaterial("Mat_DarkMetal_Desk", new Color(0.08f, 0.10f, 0.13f), 0.85f, 0.45f);
            Material trimMat = CreateLitMaterial("Mat_DarkMetal_Trim", new Color(0.16f, 0.19f, 0.23f), 0.80f, 0.40f);
            Material sonarMat = CreateLitMaterial("Mat_Screen_Sonar", new Color(0.02f, 0.12f, 0.16f), 0.1f, 0.85f, new Color(0.04f, 0.42f, 0.48f));
            Material radioMat = CreateLitMaterial("Mat_Screen_Radio", new Color(0.05f, 0.10f, 0.08f), 0.1f, 0.80f, new Color(0.14f, 0.38f, 0.24f));
            Material blackBoxMat = CreateLitMaterial("Mat_Screen_BlackBox", new Color(0.12f, 0.08f, 0.04f), 0.1f, 0.80f, new Color(0.45f, 0.24f, 0.06f));
            Material switchRedMat = CreateLitMaterial("Mat_Switch_Red", new Color(0.55f, 0.10f, 0.10f), 0.4f, 0.5f, new Color(0.28f, 0.03f, 0.03f));
            Material switchCyanMat = CreateLitMaterial("Mat_Switch_Cyan", new Color(0.08f, 0.48f, 0.56f), 0.4f, 0.5f, new Color(0.04f, 0.24f, 0.28f));
            Material switchNeutralMat = CreateLitMaterial("Mat_Switch_Neutral", new Color(0.42f, 0.45f, 0.48f), 0.8f, 0.55f);
            Material abyssMat = CreateLitMaterial("Mat_Abyss_Exterior", new Color(0.005f, 0.02f, 0.04f), 0.0f, 0.1f, new Color(0.01f, 0.09f, 0.14f));
            Material lampBulbMat = CreateLitMaterial("Mat_Lamp_Bulb", new Color(1.0f, 0.72f, 0.36f), 0.0f, 0.2f, new Color(1.0f, 0.62f, 0.22f) * 1.4f);

            // Lighting & Atmosphere (dim cool-blue ambient)
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.05f, 0.11f, 0.19f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.01f, 0.03f, 0.06f);
            RenderSettings.fogDensity = 0.06f;

            // Player Camera (seated at height 1.2m)
            GameObject playerRoot = new GameObject("Player_Seated");
            playerRoot.transform.position = Vector3.zero;

            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            camObj.transform.SetParent(playerRoot.transform, false);
            camObj.transform.localPosition = new Vector3(0f, 1.2f, 0f);
            camObj.transform.localRotation = Quaternion.identity;

            Camera cam = camObj.AddComponent<Camera>();
            cam.fieldOfView = 65f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 40f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.01f, 0.02f, 0.04f);
            camObj.AddComponent<AudioListener>();
            camObj.AddComponent<PlayerLookAndInteract>();

            // Chair placeholder under player
            CreateBox("Chair_Seat", playerRoot.transform, new Vector3(0f, 0.45f, -0.05f), Vector3.zero, new Vector3(0.5f, 0.08f, 0.5f), trimMat);
            CreateCylinder("Chair_Pedestal", playerRoot.transform, new Vector3(0f, 0.22f, -0.05f), Vector3.zero, new Vector3(0.12f, 0.22f, 0.12f), deskMat);

            // Room Shell (cramped 3.8m x 2.5m x 3.4m)
            GameObject roomRoot = new GameObject("ControlRoom_Shell");
            BuildRoomShell(roomRoot.transform, wallMat, trimMat, abyssMat);

            // 1. Curved Wrap-Around Desk
            GameObject deskRoot = new GameObject("Curved_WrapAround_Desk");
            BuildCurvedDesk(deskRoot.transform, deskMat, trimMat);

            // 2. Five Clearly Labeled Stations (within 180-degree view)
            GameObject stationsRoot = new GameObject("Stations");

            // Station 1: Center Console (Sonar Monitor) at 0 deg
            BuildCenterSonarConsole(stationsRoot.transform, deskMat, trimMat, sonarMat, switchCyanMat);

            // Station 2: Left Console (Radio Tuner + Frequency4Switch) at -46 deg
            BuildLeftRadioConsole(stationsRoot.transform, deskMat, trimMat, radioMat, switchCyanMat, switchNeutralMat);

            // Station 3: Right Console (Black-Box Terminal) at +46 deg
            BuildRightBlackBoxConsole(stationsRoot.transform, deskMat, trimMat, blackBoxMat);

            // Station 4: Right Wall Panel (O2 Scrubber + 3 switches) at +80 deg
            BuildRightWallScrubberPanel(stationsRoot.transform, deskMat, trimMat, switchNeutralMat, switchCyanMat);

            // Station 5: Left/Front Bulkhead (Viewport window + abyss box + ThermalPurgeSwitch + CycleAirlockSwitch)
            BuildBulkheadViewportStation(stationsRoot.transform, deskMat, trimMat, abyssMat, switchRedMat, switchCyanMat);

            // 3. Soft Amber Desk Lamp
            BuildAmberDeskLamp(deskRoot.transform, trimMat, lampBulbMat);

            // Save Scene
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[RelayPost9SceneBuilder] Built and saved {ScenePath}");
        }

        private static void BuildRoomShell(Transform parent, Material wallMat, Material trimMat, Material abyssMat)
        {
            // Floor & Ceiling
            CreateBox("Floor", parent, new Vector3(0f, -0.05f, 0.3f), Vector3.zero, new Vector3(4.0f, 0.1f, 3.6f), wallMat);
            CreateBox("Ceiling", parent, new Vector3(0f, 2.55f, 0.3f), Vector3.zero, new Vector3(4.0f, 0.1f, 3.6f), wallMat);

            // Back & Right & Left Walls
            CreateBox("Wall_Back", parent, new Vector3(0f, 1.25f, -1.45f), Vector3.zero, new Vector3(4.0f, 2.6f, 0.1f), wallMat);
            CreateBox("Wall_Right", parent, new Vector3(1.95f, 1.25f, 0.3f), Vector3.zero, new Vector3(0.1f, 2.6f, 3.6f), wallMat);
            CreateBox("Wall_Left", parent, new Vector3(-1.95f, 1.25f, 0.3f), Vector3.zero, new Vector3(0.1f, 2.6f, 3.6f), wallMat);

            // Front Wall segmented around the Left/Front Viewport opening (centered at X = -0.95, Y = 1.48, size 0.7 x 0.5)
            // Viewport opening spans X: [-1.30, -0.60], Y: [1.23, 1.73]
            CreateBox("Wall_Front_Right", parent, new Vector3(0.70f, 1.25f, 2.0f), Vector3.zero, new Vector3(2.60f, 2.6f, 0.12f), wallMat);
            CreateBox("Wall_Front_LeftStrip", parent, new Vector3(-1.65f, 1.25f, 2.0f), Vector3.zero, new Vector3(0.70f, 2.6f, 0.12f), wallMat);
            CreateBox("Wall_Front_BelowViewport", parent, new Vector3(-0.95f, 0.615f, 2.0f), Vector3.zero, new Vector3(0.70f, 1.23f, 0.12f), wallMat);
            CreateBox("Wall_Front_AboveViewport", parent, new Vector3(-0.95f, 2.14f, 2.0f), Vector3.zero, new Vector3(0.70f, 0.82f, 0.12f), wallMat);

            // Cramped structural ribs & overhead pipes
            for (int i = -1; i <= 1; i++)
            {
                float z = i * 1.0f + 0.3f;
                CreateBox($"Ceiling_Beam_{i + 1}", parent, new Vector3(0f, 2.42f, z), Vector3.zero, new Vector3(3.8f, 0.14f, 0.14f), trimMat);
            }
            CreateCylinder("Overhead_Pipe_L", parent, new Vector3(-1.55f, 2.28f, 0.3f), new Vector3(90f, 0f, 0f), new Vector3(0.08f, 1.75f, 0.08f), trimMat);
            CreateCylinder("Overhead_Pipe_R", parent, new Vector3(1.55f, 2.28f, 0.3f), new Vector3(90f, 0f, 0f), new Vector3(0.08f, 1.75f, 0.08f), trimMat);
        }

        private static void BuildCurvedDesk(Transform parent, Material deskMat, Material trimMat)
        {
            const int segments = 9;
            const float radius = 1.12f;
            const float startAngle = -76f;
            const float endAngle = 76f;

            for (int i = 0; i < segments; i++)
            {
                float t = i / (float)(segments - 1);
                float angleDeg = Mathf.Lerp(startAngle, endAngle, t);
                float rad = angleDeg * Mathf.Deg2Rad;

                Vector3 dir = new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad));
                Vector3 pos = dir * radius + new Vector3(0f, 0.72f, 0f);
                Quaternion rot = Quaternion.Euler(0f, angleDeg, 0f);

                // Desk top segment
                GameObject seg = CreateBox($"Desk_Top_{i}", parent, pos, rot.eulerAngles, new Vector3(0.38f, 0.07f, 0.56f), deskMat);
                // Under-desk support panel
                Vector3 basePos = dir * (radius + 0.14f) + new Vector3(0f, 0.35f, 0f);
                CreateBox($"Desk_Base_{i}", seg.transform.parent, basePos, rot.eulerAngles, new Vector3(0.36f, 0.68f, 0.12f), trimMat);
            }
        }

        private static void BuildCenterSonarConsole(Transform parent, Material deskMat, Material trimMat, Material sonarMat, Material cyanMat)
        {
            GameObject root = new GameObject("Station_CenterConsole_SonarMonitor");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(0f, 0.755f, 1.12f);
            root.transform.rotation = Quaternion.identity;

            CreateBox("Sonar_Stand", root.transform, new Vector3(0f, 0.08f, 0.05f), Vector3.zero, new Vector3(0.45f, 0.16f, 0.25f), trimMat);
            CreateBox("Sonar_Housing", root.transform, new Vector3(0f, 0.30f, 0.08f), new Vector3(-14f, 0f, 0f), new Vector3(0.62f, 0.42f, 0.12f), deskMat);
            CreateBox("Sonar_Screen", root.transform, new Vector3(0f, 0.31f, 0.015f), new Vector3(-14f, 0f, 0f), new Vector3(0.54f, 0.32f, 0.02f), sonarMat);

            // 4 decorative bulkhead override button caps on lower bezel
            for (int i = 0; i < 4; i++)
            {
                float x = -0.18f + i * 0.12f;
                CreateBox($"Bulkhead_Btn_{i + 1}", root.transform, new Vector3(x, 0.08f, -0.09f), new Vector3(20f, 0f, 0f), new Vector3(0.06f, 0.03f, 0.05f), cyanMat);
            }

            CreateWorldLabel(root.transform, "Label_CenterConsole", "CENTER CONSOLE\nSONAR MONITOR", new Vector3(0f, 0.58f, 0.02f), Vector3.zero);
        }

        private static void BuildLeftRadioConsole(Transform parent, Material deskMat, Material trimMat, Material radioMat, Material cyanMat, Material neutralMat)
        {
            GameObject root = new GameObject("Station_LeftConsole_RadioTuner");
            root.transform.SetParent(parent, false);
            float angle = -46f;
            float rad = angle * Mathf.Deg2Rad;
            root.transform.position = new Vector3(Mathf.Sin(rad) * 1.12f, 0.755f, Mathf.Cos(rad) * 1.12f);
            root.transform.rotation = Quaternion.Euler(0f, angle, 0f);

            CreateBox("Radio_Housing", root.transform, new Vector3(0f, 0.16f, 0.04f), new Vector3(-18f, 0f, 0f), new Vector3(0.52f, 0.30f, 0.24f), trimMat);
            CreateBox("Radio_WaveformScreen", root.transform, new Vector3(-0.06f, 0.20f, -0.08f), new Vector3(-18f, 0f, 0f), new Vector3(0.30f, 0.15f, 0.02f), radioMat);
            CreateCylinder("Radio_TuningDial", root.transform, new Vector3(0.16f, 0.20f, -0.09f), new Vector3(72f, 0f, 0f), new Vector3(0.07f, 0.03f, 0.07f), neutralMat);

            // Clickable Frequency 4 Switch
            CreateClickableSwitch(
                root.transform,
                "Frequency4Switch",
                new Vector3(0.16f, 0.09f, -0.10f),
                new Vector3(-18f, 0f, 0f),
                cyanMat,
                deskMat
            );

            CreateWorldLabel(root.transform, "Label_Frequency4", "FREQ 4", new Vector3(0.16f, 0.03f, -0.14f), new Vector3(25f, 0f, 0f), 0.0012f);
            CreateWorldLabel(root.transform, "Label_LeftConsole", "LEFT CONSOLE\nRADIO TUNER", new Vector3(0f, 0.39f, -0.02f), Vector3.zero);
        }

        private static void BuildRightBlackBoxConsole(Transform parent, Material deskMat, Material trimMat, Material blackBoxMat)
        {
            GameObject root = new GameObject("Station_RightConsole_BlackBoxTerminal");
            root.transform.SetParent(parent, false);
            float angle = 46f;
            float rad = angle * Mathf.Deg2Rad;
            root.transform.position = new Vector3(Mathf.Sin(rad) * 1.12f, 0.755f, Mathf.Cos(rad) * 1.12f);
            root.transform.rotation = Quaternion.Euler(0f, angle, 0f);

            CreateBox("BlackBox_Housing", root.transform, new Vector3(0f, 0.20f, 0.05f), new Vector3(-15f, 0f, 0f), new Vector3(0.50f, 0.36f, 0.20f), trimMat);
            CreateBox("BlackBox_Screen", root.transform, new Vector3(0f, 0.22f, -0.05f), new Vector3(-15f, 0f, 0f), new Vector3(0.40f, 0.24f, 0.02f), blackBoxMat);
            CreateBox("BlackBox_Deck", root.transform, new Vector3(0f, 0.03f, -0.10f), Vector3.zero, new Vector3(0.44f, 0.05f, 0.16f), deskMat);

            CreateWorldLabel(root.transform, "Label_RightConsole", "RIGHT CONSOLE\nBLACK-BOX TERMINAL", new Vector3(0f, 0.45f, -0.02f), Vector3.zero);
        }

        private static void BuildRightWallScrubberPanel(Transform parent, Material deskMat, Material trimMat, Material neutralMat, Material cyanMat)
        {
            GameObject root = new GameObject("Station_RightWallPanel_O2Scrubber");
            root.transform.SetParent(parent, false);
            // Mounted on the right wall at +80 deg from player forward, easily visible in 180-deg seated view
            root.transform.position = new Vector3(1.86f, 1.22f, 0.22f);
            root.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

            CreateBox("Scrubber_BreakerBox", root.transform, new Vector3(0f, 0f, 0f), Vector3.zero, new Vector3(0.76f, 0.56f, 0.10f), trimMat);
            CreateCylinder("Scrubber_O2Gauge", root.transform, new Vector3(-0.22f, 0.12f, -0.06f), new Vector3(90f, 0f, 0f), new Vector3(0.16f, 0.03f, 0.16f), cyanMat);

            // 3 clickable bypass switches
            for (int i = 0; i < 3; i++)
            {
                float x = -0.02f + i * 0.14f;
                CreateClickableSwitch(
                    root.transform,
                    $"O2ScrubberSwitch_{i + 1}",
                    new Vector3(x, -0.06f, -0.06f),
                    Vector3.zero,
                    neutralMat,
                    deskMat
                );
            }

            CreateWorldLabel(root.transform, "Label_RightWallPanel", "RIGHT WALL PANEL\nO2 SCRUBBER", new Vector3(0f, 0.36f, -0.06f), Vector3.zero);
        }

        private static void BuildBulkheadViewportStation(Transform parent, Material deskMat, Material trimMat, Material abyssMat, Material redMat, Material cyanMat)
        {
            GameObject root = new GameObject("Station_LeftFrontBulkhead_Viewport");
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector3(-0.95f, 1.48f, 1.94f);
            root.transform.rotation = Quaternion.identity;

            // Porthole frame around the front-wall opening
            CreateBox("Viewport_Frame_Top", root.transform, new Vector3(0f, 0.27f, 0f), Vector3.zero, new Vector3(0.80f, 0.08f, 0.18f), trimMat);
            CreateBox("Viewport_Frame_Bottom", root.transform, new Vector3(0f, -0.27f, 0f), Vector3.zero, new Vector3(0.80f, 0.08f, 0.18f), trimMat);
            CreateBox("Viewport_Frame_Left", root.transform, new Vector3(-0.36f, 0f, 0f), Vector3.zero, new Vector3(0.08f, 0.46f, 0.18f), trimMat);
            CreateBox("Viewport_Frame_Right", root.transform, new Vector3(0.36f, 0f, 0f), Vector3.zero, new Vector3(0.08f, 0.46f, 0.18f), trimMat);

            // Dark Abyss Box outside the viewport window (hollow dark chamber with glowing abyss backdrop)
            GameObject abyssBox = new GameObject("DarkAbyss_ExteriorBox");
            abyssBox.transform.SetParent(root.transform, false);
            abyssBox.transform.localPosition = new Vector3(0f, 0f, 1.1f);
            CreateBox("Abyss_Back", abyssBox.transform, new Vector3(0f, 0f, 1.0f), Vector3.zero, new Vector3(2.4f, 2.0f, 0.1f), abyssMat);
            CreateBox("Abyss_Top", abyssBox.transform, new Vector3(0f, 0.95f, 0f), Vector3.zero, new Vector3(2.4f, 0.1f, 2.0f), abyssMat);
            CreateBox("Abyss_Bottom", abyssBox.transform, new Vector3(0f, -0.95f, 0f), Vector3.zero, new Vector3(2.4f, 0.1f, 2.0f), abyssMat);
            CreateBox("Abyss_Left", abyssBox.transform, new Vector3(-1.15f, 0f, 0f), Vector3.zero, new Vector3(0.1f, 2.0f, 2.0f), abyssMat);
            CreateBox("Abyss_Right", abyssBox.transform, new Vector3(1.15f, 0f, 0f), Vector3.zero, new Vector3(0.1f, 2.0f, 2.0f), abyssMat);

            // Two clickable bulkhead switches flanking the viewport
            CreateClickableSwitch(
                root.transform,
                "ThermalPurgeSwitch",
                new Vector3(-0.54f, -0.08f, -0.04f),
                Vector3.zero,
                redMat,
                deskMat
            );
            CreateWorldLabel(root.transform, "Label_ThermalPurge", "THERMAL PURGE", new Vector3(-0.54f, -0.22f, -0.06f), Vector3.zero, 0.0012f);

            CreateClickableSwitch(
                root.transform,
                "CycleAirlockSwitch",
                new Vector3(0.54f, -0.08f, -0.04f),
                Vector3.zero,
                cyanMat,
                deskMat
            );
            CreateWorldLabel(root.transform, "Label_CycleAirlock", "CYCLE AIRLOCK", new Vector3(0.54f, -0.22f, -0.06f), Vector3.zero, 0.0012f);

            CreateWorldLabel(root.transform, "Label_BulkheadViewport", "LEFT/FRONT BULKHEAD\nVIEWPORT & AIRLOCK", new Vector3(0f, 0.42f, -0.06f), Vector3.zero);
        }

        private static void BuildAmberDeskLamp(Transform parent, Material trimMat, Material bulbMat)
        {
            GameObject lampRoot = new GameObject("DeskLamp_SoftAmber");
            lampRoot.transform.SetParent(parent, false);
            lampRoot.transform.position = new Vector3(0.42f, 0.755f, 0.98f);
            lampRoot.transform.rotation = Quaternion.Euler(0f, 20f, 0f);

            CreateCylinder("Lamp_Base", lampRoot.transform, new Vector3(0f, 0.015f, 0f), Vector3.zero, new Vector3(0.14f, 0.015f, 0.14f), trimMat);
            CreateCylinder("Lamp_Stem", lampRoot.transform, new Vector3(0f, 0.14f, 0.02f), new Vector3(-12f, 0f, 0f), new Vector3(0.022f, 0.14f, 0.022f), trimMat);
            CreateCylinder("Lamp_Shade", lampRoot.transform, new Vector3(0f, 0.27f, -0.03f), new Vector3(28f, 0f, 0f), new Vector3(0.13f, 0.05f, 0.13f), trimMat);
            CreateCylinder("Lamp_Bulb", lampRoot.transform, new Vector3(0f, 0.24f, -0.04f), new Vector3(28f, 0f, 0f), new Vector3(0.06f, 0.02f, 0.06f), bulbMat);

            GameObject lightObj = new GameObject("AmberDeskLight");
            lightObj.transform.SetParent(lampRoot.transform, false);
            lightObj.transform.localPosition = new Vector3(0f, 0.22f, -0.05f);
            lightObj.transform.localRotation = Quaternion.Euler(65f, 0f, 0f);

            Light spot = lightObj.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.color = new Color(1.0f, 0.68f, 0.32f);
            spot.intensity = 2.6f;
            spot.range = 4.0f;
            spot.spotAngle = 105f;
            spot.innerSpotAngle = 45f;
            spot.shadows = LightShadows.Soft;
        }

        private static GameObject CreateClickableSwitch(
            Transform parent,
            string switchName,
            Vector3 localPos,
            Vector3 localEuler,
            Material leverMat,
            Material baseMat)
        {
            GameObject switchObj = new GameObject(switchName);
            switchObj.transform.SetParent(parent, false);
            switchObj.transform.localPosition = localPos;
            switchObj.transform.localRotation = Quaternion.Euler(localEuler);

            BoxCollider col = switchObj.AddComponent<BoxCollider>();
            col.size = new Vector3(0.10f, 0.14f, 0.10f);
            col.center = new Vector3(0f, 0f, -0.02f);

            CreateBox("Switch_Base", switchObj.transform, Vector3.zero, Vector3.zero, new Vector3(0.08f, 0.11f, 0.04f), baseMat);

            GameObject pivot = new GameObject("LeverPivot");
            pivot.transform.SetParent(switchObj.transform, false);
            pivot.transform.localPosition = new Vector3(0f, 0f, -0.02f);

            CreateBox("Switch_Lever", pivot.transform, new Vector3(0f, 0.025f, -0.03f), Vector3.zero, new Vector3(0.035f, 0.07f, 0.04f), leverMat);

            PlaceholderSwitch ps = switchObj.AddComponent<PlaceholderSwitch>();
            SerializedObject so = new SerializedObject(ps);
            so.FindProperty("switchName").stringValue = switchName;
            so.FindProperty("leverPivot").objectReferenceValue = pivot.transform;
            so.ApplyModifiedPropertiesWithoutUndo();

            return switchObj;
        }

        private static void CreateWorldLabel(Transform parent, string name, string text, Vector3 localPos, Vector3 localEuler, float scale = 0.0018f)
        {
            GameObject canvasObj = new GameObject(name);
            canvasObj.transform.SetParent(parent, false);
            canvasObj.transform.localPosition = localPos;
            canvasObj.transform.localRotation = Quaternion.Euler(localEuler);
            canvasObj.transform.localScale = Vector3.one * scale;

            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;

            RectTransform rect = canvasObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(420f, 120f);

            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(canvasObj.transform, false);
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            Text uiText = textObj.AddComponent<Text>();
            uiText.text = text;
            uiText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            uiText.fontSize = 28;
            uiText.fontStyle = FontStyle.Bold;
            uiText.alignment = TextAnchor.MiddleCenter;
            uiText.color = new Color(0.75f, 0.90f, 0.96f, 0.95f);
            uiText.horizontalOverflow = HorizontalWrapMode.Overflow;
            uiText.verticalOverflow = VerticalWrapMode.Overflow;
        }

        private static GameObject CreateBox(string name, Transform parent, Vector3 localPos, Vector3 localEuler, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(localEuler);
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static GameObject CreateCylinder(string name, Transform parent, Vector3 localPos, Vector3 localEuler, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(localEuler);
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        private static Material CreateLitMaterial(string name, Color baseColor, float metallic, float smoothness, Color? emission = null)
        {
            string path = $"{MaterialsFolder}/{name}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader litShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");

            if (mat == null)
            {
                mat = new Material(litShader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = litShader;
            }

            mat.SetColor("_BaseColor", baseColor);
            mat.SetColor("_Color", baseColor);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);

            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emission.Value);
            }
            else
            {
                mat.DisableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.black);
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
            {
                return;
            }

            string parent = Path.GetDirectoryName(folderPath)?.Replace("\\", "/");
            string folderName = Path.GetFileName(folderPath);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}
