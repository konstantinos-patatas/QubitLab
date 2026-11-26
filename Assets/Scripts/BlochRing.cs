using UnityEngine;
using UnityEngine.Rendering;

public class BlochRing : MonoBehaviour
{
    public float radius = 0.5f;          // sphere radius in its local units
    public float thickness = 0.008f;
    public int segments = 48;            // dashes, or pieces of a solid arc
    public float startDegrees = 0f;
    public float arcDegrees = 360f;
    [Range(0f, 0.9f)] public float gapFraction = 0f;   // 0 = solid, 0.5 = dashed
    public Material lineMaterial;

    void Start()
    {
        float step = arcDegrees / segments;
        for (int i = 0; i < segments; i++)
        {
            float mid = (startDegrees + (i + 0.5f) * step) * Mathf.Deg2Rad;
            float length = step * Mathf.Deg2Rad * radius * (1f - gapFraction);
            if (gapFraction == 0f) length *= 1.05f;   // tiny overlap so no cracks

            GameObject piece = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(piece.GetComponent<Collider>());
            piece.transform.SetParent(transform, false);
            piece.transform.localPosition = new Vector3(Mathf.Cos(mid), 0f, Mathf.Sin(mid)) * radius;
            piece.transform.localRotation = Quaternion.LookRotation(
                new Vector3(-Mathf.Sin(mid), 0f, Mathf.Cos(mid)), Vector3.up);
            piece.transform.localScale = new Vector3(thickness, thickness, length);

            Renderer r = piece.GetComponent<Renderer>();
            r.sharedMaterial = lineMaterial;
            r.shadowCastingMode = ShadowCastingMode.Off;
        }
    }
}