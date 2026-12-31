using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using Unity.AI.Navigation;
using Sound = LighthouseNoise.Kind;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class BlindKeeper : MonoBehaviour
{
    enum Mode { Patrol, Investigate, Chase, Search }
    public NavMeshSurface surface;
    public QuartersInteraction player;
    public SlidingDoor[] doors;
    public Transform leftLeg, rightLeg, lantern;
    public Vector3[] route;
    NavMeshAgent agent;
    Mode mode;
    Vector3 home, lastSound, cabinetFront;
    int waypoint, catches;
    float deadline, nextScan, nextStep, distractionUntil, lastFootstep = -10, grace, gait;
    bool inspecting, debug;
    string heard = "тишина";
    static readonly string[] states = { "Патруль", "Проверка шума", "Погоня", "Поиск" };

    void Start()
    {
        home = transform.position;
        cabinetFront = player.wardrobe.TransformPoint(new Vector3(0,0,1.35f));
        agent = GetComponent<NavMeshAgent>();
        Physics.SyncTransforms();
        surface.BuildNavMesh();
        if (!NavMesh.SamplePosition(home, out var start, 1, NavMesh.AllAreas))
        {
            Debug.LogError("Смотритель не нашёл пол. Создайте сцену через Lighthouse → Build Level.");
            enabled = false;
            return;
        }
        transform.position = home = start.position;
        agent.enabled = true;
        var path = new NavMeshPath();
        foreach (var point in route)
        {
            if (!agent.CalculatePath(point, path) || path.status != NavMeshPathStatus.PathComplete)
                Debug.LogWarning($"Нет полного пути патруля до {point}. Проверьте лестницу и левый проход.");
        }
        LighthouseNoise.Heard += Hear;
        Patrol();
    }

    void OnDestroy() => LighthouseNoise.Heard -= Hear;

    void MoveTo(Vector3 point)
    {
        // Preserve the height of steps and landings between storeys.
        if (NavMesh.SamplePosition(point, out var hit, 2, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    void Patrol()
    {
        mode = Mode.Patrol;
        inspecting = false;

        deadline = Time.time + 50;
        MoveTo(route[waypoint]);
        waypoint = (waypoint + 1) % route.Length;
    }

    void Hear(Vector3 source, Sound sound)
    {
        if (!isActiveAndEnabled || Time.time < grace) return;
        bool lure = sound == Sound.Bell || sound == Sound.Impact;
        if (!lure && Time.time < distractionUntil) return;
        float range = sound switch { Sound.Step => 5.2f, Sound.Door => 7, Sound.Creak => 9,
            Sound.Impact => 12, _ => 18 };
        if (!lure) range *= LighthouseMenu.Hearing;
        if (Vector3.Distance(transform.position, source) > range) return;
        heard = sound switch { Sound.Step => "шаги", Sound.Creak => "скрип доски",
            Sound.Impact => "удар предмета", Sound.Bell => "колокол", _ => "дверь" };
        if (lure) distractionUntil = Time.time + (sound == Sound.Bell ? 4 : 2.5f);
        bool pursuit = sound == Sound.Step && Time.time - lastFootstep < .75f;
        lastFootstep = sound == Sound.Step ? Time.time : -10;
        mode = pursuit ? Mode.Chase : Mode.Investigate;
        inspecting = false;

        lastSound = source;
        deadline = Time.time + (pursuit ? 3 : 24);
        MoveTo(source);
    }

    void Search()
    {
        mode = Mode.Search;

        deadline = Time.time + 7;
        nextScan = 0;
        // Decide from the noise location alone, regardless of occupancy.
        inspecting = Vector3.Distance(lastSound, cabinetFront) < 4.5f && Random.value < .45f;
        if (inspecting) MoveTo(cabinetFront);
    }

    void Catch()
    {
        if (player.run && player.run.Capture()) return;
        catches++;
        player.Caught();
        agent.Warp(home);
        agent.ResetPath();
        waypoint = 0;
        distractionUntil = 0;
        grace = Time.time + 3;
        lastFootstep = -10;
        heard = "тишина";
        Patrol();
    }

    void Update()
    {
        if (Time.timeScale == 0 || !agent.isOnNavMesh) return;
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame) debug = !debug;
        float pace = mode switch { Mode.Patrol => 1.18f, Mode.Search => 1.45f, Mode.Chase => 3.65f, _ => 2.45f };
        agent.speed = pace * LighthouseMenu.Speed;
        bool wait = Time.time < grace;
        foreach (var door in doors) wait |= door.WaitForPassage(transform.position);
        agent.isStopped = wait;
        AnimateBody();
        if (Time.time < grace) return;

        // Only physical contact or a deliberate cupboard inspection reveals the player.
        if (!player.Hidden && Vector3.Distance(transform.position, player.transform.position) < .88f &&
            !Physics.Linecast(transform.position + Vector3.up, player.transform.position + Vector3.up,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            Catch();
            return;
        }
        if (wait) return;
        bool reached = !agent.pathPending && (!agent.hasPath || agent.remainingDistance < .38f);
        if (mode == Mode.Search)
        {
            if (inspecting && Vector3.Distance(transform.position, cabinetFront) < .65f)
            {
                if (player.Hidden) { Catch(); return; }
                inspecting = false;
            }
            if (Time.time >= deadline) Patrol();
            else if (!inspecting && Time.time >= nextScan)
            {
                Vector2 offset = Random.insideUnitCircle * 2.2f;
                MoveTo(lastSound + new Vector3(offset.x, 0, offset.y));
                nextScan = Time.time + 2;
            }
        }
        else if (reached || Time.time >= deadline)
        {
            if (mode == Mode.Patrol) Patrol();
            else Search();
        }
    }

    void AnimateBody()
    {
        float speed = agent.velocity.magnitude;
        gait += speed * Time.deltaTime * 5;
        float swing = Mathf.Sin(gait) * Mathf.Min(1, speed);
        leftLeg.localRotation = Quaternion.Euler(22*swing,0,0);
        rightLeg.localRotation = Quaternion.Euler(-22*swing,0,0);
        lantern.localRotation = Quaternion.Euler(9*swing,0,5*Mathf.Sin(Time.time*1.6f));
        if (speed > .3f && Time.time > nextStep)
        {
            LighthouseNoise.Emit(transform.position, Sound.KeeperStep);
            nextStep = Time.time + .68f / speed;
        }
    }

    void OnGUI()
    {
        if (Time.timeScale == 0) return;
        if (Time.time < grace)
            GUI.Box(new Rect(Screen.width/2f-175,60,350,40), $"Смотритель поймал вас  ·  Поимок: {catches}");
        if (debug)
            GUI.Box(new Rect(12,12,350,68), $"F1   {states[(int)mode]}   /   {heard}\n" +
                $"Цель X {agent.destination.x:F1} Y {agent.destination.y:F1} Z {agent.destination.z:F1}   " +
                (inspecting ? "Проверяет шкаф" : $"Поимок: {catches}"));
    }
}
