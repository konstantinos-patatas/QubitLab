using UnityEngine;
using TMPro;

public class MonitorDisplay : MonoBehaviour
{
    // --- Scene references (set in the Inspector) ---
    public QubitState qubit;
    public MeasureShots measure;
    public TMP_Text text;                    // Monitor/MonitorCanvas/MonitorText

    // --- Colours (hex, no #) ---
    public string onColour = "F2B632";       // amber
    public string offColour = "E05A5A";      // red
    public string headerColour = "7FC8E0";   // dim cyan

    // What is on screen now, so the text is rebuilt only when something changes.
    string lastCircuit = "";
    bool lastMeasuring;
    int lastShots = -1;
    int lastZeros = -1;

    void Update()
    {
        bool measuring = qubit.measureSeated;

        if (qubit.circuit == lastCircuit && measuring == lastMeasuring
            && measure.shots == lastShots && measure.zeros == lastZeros) return;

        lastCircuit = qubit.circuit;
        lastMeasuring = measuring;
        lastShots = measure.shots;
        lastZeros = measure.zeros;

        text.text = BuildText(measuring);
    }

    // Writes the 7 monitor lines.
    string BuildText(bool measuring)
    {
        string t = "";

        // 1. Status line.
        if (measuring) t += Colour("MEASURE: ON", onColour) + "\n";
        else t += Colour("MEASURE: OFF", offColour) + "\n";
        t += "\n"; // one more space to seperate sections

        // 2. The circuit that is built.
        t += Colour("CIRCUIT", headerColour) + "\n";
        t += "  " + qubit.circuit + "\n";
        t += "\n"; // one more space to seperate sections

        // 3. The chance of each result, from the arrow.
        int chance0 = Mathf.RoundToInt(qubit.probabilityZero * 100f);
        int chance1 = 100 - chance0;
        t += Colour("CHANCE OF EACH RESULT", headerColour) + "\n";
        t += "  0: " + chance0 + "%   1: " + chance1 + "%\n";
        t += "\n"; // one more space to seperate sections

        // 4. The results so far, from the shots.
        if (!measuring)
        {
            t += Colour("RESULTS", headerColour) + "\n";
            t += "  seat M to measure";
        }
        else if (measure.shots == 0)
        {
            t += Colour("RESULTS", headerColour) + "\n";
            t += "  waiting...";
        }
        else
        {
            int seen0 = Mathf.RoundToInt(100f * measure.zeros / measure.shots);
            int seen1 = 100 - seen0;
            string unit = (measure.shots == 1) ? " shot" : " shots";
            t += Colour("RESULTS (" + measure.shots + unit + ")", headerColour) + "\n";
            t += "  0: " + seen0 + "%   1: " + seen1 + "%";
        }

        return t;
    }

    // Wraps words in a TextMeshPro colour tag.
    string Colour(string words, string hex)
    {
        return "<color=#" + hex + ">" + words + "</color>";
    }
}