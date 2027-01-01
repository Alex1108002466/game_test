using UnityEngine;
using static DrainPassage;

public static partial class LighthouseLevel
{
    const float PipeX = DrainPassage.X, ShaftZ = DrainPassage.Z;
    static readonly Quaternion LowerTilt=Quaternion.Euler(Pitch(LowerGrade),0,0);
    static readonly Quaternion UpperTilt=Quaternion.Euler(Pitch(UpperGrade),0,0);

    // Tangential plates leave a circular bore. Short, thick sections form flanges.
    static void Tube(float z,float length,float bore,float thickness,Material finish,bool upper=false)
    {
        float y=upper ? Upper(z) : Floor(z)+.56f;
        Quaternion tilt=upper ? UpperTilt : LowerTilt;
        length/=(tilt*Vector3.forward).z;
        const int count=24;
        float width=2*(bore+thickness)*Mathf.Tan(Mathf.PI/count);
        for (int i=0;i<count;i++)
        {
            var rotation=tilt*Quaternion.Euler(0,0,i*360f/count);
            var center=new Vector3(PipeX,y,z)+rotation*Vector3.up*(bore+thickness/2);
            Decor("Pipe plate",null,center,new(width,thickness,length),finish).rotation=rotation;
        }
    }

    static void BuildDrain(Material iron,Material amber,Material sea,Transform water)
    {
        var rust=Paint("Oxide","963C1F");
        var steel=Paint("Galvanized","738688");
        var room=new GameObject("Кессон").transform;
        room.position=Vector3.down*H;
        Box("Floor",room,new(0,-.12f,.6f),new(12,.24f,12.6f),iron);
        foreach (int side in new[]{-1,1})
        {
            Box("Masonry",room,new(side*5.89f,1.73f,0),new(.22f,3.46f,11.8f),sea);
            Box("Bulkhead wall",room,new(side*3.5f,1.73f,5.8f),new(5,3.46f,.2f),sea);
            for (int j=-2;j<=2;j++)
            {
                Box("Buttress",room,new(side*5.64f,1.73f,j*2.35f),new(.3f,3.46f,.24f),iron);
                Decor("Tie",room,new(0,3.36f,j*2.35f),new(11.6f,.2f,.21f),iron);
            }
            Decor("Flood scale",room,new(side*1.3f,1,5.67f),new(.18f,2,.05f),iron);
            for(int j=1;j<=3;j++)
                Decor("Mark",room,new(side*1.3f,.4f*j,5.63f),new(.22f,.055f,.04f),j==3?rust:amber);
            Lamp(room,new(side*3.3f,2.4f,side*3.9f),new(.48f,.78f,1),8,8);
        }
        Box("Header",room,new(0,3,5.8f),new(2,.92f,.2f),sea);
        var door=Station(TowerStation.Type.Bulkhead,new(0,-H,5.8f)).transform;
        Box("Sealed steel",door,new(0,1.28f,0),new(2,2.56f,.24f),iron);
        foreach(int side in new[]{-1,1})
        {
            Decor("Inset",door,new(0,1.28f,side*.13f),new(1.7f,2.25f,.05f),steel);
            for(int i=0;i<5;i++)
                Decor("Rivet",door,new(side*.91f,.24f+.51f*i,-.13f),new(.07f,.07f,.05f),rust);
            Lamp(door,new(0,2.36f,side*.85f),new(1,.54f,.24f),4,3);
        }
        Box("Stem",door,new(0,1.37f,.24f),new(.13f,.13f,.24f),rust);
        for(int i=0;i<16;i++)
        {
            var rot=Quaternion.Euler(0,0,i*22.5f);
            Vector3 hub=new(0,1.37f,.36f);
            Box("Rusted rim",door,hub+rot*Vector3.up*.39f,new(.18f,.06f,.06f),rust).localRotation=rot;
            if (i%4==0)
                Box("Spoke",door,hub+rot*Vector3.up*.19f,new(.05f,.39f,.05f),rust).localRotation=rot;
        }

        Box("West jamb",room,new(-4.95f,1.73f,-5.8f),new(2.1f,3.46f,.2f),sea);
        Box("East jamb",room,new(1.65f,1.73f,-5.8f),new(8.7f,3.46f,.2f),sea);
        Box("Drain header",room,new(PipeX,2.33f,-5.8f),new(1.2f,2.26f,.2f),sea);
        Decor("Guide",room,new(PipeX,1.55f,-5.64f),new(.62f,.1f,.09f),amber);
        // Flat collision guides avoid catching the controller on plate seams.
        void Guide(Vector3 center,Vector3 size)
        {
            var shape=new GameObject("Drain clearance").AddComponent<BoxCollider>();
            center.y+=Floor(center.z)+H;
            shape.transform.SetPositionAndRotation(center,LowerTilt);
            shape.size=size;
        }
        Guide(new(PipeX,-H-.08f,-9.5f),new(1.2f,.16f,7.8f));
        Guide(new(PipeX,-H+1.24f,-9.5f),new(1.2f,.18f,7.6f));
        foreach(int side in new[]{-1,1})
            Guide(new(PipeX+side*.51f,-H+.56f,-9.5f),new(.12f,1.25f,7.6f));
        Tube(-7.7f,4.2f,.59f,.085f,steel);
        Tube(-12.1f,2.2f,.59f,.085f,steel);
        Tube(-5.63f,.16f,.59f,.3f,iron);
        foreach(float z in new[]{-7.4f,-9.68f,-11.12f,-12.94f})
            Tube(z,.09f,.575f,.08f,rust);
        var grate=Station(TowerStation.Type.Grate,new(PipeX,Floor(-13)+.56f,-13)).transform;
        grate.rotation=LowerTilt;
        for(int i=-3;i<=3;i++)
        {
            float span=2*Mathf.Sqrt(.36f-i*i*.0225f);
            Box("Bars",grate,new(i*.15f,0,0),new(.04f,span,.06f),iron);
            Box("Bars",grate,new(0,i*.15f,-.04f),new(span,.04f,.04f),iron);
        }
        Box("Beyond grate",grate,new(0,0,-.19f),new(1.3f,1.3f,.09f),sea);
        Lamp(grate,new(0,.19f,.6f),new(.28f,.68f,1),3,1);
        Lamp(null,new(PipeX,Floor(-7.8f)+.56f,-7.8f),new(.36f,.72f,.91f),3,1);

        var shaft=new GameObject("Скобы").transform;
        shaft.position=new(PipeX,-H,ShaftZ);
        float drop=-H-Floor(ShaftZ);
        Decor("Base",shaft,new(0,-drop-.05f,0),new(1.32f,.1f,1.24f),iron).rotation=LowerTilt;
        foreach(int side in new[]{-1,1})
        {
            Box("Lining",shaft,new(side*.65f,2.97f-drop/2,0),new(.1f,5.94f+drop,1.4f),iron);
            Box("Riser",shaft,new(0,2.69f,side*.65f),new(1.2f,3.22f,.1f),sea);
            Decor("Ladder",shaft,new(.51f,2.74f-drop/2,side*.28f),new(.06f,5.48f+drop,.06f),rust);
        }
        for(int i=0;i<16;i++)
            Decor("Rung",shaft,new(.49f,.31f-drop+i*.33f,0),new(.08f,.055f,.63f),i%4==2?amber:steel);
        Box("Cap",shaft,new(0,5.94f,0),new(1.4f,.12f,1.4f),iron);
        Box("Back",shaft,new(0,5.09f,-.65f),new(1.2f,1.58f,.1f),sea);
        Tube(-9.81f,.08f,.59f,.27f,iron);
        Tube(-10.99f,.08f,.59f,.27f,iron);
        Lamp(shaft,new(-.3f,1.2f,0),new(1,.56f,.23f),4,2);
        Lamp(shaft,new(-.32f,5.32f,0),new(.46f,.68f,1),5,3);
        Box("Upper casing",shaft,new(0,5.69f,.65f),new(1.2f,.5f,.1f),sea);
        Tube(-8.32f,3,.4f,.09f,steel,true);
        Tube(-9.8f,.14f,.4f,.5f,iron,true);
        Tube(-8.35f,.08f,.38f,.08f,rust,true);
        Tube(-6.82f,.16f,.4f,.22f,iron,true);
        // A shallow runoff channel on the low side of the waste chute.
        var wet=Paint("Runoff","37615E");
        wet.SetFloat("_Smoothness",.94f);
        Decor("Runoff",null,new(PipeX,Upper(-8.42f)-.37f,-8.42f),
            new(.24f,.016f,2.93f),wet).rotation=UpperTilt;
        var flow=new GameObject("Trickle").AddComponent<DrainFlow>();
        flow.water=water;
        flow.drops=new Transform[14];
        for(int i=0;i<flow.drops.Length;i++)
            flow.drops[i]=Decor("Droplet",flow.transform,new(PipeX,1,-9.9f),new(.018f,.05f,.018f),steel);
        var exit=Station(TowerStation.Type.Outlet,new(PipeX,Top,-6.89f));
        exit.gameObject.AddComponent<BoxCollider>().size=new(.81f,.81f,.1f);
    }

