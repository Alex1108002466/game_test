using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public sealed class CarryItem : MonoBehaviour
{
    public bool isKey;
    public Light beam;
    public string Title => isKey ? "Латунный ключ" : "Фонарь";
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
        if (body.position.y >= -1 && body.position.y < 3.6f &&
            new Vector2(body.position.x,body.position.z).magnitude < 6.2f) return;
        body.position = home;
        body.rotation = startRotation;
        body.linearVelocity = body.angularVelocity = Vector3.zero;
    }
}
