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

    public IEnumerator Reveal()
    {
        while (fade>0)
        {
            fade = Mathf.MoveTowards(fade,0,Time.deltaTime*2.3f);
            yield return null;
        }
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
