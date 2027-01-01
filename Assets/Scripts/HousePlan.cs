using UnityEngine;
using UnityEngine.InputSystem;

public sealed class HousePlan : MonoBehaviour
{
    QuartersInteraction player;
    GUIStyle style;
    public static bool Open => Keyboard.current != null && Keyboard.current.mKey.isPressed;
    void Awake() => player = GetComponent<QuartersInteraction>();

    public static string Room(Vector3 p)
    {
        if (p.z < -6.9f && Mathf.Abs(p.x)<5) return p.y < -2 ? "Водоотвод" : p.z < -12 ? "Мастерская" : "Мостик";
        if (p.z>7) return "Винтовая лестница";
        if (p.y < -1.85f) return "Подвал";
        if (p.y > 5.55f) return "Фонарная";
        if (Mathf.Abs(p.x)>12.5f) return p.x<0 ? "Западная лестница" : "Восточная лестница";
        bool upstairs=p.y>1.85f;
        if (Mathf.Abs(p.x)<5.6f) return upstairs ? "Галерея" : p.z>0 ? "Главный холл" : "Вестибюль";
        if (p.x<0) return upstairs ? (p.z>0 ? "Спальня" : "Радиорубка") : (p.z>0 ? "Кухня" : "Столовая");
        return upstairs ? (p.z>0 ? "Штурманская" : "Архив") : (p.z>0 ? "Читальня" : "Лазарет");
    }

    static void Paint(Rect r,Color color)
    {
        GUI.color=color;
        GUI.DrawTexture(r,Texture2D.whiteTexture);
        GUI.color=Color.white;
    }

    void OnGUI()
    {
        if (!Open || Time.timeScale==0 || player.Captured) return;
        var old=GUI.matrix;
        float scale=Mathf.Min(Screen.width/860f,Screen.height/620f);
        GUI.matrix=Matrix4x4.TRS(new Vector3(Screen.width*.5f,Screen.height*.5f,0),Quaternion.identity,Vector3.one*scale);
        GUI.depth=-80;
        style ??= new GUIStyle(GUI.skin.label) { alignment=TextAnchor.MiddleCenter,fontSize=16 };
        Vector3 p=transform.position;
        bool upper=p.y>StormRun.Storey*.5f;
        Color wall=new(.68f,.78f,.76f), gold=new(1,.7f,.28f), ink=new(.04f,.085f,.1f);
        Paint(new Rect(-420,-300,840,600),ink);
        if (p.y < -1.85f && p.z<5.8f)
        {
            // Rotate the basement so the pipe runs left as in the sketch.
            GUI.Label(new Rect(-395,-286,790,34),"ПОДВАЛ     ·     "+Room(p),style);
            Paint(new Rect(-162,-162,324,324),wall);
            Paint(new Rect(-158,-158,316,316),new Color(.095f,.19f,.21f));
            Paint(new Rect(-364,-109,210,34),wall);
            Paint(new Rect(-360,-105,210,26),ink);
            for (int j=0;j<4;j++) Paint(new Rect(-305+9*j,-106,3,28),gold);
            Paint(new Rect(158,-28,6,56),gold);
            GUI.Label(new Rect(-414,-147,108,32),"Решётка",style);
            GUI.Label(new Rect(-350,-65,135,32),"Скобы  ·  E",style);
            GUI.Label(new Rect(-116,56,232,32),"Кессон",style);
            GUI.Label(new Rect(170,-32,240,64),"Гермодверь закрыта\nЗа ней винтовая лестница",style);
            GUI.Label(new Rect(-395,235,790,34),"Ctrl  ·  Войти в слив      E  ·  Пролезть в дом      M  ·  Закрыть",style);
            Vector2 dot=new(p.z*28,p.x*28);
            Paint(new Rect(dot.x-6,dot.y-6,12,12),gold);
            Paint(new Rect(dot.x+15*transform.forward.z-3,dot.y+15*transform.forward.x-3,6,6),Color.white);
            GUI.matrix=old;
            GUI.depth=0;
            return;
        }
        GUI.Label(new Rect(-395,-286,790,34),"ДОМ НА МЫСЕ    /    "+(upper?"ВЕРХНИЙ":"НИЖНИЙ")+" ЭТАЖ     ·     "+Room(p),style);
        GUI.Label(new Rect(-200,-240,400,34),"Винтовая лестница  ·  подвал и маяк",style);
        Rect Area(float x,float z,float w,float d) => new(24*(x-w/2),-24*(z+d/2),w*24,d*24);
        void Line(float x,float z,float w,float d) => Paint(Area(x,z,w,d),wall);
        void Mark(float x,float z,string value) => GUI.Label(Area(x,z,6.8f,1.3f),value,style);
        Paint(Area(0,0,30,14),new Color(.095f,.19f,.21f));
        foreach (int side in new[]{-1,1})
        {
            Paint(Area(13.75f*side,0,2.5f,6.6f),new Color(.21f,.31f,.33f));
            for(int j=-4;j<=4;j++) Line(13.75f*side,j*.64f,1.98f,.055f);
            Line(side*15,0,.1f,14);
            Line(side*8.05f,7,13.9f,.1f);
            Line(side*8.05f,-7,13.9f,.1f);
            Line(side*5.6f,0,.1f,6.6f);
            Line(side*12.5f,0,.1f,6.6f);
            foreach (int end in new[]{-1,1})
            {
                Line(side*5.6f,end*6.4f,.1f,1.2f);
                Mark(side*9,end*3.4f,Room(new Vector3(side*9,upper ? StormRun.Storey : 0,end*3.4f)));
            }
            Line(side*6.88f,0,2.56f,.1f);
            Line(side*11.15f,0,2.7f,.1f);
            Paint(Area(side*11.135f,0,1.25f,.19f),gold);
            if (upper) Line(side*3.45f,0,4.5f,.1f);
            else
            {
                Line(side*1.98f,0,2.2f,.1f);
                Line(side*5.15f,0,1,.1f);
            }
        }
        if (upper)
        {
            Line(0,-7,2.2f,.1f);
            Paint(Area(0,2.65f,5,3.1f),ink);
            Mark(0,2.65f,"Проём");
        }
        else
        {
            Mark(0,3.2f,"Холл");
            Paint(Area(0,0,1.8f,.19f),gold);
        }
        Mark(0,-3.3f,upper ? "Галерея" : "Вестибюль");
        GUI.Label(new Rect(-300,178,600,34),upper ? "На первом этаже — мостик к мастерской" : "Мостик   →   Мастерская с лодкой",style);
        GUI.Label(new Rect(-400,235,800,38),"Золотая линия — лаз на Ctrl     ·     Полосы — лестница     ·     M — закрыть",style);
        if (p.y>-1.85f && p.y<5.55f && Mathf.Abs(p.z)<=7)
        {
            Paint(Area(p.x,p.z,.48f,.48f),gold);
            var f=transform.forward;
            Paint(Area(p.x+.5f*f.x,p.z+.5f*f.z,.2f,.2f),Color.white);
        }
        GUI.matrix=old;
        GUI.depth=0;
    }
}
