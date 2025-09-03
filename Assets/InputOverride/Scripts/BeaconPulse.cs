using UnityEngine;

public class BeaconPulse : MonoBehaviour
{
    public float pulseSpeed = 1f;
    public float minSize = 2f;
    public float maxSize = 3f;
    public Color pulseColor = new Color(0, 1, 0.5f, 0.7f);

    private Renderer beaconRenderer;
    private float timer;

    void Start()
    {
        beaconRenderer = GetComponent<Renderer>();
        transform.localScale = Vector3.one * minSize;
    }

    void Update()
    {
        timer += Time.deltaTime * pulseSpeed;
        float scale = Mathf.Lerp(minSize, maxSize, Mathf.PingPong(timer, 1));
        transform.localScale = Vector3.one * scale;

        if (beaconRenderer != null)
        {
            Color color = pulseColor;
            color.a = Mathf.Lerp(0.3f, 0.8f, Mathf.PingPong(timer * 0.5f, 1));
            beaconRenderer.material.color = color;

            float emission = Mathf.Sin(timer * 3f) > 0.9f ? 5f : 1.5f;
            beaconRenderer.material.SetColor("_EmissionColor", pulseColor * emission);
        }
    }
}
