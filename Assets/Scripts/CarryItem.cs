using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public sealed class CarryItem : MonoBehaviour
{
    public int part = -1;
    float recallAt = float.PositiveInfinity;
    public bool isKey;
    public Light beam;
    public string Title => part >= 0 ? StormRun.Names[part] : isKey ? "Латунный ключ" : "Фонарь";
    Vector3 home;
    Quaternion startRotation;
    Rigidbody body;
    BoxCollider shape;
    CharacterController owner;
    bool airborne;

    void Awake()
    {
        home = transform.position;
        startRotation = transform.rotation;
        body = GetComponent<Rigidbody>();
        shape = GetComponent<BoxCollider>();
    }

    public void SetHome(Vector3 point)
    {
        home = point;
        body.position = point;
        body.rotation = startRotation;
        body.linearVelocity = body.angularVelocity = Vector3.zero;
        recallAt = float.PositiveInfinity;
        airborne = false;
    }

    public void Take(Transform eyes, CharacterController player)
    {
        airborne = false;
        owner = player;
        body.collisionDetectionMode = CollisionDetectionMode.Discrete;
        body.isKinematic = true;
        shape.enabled = false;
        transform.SetParent(eyes, false);
        transform.localPosition = new Vector3(.22f,-.17f,.44f);
        transform.localRotation = Quaternion.identity;
    }

    public void Throw(Transform eyes)
    {
        transform.SetParent(null, true);
        body.constraints = RigidbodyConstraints.None;
        body.position = eyes.position;
        body.rotation = eyes.rotation;
        airborne = true;
        recallAt = Time.time + 45;
        shape.enabled = true;
        Physics.IgnoreCollision(shape, owner);
        body.isKinematic = false;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.angularVelocity = Vector3.zero;
        body.linearVelocity = eyes.forward * 7;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!airborne || collision.collider == owner) return;
        airborne = false;
        LighthouseNoise.Emit(transform.position, LighthouseNoise.Kind.Impact);
    }

    void FixedUpdate()
    {
        if (body.isKinematic) return;
        if (owner && (owner.bounds.ClosestPoint(transform.position) - transform.position).sqrMagnitude > .04f)
        {
            Physics.IgnoreCollision(shape, owner, false);
            owner = null;
        }
        Vector3 p = body.position;
        if (Time.time >= recallAt || p.y < -4 || p.y > 11 || Mathf.Abs(p.x)>15.1f ||
            p.z < -20.2f || p.z > 16.5f) SetHome(home);
    }
}
