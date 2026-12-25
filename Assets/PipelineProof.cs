using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public static class Bootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        var camGo = new GameObject("Main Camera");
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.08f, 0.10f, 0.14f);
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(0f, 1f, -4f);

        var lightGo = new GameObject("Directional Light");
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Cube";
        cube.transform.rotation = Quaternion.Euler(20f, 35f, 0f);

        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>();
        canvasGo.AddComponent<GraphicRaycaster>();

        var btnGo = new GameObject("Button");
        btnGo.transform.SetParent(canvasGo.transform, false);
        var img = btnGo.AddComponent<Image>();
        img.color = new Color(0.16f, 0.45f, 0.90f, 1f);
        var btn = btnGo.AddComponent<Button>();
        var rt = btnGo.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 80f);
        rt.sizeDelta = new Vector2(320f, 90f);

        var labelGo = new GameObject("Label");
        labelGo.transform.SetParent(btnGo.transform, false);
        var txt = labelGo.AddComponent<Text>();
        txt.text = "OMEGA SURVIVAL - pipeline proof";
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.fontSize = 26;
        var lrt = labelGo.GetComponent<RectTransform>();
        lrt.anchorMin = Vector2.zero;
        lrt.anchorMax = Vector2.one;
        lrt.offsetMin = Vector2.zero;
        lrt.offsetMax = Vector2.zero;

        btn.onClick.AddListener(() => Debug.Log("Button clicked - pipeline proof OK"));
        Object.DontDestroyOnLoad(canvasGo);
        Debug.Log("Bootstrap: camera + cube + button created");
    }
}

#if UNITY_EDITOR
[InitializeOnLoad]
public static class PipelineSetup
{
    const string ScenePath = "Assets/Scenes/Main.unity";

    static PipelineSetup()
    {
        try { Ensure(); }
        catch (System.Exception e) { Debug.LogError("PipelineSetup failed: " + e); }
    }

    static void Ensure()
    {
        if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
        if (!File.Exists(ScenePath))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            Debug.Log("PipelineSetup: created " + ScenePath);
        }
        bool present = false;
        foreach (var s in EditorBuildSettings.scenes) if (s.path == ScenePath) { present = true; break; }
        if (!present)
        {
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("PipelineSetup: scene added to build settings");
        }
    }
}
#endif
