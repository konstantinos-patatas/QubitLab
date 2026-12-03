using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GateReturn : MonoBehaviour
{
    public Transform home;          // set on each gate in the scene
    public BoxCollider workZone;    // set on each gate in the scene
    public float waitInZone = 10f;  // seconds on the bench before going home
    public float waitOutside = 2.5f;// seconds off the bench before going home
    public float glideTime = 0.3f;  // seconds the trip home takes

    XRGrabInteractable grab;
    Rigidbody body;
    Collider[] colliders;
    GateReturn[] allGates;

    float timer;
    bool gliding;
    float glideClock;
    Vector3 startPos;
    Quaternion startRot;

    void Start()
    {
        grab = GetComponent<XRGrabInteractable>();
        body = GetComponent<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();
        allGates = FindObjectsByType<GateReturn>(FindObjectsSortMode.None);
    }

    void Update()
    {
        if (gliding) { Glide(); return; }

        // Held or seated: leave it alone.
        if (grab.isSelected) { timer = 0f; return; }

        // Already at home.
        if (Vector3.Distance(transform.position, home.position) < 0.03f) { timer = 0f; return; }

        timer += Time.deltaTime;

        float wait = waitOutside;
        if (workZone.bounds.Contains(transform.position)) wait = waitInZone;

        if (timer >= wait && !HomeIsTaken()) StartGlide();
    }

    // True if another gate is sitting on this gate's home.
    bool HomeIsTaken()
    {
        foreach (GateReturn other in allGates)
        {
            if (other != this && Vector3.Distance(other.transform.position, home.position) < 0.08f)
                return true;
        }
        return false;
    }

    void StartGlide()
    {
        gliding = true;
        glideClock = 0f;
        startPos = transform.position;
        startRot = transform.rotation;

        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.isKinematic = true;                       // no gravity during the trip
        foreach (Collider c in colliders) c.enabled = false;   // pass through other gates
    }

    void Glide()
    {
        glideClock += Time.deltaTime;
        float t = glideClock / glideTime;
        transform.position = Vector3.Lerp(startPos, home.position, t);
        transform.rotation = Quaternion.Lerp(startRot, home.rotation, t);

        if (t >= 1f)
        {
            gliding = false;
            timer = 0f;
            foreach (Collider c in colliders) c.enabled = true;
            body.isKinematic = false;
        }
    }
}