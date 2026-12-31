using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public sealed class KeeperStrike : MonoBehaviour
{
    public Transform shoulder, elbow, bat, torso;
    public bool Active { get; private set; }
    float fade;

    public void Walk(float swing)
    {
        if (Active) return;
        Pose(7 - 14*swing, 20, 0, new Vector3(.06f,-.41f,.84f),0);
    }

    // The bat pivots at the grip. Targets are expressed in the keeper's local space.
    void Pose(float lift, float bend, float sweep, Vector3 direction, float twist)
    {
        torso.localRotation = Quaternion.Euler(0,twist,0);
        shoulder.localRotation = Quaternion.Euler(-lift,sweep,0);
        elbow.localRotation = Quaternion.Euler(-bend,0,0);
        bat.rotation = Quaternion.LookRotation(transform.TransformDirection(direction),Vector3.up);
    }

    public IEnumerator Perform(QuartersInteraction player, NavMeshAgent agent)
    {
        Active = true;
        agent.isStopped = true;
        agent.ResetPath();
        agent.updateRotation = false;
        player.BeginCapture();
        Camera camera = player.GetComponentInChildren<Camera>();
        Transform eyes = camera.transform;
        var startLook = eyes.rotation;
        var startPosition = eyes.localPosition;
        var startYaw = transform.rotation;
        var face = Vector3.ProjectOnPlane(eyes.position - transform.position, Vector3.up);
        var endYaw = face.sqrMagnitude > .001f ? Quaternion.LookRotation(face) : startYaw;
        // Frame close grabs without pushing the camera through a wall.
        Vector3 back = endYaw * Vector3.forward;
        float clearance = Mathf.Max(0,1.22f-face.magnitude);
        if (clearance>0 && Physics.SphereCast(eyes.position,.105f,back,out var wall,clearance,
            Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))
            clearance = Mathf.Max(0,wall.distance-.05f);
        Vector3 viewpoint = eyes.position + back*clearance;
        Vector3 framed = eyes.parent.InverseTransformPoint(viewpoint);
        var focus = transform.position + Vector3.up*1.52f;
        var endLook = Quaternion.LookRotation(focus-viewpoint);
        float fov = camera.fieldOfView;
        bool hit = false;
        const float contact = 1.08f;
        Vector3 raised = new(.42f,.86f,-.63f);
        Vector3 impact = Quaternion.Inverse(endYaw) * (viewpoint-transform.position) -
            new Vector3(.23f,1.52f,.66f);
        impact.z = Mathf.Max(.22f,impact.z);

        for (float t=0; t<2.22f; t+=Time.deltaTime)
        {
            float turn = Mathf.SmoothStep(0,1,t/.38f);
            transform.rotation = Quaternion.Slerp(startYaw,endYaw,turn);
            eyes.localPosition = Vector3.Lerp(startPosition,framed,turn);
            eyes.rotation = Quaternion.Slerp(startLook,endLook,turn);
            camera.fieldOfView = Mathf.Lerp(fov,92,turn);
            if (t < .83f)
            {
                float wind = Mathf.SmoothStep(0,1,(t-.15f)/.68f);
                Pose(Mathf.Lerp(7,119,wind),Mathf.Lerp(20,54,wind),20*wind,
                    Vector3.Slerp(new Vector3(.06f,-.41f,.84f),raised,wind),-12*wind);
            }
            else if (t < contact)
            {
                float slash = Mathf.Pow((t-.83f)/(contact-.83f),1.6f);
                Pose(Mathf.Lerp(119,85,slash),Mathf.Lerp(54,16,slash),
                    Mathf.Lerp(20,-3,slash),Vector3.Slerp(raised,impact,slash),Mathf.Lerp(-12,-5,slash));
            }
            else
            {
                if (!hit)
                {
                    hit = true;
                    LighthouseNoise.Emit(eyes.position,LighthouseNoise.Kind.Strike);
                }
                float elapsed = t-contact;
                float follow = Mathf.SmoothStep(0,1,elapsed/.34f);
                Pose(85-52*follow,16,-3-35*follow,
                    Vector3.Slerp(impact,new Vector3(-.69f,-.6f,.37f),follow),-5-21*follow);
                // Accelerate under gravity, then settle just above the floor.
                float fall = Mathf.Clamp01(4.905f*elapsed*elapsed / Mathf.Max(.3f,startPosition.y-.19f));
                eyes.localPosition = Vector3.Lerp(framed,Vector3.up*.19f,fall);
                eyes.rotation = endLook * Quaternion.Euler(-18*fall,10*follow,-76*fall-9*follow);
                fade = Mathf.SmoothStep(0,1,(elapsed-.16f)/.68f);
            }
            yield return null;
        }
        camera.fieldOfView = fov;
        eyes.localPosition = startPosition;
        eyes.localRotation = Quaternion.identity;
        agent.updateRotation = true;
        Active = false;
        Walk(0);
    }

    // The fall is filmed in the real shaft. The player collider stays on the
    // basement floor until the standing camera is handed back to the controller.
    public IEnumerator Drop(QuartersInteraction player, NavMeshAgent agent, bool introductory)
    {
        Active = true;
        fade = 1;
        if (introductory) player.BeginCapture();
        agent.isStopped = true;
        agent.ResetPath();
        agent.updateRotation = false;
        agent.Warp(new Vector3(0,0,3.98f));
        transform.rotation = Quaternion.Euler(0,180,0);
        var run = player.run;
        run.Seal(introductory);
        var landing = new Vector3(0,-StormRun.Storey+.03f,StormRun.LandingZ);
        player.GetComponent<KeeperPlayer>().Relocate(landing);
        var camera = player.GetComponentInChildren<Camera>();
        var eyes = camera.transform;
        var fov = camera.fieldOfView;
        camera.fieldOfView = 86;
        run.lid.localRotation = Quaternion.Euler(0,0,93);
        bat.gameObject.SetActive(false);
        bool slam = false, impact = false;
        float startY = 1.06f;
        float bottom = Mathf.Max(landing.y+.2f,run.water.position.y+.1f);
        float flight = Mathf.Sqrt((startY-bottom)/4.905f);
        float hit = .9f+flight;
        for (float t=0;t<hit+1.24f;t+=Time.deltaTime)
        {
            float push = Mathf.SmoothStep(0,1,(t-.52f)/.38f);
            float fallTime = Mathf.Clamp(t-.9f,0,flight);
            float turn = fallTime/flight;
            float close = Mathf.SmoothStep(0,1,(t-hit-.01f)/.52f);
            run.lid.localRotation = Quaternion.Euler(0,0,93*(1-close));
            float lean = 18+push*18-14*turn+18*close;
            torso.localRotation = Quaternion.Euler(lean,0,0);
            torso.localPosition = Vector3.up*.92f-torso.localRotation*(Vector3.up*.92f);
            shoulder.localRotation = Quaternion.Euler(-118+push*43+turn*48,0,0);
            elbow.localRotation = Quaternion.Euler(-28+push*23,0,0);
            eyes.position = new Vector3(.1f*(1-push),startY-4.905f*fallTime*fallTime,
                StormRun.LandingZ+.53f*(1-push));
            eyes.rotation = Quaternion.Euler(-25-52*turn,0,5-27*turn);
            fade = 1-Mathf.SmoothStep(0,1,t/.36f);
            if (t>=hit)
            {
                if (!impact)
                {
                    impact=true;
                    LighthouseNoise.Emit(eyes.position,introductory ? LighthouseNoise.Kind.Strike : LighthouseNoise.Kind.Splash);
                }
                float elapsed = t-hit;
                eyes.position += Vector3.up*(Mathf.Sin(elapsed*23)*.055f*Mathf.Exp(-elapsed*7));
                fade = Mathf.SmoothStep(0,1,(elapsed-.53f)/.43f);
            }
            if (!slam && close>=.99f)
            {
                slam=true;
                LighthouseNoise.Emit(run.lid.position,LighthouseNoise.Kind.Door);
            }
            yield return null;
        }
        run.lid.localRotation = Quaternion.identity;
        torso.localPosition = Vector3.zero;
        bat.gameObject.SetActive(true);
        agent.updateRotation = true;
        Active = false;
        Walk(0);
        fade = 1;
        if (run.Flooded()) yield break;
        // A short blackout after landing, then a first-person rise out of the water.
        for (float t=0;t<1.88f;t+=Time.deltaTime)
        {
            float up = Mathf.SmoothStep(0,1,(t-.34f)/1.54f);
            fade = 1-Mathf.SmoothStep(0,1,t/.62f);
            eyes.localPosition = Vector3.up*Mathf.Lerp(bottom-landing.y,1.64f,up);
            eyes.localRotation = Quaternion.Euler(Mathf.Lerp(-70,0,up)+12*Mathf.Sin(up*Mathf.PI),0,-36*(1-up));
            camera.fieldOfView = Mathf.Lerp(86,fov,up);
            yield return null;
        }
        fade = 0;
        camera.fieldOfView = fov;
        eyes.localPosition = Vector3.up*1.64f;
        eyes.localRotation = Quaternion.identity;
    }

    void OnGUI()
    {
        if (fade<=0 || Time.timeScale==0) return;
        int depth = GUI.depth;
        GUI.depth = -1000;
        GUI.color = new Color(0,0,0,fade);
        GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.depth = depth;
    }
}
