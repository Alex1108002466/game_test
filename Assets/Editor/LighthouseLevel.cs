using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

public static class LighthouseLevel
{
    const string Dir = "Assets/Generated/";
    const string Level = Dir + "Quarters.unity";

    [MenuItem("Lighthouse/Build Level")]
    public static void BuildLevel()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Остановите Play перед созданием уровня.");
            return;
        }
        if (!Application.isBatchMode)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Level) &&
                !EditorUtility.DisplayDialog("Build Level", "Заменить сцену Quarters и её материалы?", "Создать", "Отмена")) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        }
        if (!AssetDatabase.IsValidFolder("Assets/Generated"))
            AssetDatabase.CreateFolder("Assets", "Generated");
        var renderer = SaveAsset<UniversalRendererData>("Renderer",
            () => ScriptableObject.CreateInstance<UniversalRendererData>());
        var pipeline = SaveAsset("Pipeline", () => UniversalRenderPipelineAsset.Create(renderer));
        GraphicsSettings.defaultRenderPipeline = pipeline;
        QualitySettings.renderPipeline = pipeline;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.32f, .38f, .46f);
        var plaster = Paint("Salt", "899591");
        var iron = Paint("Iron", "29363B");
        var wood = Paint("Oak", "714731");
        var pine = Paint("Pine", "986746");
        var cloth = Paint("Canvas", "B4AB90");
        var sea = Paint("Blue", "426270");
        var amber = Paint("Lantern", "FFC16A", true);
        var glass = Paint("Glass", "86BFD5", true);

        Box("Floor", null, new(0,-.12f,0), new(14,.24f,14), wood);
        Box("Ceiling", null, new(0,3.55f,0), new(14,.2f,14), iron);
        for (int i = -17; i <= 17; i++)
            Decor("Plank", null, new(0,.001f,i*.4f), new(14,.01f,.392f), i%3 == 0 ? pine : wood);

        for (int i = 0; i < 16; i++)
        {
            var wall = new GameObject("Sector " + i).transform;
            wall.rotation = Quaternion.Euler(0, i * 22.5f, 0);
            Box("Masonry", wall, new(0,1.75f,6), new(2.5f,3.5f,.3f), plaster);
            Box("Panelling", wall, new(0,.47f,5.8f), new(2.36f,.94f,.12f), sea);
            Box("Trim", wall, new(0,.96f,5.78f), new(2.36f,.09f,.18f), wood);
            Box("Rib", wall, new(1.13f,1.73f,5.73f), new(.15f,3.46f,.19f), iron);
            if (i%4 != 0) continue;
            Box("Frame", wall, new(0,1.95f,5.77f), new(1.36f,1.62f,.16f), iron);
            Box("Window", wall, new(0,1.95f,5.67f), new(1.18f,1.42f,.06f), glass);
            Box("Vertical", wall, new(0,1.95f,5.61f), new(.065f,1.45f,.08f), iron);
            Box("Horizontal", wall, new(0,1.95f,5.61f), new(1.2f,.065f,.08f), iron);
            Lamp(wall, new(0,2,5.2f), new(.42f,.73f,1), 4.8f, 3);
        }

        // Two side routes stay open. The central passage has 1.25 m clearance.
        foreach (int side in new[] {-1,1})
        {
            Box("Partition", null, new(side*2,1.72f,0), new(2.1f,3.44f,.24f), sea);
            Box("Post", null, new(side*.97f,1.72f,0), new(.18f,3.44f,.4f), wood);
            Box("Brace", null, new(side*2,1.18f,0), new(2,.16f,.32f), pine);
            Box("Chain", null, new(side*2,3,side*1.6f), new(.04f,1,.04f), iron);
            Box("Oil lamp", null, new(side*2,2.38f,side*1.6f), new(.22f,.33f,.22f), amber);
            Lamp(null, new(side*2,2.2f,side*1.6f), new(1,.58f,.26f), 6, 5);
        }
        Box("Lintel", null, new(0,2.35f,0), new(1.8f,2.2f,.35f), wood);
        Box("Low beam", null, new(0,1.36f,0), new(2,.22f,.48f), pine);
        Box("Bunk", null, new(-2.6f,.28f,2.65f), new(1.3f,.56f,2.4f), wood);
        Box("Mattress", null, new(-2.6f,.65f,2.65f), new(1.22f,.18f,2.3f), cloth);
        Box("Blanket", null, new(-2.6f,.77f,2.2f), new(1.25f,.09f,1.44f), sea);
        Box("Pillow", null, new(-2.6f,.8f,3.42f), new(.9f,.16f,.46f), cloth);
        Box("Desk", null, new(2.4f,.86f,3), new(2,.12f,1), pine);
        foreach (float x in new[] {1.55f,3.25f})
            Box("Support", null, new(x,.4f,3), new(.14f,.8f,.9f), wood);
        Decor("Chart", null, new(2.4f,.93f,3), new(.9f,.015f,.58f), cloth).Rotate(0,12,0);
        for (int i=0; i<3; i++)
        {
            Vector3 p = new(2.6f + (i%2)*.94f, .45f + (i/2)*.9f,-2.4f);
            Box("Crate", null, p, new(.9f,.9f,.9f), wood);
            foreach (float dy in new[] {-.31f,.31f})
                Box("Band", null, p + Vector3.up*dy, new(.92f,.08f,.92f), iron);
        }

        var player = new GameObject("Player");
        player.layer = LayerMask.NameToLayer("Ignore Raycast");
        player.transform.position = new(0,.05f,-3.9f);
        var body = player.AddComponent<CharacterController>();
        body.height = 1.8f;
        body.center = new(0,.9f,0);
        body.radius = .31f;
        body.skinWidth = .035f;
        body.stepOffset = .2f;
        var cam = new GameObject("Eyes").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.transform.SetParent(player.transform, false);
        cam.transform.localPosition = new(0,1.64f,0);
        cam.nearClipPlane = .03f;
        cam.fieldOfView = 72;
        cam.gameObject.AddComponent<AudioListener>();
        cam.GetUniversalAdditionalCameraData();
        player.AddComponent<KeeperPlayer>();
        Physics.SyncTransforms();
        if (!Physics.Raycast(new Vector3(0,1.6f,-2), Vector3.forward, 3) ||
            Physics.Raycast(new Vector3(0,.9f,-2), Vector3.forward, 3) ||
            !Physics.Raycast(new Vector3(0,1,-3.9f), Vector3.down, 2))
            throw new Exception("Проверьте пол и балку.");
        if (!EditorSceneManager.SaveScene(scene, Level)) throw new Exception(Level);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Level, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Quarters — уровень создан");
    }

    static T SaveAsset<T>(string name, Func<T> create) where T : Object
    {
        string path = Dir + name + ".asset";
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset) return asset;
        asset = create();
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }

    static Material Paint(string name, string hex, bool glow = false)
    {
        var mat = SaveAsset(name, () => new Material(Shader.Find("Universal Render Pipeline/Lit")));
        ColorUtility.TryParseHtmlString("#" + hex, out Color color);
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Smoothness", .23f);
        if (glow)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", color * 1.6f);
        }
        EditorUtility.SetDirty(mat);
        return mat;
    }

    static Transform Box(string name, Transform parent, Vector3 position, Vector3 size, Material material)
    {
        var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent, false);
        box.transform.localPosition = position;
        box.transform.localScale = size;
        box.GetComponent<Renderer>().sharedMaterial = material;
        return box.transform;
    }

    static Transform Decor(string name, Transform parent, Vector3 position, Vector3 size, Material material)
    {
        var box = Box(name, parent, position, size, material);
        Object.DestroyImmediate(box.GetComponent<Collider>());
        return box;
    }

    static void Lamp(Transform parent, Vector3 position, Color color, float range, float intensity)
    {
        var light = new GameObject("Light").AddComponent<Light>();
        light.transform.SetParent(parent, false);
        light.transform.localPosition = position;
        light.type = LightType.Point;
        light.color = color;
        light.range = range;
        light.intensity = intensity;
    }

    [MenuItem("Lighthouse/Build Windows")]
    public static void BuildWindows()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (Application.isBatchMode) BuildLevel();
        if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(Level))
            throw new Exception("Сначала выберите Lighthouse → Build Level");
        const string folder = "build/Windows";
        System.IO.Directory.CreateDirectory(folder);
        var report = BuildPipeline.BuildPlayer(new[] { Level }, folder + "/Lighthouse.exe",
            BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Ошибка сборки Windows");
    }
}
