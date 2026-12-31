using Unity.AI.Navigation;
using UnityEngine.AI;
using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

public static partial class LighthouseLevel
{
    const string Dir = "Assets/Generated/";
    const string Level = Dir + "Breakwater.unity";

    // A project extracted from source has no generated scene. Keep old Quarters
    // intact and only take over a clean, untitled startup or legacy scene.
    [InitializeOnLoadMethod]
    static void ScheduleFirstBuild()
    {
        if (!Application.isBatchMode) EditorApplication.delayCall += OpenTower;
    }

    static void OpenTower()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling ||
            UnityEngine.SceneManagement.SceneManager.sceneCount != 1) return;
        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if (!scene.isLoaded || scene.isDirty ||
            (scene.path != "" && scene.path != Dir + "Quarters.unity" && scene.path != Dir + "Watch.unity")) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Level)) EditorSceneManager.OpenScene(Level);
        else BuildLevel();
    }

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
                !EditorUtility.DisplayDialog("Build Level", "Заменить сцену Breakwater и её материалы?", "Создать", "Отмена")) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        }
        var illustration = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/CoastImage.bytes");
        if (!illustration)
            throw new Exception("Фон меню не импортирован. Проверьте Assets/Resources/CoastImage.bytes.");
        var preview = new Texture2D(2,2);
        try
        {
            if (!ImageConversion.LoadImage(preview,illustration.bytes) || preview.width < 1024 ||
                preview.GetPixelBilinear(.795f,.86f).maxColorComponent < .12f)
                throw new Exception("Не удалось проверить изображение фонаря в главном меню.");
        }
        finally { Object.DestroyImmediate(preview); }
        if (!AssetDatabase.IsValidFolder("Assets/Generated"))
            AssetDatabase.CreateFolder("Assets", "Generated");
        var renderer = SaveAsset<UniversalRendererData>("Renderer",
            () => ScriptableObject.CreateInstance<UniversalRendererData>());
        var pipeline = SaveAsset("Pipeline", () => UniversalRenderPipelineAsset.Create(renderer));
        GraphicsSettings.defaultRenderPipeline = pipeline;
        QualitySettings.renderPipeline = pipeline;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.245f, .31f, .39f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = .039f;
        RenderSettings.fogColor = new Color(.07f,.135f,.16f);
        var oil = new Light[2];
        var plaster = Paint("Salt", "899591");
        var iron = Paint("Iron", "29363B");
        var wood = Paint("Oak", "714731");
        var pine = Paint("Pine", "986746");
        var cloth = Paint("Canvas", "B4AB90");
        var sea = Paint("Blue", "426270");
        var amber = Paint("Lantern", "FFC16A", true);
        var glass = Paint("Glass", "86BFD5", true);

        var trap = TrapFloor(wood,pine,iron);
        ExtraRooms(iron,pine,sea,plaster,amber,glass);
        BuildAnnex(iron,pine,wood,sea,glass,amber,plaster);

        for (int i = 1; i < 16; i++)
        {
            if (i==8) continue;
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
            oil[side<0 ? 0 : 1] = Lamp(null, new(side*2,2.2f,side*1.6f), new(1,.58f,.26f), 6, 5);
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
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(.035f,.09f,.14f);
        cam.gameObject.AddComponent<AudioListener>();
        cam.GetUniversalAdditionalCameraData();
        player.AddComponent<KeeperPlayer>().creakyBoard =
            Decor("Loose boards",null,new(0,.009f,-1.65f),new(2.3f,.01f,1.1f),wood);
        var doors = new SlidingDoor[2];
        var actions = player.AddComponent<QuartersInteraction>();
        var brass = Paint("Brass", "F0B747", true);
        foreach (int side in new[] {-1,1})
        {
            Box("Jamb", null, new(side*3.07f,1.72f,0), new(.15f,3.44f,.24f), iron);
            Box("Outer wall", null, new(side*5.35f,1.72f,0), new(1.4f,3.44f,.24f), sea);
            Box("Rail", null, new(side*3.9f,2.88f,0), new(1.55f,1.16f,.24f), wood);
            var door = new GameObject("Sliding door").AddComponent<SlidingDoor>();
            door.transform.position = new(side*3.9f,1.15f,-.27f);
            door.travel = Vector3.left * (side*1.65f);
            door.locked = side > 0;
            doors[side > 0 ? 1 : 0] = door;
            Box("Panel", door.transform, Vector3.zero, new(1.6f,2.3f,.14f), pine).gameObject.layer = 3;
            if (door.locked)
            {
                var block = door.gameObject.AddComponent<NavMeshObstacle>();
                block.shape = NavMeshObstacleShape.Box;
                block.size = new(1.7f,2.3f,.32f);
                block.carving = true;
                block.carveOnlyStationary = false;
            }
            foreach (float face in new[] {-.08f,.08f})
            {
                for (int j=-2; j<=2; j++)
                    Decor("Board", door.transform, new(j*.31f,0,face), new(.295f,2.28f,.025f), wood);
                Decor("Pull", door.transform, new(side*.55f,0,face*1.5f),
                    new(.08f,.44f,.07f), door.locked ? brass : cloth);
            }
        }

        var cabinet = new GameObject("Wardrobe").transform;
        cabinet.position = new(-3,0,-2.55f);
        cabinet.rotation = Quaternion.Euler(90 * Vector3.up);
        actions.wardrobe = cabinet;
        var solid = cabinet.gameObject.AddComponent<BoxCollider>();
        solid.center = Vector3.up * 1.2f;
        solid.size = new(1.5f,2.4f,.98f);
        Box("Back", cabinet, new(0,1.2f,-.44f), new(1.5f,2.4f,.1f), wood);
        foreach (float side in new[] {-.7f,.7f})
            Box("Side", cabinet, new(side,1.2f,0), new(.1f,2.4f,.88f), pine);
        Box("Top", cabinet, new(0,2.38f,0), new(1.56f,.09f,1), iron);
        Box("Lower", cabinet, new(0,.76f,.42f), new(1.4f,1.52f,.09f), wood);
        Box("Upper", cabinet, new(0,2.07f,.42f), new(1.4f,.64f,.09f), wood);
        Decor("Pull", cabinet, new(.42f,1.1f,.5f), new(.075f,.32f,.08f), cloth);
        actions.peephole = new GameObject("Peephole").transform;
        actions.peephole.SetParent(cabinet,false);
        actions.peephole.localPosition = new(0,1.635f,.1f);

        var key = Prop("Key", new(2.6f,1.95f,-2.4f));
        key.isKey = true;
        key.GetComponent<BoxCollider>().size = new(.16f,.065f,.29f);
        Decor("Shaft",key.transform,Vector3.zero,new(.05f,.05f,.29f),brass);
        Decor("Tooth",key.transform,new(.04f,0,.1f),new(.09f,.05f,.05f),brass);
        Decor("Bow",key.transform,new(0,0,-.09f),new(.145f,.06f,.09f),brass);

        var torch = Prop("Flashlight",new(2.4f,1.08f,2.8f));
        Decor("Grip",torch.transform,Vector3.zero,new(.105f,.105f,.26f),iron);
        Decor("Lens",torch.transform,new(0,0,.122f),new(.15f,.15f,.035f),glass);
        Decor("Band",torch.transform,new(0,0,.08f),new(.14f,.14f,.05f),pine);
        torch.beam = new GameObject("Beam").AddComponent<Light>();
        torch.beam.transform.SetParent(torch.transform,false);
        torch.beam.transform.localPosition = Vector3.forward * .16f;
        torch.beam.type = LightType.Spot;
        torch.beam.spotAngle = 48;
        torch.beam.range = 14;
        torch.beam.intensity = 24;
        torch.beam.shadows = LightShadows.Soft;
        torch.beam.shadowStrength = .8f;
        torch.beam.enabled = false;
        actions.bell = new GameObject("Ship bell").transform;
        actions.bell.position = new(-1.95f,1.47f,-.58f);
        Box("Bracket",actions.bell,new(0,.31f,.24f),new(.09f,.09f,.58f),iron);
        Box("Crown",actions.bell,new(0,.13f,0),new(.22f,.3f,.22f),brass);
        Box("Skirt",actions.bell,new(0,-.05f,0),new(.34f,.1f,.34f),brass);
        Box("Clapper",actions.bell,new(0,-.18f,0),new(.065f,.2f,.065f),iron);
        EscapeRoutes(actions,pine,iron,sea,cloth,amber,glass,brass);
        actions.run.lid = trap;
        BuildDrain(actions.run,iron,pine,amber,sea);
        var menu = player.AddComponent<LighthouseMenu>();
        menu.imageFile = illustration;
        var weather = player.AddComponent<StormWeather>();
        weather.rain = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Atmosphere/Storm.ogg");
        if (!weather.rain) Debug.LogWarning("Нет звука шторма в Assets/Atmosphere.");
        weather.lamps = oil;
        weather.flash = Lamp(null,new(0,2.7f,0),new(.56f,.76f,1),10,0);
        weather.flash.name = "Lightning";
        var surface = AddKeeper(actions, doors, iron, amber, cloth, wood, weather);
        Physics.SyncTransforms();
        if (!Physics.Raycast(new Vector3(0,1.6f,-2), Vector3.forward, 3) ||
            Physics.Raycast(new Vector3(0,.9f,-2), Vector3.forward, 3) ||
            !Physics.Raycast(new Vector3(0,1,-3.9f), Vector3.down, 2))
            throw new Exception("Проверьте пол и балку.");
        foreach (int side in new[] {-1,1})
        {
            if (!Physics.Raycast(new Vector3(side*3.9f,1.5f,-2), Vector3.forward, out var hit, 3) ||
                !hit.collider.transform.parent.TryGetComponent<SlidingDoor>(out var door) || door.locked != (side > 0))
                throw new Exception("Проверьте двери и замок.");
        }
        foreach (var prop in new[] {key, torch})
            if (!Physics.Raycast(prop.transform.position + Vector3.up, Vector3.down, out var found, 1.1f)
                || found.collider.gameObject != prop.gameObject)
                throw new Exception("Предмет перекрыт: " + prop.name);
        if (Physics.Raycast(actions.peephole.position, actions.peephole.forward, 1f))
            throw new Exception("Обзор из шкафа перекрыт.");
        var enemy = weather.handheld.GetComponentInParent<KeeperAI>();
        if (!enemy || !enemy.strike || !enemy.strike.bat || !menu.imageFile)
            throw new Exception("Проверьте Смотрителя, биту и фон.");
        CheckTower(actions.run,surface,doors[1],enemy.transform.position);
        if (!EditorSceneManager.SaveScene(scene, Level)) throw new Exception(Level);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Level, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Breakwater — уровень создан");
    }

    static NavMeshSurface AddKeeper(QuartersInteraction player, SlidingDoor[] doors, Material iron,
        Material amber, Material cloth, Material wood, StormWeather weather)
    {
        var surface = new GameObject("Navigation").AddComponent<NavMeshSurface>();
        surface.layerMask = 1 << 0; // Static architecture only.
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
        surface.overrideVoxelSize = true;
        surface.voxelSize = .075f;
        var root = new GameObject("Смотритель");
        root.transform.position = new(-.8f,0,-1.55f);
        root.transform.rotation = Quaternion.Euler(0,-90,0);
        var agent = root.AddComponent<NavMeshAgent>();
        agent.enabled = false; // Enabled after the runtime bake.
        agent.radius = .34f;
        agent.height = 1.94f;
        agent.angularSpeed = 360;
        agent.acceleration = 14;
        agent.stoppingDistance = .23f;
        var keeper = root.AddComponent<KeeperAI>();
        var strike = keeper.strike = root.AddComponent<KeeperStrike>();
        keeper.surface = surface;
        keeper.doors = doors;
        keeper.player = player;
        keeper.route = new Vector3[] { new(-3.9f,0,-1.15f), new(-3.9f,0,1.3f), new(3.2f,0,1.3f),
            new(-3.9f,0,-1.15f), new(1.45f,0,-1.65f), new(-1.3f,0,-3.6f),
            new(-3.9f,0,-1.15f), new(0,0,-4), new(0,0,-14), new(0,0,-17), new(0,0,-4), new(0,0,4), new(0,H,0), new(0,2*H,2),
            new(-2.4f,2*H,-1), new(0,H,3), new(0,0,4) };
        var coat = Paint("Raincoat", "514932");
        var skin = Paint("Wax", "9C856C");
        Transform Joint(string name, Vector3 pos)
        {
            var part = new GameObject(name).transform;
            part.SetParent(root.transform,false);
            part.localPosition = pos;
            return part;
        }
        foreach (int side in new[] {-1,1})
        {
            var leg = Joint("Hip", new(side*.13f,.78f,0));
            if (side < 0) keeper.leftLeg = leg;
            else keeper.rightLeg = leg;
            Decor("Leg",leg,new(0,-.32f,0),new(.18f,.63f,.19f),iron);
            Decor("Boot",leg,new(0,-.68f,.05f),new(.2f,.19f,.32f),iron);
            if (side > 0) continue;
            Decor("Sleeve",root.transform,new(side*.32f,1.27f,.04f),new(.15f,.55f,.21f),coat);
            Decor("Glove",root.transform,new(side*.32f,.99f,.09f),new(.14f,.17f,.17f),iron);
        }
        strike.torso = Joint("Spine",Vector3.zero);
        strike.shoulder = Joint("Right shoulder",new(.32f,1.5f,0));
        strike.shoulder.SetParent(strike.torso,false);
        strike.elbow = Joint("Elbow",new(0,-.335f,0));
        strike.elbow.SetParent(strike.shoulder,false);
        Decor("Upper arm",strike.shoulder,new(0,-.14f,0),new(.18f,.39f,.21f),coat);
        Decor("Forearm",strike.elbow,new(0,-.13f,0),new(.16f,.31f,.18f),coat);
        Decor("Fist",strike.elbow,new(0,-.316f,0),new(.15f,.17f,.17f),iron);
        strike.bat = Joint("Bat grip",new(0,-.316f,0));
        strike.bat.SetParent(strike.elbow,false);
        void BatPart(float z,float length,float width,Material finish)
        {
            var part = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            part.name = "Bat";
            part.transform.SetParent(strike.bat,false);
            part.transform.localPosition = new(0,0,z);
            part.transform.localRotation = Quaternion.Euler(90,0,0);
            part.transform.localScale = new(width,length/2,width);
            Object.DestroyImmediate(part.GetComponent<Collider>());
            part.GetComponent<Renderer>().sharedMaterial = finish;
        }
        var ash = Paint("Ash","B17A4D");
        BatPart(.07f,.42f,.055f,wood);
        BatPart(-.14f,.04f,.084f,iron);
        BatPart(.27f,.14f,.074f,ash);
        BatPart(.58f,.52f,.105f,ash);
        BatPart(.75f,.035f,.11f,iron);
        BatPart(.8f,.026f,.11f,iron);
        strike.Walk(0);
        Decor("Coat",strike.torso,new(0,1.09f,0),new(.5f,.92f,.33f),coat);
        Decor("Belt",strike.torso,new(0,1.03f,0),new(.53f,.09f,.35f),wood);
        Decor("Collar",strike.torso,new(0,1.54f,0),new(.54f,.14f,.38f),iron);
        Decor("Face",strike.torso,new(0,1.73f,.075f),new(.29f,.33f,.28f),skin);
        foreach (float x in new[] {-.07f,.07f})
        {
            Decor("Socket",strike.torso,new(x,1.76f,.217f),new(.095f,.046f,.02f),iron);
            Decor("Eye",strike.torso,new(x,1.755f,.23f),new(.041f,.018f,.012f),amber);
        }
        Decor("Nose",strike.torso,new(0,1.71f,.232f),new(.047f,.081f,.056f),skin);
        Decor("Beard",strike.torso,new(0,1.626f,.19f),new(.27f,.092f,.075f),iron);
        Decor("Brim",strike.torso,new(0,1.87f,.07f),new(.47f,.04f,.46f),iron);
        Decor("Cap",strike.torso,new(0,1.94f,.03f),new(.34f,.13f,.33f),coat);
        keeper.lantern = Joint("Lantern",new(-.32f,.99f,.14f));
        Decor("Hook",keeper.lantern,new(0,-.11f,0),new(.035f,.24f,.035f),iron);
        Decor("Flame",keeper.lantern,new(0,-.31f,0),new(.14f,.21f,.14f),amber);
        foreach (float y in new[] {-.2f,-.43f})
            Decor("Rim",keeper.lantern,new(0,y,0),new(.2f,.035f,.2f),iron);
        weather.handheld = Lamp(keeper.lantern,new(0,-.3f,.14f),new(1,.42f,.13f),3.7f,5);
        return surface;
    }

    static CarryItem Prop(string name, Vector3 position)
    {
        var prop = new GameObject(name);
        prop.layer = 3;
        prop.transform.position = position;
        prop.AddComponent<BoxCollider>().size = new(.16f,.15f,.29f);
        var body = prop.AddComponent<Rigidbody>();
        body.constraints = RigidbodyConstraints.FreezeRotation;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        return prop.AddComponent<CarryItem>();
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

    static Light Lamp(Transform parent, Vector3 position, Color color, float range, float intensity)
    {
        var light = new GameObject("Light").AddComponent<Light>();
        light.transform.SetParent(parent, false);
        light.transform.localPosition = position;
        light.type = LightType.Point;
        light.color = color;
        light.range = range;
        light.intensity = intensity;
        return light;
    }

    [MenuItem("Lighthouse/Build Windows")]
    public static void BuildWindows()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (Application.isBatchMode || !AssetDatabase.LoadAssetAtPath<SceneAsset>(Level)) BuildLevel();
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
