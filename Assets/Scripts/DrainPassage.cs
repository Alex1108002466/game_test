using System.Collections;
using UnityEngine;

public static class DrainPassage
{
    public const float X=-3.3f, Z=-10.4f, Top=1.6f;
    // Both branches drain towards negative Z, interrupted by a vertical drop.
    public const float Mouth=-5.7f, Wall=-6.94f, LowerGrade=.04f, UpperGrade=.09f;
    public static float Floor(float z) => -StormRun.Storey+LowerGrade*(z-Mouth);
    public static float Upper(float z) => Top+UpperGrade*(Mathf.Min(z,Wall)-Wall);
    public static float Pitch(float grade) => -Mathf.Atan(grade)*Mathf.Rad2Deg;
    public static readonly Vector3 Landing=new(X,.04f,-5.85f);

    public static bool AtLadder(Vector3 p) =>
        Mathf.Abs(p.x-X)<.46f && Mathf.Abs(p.z-Z)<.81f && p.y < -3;

    // Keep the controller below until the camera has cleared the one-way outlet.
    public static IEnumerator Climb(QuartersInteraction player,Transform eyes)
    {
        player.BeginCapture();
        var camera=eyes.GetComponent<Camera>();
        float fov=camera.fieldOfView;
        Vector3 start=eyes.position, foot=new(X,Floor(Z)+.86f,Z);
        float pitch=Pitch(UpperGrade);
        Quaternion uphill=Quaternion.Euler(pitch,0,0);
        Quaternion facing=eyes.rotation, up=Quaternion.Euler(-54,90,0);
        for(float t=0;t<.55f;t+=Time.deltaTime)
        {
            float u=Mathf.SmoothStep(0,1,t/.55f);
            eyes.SetPositionAndRotation(Vector3.Lerp(start,foot,u),Quaternion.Slerp(facing,up,u));
            yield return null;
        }
        int rung=-1;
        for(float t=0;t<3.2f;t+=Time.deltaTime)
        {
            float u=t/3.2f, step=u*12;
            float sway=Mathf.Sin(step*Mathf.PI);
            float turn=Mathf.SmoothStep(0,1,(u-.72f)/.28f);
            Vector3 p=new(X,Mathf.Lerp(foot.y,Upper(Z),u)-.032f*Mathf.Sin(2*Mathf.PI*step),Z+.043f*sway);
            eyes.SetPositionAndRotation(p,Quaternion.Slerp(up,uphill,turn)*Quaternion.Euler(0,0,3*sway));
            if ((int)step!=rung)
            {
                rung=(int)step;
                LighthouseNoise.Emit(p,LighthouseNoise.Kind.Impact);
            }
            yield return null;
        }
        LighthouseNoise.Emit(eyes.position,LighthouseNoise.Kind.Creak);
        for(float t=0;t<2.6f;t+=Time.deltaTime)
        {
            float u=t/2.6f, press=Mathf.Sin(Mathf.PI*u);
            float pull=Mathf.SmoothStep(0,1,u)-.026f*Mathf.Sin(6*Mathf.PI*u);
            float z=Mathf.Lerp(Z,-6.32f,pull);
            float tilt=pitch*(1-Mathf.SmoothStep(0,1,(z-Wall)/.62f));
            Vector3 p=new(X+.045f*press,Upper(z)-.065f*press,z);
            eyes.SetPositionAndRotation(p,Quaternion.Euler(tilt+5*press,0,-24*press));
            camera.fieldOfView=fov-10*press;
            yield return null;
        }
        camera.fieldOfView=fov;
        for(float t=0;t<.42f;t+=Time.deltaTime)
        {
            float u=t/.42f;
            eyes.SetPositionAndRotation(new(X,Top-.84f*u*u,Mathf.Lerp(-6.32f,Landing.z,u)),
                Quaternion.Euler(23*u,0,6*u));
            yield return null;
        }
        LighthouseNoise.Emit(Landing,LighthouseNoise.Kind.Step);
        for(float t=0;t<.75f;t+=Time.deltaTime)
        {
            float u=Mathf.SmoothStep(0,1,t/.75f);
            eyes.SetPositionAndRotation(Landing+Vector3.up*Mathf.Lerp(.72f,1.64f,u),
                Quaternion.Euler(23*(1-u),0,6*(1-u)));
            yield return null;
        }
        player.GetComponent<KeeperPlayer>().Relocate(Landing);
        player.Caught();
    }
}
