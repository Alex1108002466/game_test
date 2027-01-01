using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using Unity.AI.Navigation;
using Sound = LighthouseNoise.Kind;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class KeeperAI : MonoBehaviour
{
    enum Mode { Patrol, Investigate, Chase, Search }
    public NavMeshSurface surface;
    public QuartersInteraction player;
    public SlidingDoor[] doors;
    public Transform leftLeg, rightLeg, lantern;
    public Vector3[] route;
    public KeeperStrike strike;
    Transform searchCabinet;
    NavMeshAgent agent;
    Camera eyes;
    bool sees, attacking, firstDrop = true;
    float nextTarget, retry;
    Quaternion initialRotation;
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
        eyes = player.GetComponentInChildren<Camera>();
        initialRotation = transform.rotation;
        cabinetFront = player.wardrobe.TransformPoint(new Vector3(0,0,1.95f));
        agent = GetComponent<NavMeshAgent>();
        Physics.SyncTransforms();
        surface.BuildNavMesh();
        LighthouseNoise.Heard += Hear;
        RestoreAgent();
    }

    void RestoreAgent()
    {
        retry = Time.unscaledTime+2;
        agent.enabled = false;
        if (!NavMesh.SamplePosition(home,out var start,1.8f,NavMesh.AllAreas) &&
            !NavMesh.SamplePosition(new Vector3(0,0,3.8f),out start,1.5f,NavMesh.AllAreas))
        {
            Debug.LogError("Нет NavMesh у Смотрителя. Выполняется повторная генерация.");
            surface.BuildNavMesh();
            return;
        }
        transform.SetPositionAndRotation(home = start.position,initialRotation);
        agent.enabled = true;
        if (!agent.isOnNavMesh) return;
        grace = Time.time + 3;
        var path = new NavMeshPath();
        foreach (var point in route)
        {
            if (!agent.CalculatePath(point, path) || path.status != NavMeshPathStatus.PathComplete)
                Debug.LogWarning($"Нет полного пути патруля до {point}. Проверьте лестницу и левый проход.");
        }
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
        if (!isActiveAndEnabled || player.Captured || attacking || !agent.enabled || !agent.isOnNavMesh || sees || Time.time < grace) return;
        if (source.y < -2 && source.z < 5.85f) return;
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
        float nearest = 4.5f;
        searchCabinet = null;
        foreach (var cabinet in player.cabinets)
        {
            Vector3 front = cabinet.TransformPoint(new Vector3(0,0,1.95f));
            float d = Vector3.Distance(lastSound,front);
            if (d>=nearest || Mathf.Abs(lastSound.y-front.y)>2) continue;
            nearest = d;
            cabinetFront = front;
            searchCabinet = cabinet;
        }
        inspecting = searchCabinet && Random.value < .45f;
        if (inspecting) MoveTo(cabinetFront);
    }

    bool Clear(Vector3 target)
    {
        return !Physics.Linecast(transform.position + Vector3.up*1.73f, target,
            Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
    }

    bool CanSee()
    {
        if (player.Hidden || player.Captured || (player.transform.position.y < -2 && player.transform.position.z < 5.85f)) return false;
        Vector3 offset = eyes.transform.position - (transform.position + Vector3.up*1.73f);
        float range = LighthouseMenu.Difficulty == 0 ? 7 : LighthouseMenu.Difficulty == 1 ? 10 : 13;
        if (offset.sqrMagnitude > range*range) return false;
        offset.y = 0;
        return Vector3.Dot(transform.forward,offset.normalized) >= .5f && Clear(eyes.transform.position);
    }

    System.Collections.IEnumerator Catch(bool introductory=false)
    {
        attacking = true;
        sees = false;
        if (!introductory)
        {
            yield return strike.Perform(player,agent);
            catches++;
        }
        yield return strike.Drop(player,agent,introductory);
        if (player.run.Ended) yield break;
        player.Caught();
        agent.ResetPath();
        waypoint = 0;
        distractionUntil = nextTarget = 0;
        grace = Time.time + 3;
        lastFootstep = -10;
        heard = "тишина";
        Patrol();

        attacking = false;
    }

    void Update()
    {
        if (Time.timeScale == 0 || attacking) return;
        if (LighthouseMenu.Explore)
        {
            player.GetComponent<KeeperPlayer>().Relocate(new(0,-StormRun.Storey+.04f,StormRun.LandingZ));
            gameObject.SetActive(false);
            return;
        }
        if (!agent.enabled || !agent.isOnNavMesh)
        {
            if (Time.unscaledTime >= retry) RestoreAgent();
            return;
        }
        if (firstDrop)
        {
            firstDrop = false;
            StartCoroutine(Catch(true));
            return;
        }
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame) debug = !debug;
        float pace = mode switch { Mode.Patrol => 1.18f, Mode.Search => 1.45f, Mode.Chase => 3.65f, _ => 2.45f };
        agent.speed = pace * LighthouseMenu.Speed;
        bool wait = Time.time < grace;
        foreach (var door in doors) wait |= door.WaitForPassage(transform.position);
        agent.isStopped = wait;
        AnimateBody();
        if (Time.time < grace) return;

        sees = CanSee();
        float distance = Vector3.Distance(transform.position, player.transform.position);
        if (!player.Captured && !player.Hidden && (distance < .75f || (sees && distance < 1.34f)) &&
            Clear(eyes.transform.position) &&
            !Physics.Linecast(transform.position + Vector3.up, player.transform.position + Vector3.up,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            StartCoroutine(Catch());
            return;
        }
        if (sees)
        {
            mode = Mode.Chase;
            inspecting = false;
            lastSound = player.transform.position;
            deadline = Time.time + 3;
            if (Time.time >= nextTarget)
            {
                MoveTo(lastSound);
                nextTarget = Time.time + .12f;
            }
            return;
        }
        if (wait) return;
        bool reached = !agent.pathPending && (!agent.hasPath || agent.remainingDistance < .38f);
        if (mode == Mode.Search)
        {
            if (inspecting && Vector3.Distance(transform.position, cabinetFront) < .65f)
            {
                if (player.Hidden && player.wardrobe == searchCabinet) { StartCoroutine(Catch()); return; }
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
        strike.Walk(swing);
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
        if (Time.timeScale == 0 || HousePlan.Open || attacking || !agent || !agent.enabled || !agent.isOnNavMesh) return;
        if (Time.time < grace && catches>0)
            GUI.Box(new Rect(Screen.width/2f-175,60,350,40), $"Смотритель поймал вас  ·  Поимок: {catches}");
        if (debug)
            GUI.Box(new Rect(12,12,390,92), $"F1   {states[(int)mode]}   /   {heard}\n{(sees ? "Видит игрока" : "Нет контакта")}   ·   {Vector3.Distance(transform.position,player.transform.position):F1} м\n" +
                $"Цель X {agent.destination.x:F1} Y {agent.destination.y:F1} Z {agent.destination.z:F1}   " +
                (inspecting ? "Проверяет шкаф" : $"Поимок: {catches}"));
    }
}
