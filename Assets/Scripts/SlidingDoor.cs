using UnityEngine;

public sealed class SlidingDoor : MonoBehaviour
{
    public bool locked;
    public Vector3 travel;
    Vector3 closed;
    bool opening;

    public bool WaitForPassage(Vector3 position)
    {
        if (locked || Mathf.Abs(position.y - (closed.y-1.15f)) > 1 || Mathf.Abs(position.x - closed.x) > 1.05f ||
            Mathf.Abs(position.z - closed.z) > 1.15f) return false;
        opening = true;
        return (transform.position - closed).sqrMagnitude < 1.4f * 1.4f;
    }

    void Awake() => closed = transform.position;

    public string Prompt(CarryItem item)
    {
        if (locked) return item && item.isKey ? "E  ·  Отпереть ключом" : "Заперто  ·  Нужен латунный ключ";
        return opening ? "E  ·  Закрыть дверь" : "E  ·  Открыть дверь";
    }

    public void Use(CarryItem item)
    {
        if (locked && (!item || !item.isKey)) return;
        if (locked && TryGetComponent<UnityEngine.AI.NavMeshObstacle>(out var barrier))
            barrier.enabled = false;
        locked = false;
        LighthouseNoise.Emit(closed, LighthouseNoise.Kind.Door);
        opening = !opening;
    }

    void Update()
    {
        Vector3 next = Vector3.MoveTowards(transform.position, closed + (opening ? travel : Vector3.zero),
            2.1f * Time.deltaTime);
        if (next == transform.position) return;
        // The player is on Ignore Raycast. Reopen if somebody blocks the doorway.
        float half = Mathf.Abs(closed.x)>6 ? .83f : .79f;
        Vector3 edge = next + Vector3.right * (half * Mathf.Sign(next.x - transform.position.x));
        if (Physics.CheckBox(edge, new Vector3(.03f,1.14f,.08f), Quaternion.identity,
            1 << LayerMask.NameToLayer("Ignore Raycast"), QueryTriggerInteraction.Ignore))
        {
            if (!opening) opening = true;
            return;
        }
        transform.position = next;
    }
}
