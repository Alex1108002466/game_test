using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public sealed class StormWeather : MonoBehaviour
{
    public Light flash;
    public Light[] lamps;
    public Light handheld;
    public AudioClip rain;
    AudioSource surf;
    float nextStorm, strike = -100;

    void Start()
    {
        surf = GetComponent<AudioSource>();
        surf.playOnAwake = false;
        surf.clip = rain;
        surf.loop = true;
        surf.spatialBlend = 0;
        surf.ignoreListenerPause = true;
        surf.volume = .65f;
        if (rain) surf.Play();
        nextStorm = Time.time + 9;
    }

    void Update()
    {
        float exposure = Mathf.InverseLerp(-3.7f,7.4f,transform.position.y);
        float volume = Time.timeScale == 0 ? .62f : Mathf.Lerp(.36f,.94f,exposure);
        surf.volume = Mathf.MoveTowards(surf.volume,volume,Time.unscaledDeltaTime*.35f);
        if (Time.timeScale == 0) return;
        if (Time.time > nextStorm)
        {
            strike = Time.time;
            nextStorm = strike + Random.Range(14,32);
        }

        float elapsed = Time.time-strike;
        float burst = LighthouseMenu.Flashes ? Mathf.Exp(-elapsed*3.5f)*Mathf.Clamp01(elapsed*15) : 0;
        flash.transform.position = transform.position + Vector3.up*2.7f;
        flash.intensity = (transform.position.y < -2 ? .4f : 6f)*burst;
        for (int i=0; i<lamps.Length; i++)
            lamps[i].intensity = 3.5f + 1.8f*Mathf.PerlinNoise(Time.time*1.6f,i+.3f);
        if (handheld) handheld.intensity = 5.2f + Mathf.PerlinNoise(.2f,Time.time*4);
    }
}
