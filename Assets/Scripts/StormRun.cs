using UnityEngine;
using UnityEngine.InputSystem;

public sealed class StormRun : MonoBehaviour
{
    public const float Storey = 3.7f;
    float Duration => 60f * LighthouseMenu.Minutes;
    QuartersInteraction player;
    Transform eyes;
    void Awake()
    {
        player = GetComponent<QuartersInteraction>();
        eyes = GetComponentInChildren<Camera>().transform;
    }
    public Transform water, lid;
    public const float LandingZ = 2.6f;
    public CarryItem[] parts;
    public Vector3[] sockets;
    public GameObject[] repairs;
    public static readonly string[] Names = { "Складное весло", "Заплатка", "Ключ от сарая", "Линза", "Керосин", "Спички" };
    public static readonly string[] Floors = { "Подвал", "Холл", "Галерея", "Фонарная" };
    readonly bool[] installed = new bool[6];
    // A unit is one full band. Captures consume the next still-dry mark.
    double bands;
    public bool Ended { get; private set; }


    void Start()
    {
        WaterLevel();
        for (int i = sockets.Length-1; i > 0; --i)
        {
            int j = Random.Range(0,i+1);
            (sockets[i],sockets[j]) = (sockets[j],sockets[i]);
        }
        for (int i = 0; i < parts.Length; ++i)
            parts[i].SetHome(sockets[i]);
    }

    public void Seal(bool introductory)
    {
        bands = introductory ? 0 : System.Math.Min(3,System.Math.Floor(bands)+1);
        WaterLevel();
    }

    public bool Flooded()
    {
        if (bands < 3) return false;
        End("Третья отметка", "Вода достигла красной черты. Насосная и причал затоплены.");
        return true;
    }

    void WaterLevel()
    {
        water.position = new Vector3(0,-Storey-.02f+.4f*(float)bands,0);
    }

    public string Station(bool beacon, ref CarryItem held, bool use)
    {
        int start = beacon ? 3 : 0;
        string title = beacon ? "Маячный огонь" : "Лодочный сарай";
        int part = held ? held.part : -1;
        if (part >= start && part < start+3 && !installed[part])
        {
            if (!use) return "ЛКМ  ·  Установить  ·  " + Names[part];
            installed[part] = true;
            repairs[part].SetActive(true);
            held.gameObject.SetActive(false);
            held = null;
            LighthouseNoise.Emit(transform.position, LighthouseNoise.Kind.Door);
            return "Готово  ·  " + Names[part];
        }
        for (int i = start; i < start+3; ++i)
            if (!installed[i]) return title + "  ·  Нужно " + (3 - Count(start)) + "  ·  Tab";
        if (use)
        {
            if (beacon) End("Ответный огонь", "Корабль заметил ваш сигнал. За вами выслали шлюпку.",true);
            else End("Через рифы", "Вы спустили лодку на воду и добрались до берега.",true);
        }
        return beacon ? "ЛКМ  ·  Подать сигнал кораблю" : "ЛКМ  ·  Спустить лодку";
    }

    int Count(int first) => (installed[first] ? 1 : 0) + (installed[first+1] ? 1 : 0) + (installed[first+2] ? 1 : 0);

    void End(string title, string summary, bool won=false)
    {
        Ended = true;
        GetComponent<LighthouseMenu>().Finish(title,summary,won);
    }

    void Update()
    {
        if (Ended || player.Captured || Time.timeScale == 0) return;
        if (LighthouseMenu.Explore)
        {
            var keys=Keyboard.current;
            if (keys!=null)
            {
                int change=(keys.upArrowKey.isPressed?1:0)-(keys.downArrowKey.isPressed?1:0);
                bands=System.Math.Clamp(bands+change*Time.deltaTime,0,3);
                WaterLevel();
            }
            return;
        }
        bands = System.Math.Min(3,bands+3.0*Time.deltaTime/Duration);
        WaterLevel();
        Flooded();
    }

