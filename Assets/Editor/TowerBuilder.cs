using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;
using UnityEngine.Rendering;

public static partial class LighthouseLevel
{
    const float H = StormRun.Storey;
    const int Steps = 24;
    const float Turn = 360f / 32;

    // One revolution per storey. Eight flat sectors form the shared landing.
    static void Stairwell(Material iron, Material pine, Material sea, Material amber)
    {
        var axis = new Vector3(0,0,11.5f);
        var core = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        core.name = "Stair core";
        core.transform.position = axis + Vector3.up*H;
        core.transform.localScale = new(4.58f,2*H,4.58f);
        core.GetComponent<Renderer>().sharedMaterial = iron;
        Object.DestroyImmediate(core.GetComponent<Collider>());
        // Separate wall panels give the shaft vertical collision faces at all heights.
        for (int i=0; i<32; i++)
        {
            float angle = (i+.5f)*Turn;
            var sector = new GameObject("Stair sector " + i).transform;
            sector.position = axis;
            sector.rotation = Quaternion.Euler(0,-angle,0);
            Box("Core", sector, new(0,H,-2.23f),new(.48f,4*H,.14f),iron);
            if (i>=2 && i<30)
                Box("Outer wall",sector,new(0,H,-4.8f),new(.99f,4*H,.14f),sea);
            bool landing = i<4 || i>=28;
            for (int level=-1; level<=2; level++)
            {
                if (!landing && level==2) continue;
                float y = H * (level + (landing ? 0 : (i-3f)/Steps));
                Box("Tread",sector,new(0,y-.095f,-3.5f),new(.96f,.19f,2.52f),landing ? iron : pine);
                if (!landing)
                    Decor("Nosing",sector,new(-.4f,y+.005f,-3.5f),new(.04f,.01f,2.36f),iron);
                if (i%8==0 || i==4 || i==27)
                {
                    Decor("Sconce",sector,new(0,y+2.25f,-2.38f),new(.18f,.34f,.15f),amber);
                    Lamp(sector,new(0,y+2.1f,-2.65f),new(1,.62f,.35f),5.5f,4);
                }
            }
        }
        foreach (int side in new[] {-1,1})
        {
            Box("Passage wall",null,new(side*1.14f,H,6.42f),new(.18f,4*H,1.58f),iron);
            Box("Return",null,new(side*1.5f,H,7.04f),new(.86f,4*H,.18f),sea);
            var barrier = new GameObject("End of stair").transform;
            barrier.position = axis;
            barrier.rotation = Quaternion.Euler(0,-45*side,0);
            Box("End wall",barrier,new(0,(side>0 ? 2 : -1)*H+1.6f,-3.5f),new(.18f,3.2f,2.55f),sea);
        }
        for (int level=-1; level<=2; level++)
            Box("Threshold",null,new(0,level*H-.12f,7.36f),new(2.1f,.24f,1.04f),iron);
        Box("Stair roof",null,new(0,3*H-.12f,11.5f),new(10,.24f,10),iron);
    }

    static void ExtraRooms(Material iron,Material pine,Material sea,Material plaster,
        Material amber,Material glass)
    {
        Stairwell(iron,pine,sea,amber);
        foreach (int level in new[] {-1,1,2})
        {
            var room = new GameObject(StormRun.Floors[level+1]).transform;
            room.position = Vector3.up*(level*H);
            Box("Floor",room,new(0,-.12f,0),new(14,.24f,14),level==1 ? pine : iron);
            if (level==2) Box("Roof",room,new(0,3.58f,0),new(14,.24f,14),iron);
            for (int i=1; i<16; i++)
            {
                if (level==-1 && i==8) continue;
                var sector = new GameObject("Rib " + i).transform;
                sector.SetParent(room,false);
                sector.localRotation = Quaternion.Euler(0,22.5f*i,0);
                Box("Wall",sector,new(0,1.74f,6),new(2.5f,3.5f,.3f),level<0 ? sea : plaster);
                Box("Beam",sector,new(1.13f,1.74f,5.72f),new(.14f,3.48f,.18f),iron);
                if (level==2 || (level==1 && i%4==0))
                {
                    Box("Window",sector,new(0,2.14f,5.8f),new(2.1f,1.8f,.14f),glass);
                    Box("Rail",sector,new(0,1.76f,5.68f),new(2.34f,.08f,.1f),iron);
                }
                if (i%4==2)
                {
                    Decor("Lamp",sector,new(0,2.72f,4.6f),new(.32f,.45f,.32f),level==1 ? amber : glass);
                    Lamp(sector,new(0,2.47f,4.35f),level==1 ? new Color(1,.58f,.32f) : new Color(.56f,.8f,1),7,6);
                }
            }
            if (level==-1)
            {
                foreach (int i in new[]{-2,2})
                {
                    Box("Pump",room,new(i*1.16f,1,-4.58f),new(1.2f,2,.8f),iron);
                    Box("Pipe",room,new(i*1.16f,2.66f,-4.58f),new(.34f,1.6f,.34f),pine);
                    Decor("Gauge",room,new(i*1.16f,1.57f,-4.16f),new(.45f,.25f,.05f),amber);
                }
            }
            if (level==1)
            {
                Box("Chart table",room,new(2.82f,.47f,-1.7f),new(2.4f,.94f,1.44f),pine);
                Decor("Navigation chart",room,new(2.82f,.95f,-1.7f),new(1.95f,.02f,1.12f),plaster);
                for (int mark=0;mark<9;mark++)
                    Decor("Bearing",room,new(2.1f+.17f*mark,.968f,-1.7f+.28f*Mathf.Sin(mark)),
                        new(.1f,.014f,.04f),iron);
                for (int j=0;j<4;j++)
                    Box("Shelf",room,new(0,.35f+j*.72f,-4.62f),new(4.6f,.13f,.72f),pine);
                foreach (float x in new[] {-2.15f,0,2.15f})
                {
                    Box("Support",room,new(x,1.5f,-4.62f),new(.14f,3,.72f),iron);
                    Box("Tool case",room,new(x*.72f,.7f,-4.6f),new(1,.53f,.6f),sea);
                }
            }
        }
    }

