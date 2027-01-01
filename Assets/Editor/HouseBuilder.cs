using UnityEngine;

public static partial class LighthouseLevel
{
    // Central hall, paired wings and two opposing flights around the light well.
    static void House(Material iron, Material oak, Material pine,
        Material blue, Material linen, Material glow, Material glass, SlidingDoor[] doors)
    {
        var wine = Paint("Oxblood","723432");
        var moss = Paint("Moss","40534C");
        var gold = Paint("Old gold","BE914C");
        var ebony = Paint("Walnut","392620");
        var paper = Paint("Paper","C3AE87");
        var root = new GameObject("Дом на мысе").transform;
        void Wall(float x,float y,float z,float w,float d, Material finish)
        {
            Box("Wall",root,new(x,y+1.74f,z),new(w,3.48f,d),finish);
            Decor("Skirting",root,new(x,y+.13f,z),new(w+.04f,.25f,d+.04f),ebony);
            Decor("Dado",root,new(x,y+1.08f,z),new(w+.035f,.055f,d+.035f),gold);
        }
        void Deck(float x,float y,float z,float w,float d)
        {
            Box("Deck",root,new(x,y-.12f,z),new(w,.24f,d),oak);
        }
        void Rail(float x,float z,float width,float depth)
        {
            Box("Handrail",root,new(x,H+.98f,z),new(width,.1f,depth),ebony);
            int count = Mathf.CeilToInt(Mathf.Max(width,depth)/.28f);
            for (int i=0;i<=count;i++)
            {
                float t = (float)i/count-.5f;
                Box("Baluster",root,new(x+t*(width-.08f),H+.48f,z+t*(depth-.08f)),
                    new(.055f,.96f,.055f),iron);
            }
        }
        void Shelf(float x,float y,float z,Material accent)
        {
            Box("Bookcase",root,new(x,y+1.34f,z),new(2.6f,2.68f,.42f),ebony);
            for(int j=0;j<5;j++)
            {
                Decor("Shelf",root,new(x,y+.18f+j*.48f,z-.3f),new(2.64f,.065f,.3f),pine);
                for(int k=0;k<12;k++)
                {
                    float h=.24f+.035f*((k+3*j)%6);
                    Decor("Binding",root,new(x-1.11f+k*.2f,y+.21f+j*.48f+h/2,z-.29f),
                        new(.174f,h,.17f),k%4==0 ? gold : k%3==0 ? accent : oak);
                }
            }
        }
        void Table(float x,float y,float z,float w,float d)
        {
            Box("Table",root,new(x,y+.87f,z),new(w,.15f,d),pine);
            foreach(float a in new[]{-.42f,.42f}) foreach(float b in new[]{-.38f,.38f})
                Box("Leg",root,new(x+a*w,y+.4f,z+b*d),new(.12f,.8f,.12f),ebony);
        }
        // Upper floor, with a rectangular opening above the trapdoor.
        Deck(0,H,-2.95f,25,8.1f);
        Deck(0,H,5.6f,25,2.8f);
        Rail(0,1.1f,5,.1f);
        Rail(0,4.2f,5,.1f);
        Wall(0,H,-6.94f,30,.18f,moss);
        foreach (int side in new[]{-1,1})
        {
            int s=side;
            Deck(s*11,0,0,8,14);
            Deck(s*7.5f,H,2.65f,10,3.1f);
            Deck(s*11,2*H,0,8,14);
            Rail(2.5f*s,2.65f,.1f,3.1f);
            if (s>0) Wall(8.05f,0,-6.94f,13.9f,.18f,blue);
            else
            {
                // Leave a 0.8 m opening in the west half of the vestibule wall.
                Wall(-9.35f,0,-6.94f,11.3f,.18f,blue);
                Wall(-2,0,-6.94f,1.8f,.18f,blue);
                Box("Sill",root,new(-3.3f,.6f,-6.94f),new(.8f,1.2f,.18f),blue);
                Box("Lintel",root,new(-3.3f,2.74f,-6.94f),new(.8f,1.48f,.18f),blue);
            }
            // West flight rises north, east flight rises south.
            for(int i=0;i<22;i++)
            {
                float y=(i+1)*H/22;
                float z=-s*(-3.3f+(i+.5f)*.3f);
                Box("Stair",root,new(s*13.75f,y/2,z),new(2.5f,y,.302f),oak);
                Decor("Tread edge",root,new(s*13.75f,y+.004f,z+s*.123f),new(2.43f,.008f,.04f),gold);
            }
            foreach(int end in new[]{-1,1}) Deck(s*13.75f,H,end*5.15f,2.5f,3.7f);
            Rail(s*13.75f,s*3.3f,2.5f,.12f);
            Wall(s*12.5f,0,0,.18f,6.6f,ebony);
            Rail(s*12.5f,0,.12f,6.6f);
            Wall(s*3.45f,H,0,4.5f,.2f,moss);
            for(int storey=0;storey<2;storey++)
            {
                float y=storey*H;
                Material tint=s<0 ? (storey==0 ? moss : wine) : (storey==0 ? wine : blue);
                Wall(s*14.96f,y,0,.19f,14,tint);
                Wall(s*8.05f,y,6.94f,13.9f,.18f,tint);
                Wall(s*5.6f,y,0,.2f,6.6f,tint);
                foreach(int end in new[]{-1,1})
                {
                    Wall(s*5.6f,y,end*6.4f,.2f,1.2f,tint);
                    Box("Arch",root,new(s*5.6f,y+2.99f,end*4.55f),new(.23f,1,2.5f),ebony);
                    float z=end*6.77f;
                    if (s>0 || end>0 || storey>0)
                    {
                        Box("Glass",root,new(s*3.3f,y+1.96f,z),new(1.48f,1.96f,.06f),glass);
                        Decor("Mullion",root,new(s*3.3f,y+1.96f,z-end*.06f),new(.085f,2,.08f),iron);
                        Decor("Transom",root,new(s*3.3f,y+1.96f,z-end*.06f),new(1.5f,.08f,.08f),iron);
                    }
                    Lamp(root,new(3.2f*s,y+2,end*6.34f),new(.38f,.65f,.92f),5.6f,4);
                    float x=s*8.92f, center=end*3.54f;
                    Decor("Rug border",root,new(x,y+.012f,center),new(4.5f,.014f,4.1f),gold);
                    Decor("Rug",root,new(x,y+.023f,center),new(4.32f,.012f,3.92f),tint);
                    Decor("Pendant",root,new(x,y+2.8f,center),new(.04f,1.3f,.04f),iron);
                    Decor("Lamp",root,new(x,y+2.25f,center),new(.34f,.3f,.34f),glow);
                    Lamp(root,new(x,y+2.1f,center),new(1,.65f,.35f),7,6);
                    Lamp(root,new(s*13.6f,y+2.7f,end*4.6f),new(.42f,.74f,1),6,4);
                }
                // A full-size sliding door and a low bypass at the back of each wing.
                Wall(6.88f*s,y,0,2.56f,.2f,tint);
                Wall(10.15f*s,y,0,.7f,.2f,tint);
                Wall(12.12f*s,y,0,.7f,.2f,tint);
                Box("Crawlspace",root,new(11.135f*s,y+2.37f,0),new(1.29f,2.2f,.34f),ebony);
                Decor("Brass strip",root,new(11.135f*s,y+1.34f,0),new(1.29f,.062f,.36f),gold);
                Box("Door rail",root,new(8.98f*s,y+2.89f,0),new(1.65f,1.18f,.21f),ebony);
                var door=new GameObject("Wing door").AddComponent<SlidingDoor>();
                door.transform.position=new(8.98f*s,y+1.15f,-.21f);
                door.travel=Vector3.left*(s*1.72f);
                Box("Panel",door.transform,Vector3.zero,new(1.68f,2.3f,.14f),oak).gameObject.layer=3;
                foreach(float f in new[]{-1f,1f})
                {
                    Decor("Inset",door.transform,new(0,.35f,f*.08f),new(1.35f,1.14f,.02f),pine);
                    Decor("Handle",door.transform,new(s*.61f,-.18f,f*.12f),new(.08f,.37f,.09f),gold);
                }
                doors[2+2*storey+(s>0?1:0)]=door;
            }
        }

        // North-west galley, south-west mess, north-east reading room, south-east infirmary.
        Box("Range",root,new(-8.8f,.62f,6.23f),new(4.6f,1.24f,.94f),iron);
        for(int i=0;i<5;i++)
            Decor("Hotplate",root,new(-10.45f+i*.82f,1.26f,6.18f),new(.58f,.05f,.58f),ebony);
        Box("Extractor",root,new(-8.8f,2.91f,6.23f),new(3.6f,.87f,.9f),iron);
        Table(-8.75f,0,3.12f,2.9f,1.04f);
        Table(-8.75f,0,-3.6f,1.24f,3.18f);
        foreach(int s in new[]{-1,1})
        {
            Box("Bench",root,new(-8.75f+s*1.16f,.26f,-3.6f),new(.39f,.52f,2.44f),oak);
            for(int j=-1;j<=1;j++)
                Decor("Plate",root,new(-8.75f+s*.35f,.97f,-3.6f+j),new(.32f,.04f,.32f),linen);
        }
        Shelf(8.6f,0,6.51f,wine);
        Shelf(8.6f,H,6.51f,blue);
        Table(8.1f,0,2.8f,2.45f,1.12f);
        Table(8,H,2.95f,2.54f,1.12f);
        Decor("Chart",root,new(8,H+.96f,2.95f),new(2,.025f,.84f),paper);
        foreach(var bed in new Vector3[]{new(7,0,-2.4f),new(-7.3f,H,2.4f),new(-10,H,2.4f)})
        {
            Box("Bunk",root,bed+Vector3.up*.29f,new(1.18f,.58f,2.25f),oak);
            Box("Blanket",root,bed+Vector3.up*.66f,new(1.16f,.16f,2.2f),blue);
            Decor("Pillow",root,bed+new Vector3(0,.81f,.72f),new(.93f,.17f,.52f),linen);
        }
        Box("Medicine cabinet",root,new(8.3f,1.56f,-6.54f),new(2.2f,1.8f,.47f),linen);
        Decor("Cross",root,new(8.3f,1.56f,-6.28f),new(.74f,.17f,.05f),wine);
        Decor("Cross",root,new(8.3f,1.56f,-6.28f),new(.17f,.74f,.05f),wine);
        Table(-8.25f,H,-3.6f,2.55f,1.12f);
        Box("Receiver",root,new(-8.25f,H+1.3f,-3.6f),new(1.5f,.72f,.66f),iron);
        for(int i=0;i<5;i++)
            Decor("Dial",root,new(-8.8f+i*.27f,H+1.36f,-3.25f),new(.14f,.09f,.055f),glow);
        for(int i=0;i<3;i++)
            Box("Archive",root,new(6.8f+i*1.58f,H+.97f,-2.92f),new(.58f,1.94f,2.56f),oak);
        // Suspended light over the well and a runner between the stair doors.
        Decor("Chain",root,new(0,6.31f,2.62f),new(.045f,1.72f,.045f),iron);
        Decor("Chandelier",root,new(0,5.46f,2.62f),new(2.7f,.1f,.12f),ebony);
        foreach(int i in new[]{-1,0,1})
            Decor("Glass",root,new(i,5.66f,2.62f),new(.24f,.4f,.24f),glow);
        Lamp(root,new(0,5.15f,2.62f),new(1,.66f,.32f),8,9);
        Lamp(root,new(0,H+2,-3),new(.46f,.68f,.92f),8,6);
        Decor("Runner",root,new(0,.02f,-4.55f),new(1.76f,.015f,4.42f),wine);
    }
}
