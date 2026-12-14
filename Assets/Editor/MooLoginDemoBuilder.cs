#if UNITY_EDITOR
using System.IO;
using TMPro;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

namespace MooVERSE.Editor
{
    /// <summary>
    /// Generates a playable Login → Splash → Rec Center OpenXR demo scene from code.
    /// Menu: mooVERSE → Generate Login + Rec Center Demo
    /// </summary>
    public static class MooLoginDemoBuilder
    {
        const string ScenePath = "Assets/Scenes/mooVERSE_LoginDemo.unity";

        [MenuItem("mooVERSE/Generate Login + Rec Center Demo")]
        public static void Generate()
        {
            EnsureFolders();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Lighting
            var lightGo = new GameObject("Lobby Lighting");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.color = new Color(1f, 0.98f, 0.94f);
            lightGo.transform.rotation = Quaternion.Euler(48f, -28f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.47f, 0.52f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.12f, 0.13f, 0.15f);
            RenderSettings.fogStartDistance = 18f;
            RenderSettings.fogEndDistance = 42f;

            // XR Origin (basic; user should finish controller binding in XR Plug-in Management)
            var rig = new GameObject("XR Origin");
            rig.transform.position = new Vector3(0f, 0f, -5f);
            var origin = rig.AddComponent<XROrigin>();
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(rig.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.65f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.05f;
            camGo.AddComponent<AudioListener>();
            origin.Camera = cam;

            var cc = rig.AddComponent<CharacterController>();
            cc.height = 1.7f;
            cc.radius = 0.25f;
            cc.center = new Vector3(0f, 0.85f, 0f);
            rig.AddComponent<MooWalkRig>();

            // Try to add XRI locomotion if types exist in this package version
            TryAddLocomotion(rig);

            // World geometry
            var lobby = new GameObject("Rec Center");
            Cube("Floor", new Vector3(0f, -0.15f, 4f), new Vector3(28f, 0.3f, 28f), new Color(0.28f, 0.24f, 0.22f), lobby.transform);
            Cube("Back Wall", new Vector3(0f, 4f, 17.8f), new Vector3(28f, 8f, 0.35f), new Color(0.13f, 0.14f, 0.17f), lobby.transform);
            Cube("Left Wall", new Vector3(-13.8f, 4f, 4f), new Vector3(0.35f, 8f, 28f), new Color(0.13f, 0.14f, 0.17f), lobby.transform);
            Cube("Right Wall", new Vector3(13.8f, 4f, 4f), new Vector3(0.35f, 8f, 28f), new Color(0.13f, 0.14f, 0.17f), lobby.transform);
            Cube("Upper Balcony", new Vector3(0f, 4.1f, 3f), new Vector3(20f, 0.35f, 10f), new Color(0.2f, 0.21f, 0.24f), lobby.transform);
            Cube("Balcony Rail", new Vector3(0f, 4.6f, -1.9f), new Vector3(20f, 0.9f, 0.2f), new Color(0.38f, 0.4f, 0.43f), lobby.transform);

            for (int i = 0; i < 6; i++)
            {
                float x = -10f + i * 4f;
                Cube("Pillar", new Vector3(x, 2f, 4f), new Vector3(0.4f, 4f, 0.4f), new Color(0.85f, 0.86f, 0.88f), lobby.transform);
                Cube("Mint Accent", new Vector3(x, 3.15f, 3.78f), new Vector3(0.42f, 0.12f, 0.08f), new Color(0.35f, 0.85f, 0.7f), lobby.transform);
            }

            // Lounge furniture
            Cube("Reception Desk", new Vector3(0f, 0.55f, 14.5f), new Vector3(6f, 1.1f, 1.4f), new Color(0.22f, 0.18f, 0.16f), lobby.transform);
            Cube("Couch", new Vector3(-6.5f, 0.35f, 8f), new Vector3(3.2f, 0.7f, 1.2f), new Color(0.25f, 0.28f, 0.4f), lobby.transform);
            Cube("Couch Back", new Vector3(-6.5f, 0.85f, 8.55f), new Vector3(3.2f, 0.9f, 0.25f), new Color(0.22f, 0.24f, 0.35f), lobby.transform);
            Cube("Pool Table", new Vector3(6f, 0.8f, 9f), new Vector3(2.4f, 0.12f, 4.2f), new Color(0.12f, 0.45f, 0.22f), lobby.transform);
            Cube("Pool Rails", new Vector3(6f, 0.68f, 9f), new Vector3(2.55f, 0.25f, 4.35f), new Color(0.25f, 0.14f, 0.08f), lobby.transform);
            Cube("Arcade", new Vector3(9.5f, 1f, 13f), new Vector3(1f, 2f, 0.9f), new Color(0.1f, 0.1f, 0.12f), lobby.transform);
            Cube("Vending", new Vector3(-9.5f, 1.05f, 13f), new Vector3(1f, 2.1f, 0.8f), new Color(0.15f, 0.12f, 0.12f), lobby.transform);

            // Neon-ish point lights
            PointLight(new Vector3(-6f, 3.2f, 8f), new Color(0.4f, 0.7f, 1f), 1.4f, 10f);
            PointLight(new Vector3(6f, 3.2f, 9f), new Color(0.4f, 1f, 0.6f), 1.2f, 10f);
            PointLight(new Vector3(9.5f, 2.4f, 13f), new Color(0.3f, 0.85f, 1f), 1.6f, 8f);
            PointLight(new Vector3(-9.5f, 2.4f, 13f), new Color(1f, 0.3f, 0.35f), 1.4f, 8f);

            Text3D("mooVERSE REC CENTER", new Vector3(0f, 6.2f, 17.4f), 1.1f, new Color(0.92f, 0.94f, 0.98f), lobby.transform);
            Text3D("HANG OUT  ·  PLAY  ·  CHILL", new Vector3(0f, 5.35f, 17.4f), 0.55f, new Color(0.55f, 0.9f, 0.75f), lobby.transform);

            lobby.SetActive(false); // revealed after login flow

            // ----- UI: Login -----
            var loginRoot = new GameObject("Login Root");
            var loginCanvas = MakeScreenCanvas("Login Canvas", loginRoot.transform);
            var loginGroup = loginCanvas.gameObject.AddComponent<CanvasGroup>();

            var panel = Panel("Panel", loginCanvas.transform, Vector2.zero, new Vector2(520, 420), new Color(0.07f, 0.075f, 0.09f, 0.96f));
            Label("mooVERSE", panel.transform, new Vector2(0, 150), new Vector2(480, 48), 36, Color.white);
            Label("DEMO LOGIN — not a real account", panel.transform, new Vector2(0, 112), new Vector2(480, 28), 16, new Color(0.65f, 0.7f, 0.75f));
            var user = InputField("Username", panel.transform, new Vector2(0, 40), new Vector2(400, 48), false);
            var pass = InputField("Password", panel.transform, new Vector2(0, -24), new Vector2(400, 48), true);
            var error = Label("", panel.transform, new Vector2(0, -72), new Vector2(400, 24), 14, new Color(1f, 0.45f, 0.45f));
            var joinBtn = Button("JOIN", panel.transform, new Vector2(0, -130), new Vector2(220, 52), new Color(0.25f, 0.85f, 0.65f), Color.black);
            user.onSubmit.AddListener(_ => joinBtn.onClick.Invoke());
            pass.onSubmit.AddListener(_ => joinBtn.onClick.Invoke());

            // ----- UI: Splash -----
            var splashRoot = new GameObject("Splash Root");
            splashRoot.SetActive(false);
            var splashCanvas = MakeScreenCanvas("Splash Canvas", splashRoot.transform);
            var splashGroup = splashCanvas.gameObject.AddComponent<CanvasGroup>();
            splashGroup.alpha = 0f;
            Label("mooVERSE", splashCanvas.transform, Vector2.zero, new Vector2(800, 80), 64, Color.white);
            Label("FIND YOUR VERSE", splashCanvas.transform, new Vector2(0, -60), new Vector2(800, 40), 22, new Color(0.7f, 0.75f, 0.8f));

            // Wire flow
            var flowGo = new GameObject("Login Flow");
            var flow = flowGo.AddComponent<MooLoginFlow>();
            flow.loginRoot = loginRoot;
            flow.splashRoot = splashRoot;
            flow.recCenterRoot = lobby;
            flow.usernameField = user;
            flow.passwordField = pass;
            flow.errorLabel = error;
            flow.loginGroup = loginGroup;
            flow.splashGroup = splashGroup;
            joinBtn.onClick.AddListener(flow.Join);

            // Save scene
            Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog(
                "mooVERSE",
                "Demo scene generated at:\n" + ScenePath +
                "\n\nNext:\n1) XR Plug-in Management → OpenXR → enable Meta Quest\n2) Build Settings → Android, IL2CPP, ARM64\n3) Build And Run",
                "OK");
        }

        static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");
            if (!AssetDatabase.IsValidFolder("Assets/Scripts"))
                AssetDatabase.CreateFolder("Assets", "Scripts");
        }

