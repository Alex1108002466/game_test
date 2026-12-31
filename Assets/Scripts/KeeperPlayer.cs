using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class KeeperPlayer : MonoBehaviour
{
    const float Standing = 1.8f, Ducking = 1.05f;
    CharacterController body;
    Transform eyes;
    float pitch, vertical;
    float stride;
    public Transform creakyBoard;

    public void Relocate(Vector3 position)
    {
        body.enabled = false;
        body.height = Standing;
        body.center = Vector3.up * (Standing/2);
        transform.SetPositionAndRotation(position, Quaternion.identity);
        body.enabled = true;
        pitch = vertical = stride = 0;
        eyes.localPosition = Vector3.up*1.64f;
        eyes.localRotation = Quaternion.identity;
    }

    QuartersInteraction interaction;

    void Awake()
    {
        interaction = GetComponent<QuartersInteraction>();
        body = GetComponent<CharacterController>();
        eyes = GetComponentInChildren<Camera>().transform;
    }

    void Update()
    {
        if (Time.timeScale == 0 || (interaction && (interaction.Hidden || interaction.Captured))) return;
        var keys = Keyboard.current;
        var mouse = Mouse.current;
        if (keys == null || mouse == null) return;
        Vector2 look = mouse.delta.ReadValue() * LighthouseMenu.Sensitivity;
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
        Vector3 before = transform.position;
        body.Move((speed + Vector3.up * vertical) * Time.deltaTime);
        Vector3 delta = transform.position - before;
        stride += new Vector2(delta.x,delta.z).magnitude;
        if (stride >= .82f && body.isGrounded)
        {
            stride = 0;
            Vector3 p = transform.position;
            if (creakyBoard && Mathf.Abs(p.y) < .3f && Mathf.Abs(p.z - creakyBoard.position.z) < .55f &&
                Mathf.Abs(p.x - creakyBoard.position.x) < 1.15f)
                LighthouseNoise.Emit(p, LighthouseNoise.Kind.Creak);
            else if (!low) LighthouseNoise.Emit(p, LighthouseNoise.Kind.Step);
        }
    }
}
