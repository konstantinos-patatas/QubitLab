using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class QubitState : MonoBehaviour
{
    // --- Scene references (set in the Inspector) ---
    public XRSocketInteractor[] slots;      // circuit Seat objects of slots in order, left to right
    public XRSocketInteractor seatM;        // the Measure slot
    public Transform arrow;                 // the arrow's root object

    // --- Settings ---
    public float turnSpeed = 600f;          // degrees per second: a full flip takes 0.3 s
    public float strength = 1f;             // hook for V2 noise, unused in V1(if noise is added ApllyGate and strength must be modified)

    // --- Results, read by the display scripts in Monitor on vr ---
    public Vector3 bloch = new Vector3(0f, 0f, 1f);
    public float probabilityZero = 1f;
    public bool measureSeated;
    public string circuit = "";             // e.g. "H > X > _", shown on the monitor

    string lastContents = "";

    void Update()
    {
        // 1. Start in |0> and apply the seated gates, left to right.
        Vector3 v = new Vector3(0f, 0f, 1f);
        string contents = "";

        foreach (XRSocketInteractor slot in slots)
        {
            GateToken gate = GateIn(slot);

            string name = "_";                         // empty slot
            if (gate != null)
            {
                name = gate.type.ToString();
                v = ApplyGate(gate.type, v);
            }

            if (contents != "") contents += " > ";
            contents += name;
        }

        // 2. Store the results for the display scripts(to apear on monitor).
        bloch = v;
        circuit = contents;
        probabilityZero = (1f + v.z) / 2f;
        measureSeated = GateIn(seatM) != null; // make sure M gate is on for measure to happen

        // 3. Log only when the circuit changes.
        if (contents != lastContents)
        {
            Debug.Log("Slots: " + contents + "| bloch " + v + " | P(0) = " + probabilityZero);
            lastContents = contents;
        }

        // 4. Turn the arrow towards the new state (Bloch z is Unity up).
        Vector3 direction = new Vector3(v.x, v.z, v.y);
        Quaternion target = Quaternion.FromToRotation(Vector3.up, direction);
        arrow.localRotation = Quaternion.RotateTowards(arrow.localRotation, target, turnSpeed * Time.deltaTime);
    }

    // What each gate does to the Bloch vector.
    // To add a gate: add its name to GateType, then add one case here.
    Vector3 ApplyGate(GateType type, Vector3 v)
    {
        switch (type)
        {
            case GateType.H: 
                return new Vector3(v.z, -v.y, v.x);
            case GateType.X: 
                return new Vector3(v.x, -v.y, -v.z);

            // case GateType.Z: return new Vector3(-v.x, -v.y, v.z);   // example for later
            default: return v;   // Measure or unknown: no change
        }
    }

    // The gate type label of whatever sits in a seat, or null if empty.
    GateToken GateIn(XRSocketInteractor seat)
    {
        if (!seat.hasSelection) return null;
        return seat.firstInteractableSelected.transform.GetComponent<GateToken>();
    }
}