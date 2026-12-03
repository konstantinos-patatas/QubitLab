using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SlotFeedback : MonoBehaviour
{
    public Renderer ring;                                         // this slot's ring quad
    public Color seatedColor = new Color(0.36f, 1f, 0.54f);       // green
    public float pulseSize = 1.2f;                                // ring starts this much bigger
    public float pulseTime = 0.4f;                                // seconds to settle back

    XRSocketInteractor socket;
    Material material;
    Color emptyColor;
    Vector3 normalScale;
    bool wasSeated;
    float pulseClock;

    void Start()
    {
        socket = GetComponent<XRSocketInteractor>();
        material = ring.material;                    // this ring's own copy
        emptyColor = material.GetColor("_BaseColor");
        normalScale = ring.transform.localScale;
        pulseClock = pulseTime;                       // no pulse until a gate seats
    }

    void Update()
    {
        bool seated = socket.hasSelection;

        if (seated && !wasSeated) pulseClock = 0f;    // a gate has just seated
        wasSeated = seated;

        pulseClock += Time.deltaTime;
        float t = Mathf.Clamp01(pulseClock / pulseTime);
        ring.transform.localScale = normalScale * Mathf.Lerp(pulseSize, 1f, t);

        if (seated) material.SetColor("_BaseColor", seatedColor);
        else material.SetColor("_BaseColor", emptyColor);
    }
}