using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public sealed class LighthouseMenu : MonoBehaviour
{
    enum Page { Main, Play, Pause, Settings, Guide, Ending }
    public TextAsset imageFile;
    Texture2D coast;
    public static int Difficulty { get; private set; }
    public static float Sensitivity { get; private set; }
    public static bool Hints { get; private set; }
    public static bool Flashes { get; private set; }
    public static int Minutes => Difficulty == 0 ? 16 : Difficulty == 1 ? 12 : 9;
    public static float Speed => Difficulty == 0 ? .8f : Difficulty == 1 ? 1f : 1.15f;
    public static float Hearing => Difficulty == 0 ? .7f : Difficulty == 1 ? 1f : 1.25f;
    static readonly string[] Modes = { "Лёгкая", "Обычная", "Сложная" };
    static readonly Color Gold = new(1,.75f,.39f);
    static readonly Color Mist = new(.7f,.83f,.83f);
    static readonly Color Ink = new(.03f,.085f,.1f);
    public static bool Explore { get; private set; }
    static bool replay;
    Page page, parent;
    GUIStyle text;
    float left;
    string result, detail;
    bool won;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ClearReplay() { replay = false; Explore = false; }

    void Awake()
    {
        if (!imageFile) imageFile = Resources.Load<TextAsset>("CoastImage");
        coast = new Texture2D(2,2,TextureFormat.RGBA32,false,false);
        if (!imageFile || !ImageConversion.LoadImage(coast,imageFile.bytes,true))
            Debug.LogError("Не удалось прочитать CoastImage.bytes");
        coast.wrapMode = TextureWrapMode.Clamp;
        Difficulty = Mathf.Clamp(PlayerPrefs.GetInt("mode",1),0,2);
        AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat("volume",.8f));
        Sensitivity = Mathf.Clamp(PlayerPrefs.GetFloat("look",.095f),.025f,.25f);
        Hints = PlayerPrefs.GetInt("hints",1)!=0;
        Flashes = PlayerPrefs.GetInt("flashes",1)!=0;
        Switch(replay ? Page.Play : Page.Main);
        replay = false;
    }

    void Save()
    {
        PlayerPrefs.SetInt("mode",Difficulty);
        PlayerPrefs.SetFloat("volume",AudioListener.volume);
        PlayerPrefs.SetFloat("look",Sensitivity);
        PlayerPrefs.SetInt("hints",Hints ? 1 : 0);
        PlayerPrefs.SetInt("flashes",Flashes ? 1 : 0);
        PlayerPrefs.Save();
    }

    void Switch(Page target)
    {
        if (target == Page.Settings || target == Page.Guide) parent = page;
        page = target;
        bool playing = page == Page.Play;
        Time.timeScale = playing ? 1 : 0;
        AudioListener.pause = !playing;
        Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !playing;
    }

    void Back()
    {
        if (page == Page.Settings || page == Page.Guide) { Save(); Switch(parent); }
        else if (page == Page.Pause) Switch(Page.Play);
        else if (page == Page.Play) Switch(Page.Pause);
    }

    void OnApplicationFocus(bool focus)
    {
        if (!focus && page == Page.Play) Switch(Page.Pause);
    }

    void OnDestroy() { if (coast) Destroy(coast); }

    void OnDisable()
    {
        Time.timeScale = 1;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Back();
    }

    public void Finish(string title, string summary, bool victory)
    {
        result = title;
        detail = summary;
        won = victory;
        Switch(Page.Ending);
    }

    void Reload(bool start)
    {
        Save();
        replay = start;
        if (!start) Explore = false;
        SceneManager.LoadScene(gameObject.scene.name);
    }

    static void Fill(Rect area,Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(area,Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void Label(string value,float y,int size,Color color,float width=510,float height=45,
        float offset=0,bool strong=false)
    {
        text.fontSize = size;
        text.normal.textColor = color;
        text.fontStyle = strong ? FontStyle.Bold : FontStyle.Normal;
        GUI.Label(new Rect(left+offset,y,width,height),value,text);
    }

    bool Button(string title,float y,bool accent=false,float offset=0,float width=390)
    {
        var rect = new Rect(left+offset,y,width,46);
        bool over = rect.Contains(Event.current.mousePosition);
        Fill(rect,over ? Color.white : accent ? Gold : new Color(.08f,.16f,.18f,.95f));
        Label(title,y,17,over || accent ? Ink : Color.white,width-22,46,offset+16,true);
        return GUI.Button(rect,GUIContent.none,GUIStyle.none);
    }

    void Heading(string category,string title)
    {
        Fill(new Rect(left,85,40,2),Gold);
        Label(category,95,14,Gold);
        Label(title,141,39,Color.white,575,68,0,true);
    }

    void OnGUI()
    {
        if (page == Page.Play) return;
        text ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, wordWrap = true };
        var old = GUI.matrix;
        // Paint the PNG in physical screen space before transforming the controls.
        // Never paint a full-screen colour layer on top of the illustration.
        GUI.color = Color.white;
        if (page != Page.Pause)
            GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),coast,ScaleMode.StretchToFill,false);
        else Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.01f,.045f,.055f,.87f));
        float scale = Mathf.Min(Screen.width/980f,Screen.height/720f);
        left = Screen.width/scale*.078f;
        GUI.matrix = Matrix4x4.TRS(new Vector3(0,(Screen.height-720*scale)/2,0),Quaternion.identity,Vector3.one*scale);

        switch(page)
        {
            case Page.Main:
                Heading("СЕВЕРНЫЙ БЕРЕГ     /     03:17","СМОТРИТЕЛЬ");
                Label("МАЯКА",191,57,Color.white,510,72,0,true);
                Label("Сложность",280,16,Mist);
                for (int i=0;i<3;i++)
                    if (Button(Modes[i],326,i==Difficulty,132*i,126)) { Difficulty=i; Save(); }
                string danger = Difficulty==0 ? "Слабый слух, медленная погоня" :
                    Difficulty==1 ? "Обычный слух и скорость" : "Острый слух, быстрая погоня";
                Label($"{Minutes} мин. до прилива   ·   {danger}",380,15,Mist);
                if (Button("Начать игру",428,true)) { Explore=false; Switch(Page.Play); }
                if (Button("Осмотр с подвала   ·   без врага и прилива",480)) { Explore=true; Switch(Page.Play); }
                if (Button("Настройки",532)) Switch(Page.Settings);
                if (Button("Как играть",584)) Switch(Page.Guide);
                if (Button("Выйти",636)) Quit();
                break;
            case Page.Pause:
                Heading("СМОТРИТЕЛЬ МАЯКА     /     " + Modes[Difficulty],"Пауза");
                if (Button("Продолжить    ·    Esc",248,true)) Switch(Page.Play);
                if (Button("Настройки",302)) Switch(Page.Settings);
                if (Button("Как играть",356)) Switch(Page.Guide);
                if (Button("Начать заново",410)) Reload(true);
                if (Button("Завершить игру и выйти в меню",464)) Reload(false);
                if (Button("Выйти на рабочий стол",518)) Quit();
                break;
            case Page.Settings:
                Heading("СМОТРИТЕЛЬ МАЯКА","Настройки");
                Label($"Общая громкость   ·   {AudioListener.volume:P0}",230,18,Color.white);
                AudioListener.volume = GUI.HorizontalSlider(new Rect(left,281,390,24),AudioListener.volume,0,1);
                Label($"Чувствительность мыши   ·   {Sensitivity/.095f:F2}×",313,18,Color.white);
                Sensitivity = GUI.HorizontalSlider(new Rect(left,364,390,24),Sensitivity,.025f,.25f);
                if (Button("Подсказки    /    " + (Hints ? "вкл." : "выкл."),417)) Hints=!Hints;
                if (Button("Вспышки молний    /    " + (Flashes ? "вкл." : "выкл."),471)) Flashes=!Flashes;
                if (Button("Сохранить и вернуться",575,true)) Back();
                break;
            case Page.Guide:
                Heading("СМОТРИТЕЛЬ МАЯКА","Как играть");
                Label("Присядьте в сливе на Ctrl. У скоб нажмите E, чтобы попасть в дом. Почините лодку в мастерской или зажгите маяк.",218,18,Color.white,444,103);
                Label("Смотритель видит и слышит вас. Прилив растёт сам. Поимка поднимает воду до следующей отметки. На третьей вы погибнете.",320,18,Mist,444,100);
                Label("WASD    Ходьба       Ctrl    Присесть\nE    Предметы, двери, шкаф, скобы\nЛКМ    Установить деталь или ударить в колокол\nG    Бросить       F    Свет       Tab    Журнал      M    План",429,17,Color.white,490,112);
                if (Button("Назад",583,true)) Back();
                break;
            case Page.Ending:
                Heading(won ? "СПАСЕНИЕ" : "ПОРАЖЕНИЕ",result);
                Label(detail,221,20,Mist,465,95);
                if (Button("Новая попытка",362,true)) Reload(true);
                if (Button("Главное меню",416)) Reload(false);
                if (Button("Выйти",470)) Quit();
                break;
        }
        GUI.matrix = old;
    }

    static void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
