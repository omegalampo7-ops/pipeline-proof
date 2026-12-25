using UnityEngine;
#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

public class PipelineProof : MonoBehaviour
{
    int clicks = 0;

    void OnGUI()
    {
        var style = new GUIStyle(GUI.skin.label);
        style.fontSize = 28;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(0f, 40f, Screen.width, 60f), "OMEGA SURVIVAL - pipeline proof", style);

        var btnRect = new Rect(Screen.width / 2f - 160f, Screen.height - 170f, 320f, 90f);
        if (GUI.Button(btnRect, "TAP ME (" + clicks + ")"))
        {
            clicks++;
            Debug.Log("Button clicked - pipeline proof OK: " + clicks);
        }
    }
}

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
        Object.DontDestroyOnLoad(camGo);

        var lightGo = new GameObject("Directional Light");
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        Object.DontDestroyOnLoad(lightGo);

        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Cube";
        cube.transform.rotation = Quaternion.Euler(20f, 35f, 0f);
        Object.DontDestroyOnLoad(cube);

        var proofGo = new GameObject("PipelineProof");
        proofGo.AddComponent<PipelineProof>();
        Object.DontDestroyOnLoad(proofGo);

        Debug.Log("Bootstrap: camera + cube + OnGUI overlay created");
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
