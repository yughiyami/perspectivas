using UnityEngine;
using System.Collections;

public class PedestalLightPulse : MonoBehaviour
{
    private Light pedestalLight;
    public float minIntensity = 0.8f;
    public float maxIntensity = 2.0f;
    public float pulseSpeed = 1.5f;

    void Start()
    {
        pedestalLight = GetComponent<Light>();
        if (pedestalLight != null)
        {
            StartCoroutine(PulseRoutine());
        }
    }

    IEnumerator PulseRoutine()
    {
        while (true)
        {
            float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;
            pedestalLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
            yield return null;
        }
    }
}