    static void CheckDrain(Transform water)
    {
        Bounds room=water.Find("Basement tide").GetComponent<Renderer>().bounds;
        Bounds drain=water.Find("Drain tide").GetComponent<Renderer>().bounds;
        if (Mathf.Abs(room.min.z-drain.max.z)>.001f || drain.min.z>-13 ||
            drain.min.x>PipeX-.59f || drain.max.x<PipeX+.59f ||
            Mathf.Abs(room.center.y-drain.center.y)>.001f)
            throw new System.Exception("Проверьте стык воды в подвале и сливе.");
        for(int i=0;i<=72;i++)
        {
            float z=-5.25f-i*.1f;
            Vector3 p=new(PipeX,Floor(Mathf.Min(z,Mouth)),z);
            if (Physics.CheckCapsule(p+Vector3.up*.35f,p+Vector3.up*.78f,.31f,1) ||
                !Physics.Raycast(p+Vector3.up*.1f,Vector3.down,out var ground,.2f,1) ||
                Mathf.Abs(ground.point.y-p.y)>.01f ||
                (i>=6 && !Physics.Raycast(p+Vector3.up*.1f,Vector3.up,1.5f,1)))
                throw new System.Exception("Проверьте проход на Ctrl у "+p);
        }
        void Expect(Vector3 p,Vector3 direction,TowerStation.Type type)
        {
            if (!Physics.Raycast(p,direction,out var hit,1.4f,1) ||
                hit.collider.GetComponentInParent<TowerStation>()?.type != type)
                throw new System.Exception("Нет преграды "+type);
        }
        Expect(new(PipeX,Floor(-12)+.56f,-12),Vector3.back,TowerStation.Type.Grate);
        Expect(new(0,-H+1.37f,5),Vector3.forward,TowerStation.Type.Bulkhead);
        Expect(new(0,-H+1.37f,7),Vector3.back,TowerStation.Type.Bulkhead);
        Expect(new(PipeX,Top,-6),Vector3.back,TowerStation.Type.Outlet);
    }
}