        static void TryAddLocomotion(GameObject rig)
        {
            // XRI APIs differ slightly across versions; keep generation resilient.
            try
            {
                var locoType = System.Type.GetType("UnityEngine.XR.Interaction.Toolkit.LocomotionSystem, Unity.XR.Interaction.Toolkit");
                if (locoType != null)
                {
                    var loco = rig.AddComponent(locoType);
                    var moveType = System.Type.GetType("UnityEngine.XR.Interaction.Toolkit.ContinuousMoveProviderBase, Unity.XR.Interaction.Toolkit")
                                   ?? System.Type.GetType("UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement.ContinuousMoveProvider, Unity.XR.Interaction.Toolkit");
                    var turnType = System.Type.GetType("UnityEngine.XR.Interaction.Toolkit.ContinuousTurnProviderBase, Unity.XR.Interaction.Toolkit")
                                   ?? System.Type.GetType("UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning.ContinuousTurnProvider, Unity.XR.Interaction.Toolkit");
                    // Prefer concrete DynamicMoveProvider / ActionBased providers if present in project
                    // User will wire input actions in the Inspector for Quest controllers.
                }
            }
            catch
            {
                // Non-fatal: Editor keyboard walk still works via MooWalkRig
            }
        }

        static GameObject Cube(string name, Vector3 pos, Vector3 scale, Color color, Transform parent)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, true);
            go.transform.position = pos;
            go.transform.localScale = scale;
            var r = go.GetComponent<Renderer>();
            if (r)
            {
                r.sharedMaterial = new Material(Shader.Find("Standard") ?? Shader.Find("Universal Render Pipeline/Lit") ?? r.sharedMaterial.shader);
                r.sharedMaterial.color = color;
            }
            return go;
        }

        static void PointLight(Vector3 pos, Color color, float intensity, float range)
        {
            var go = new GameObject("Point Light");
            go.transform.position = pos;
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;
        }

        static TextMeshPro Text3D(string value, Vector3 pos, float size, Color color, Transform parent)
        {
            var go = new GameObject(value);
            go.transform.SetParent(parent, true);
            go.transform.position = pos;
            var t = go.AddComponent<TextMeshPro>();
            t.text = value;
            t.fontSize = 8f * size;
            t.alignment = TextAlignmentOptions.Center;
            t.color = color;
            t.rectTransform.sizeDelta = new Vector2(16f, 2f);
            return t;
        }

        static Canvas MakeScreenCanvas(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            return canvas;
        }

        static GameObject Panel(string name, Transform parent, Vector2 pos, Vector2 size, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = color;
            return go;
        }

        static TextMeshProUGUI Label(string value, Transform parent, Vector2 pos, Vector2 size, float fontSize, Color color)
        {
            var go = new GameObject(string.IsNullOrEmpty(value) ? "Label" : value, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text = value;
            t.fontSize = fontSize;
            t.color = color;
            t.alignment = TextAlignmentOptions.Center;
            return t;
        }

        static TMP_InputField InputField(string hint, Transform parent, Vector2 pos, Vector2 size, bool password)
        {
            var root = Panel(hint, parent, pos, size, new Color(0.14f, 0.15f, 0.17f, 1f));
            var textGo = new GameObject("Text", typeof(RectTransform));
            textGo.transform.SetParent(root.transform, false);
            var tr = textGo.GetComponent<RectTransform>();
            tr.anchorMin = Vector2.zero;
            tr.anchorMax = Vector2.one;
            tr.offsetMin = new Vector2(16, 8);
            tr.offsetMax = new Vector2(-16, -8);
            var text = textGo.AddComponent<TextMeshProUGUI>();
            text.fontSize = 22;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.Left;

            var phGo = new GameObject("Placeholder", typeof(RectTransform));
            phGo.transform.SetParent(root.transform, false);
            var pr = phGo.GetComponent<RectTransform>();
            pr.anchorMin = Vector2.zero;
            pr.anchorMax = Vector2.one;
            pr.offsetMin = new Vector2(16, 8);
            pr.offsetMax = new Vector2(-16, -8);
            var ph = phGo.AddComponent<TextMeshProUGUI>();
            ph.text = hint;
            ph.fontSize = 20;
            ph.color = new Color(0.6f, 0.62f, 0.65f);
            ph.alignment = TextAlignmentOptions.Left;

            var input = root.AddComponent<TMP_InputField>();
            input.textComponent = text;
            input.placeholder = ph;
            if (password)
                input.contentType = TMP_InputField.ContentType.Password;
            return input;
        }

        static Button Button(string value, Transform parent, Vector2 pos, Vector2 size, Color bg, Color fg)
        {
            var root = Panel(value, parent, pos, size, bg);
            var btn = root.AddComponent<Button>();
            var label = Label(value, root.transform, Vector2.zero, size, 24, fg);
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = Vector2.zero;
            label.rectTransform.offsetMax = Vector2.zero;
            return btn;
        }
    }
}
#endif
