using UnityEngine;

public static partial class LighthouseLevel
{
    const float PipeX = DrainPassage.X, ShaftZ = DrainPassage.Z;
    const float BottomAxis = -H+.56f, TopAxis = DrainPassage.Top;

    // Tangential plates leave a circular bore. Short, thick sections form flanges.
    static void Tube(float y,float z,float length,float bore,float thickness,Material finish)
    {
        const int count=24;
        float width=2*(bore+thickness)*Mathf.Tan(Mathf.PI/count);
        for (int i=0;i<count;i++)
        {
            var rotation=Quaternion.Euler(0,0,i*360f/count);
            var center=new Vector3(PipeX,y,z)+rotation*Vector3.up*(bore+thickness/2);
            Decor("Pipe plate",null,center,new(width,thickness,length),finish).rotation=rotation;
        }
    }

    static void BuildDrain(Material iron,Material amber,Material sea)
    {
        var rust=Paint("Oxide","963C1F");
        var steel=Paint("Galvanized","738688");
        var room=new GameObject("Кессон").transform;
        room.position=Vector3.down*H;
        Box("Floor",room,new(0,-.12f,0),new(12,.24f,13.8f),iron);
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
            shape.transform.position=center;
            shape.size=size;
        }
        Guide(new(PipeX,-H-.08f,-10),new(1.2f,.16f,7));
        Guide(new(PipeX,-H+1.24f,-9.5f),new(1.2f,.18f,7.6f));
        foreach(int side in new[]{-1,1})
            Guide(new(PipeX+side*.51f,BottomAxis,-9.5f),new(.12f,1.25f,7.6f));
        Tube(BottomAxis,-7.7f,4.2f,.59f,.085f,steel);
        Tube(BottomAxis,-12.1f,2.2f,.59f,.085f,steel);
        Tube(BottomAxis,-5.63f,.16f,.59f,.3f,iron);
        foreach(float z in new[]{-7.4f,-9.68f,-11.12f,-12.94f})
            Tube(BottomAxis,z,.09f,.575f,.08f,rust);
        var grate=Station(TowerStation.Type.Grate,new(PipeX,BottomAxis,-13)).transform;
        for(int i=-3;i<=3;i++)
        {
            float span=2*Mathf.Sqrt(.36f-i*i*.0225f);
            Box("Bars",grate,new(i*.15f,0,0),new(.04f,span,.06f),iron);
            Box("Bars",grate,new(0,i*.15f,-.04f),new(span,.04f,.04f),iron);
        }
        Box("Beyond grate",grate,new(0,0,-.19f),new(1.3f,1.3f,.09f),sea);
        Lamp(grate,new(0,.19f,.6f),new(.28f,.68f,1),3,1);
        Lamp(null,new(PipeX,BottomAxis,-7.8f),new(.36f,.72f,.91f),3,1);

        var shaft=new GameObject("Скобы").transform;
        shaft.position=new(PipeX,-H,ShaftZ);
        Box("Base",shaft,new(0,-.05f,0),new(1.32f,.1f,1.2f),iron);
        foreach(int side in new[]{-1,1})
        {
            Box("Lining",shaft,new(side*.65f,2.97f,0),new(.1f,5.94f,1.4f),iron);
            Box("Riser",shaft,new(0,2.95f,side*.65f),new(1.2f,3.5f,.1f),sea);
            Decor("Ladder",shaft,new(.51f,2.74f,side*.28f),new(.06f,5.48f,.06f),rust);
        }
        for(int i=0;i<16;i++)
            Decor("Rung",shaft,new(.49f,.31f+i*.33f,0),new(.08f,.055f,.63f),i%4==2?amber:steel);
        Box("Cap",shaft,new(0,5.94f,0),new(1.4f,.12f,1.4f),iron);
        Box("Back",shaft,new(0,5.29f,-.65f),new(1.2f,1.18f,.1f),sea);
        Tube(BottomAxis,-9.81f,.08f,.59f,.27f,iron);
        Tube(BottomAxis,-10.99f,.08f,.59f,.27f,iron);
        Lamp(shaft,new(-.3f,1.2f,0),new(1,.56f,.23f),4,2);
        Lamp(shaft,new(-.32f,5.32f,0),new(.46f,.68f,1),5,3);
        Tube(TopAxis,-8.32f,3,.4f,.09f,steel);
        Tube(TopAxis,-9.8f,.14f,.4f,.5f,iron);
        Tube(TopAxis,-8.35f,.08f,.38f,.08f,rust);
        Tube(TopAxis,-6.82f,.16f,.4f,.22f,iron);
        var exit=Station(TowerStation.Type.Outlet,new(PipeX,TopAxis,-6.89f));
        exit.gameObject.AddComponent<BoxCollider>().size=new(.81f,.81f,.1f);
    }

    static void CheckDrain()
    {
        for(int i=0;i<=72;i++)
        {
            Vector3 p=new(PipeX,-H,-5.25f-i*.1f);
            if (Physics.CheckCapsule(p+Vector3.up*.35f,p+Vector3.up*.78f,.31f,1) ||
                !Physics.Raycast(p+Vector3.up*.1f,Vector3.down,.2f,1) ||
                (i>=6 && !Physics.Raycast(p+Vector3.up*.1f,Vector3.up,1.5f,1)))
                throw new System.Exception("Проверьте проход на Ctrl у "+p);
        }
        void Expect(Vector3 p,Vector3 direction,TowerStation.Type type)
        {
            if (!Physics.Raycast(p,direction,out var hit,1.4f,1) ||
                hit.collider.GetComponentInParent<TowerStation>()?.type != type)
                throw new System.Exception("Нет преграды "+type);
        }
        Expect(new(PipeX,BottomAxis,-12),Vector3.back,TowerStation.Type.Grate);
        Expect(new(0,-H+1.37f,5),Vector3.forward,TowerStation.Type.Bulkhead);
        Expect(new(0,-H+1.37f,7),Vector3.back,TowerStation.Type.Bulkhead);
        Expect(new(PipeX,TopAxis,-6),Vector3.back,TowerStation.Type.Outlet);
    }
}
