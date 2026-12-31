using UnityEngine;

public static partial class LighthouseLevel
{
    // Four solid floor sections leave an actual opening above the pump room.
    static Transform TrapFloor(Material wood,Material pine,Material iron)
    {
        Box("South deck",null,new(0,-.12f,-2.7f),new(14,.24f,8.6f),wood);
        Box("North deck",null,new(0,-.12f,5.3f),new(14,.24f,3.4f),wood);
        foreach (float x in new[]{-4f,4f})
            Box("Side deck",null,new(x,-.12f,2.6f),new(6,.24f,2),wood);
        for (int i=0;i<35;i++)
        {
            float z=-6.8f+i*.4f;
            if (i>=21 && i<=26)
            {
                foreach (float x in new[]{-4f,4f})
                    Decor("Plank",null,new(x,.001f,z),new(6,.01f,.392f),i%3==0 ? pine : wood);
            }
            else Decor("Plank",null,new(0,.001f,z),new(14,.01f,.392f),i%3==0 ? pine : wood);
        }
        var hinge = new GameObject("Trapdoor hinge").transform;
        hinge.position = new(-1,0,2.6f);
        Box("Iron trapdoor",hinge,new(1,-.068f,0),new(2,.14f,2),iron);
        foreach (float z in new[]{-.78f,.78f})
            Decor("Brace",hinge,new(1,-.072f,z),new(1.96f,.185f,.095f),pine);
        Decor("Bolt",hinge,new(1.8f,.023f,0),new(.12f,.045f,.55f),pine);
        return hinge;
    }

    static void BuildAnnex(Material iron,Material pine,Material wood,Material sea,
        Material glass,Material amber,Material plaster)
    {
        // The negative Z opening faces a detached boathouse across a narrow bridge.
        Box("Pier",null,new(0,-.14f,-9.5f),new(2.5f,.28f,5.1f),wood);
        for (int i=0;i<15;i++)
            Decor("Sleeper",null,new(0,.01f,-7.16f-i/3f),new(2.5f,.02f,.318f),i%2==0?pine:wood);
        foreach (int side in new[]{-1,1})
        {
            Box("Pier rail",null,new(side*1.17f,.96f,-8.92f),new(.14f,.15f,6.35f),wood);
            Box("Pier curb",null,new(side*1.17f,.24f,-8.92f),new(.15f,.48f,6.35f),iron);
            for (int j=0;j<=6;j++)
                Box("Pier post",null,new(side*1.17f,0,-6-j),new(.16f,2.34f,.16f),pine);
            for (int j=0;j<20;j++)
            {
                float x = side*(2.5f+j*1.2f);
                Decor("Foam",null,new(x,-1.47f,-10+Mathf.Sin(j*12)*3),
                    new(1.15f,.026f,.16f),plaster);
                Decor("Reef",null,new(x*1.6f,-1.7f,-21+Mathf.Cos(j*5)*3),
                    new(2,1.3f+Mathf.Sin(j)*.9f,3),iron).Rotate(12,j*37,28);
            }
        }
        foreach (int side in new[]{-1,1})
            Decor("Open sea",null,new(side*55.9f,-1.59f,-36),new(108,.15f,60),sea);
        Lamp(null,new(0,3,-9),new(.4f,.69f,1),10,7);
        var house = new GameObject("Мастерская на сваях").transform;
        house.position = new(0,0,-16);
        Box("Floor",house,new(0,-.13f,0),new(9,.26f,8),wood);
        Box("Rear wall",house,new(0,1.65f,-4),new(9,3.3f,.21f),sea);
        Box("Lintel",house,new(0,2.97f,4),new(2.4f,.68f,.24f),wood);
        for(int i=-4;i<=4;i++)
        {
            float height = (4.6f-Mathf.Abs(i))*.49f;
            Box("Gable",house,new(i,3.3f+height/2,4),new(1,height,.2f),pine);
            Box("Gable",house,new(i,3.3f+height/2,-4),new(1,height,.2f),pine);
        }
        for(int j=-1;j<=1;j++)
            Box("Rafter",house,new(0,3.18f,j*3),new(9,.21f,.2f),pine);
        foreach(int side in new[]{-1,1})
        {
            Box("Roof",house,new(side*2.35f,4.36f,0),new(5.65f,.24f,9.3f),iron).Rotate(0,0,-side*26);
            Box("Wall",house,new(side*4.5f,1.65f,0),new(.22f,3.3f,8),sea);
            Box("Facade",house,new(side*2.8f,1.65f,4),new(3.4f,3.3f,.24f),wood);
            Box("Lit window",house,new(side*2.75f,1.76f,4.14f),new(1.68f,1.24f,.08f),amber);
            Box("Mullion",house,new(side*2.75f,1.76f,4.2f),new(.08f,1.3f,.08f),iron);
            Box("Crossbar",house,new(side*2.75f,1.76f,4.2f),new(1.7f,.08f,.08f),iron);
            Box("Side window",house,new(side*4.35f,2,0),new(.1f,1.5f,3),glass);
            Lamp(house,new(side*2.4f,2.7f,.2f),new(1,.58f,.26f),7,6);
            Box("Tool bench",house,new(side*3.1f,.53f,-3.15f),new(2.5f,1.06f,1.15f),pine);
            for (int i=0;i<5;i++)
                Decor("Tools",house,new(side*(2.3f+.36f*i),1.79f,-3.83f),new(.1f,.55f+.06f*i,.12f),iron);
        }
        Box("Chimney",house,new(3.24f,4.57f,-2),new(.74f,3.15f,.76f),iron);
        Box("Forge",house,new(3.24f,1.4f,-3),new(.93f,.7f,.77f),iron);
        Decor("Coals",house,new(3.24f,1.37f,-2.6f),new(.64f,.35f,.04f),amber);
    }

