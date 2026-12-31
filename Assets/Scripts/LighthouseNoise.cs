using System;
using UnityEngine;

public static class LighthouseNoise
{
    public enum Kind { Step, Door, Creak, Impact, Bell, KeeperStep, Strike, Splash }
    public static event Action<Vector3,Kind> Heard;
    static readonly AudioClip[] clips = new AudioClip[8];

    public static void Emit(Vector3 position, Kind kind)
    {
        if (kind != Kind.KeeperStep && kind != Kind.Strike && kind != Kind.Splash) Heard?.Invoke(position, kind);
        int index = (int)kind;
        if (!clips[index]) clips[index] = MakeClip(kind);
        AudioSource.PlayClipAtPoint(clips[index], position, kind == Kind.Bell ? 1f : .65f);
    }

    // Short mono effects. Only the bell has a long metallic decay.
    static AudioClip MakeClip(Kind kind)
    {
        const int rate = 22050;
        float duration = kind switch { Kind.Bell => 2.8f, Kind.Splash => .92f, Kind.Creak => .58f, Kind.Door => .38f, _ => .21f };
        float hz = kind switch { Kind.Bell => 410, Kind.Impact => 735, Kind.Creak => 250,
            Kind.Door => 125, Kind.KeeperStep => 65, _ => 95 };
        var samples = new float[(int)(rate * duration)];
        var rng = new System.Random(58);
        float phase = 0, wash = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = (float)i / rate;
            float drift = kind == Kind.Creak ? .26f * Mathf.Sin(28*t) : 0;
            phase += 2 * Mathf.PI * hz * (1 + drift) / rate;
            float hiss = (float)rng.NextDouble() * 2 - 1;
            if (kind == Kind.Splash)
            {
                wash += (hiss-wash)*(.24f+.15f*Mathf.Sin(t*33));
                samples[i] = wash*Mathf.Exp(-3*t)*(.9f+.4f*Mathf.Sin(t*44)) +
                    .52f*Mathf.Sin(t*390)*Mathf.Exp(-19*t);
                continue;
            }
            if (kind == Kind.Strike)
            {
                samples[i] = .65f*Mathf.Sin(2*Mathf.PI*(125-220*t)*t)*Mathf.Exp(-19*t)
                    + .34f*hiss*Mathf.Exp(-68*t);
                continue;
            }
            float wave = .48f * Mathf.Sin(phase) + .28f * Mathf.Sin(phase * 2.37f);
            samples[i] = Mathf.Min(1, t*250) * Mathf.Exp(-6*t/duration) *
                (wave + hiss * (kind == Kind.Bell ? .01f : .2f));
        }
        var clip = AudioClip.Create(kind.ToString(), samples.Length, 1, rate, false);
        clip.SetData(samples,0);
        return clip;
    }
}
