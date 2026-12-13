using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DayLightCycle : MonoBehaviour
{
    public Light2D globalLight;
    private float dayLength = 120f;
    public float minIntensity = 0.05f;
    public float maxIntensity = 1.0f;

    private float counter = 60f;

    void Update()
    {
        if (globalLight == null || dayLength <= 0f) return;

        counter += Time.deltaTime;
        float normalizedTime = (counter % dayLength) / dayLength;
        float wave = Mathf.Sin(normalizedTime * Mathf.PI);
        globalLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, wave);
    }
}