    // Exercise the generated colliders before saving. Moving doors are excluded
    // from the bake. Temporarily close the locked side with a static panel.
    static void CheckTower(StormRun run, NavMeshSurface surface, SlidingDoor locked, Vector3 keeperStart)
    {
        var panel = locked.GetComponentInChildren<BoxCollider>().gameObject;
        int previous = panel.layer;
        panel.layer = 0;
        try
        {
            surface.BuildNavMesh();
            if (!NavMesh.SamplePosition(run.transform.position, out var from, .75f, NavMesh.AllAreas))
                throw new System.Exception("NavMesh не найден на старте.");
            var path = new NavMeshPath();
            void Reach(Vector3 position)
            {
                if (!NavMesh.SamplePosition(position,out var to,.65f,NavMesh.AllAreas) ||
                    !NavMesh.CalculatePath(from.position,to.position,NavMesh.AllAreas,path) ||
                    path.status != NavMeshPathStatus.PathComplete)
                    throw new System.Exception("Нет пути от старта к " + position);
            }
            Reach(keeperStart);
            Reach(new(1.25f,-H,0));
            Reach(new(0,2*H,1.9f));
            Reach(new(0,-H,2.6f));
            Reach(new(-1.6f,-H,3.5f));
            Reach(new(0,0,-15));
            Reach(new(0,0,-17.5f));
            Reach(new(0,0,3.98f));
            // The crawl route is intentionally below NavMesh agent clearance.
            if (Physics.CheckBox(new Vector3(0,-H+.59f,-10),new Vector3(.34f,.54f,3.86f),
                    Quaternion.identity,1,QueryTriggerInteraction.Ignore) ||
                !Physics.Raycast(new Vector3(0,-H+.05f,-9),Vector3.up,1.7f,1))
                throw new System.Exception("Проверьте высоту водоотвода и место для прохода на Ctrl.");
            for (int i=0; i<run.sockets.Length; i++)
            {
                Vector3 point = run.sockets[i];
                Vector3 stand = point + Vector3.left * (Mathf.Sign(point.x)*1.25f) - Vector3.up*1.39f;
                Reach(stand);
                Vector3 eye = stand + Vector3.up*1.64f;
                if (!Physics.Raycast(eye,point-eye,out var hit,2.6f) ||
                    hit.collider.gameObject != run.parts[i].gameObject)
                    throw new System.Exception("Нет доступа к детали " + point);
            }
            Debug.Log("Проверены 6 мест для деталей, люки, лодка и маячный огонь.");
        }
        finally
        {
            panel.layer = previous;
            surface.RemoveData();
            var data = surface.navMeshData;
            surface.navMeshData = null;
            if (data) Object.DestroyImmediate(data);
        }
    }

    static TowerStation Station(TowerStation.Type type,Vector3 position)
    {
        var s = new GameObject(type.ToString()).AddComponent<TowerStation>();
        s.transform.position = position;
        s.type = type;
        return s;
    }

