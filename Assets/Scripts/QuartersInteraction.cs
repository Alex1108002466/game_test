using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class QuartersInteraction : MonoBehaviour
{
    public StormRun run;
    public Transform bell;
    public Transform[] cabinets;
    public Transform wardrobe;
    public Transform peephole;
    public bool Hidden { get; private set; }
    CarryItem held;
    Transform eyes;
    Vector3 previousPosition;
    Quaternion previousRotation;
    string prompt;
    GUIStyle label;

    void Awake() => eyes = GetComponentInChildren<Camera>().transform;

    void Hide(bool enter)
    {
        Hidden = enter;
        if (held) held.gameObject.SetActive(!enter);
        if (enter)
        {
            previousPosition = eyes.localPosition;
            previousRotation = eyes.localRotation;
            eyes.SetPositionAndRotation(peephole.position, peephole.rotation);
        }
        else
        {
            eyes.SetLocalPositionAndRotation(previousPosition, previousRotation);
        }
    }

    public bool Captured { get; private set; }
    public void BeginCapture()
    {
        Captured = true;
        if (Hidden)
        {
            Hide(false);
            GetComponent<KeeperPlayer>().Relocate(wardrobe.TransformPoint(new Vector3(0,.04f,.93f)));
        }
        if (held) held.gameObject.SetActive(false);
    }

    public void Caught()
    {
        Captured = false;
        if (held) held.gameObject.SetActive(true);

    }

    void LateUpdate()
    {
        if (Captured || Time.timeScale == 0 || Keyboard.current == null || Mouse.current == null) return;
        bool interact = Keyboard.current.eKey.wasPressedThisFrame;
        bool use = Mouse.current.leftButton.wasPressedThisFrame;
        prompt = "";
        if (Hidden)
        {
            if (interact) Hide(false);
            return;
        }

        if (held && held.beam && Keyboard.current.fKey.wasPressedThisFrame)
            held.beam.enabled = !held.beam.enabled;

        if (held && Keyboard.current.gKey.wasPressedThisFrame)
        {
            held.Throw(eyes);
            held = null;
            return;
        }

        if (Physics.Raycast(eyes.position, eyes.forward, out var hit, 2.6f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (!run.CanPass && (hit.transform.IsChildOf(run.stairGate) || hit.transform.IsChildOf(run.drainGate)))
            {
                prompt = "Решётка заперта  ·  Найдите красный вентиль";
                return;
            }
            var station = hit.collider.GetComponentInParent<TowerStation>();
            if (station)
            {
                if (station.type == TowerStation.Type.Valve)
                    prompt = run.Valve(interact);
                else if (station.type == TowerStation.Type.Hatch)
                {
                    prompt = "E  ·  Люк  ·  " + station.destination;
                    if (interact)
                    {
                        GetComponent<KeeperPlayer>().Relocate(station.exit);
                        LighthouseNoise.Emit(station.exit, LighthouseNoise.Kind.Creak);
                    }
                }
                else prompt = run.Station(station.type == TowerStation.Type.Beacon, ref held, use);
                return;
            }
            var door = hit.collider.GetComponentInParent<SlidingDoor>();
            var item = hit.collider.GetComponentInParent<CarryItem>();
            if (door)
            {
                prompt = door.Prompt(held);
                if (interact) door.Use(held);
                return;
            }
            if (bell && hit.transform.IsChildOf(bell))
            {
                prompt = "ЛКМ  ·  Ударить в колокол";
                if (use) LighthouseNoise.Emit(bell.position, LighthouseNoise.Kind.Bell);
                return;
            }
            foreach (var cabinet in cabinets)
            {
                if (!hit.transform.IsChildOf(cabinet)) continue;
                wardrobe = cabinet;
                peephole = cabinet.Find("Peephole");
                prompt = "E  ·  Спрятаться в шкафу";
                if (interact) Hide(true);
                return;
            }
            if (item)
            {
                prompt = held ? "Рука занята  ·  G бросить" : "E  ·  " + item.Title;
                if (interact && !held)
                {
                    held = item;
                    held.Take(eyes, GetComponent<CharacterController>());
                    prompt = "";
                }
            }
        }
    }

    void OnGUI()
    {
        if (Captured || HousePlan.Open || Time.timeScale == 0) return;
        label ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 16 };
        float x = Screen.width * .5f, y = Screen.height * .5f;
        if (Hidden)
        {
            GUI.Box(new Rect(x-155,Screen.height-67,310,36), "В укрытии    ·    E выйти", label);
            return;
        }
        GUI.DrawTexture(new Rect(x-2,y-2,4,4), Texture2D.whiteTexture);
        if (LighthouseMenu.Hints && !string.IsNullOrEmpty(prompt)) GUI.Box(new Rect(x-210,y+28,420,36), prompt, label);
        if (held) GUI.Box(new Rect(16, Screen.height-55, 330,36),
            held.Title + (LighthouseMenu.Hints ? (held.beam ? "    ·    F свет" : "") + "    ·    G бросить" : ""), label);
    }
}
