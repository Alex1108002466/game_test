using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class StormRun : MonoBehaviour
{
    public const float Storey = 3.7f;
    public const float Duration = 720;
    public Transform water;
    public CarryItem[] parts;
    public Vector3[] sockets;
    public GameObject[] repairs;
    public static readonly string[] Names = { "Складное весло", "Заплатка", "Ключ от сарая", "Линза", "Керосин", "Спички" };
    public static readonly string[] Floors = { "Подвал", "Жилой этаж", "Мастерская", "Фонарная" };
    readonly bool[] installed = new bool[6];
    int catches;
    float progress;
    string ending, detail;
    public bool Ended => ending != null;
    float Rate => 1 + .35f * catches;

    void Start()
    {
        for (int i = sockets.Length-1; i > 0; --i)
        {
            int j = Random.Range(0,i+1);
            (sockets[i],sockets[j]) = (sockets[j],sockets[i]);
        }
        for (int i = 0; i < parts.Length; ++i)
            parts[i].SetHome(sockets[i]);
    }

    public bool Capture()
    {
        if (++catches < 3) return false;
        End("Третья поимка", "Смотритель запер вас в насосной. Вода уже у порога.");
        return true;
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
            if (beacon) End("Ответный огонь", "Корабль заметил ваш сигнал. За вами выслали шлюпку.");
            else End("Через рифы", "Вы спустили лодку на воду и добрались до берега.");
        }
        return beacon ? "ЛКМ  ·  Подать сигнал кораблю" : "ЛКМ  ·  Спустить лодку";
    }

    int Count(int first) => (installed[first] ? 1 : 0) + (installed[first+1] ? 1 : 0) + (installed[first+2] ? 1 : 0);

    void End(string title, string text)
    {
        ending = title;
        detail = text;
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (Ended || Time.timeScale == 0) return;
        progress = Mathf.Min(1, progress + Time.deltaTime * Rate / Duration);
        water.position = new Vector3(0,-Storey + .12f + progress * 1.08f,0);
        if (progress >= 1)
            End("Маяк затоплен", "Насосная ушла под воду. Причал разрушен, огонь погас.");
    }

    static string Floor(float y) => Floors[Mathf.Clamp(Mathf.RoundToInt(y/Storey)+1,0,3)];

    void OnGUI()
    {
        float mid = Screen.width*.5f, top = Screen.height*.5f;
        if (Ended)
        {
            GUI.Box(new Rect(mid-250,top-85,500,170), ending);
            GUI.Label(new Rect(mid-225,top-48,450,50), detail);
            if (GUI.Button(new Rect(mid-190,top+22,180,40),"Новая попытка"))
            {
                Time.timeScale = 1;
                SceneManager.LoadScene(gameObject.scene.name);
            }
            if (GUI.Button(new Rect(mid+10,top+22,180,40),"Выйти"))
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }
            return;
        }
        if (Time.timeScale == 0) return;
        int s = Mathf.CeilToInt(Duration*(1-progress)/Rate);
        float x = Screen.width-312;
        GUI.Box(new Rect(x,12,300,68),
            $"{Floor(transform.position.y)}    ·    Прилив {s/60:00}:{s%60:00}    ×{Rate:0.##}\nПоимки {catches}/3   ·   Tab  Журнал");
        GUI.color = new Color(.22f,.78f,.9f);
        GUI.DrawTexture(new Rect(x+10,66,280*progress,5),Texture2D.whiteTexture);
        GUI.color = Color.white;
        Vector3 p = transform.position;
        if (p.z > 5 && p.z < 9 && Mathf.Abs(p.x) < 1.65f)
        {
            int landing = Mathf.Clamp(Mathf.RoundToInt(p.y/Storey),-1,2);
            string down = landing > -1 ? "←  " + Floors[landing] : "";
            string up = landing < 2 ? Floors[landing+2] + "  →" : "";
            if (transform.forward.z < 0)
                GUI.Box(new Rect(mid-175,98,350,28), "Прямо  ·  " + Floor(p.y));
            else GUI.Box(new Rect(mid-175,98,350,28), down + "       " + up);
        }
        if (Keyboard.current == null || !Keyboard.current.tabKey.isPressed) return;
        GUI.Box(new Rect(mid-225,top-177,450,354),"Журнал смотрителя    /    Выберите один путь");
        for (int i=0; i<6; i++)
        {
            float y = top - 108 + 28*i + (i>=3 ? 42 : 0);
            if (i%3 == 0) GUI.Label(new Rect(mid-198,y-31,400,28),
                (i==0 ? "01    Лодка   /   Подвал" : "02    Сигнал   /   Фонарная") + $"     {Count(i)}/3");
            GUI.Label(new Rect(mid-185,y,380,26), Names[i] + "    ·    " +
                (installed[i] ? "установлено" : parts[i].transform.parent ? "в руке" : Floor(parts[i].transform.position.y)));
        }
        GUI.Label(new Rect(mid-198,top+116,406,54),"E взять   ·   ЛКМ установить на месте побега\nПосле установки трёх деталей нажмите ЛКМ ещё раз.");
    }
}