    static void EscapeRoutes(QuartersInteraction player,Material pine,Material iron,Material sea,
        Material cloth,Material amber,Material glass,Material brass)
    {
        var run = player.run = player.gameObject.AddComponent<StormRun>();
        var water = Paint("Tide","267186");
        water.SetFloat("_Surface",1);
        water.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
        water.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
        water.SetFloat("_ZWrite",0);
        water.SetColor("_BaseColor",new Color(.12f,.47f,.58f,.58f));
        water.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        water.SetFloat("_Smoothness",.9f);
        water.SetShaderPassEnabled("ShadowCaster",false);
        water.renderQueue = (int)RenderQueue.Transparent;
        run.water = Decor("Flood",null,new(0,-H+.12f,0),new(13,.03f,13),water);

        var boat = Station(TowerStation.Type.Boat,new(2.9f,-H,0)).transform;
        Box("Keel",boat,new(0,.82f,0),new(1.55f,.65f,3.4f),pine);
        foreach (int side in new[] {-1,1})
        {
            Box("Gunwale",boat,new(side*.76f,1.27f,0),new(.14f,.38f,3.5f),sea);
            Box("Bench",boat,new(0,1.24f,side*.92f),new(1.46f,.13f,.42f),cloth);
        }
        var beacon = Station(TowerStation.Type.Beacon,new(0,2*H,0)).transform;
        Box("Plinth",beacon,new(0,.56f,0),new(1.8f,1.12f,1.8f),iron);
        Box("Burner",beacon,new(0,1.27f,0),new(1.1f,.32f,1.1f),pine);
        Box("Crown",beacon,new(0,2.75f,0),new(1.72f,.2f,1.72f),iron);
        foreach (int x in new[]{-1,1})
            foreach (int z in new[]{-1,1})
                Box("Pillar",beacon,new(.71f*x,1.9f,.71f*z),new(.08f,1.6f,.08f),brass);
        Box("Wick",beacon,new(0,1.94f,0),new(.42f,1.1f,.42f),cloth);
        run.repairs = new[] {
            Decor("Oar",boat,new(.48f,1.54f,0),new(.14f,.1f,3),pine).gameObject,
            Decor("Patch",boat,new(-.8f,1,0),new(.08f,.45f,.64f),cloth).gameObject,
            Decor("Lock",boat,new(0,1.2f,1.69f),new(.28f,.3f,.11f),brass).gameObject,
            Decor("Lens",beacon,new(0,2,0),new(1.2f,1,1.2f),glass).gameObject,
            Decor("Tank",beacon,new(0,1.34f,0),new(1.2f,.25f,1.2f),sea).gameObject,
            Decor("Flame",beacon,new(0,2,0),new(.5f,1.3f,.5f),amber).gameObject
        };
        foreach (var visual in run.repairs) visual.SetActive(false);

        run.sockets = new Vector3[6];
        run.parts = new CarryItem[6];
        int[] floors = { -1,0,0,0,1,2 };
        var red = Paint("SafetyRed","B23E24");
        for (int i=0;i<6;i++)
        {
            int floor = floors[i];
            float x = i%2==0 ? -2.5f : 2.5f;
            Vector3 p = new(x,H*floor, i==1 ? -3.84f : i==2 || i==3 ? -16.3f : 3.28f);
            Box("Supplies",null,p+Vector3.up*.62f,new(1.24f,1.24f,.84f),iron);
            Box("Red rim",null,p+Vector3.up*1.26f,new(1.28f,.06f,.88f),red);
            run.sockets[i] = p+Vector3.up*1.39f;
            var prop = run.parts[i] = Prop(StormRun.Names[i],run.sockets[i]);
            prop.part = i;
            var t = prop.transform;
            switch (i)
            {
                case 0:
                    Decor("Blade",t,new(0,0,-.055f),new(.15f,.05f,.17f),pine);
                    Decor("Handle",t,new(0,0,.07f),new(.045f,.05f,.2f),pine);
                    Decor("Hinge",t,new(0,0,.04f),new(.06f,.06f,.04f),brass);
                    break;
                case 1:
                    Decor("Canvas",t,Vector3.zero,new(.16f,.055f,.24f),cloth);
                    foreach (float z in new[]{-.065f,.065f})
                        Decor("Strap",t,new(0,0,z),new(.17f,.065f,.034f),red);
                    break;
                case 2:
                    Decor("Bow",t,new(0,0,-.09f),new(.15f,.05f,.1f),red);
                    Decor("Shaft",t,new(0,0,.035f),new(.04f,.04f,.21f),brass);
                    Decor("Bit",t,new(.03f,0,.11f),new(.075f,.05f,.04f),brass);
                    break;
                case 3:
                    Decor("Lens",t,Vector3.zero,new(.15f,.1f,.19f),glass);
                    foreach (float z in new[]{-.1f,.1f})
                        Decor("Frame",t,new(0,0,z),new(.16f,.13f,.02f),brass);
                    break;
                case 4:
                    Decor("Can",t,Vector3.zero,new(.145f,.12f,.26f),sea);
                    Decor("Cap",t,new(0,.08f,-.08f),new(.06f,.06f,.06f),red);
                    Decor("Stripe",t,new(0,0,.03f),new(.15f,.13f,.04f),cloth);
                    break;
                case 5:
                    Decor("Matches",t,Vector3.zero,new(.14f,.06f,.22f),red);
                    Decor("Label",t,new(0,.034f,0),new(.1f,.01f,.16f),cloth);
                    Decor("Spark",t,new(0,.04f,0),new(.04f,.01f,.1f),amber);
                    break;
            }
            if (i==0 || i==1 || i==2 || i==5)
                prop.GetComponent<BoxCollider>().size = new(.16f,.07f,.29f);
        }
    }
}
