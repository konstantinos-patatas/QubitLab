using UnityEngine;

public class MeasureShots : MonoBehaviour
{
    // --- Scene reference ---
    public QubitState qubit;                // drag the QubitState object here

    // --- Settings ---
    public float tickSeconds = 0.5f;        // time between batches of shots
    public int shotsPerTick = 5;            // shots taken each tick (10 shots per second)

    // --- Results, read by MonitorDisplay ---
    public int zeros;
    public int ones;
    public int shots;

    float timer;
    string lastCircuit = "";
    bool wasMeasuring;

    void Update()
    {
        // 1. Start a fresh tally when the circuit changes or the Measure gate is seated again.
        bool measuring = qubit.measureSeated;
        if (qubit.circuit != lastCircuit || (measuring && !wasMeasuring))
        {
            ResetTally();
            lastCircuit = qubit.circuit;
        }
        wasMeasuring = measuring;

        // 2. No Measure gate, no shots.
        if (!measuring) return;

        // 3. Every tick, take a batch of shots.
        timer += Time.deltaTime;
        if (timer >= tickSeconds)
        {
            timer = 0f;
            for (int i = 0; i < shotsPerTick; i++) TakeShot();
        }
    }

    // One shot: one random measurement of the current state.
    void TakeShot()
    {
        float roll = Random.value;              // 0 to 1
        if (roll >= 1f) roll = 0f;              // keeps certain states exact (always 0 or always 1)

        if (roll < qubit.probabilityZero) zeros++;
        else ones++;
        shots++;
    }

    void ResetTally()
    {
        zeros = 0;
        ones = 0;
        shots = 0;
        timer = 0f;
    }
}