    static void BuildDrain(StormRun run,Material iron,Material pine,Material amber,Material sea)
    {
        var red = Paint("Valve red","E13921",true);
        var valve = Station(TowerStation.Type.Valve,new(-1.65f,-H+1.57f,4.68f));
        Box("Stem",valve.transform,new(0,-.77f,.18f),new(.22f,1.6f,.22f),iron);
        Box("Hub",valve.transform,Vector3.zero,new(.24f,.24f,.4f),red);
        run.wheel = new GameObject("Handwheel").transform;
        run.wheel.SetParent(valve.transform,false);
        run.wheel.localPosition = Vector3.back*.22f;
        for(int i=0;i<12;i++)
        {
            var spoke = new GameObject("Rim section").transform;
            spoke.SetParent(run.wheel,false);
            spoke.localRotation = Quaternion.Euler(0,0,i*30);
            Box("Rim",spoke,new(0,.4f,0),new(.22f,.085f,.09f),red);
            if(i%3==0) Box("Spoke",spoke,new(0,.21f,0),new(.065f,.4f,.08f),red);
        }
        Box("Knob",run.wheel,new(0,.4f,-.08f),new(.12f,.12f,.22f),pine);
        foreach (int side in new[]{-1,1})
        {
            var grill = new GameObject("Sluice").transform;
            grill.position = new(0,-H,side*5.95f);
            if (side>0) run.stairGate=grill;
            else run.drainGate=grill;
            for(int i=-4;i<=4;i++)
                Box("Bar",grill,new(i*.27f,1.45f,0),new(.11f,2.9f,.12f),iron).gameObject.layer=3;
            Box("Latch",grill,new(0,1.46f,0),new(2.3f,.15f,.14f),pine).gameObject.layer=3;
            Box("Gate header",null,new(0,-H+3.16f,side*5.95f),new(2.35f,.61f,.23f),iron);
            Decor("Exit light",null,new(0,-H+2.94f,side*5.8f),new(.85f,.12f,.08f),amber);
        }
        Box("Drain floor",null,new(0,-H-.12f,-11.5f),new(2.4f,.24f,9),sea);
        Box("Low drain",null,new(0,-H+1.41f,-9.45f),new(2.4f,.22f,6.7f),iron);
        Box("Shaft end",null,new(0,-H+1.7f,-16),new(2.4f,3.4f,.2f),iron);
        foreach(int side in new[]{-1,1})
            Box("Drain wall",null,new(side*1.15f,-H+1.72f,-10.9f),new(.2f,3.44f,10.2f),sea);
        for (int i=0;i<3;i++)
        {
            Decor("Guide",null,new(0,-H+1.27f,-7-i*2.55f),new(.6f,.05f,.14f),amber);
            Lamp(null,new(0,-H+1,-7-i*2.55f),new(.3f,.66f,.8f),3.7f,2);
        }
        var ladder = Station(TowerStation.Type.Hatch,new(0,-H,-15.7f));
        ladder.destination="Мастерская";
        ladder.exit=new(0,.04f,-14.5f);
        for (int i=0;i<11;i++)
            Box("Rung",ladder.transform,new(0,.26f+i*.3f,0),new(.9f,.075f,.15f),amber);
        foreach(float x in new[]{-.43f,.43f})
            Box("Rail",ladder.transform,new(x,1.7f,0),new(.065f,3.4f,.08f),iron);
        var cover = Station(TowerStation.Type.Hatch,new(0,0,-15.7f));
        cover.destination="Водоотвод";
        cover.exit=new(0,-H+.05f,-14.7f);
        Box("Hatch",cover.transform,new(0,.045f,0),new(1.25f,.09f,1.32f),iron);
        for(int i=-1;i<=1;i++)
            Decor("Stripe",cover.transform,new(i*.37f,.1f,0),new(.06f,.024f,1.1f),amber);
    }
}
