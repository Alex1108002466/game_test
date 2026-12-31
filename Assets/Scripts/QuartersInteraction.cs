using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class QuartersInteraction : MonoBehaviour
{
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

    void LateUpdate()
    {
        if (Time.timeScale == 0 || Keyboard.current == null || Mouse.current == null) return;
        bool take = Keyboard.current.eKey.wasPressedThisFrame;
        bool use = Mouse.current.leftButton.wasPressedThisFrame;
        prompt = "";
        if (Hidden)
        {
            if (take) Hide(false);
            return;
        }

        if (held && Keyboard.current.gKey.wasPressedThisFrame)
        {
            held.Throw(eyes);
            held = null;
            return;
        }

        if (Physics.Raycast(eyes.position, eyes.forward, out var hit, 2.6f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            var door = hit.collider.GetComponentInParent<SlidingDoor>();
            var item = hit.collider.GetComponentInParent<CarryItem>();
            if (door)
            {
                prompt = door.Prompt(held);
                if (use) door.Use(held);
                return;
            }
            if (hit.transform.IsChildOf(wardrobe))
            {
                prompt = "E  ·  Спрятаться в шкафу";
                if (take) Hide(true);
                return;
            }
            if (item)
            {
                prompt = held ? "Рука занята  ·  G бросить" : "E  ·  " + item.Title;
                if (take && !held)
                {
                    held = item;
                    held.Take(eyes, GetComponent<CharacterController>());
                    prompt = "";
                }
            }
        }
        if (use && held && held.beam) held.beam.enabled = !held.beam.enabled;
    }

    void OnGUI()
    {
        if (Time.timeScale == 0) return;
        label ??= new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 16 };
        float x = Screen.width * .5f, y = Screen.height * .5f;
        if (Hidden)
        {
            GUI.Box(new Rect(x-155,Screen.height-67,310,36), "В укрытии    ·    E выйти", label);
            return;
        }
        GUI.DrawTexture(new Rect(x-2,y-2,4,4), Texture2D.whiteTexture);
        if (!string.IsNullOrEmpty(prompt)) GUI.Box(new Rect(x-165,y+28,330,36), prompt, label);
        if (held) GUI.Box(new Rect(16, Screen.height-55, 330,36),
            held.Title + (held.beam ? "    ·    ЛКМ свет" : "") + "    ·    G бросить", label);
    }
}
