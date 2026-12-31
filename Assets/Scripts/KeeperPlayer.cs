using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class KeeperPlayer : MonoBehaviour
{
    [SerializeField] float sensitivity = .095f;
    const float Standing = 1.8f, Ducking = 1.05f;
    CharacterController body;
    Transform eyes;
    float pitch, vertical;
    bool paused;
    QuartersInteraction interaction;

    void Awake()
    {
        interaction = GetComponent<QuartersInteraction>();
        body = GetComponent<CharacterController>();
        eyes = GetComponentInChildren<Camera>().transform;
        Pause(false);
    }

    void Pause(bool value)
    {
        paused = value;
        Time.timeScale = value ? 0 : 1;
        Cursor.lockState = value ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = value;
    }

    void OnApplicationFocus(bool focused)
    {
        if (!focused) Pause(true);
    }

    void OnDisable()
    {
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        var keys = Keyboard.current;
        var mouse = Mouse.current;
        if (keys == null || mouse == null) return;
        if (keys.escapeKey.wasPressedThisFrame)
        {
            Pause(!paused);
            return;
        }
        if (paused || (interaction && interaction.Hidden)) return;

        Vector2 look = mouse.delta.ReadValue() * sensitivity;
        transform.Rotate(0, look.x, 0);
        pitch = Mathf.Clamp(pitch - look.y, -85, 85);
        eyes.localRotation = Quaternion.Euler(pitch, 0, 0);

        // The player is on Ignore Raycast. Only test the extra headroom.
        bool low = keys.leftCtrlKey.isPressed || keys.rightCtrlKey.isPressed;
        if (!low && body.height < Standing)
            low = Physics.CheckCapsule(transform.position + Vector3.up * (body.height - body.radius),
                transform.position + Vector3.up * (Standing - body.radius),
                body.radius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        float height = low ? Ducking : Standing;
        if (body.height != height)
        {
            body.height = height;
            body.center = Vector3.up * (height / 2);
        }
        eyes.localPosition = Vector3.MoveTowards(eyes.localPosition,
            Vector3.up * (height - .16f), Time.deltaTime * 5);

        Vector3 input = new Vector3(keys.dKey.ReadValue() - keys.aKey.ReadValue(), 0,
            keys.wKey.ReadValue() - keys.sKey.ReadValue());
        Vector3 speed = transform.TransformDirection(Vector3.ClampMagnitude(input, 1)) * (low ? 1.55f : 3.2f);
        vertical = body.isGrounded ? -2 : Mathf.Max(-30, vertical - 18 * Time.deltaTime);
        body.Move((speed + Vector3.up * vertical) * Time.deltaTime);
    }

    void OnGUI()
    {
        if (!paused) return;
        float x = Screen.width / 2f - 120, y = Screen.height / 2f - 65;
        GUI.Box(new Rect(x, y, 240, 130), "Смотритель маяка  /  Пауза");
        if (GUI.Button(new Rect(x + 20, y + 34, 200, 34), "Продолжить (Esc)")) Pause(false);
        if (GUI.Button(new Rect(x + 20, y + 78, 200, 34), "Выйти"))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
