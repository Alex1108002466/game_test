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

    void Awake()
    {
        home = transform.position;
        startRotation = transform.rotation;
        body = GetComponent<Rigidbody>();
        shape = GetComponent<BoxCollider>();
    }

    public void Take(Transform eyes, CharacterController player)
    {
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
        transform.SetPositionAndRotation(eyes.position, startRotation);
        shape.enabled = true;
        Physics.IgnoreCollision(shape, owner);
        body.isKinematic = false;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.linearVelocity = eyes.forward * 6 + Vector3.up;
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
