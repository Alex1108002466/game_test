using UnityEngine;

// Follow the inclined chute, then fall down the wall opposite the rungs.
public sealed class DrainFlow : MonoBehaviour
{
    public Transform[] drops;
    public Transform water;

    void Update()
    {
        const float lip=-9.88f, travel=2.4f, cycle=3.45f;
        for(int i=0;i<drops.Length;i++)
        {
            float t=Mathf.Repeat(Time.time+i*cycle/drops.Length,cycle);
            float fall=Mathf.Max(0,t-travel);
            float z=Mathf.Lerp(-6.99f,lip,t/travel);
            float y=DrainPassage.Upper(z)-.355f-4.905f*fall*fall;
            var drop=drops[i];
            drop.gameObject.SetActive(y>water.position.y);
            drop.position=new(DrainPassage.X+.062f*Mathf.Sin(3.7f*i),y,z-.11f*fall);
            drop.localScale=fall>0 ? new(.015f,.04f+.09f*fall,.015f) : new(.024f,.008f,.075f);
        }
    }
}
