using UnityEngine;

public sealed class TowerStation : MonoBehaviour
{
    public enum Type { Boat, Beacon, Hatch }
    public Type type;
    public Vector3 exit;
    public string destination;
}