    static string Floor(Vector3 point) => HousePlan.Room(point);

    void OnGUI()
    {
        if (Time.timeScale>0 && !HousePlan.Open && eyes.position.y<water.position.y)
        {
            float depth=water.position.y-eyes.position.y;
            Color previous=GUI.color;
            int order=GUI.depth;
            GUI.depth=100;
            GUI.color=new Color(.025f,.24f,.29f,.48f*Mathf.Clamp01(depth/.08f));
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
            GUI.color=previous;
            GUI.depth=order;
        }
        float mid = Screen.width*.5f, top = Screen.height*.5f;
        if (HousePlan.Open || player.Captured || Time.timeScale == 0) return;
        int s = Mathf.CeilToInt(Duration*(1-(float)bands/3));
        float x = Screen.width-312;
        Vector3 p = transform.position;
        if (LighthouseMenu.Explore)
            GUI.Box(new Rect(x,12,300,72),$"Осмотр   ·   {Floor(p)}\nM  План дома     Tab  Журнал\n↑ ↓  Вода    {(float)bands:F1} / 3");
        else
        {
            GUI.Box(new Rect(x,12,300,72),
                $"{Floor(p)}    ·    {s/60:00}:{s%60:00}    ·    M  План\nЗатопление    {(int)bands} / 3    ·    Tab  Журнал");
            for (int i=0;i<3;i++)
            {
                float left = x+10+i*95;
                GUI.color = new Color(.22f,.30f,.32f);
                GUI.DrawTexture(new Rect(left,62,90,12),Texture2D.whiteTexture);
                float fraction = Mathf.Clamp01((float)bands-i);
                GUI.color = i==2 ? new Color(1,.34f,.18f) : new Color(.18f,.76f,.91f);
                if (fraction>0) GUI.DrawTexture(new Rect(left,62,90*fraction,12),Texture2D.whiteTexture);
            }
            GUI.color = Color.white;
        }
        if (LighthouseMenu.Hints && p.y < -2 && p.z > -13 && p.z < 5.85f)
        {
            string hint = p.z < -5.6f ? "Перед решёткой найдите скобы и нажмите E" :
                "Напротив гермодвери — круглый слив. Присядьте на Ctrl";
            GUI.Box(new Rect(mid-250,94,500,35),hint);
        }
        if (LighthouseMenu.Hints && p.z > 5.85f && p.z < 9 && Mathf.Abs(p.x) < 1.65f)
        {
            int landing = Mathf.Clamp(Mathf.RoundToInt(p.y/Storey),-1,2);
            string down = landing > -1 ? "←  " + Floors[landing] : "";
            string up = landing < 2 ? Floors[landing+2] + "  →" : "";
            if (transform.forward.z < 0)
                GUI.Box(new Rect(mid-175,98,350,28), "Прямо  ·  " + Floor(p));
            else GUI.Box(new Rect(mid-175,98,350,28), down + "       " + up);
        }
        if (Keyboard.current == null || !Keyboard.current.tabKey.isPressed) return;
        GUI.Box(new Rect(mid-225,top-177,450,354),"Журнал смотрителя    /    Выберите один путь");
        for (int i=0; i<6; i++)
        {
            float y = top - 108 + 28*i + (i>=3 ? 42 : 0);
            if (i%3 == 0) GUI.Label(new Rect(mid-198,y-31,400,28),
                (i==0 ? "01    Лодка   /   Мастерская" : "02    Сигнал   /   Фонарная") + $"     {Count(i)}/3");
            GUI.Label(new Rect(mid-185,y,380,26), Names[i] + "    ·    " +
                (installed[i] ? "установлено" : parts[i].transform.parent ? "в руке" : Floor(parts[i].transform.position)));
        }
        GUI.Label(new Rect(mid-198,top+116,406,54),"E взять   ·   ЛКМ установить на месте побега\nПосле установки трёх деталей нажмите ЛКМ ещё раз.");
    }
}
