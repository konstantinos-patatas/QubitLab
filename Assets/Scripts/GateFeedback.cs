using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class GateFeedback : MonoBehaviour
{
    public Renderer body;               // the gate's Body mesh
    public float hoverAmount = 0.35f;   // 0 = normal colour, 1 = white
    public float heldAmount = 0.65f;

    XRGrabInteractable grab;
    Material material;
    Color baseColor;


    void Start()
    {
        grab = GetComponent<XRGrabInteractable>();
        material = body.material;                    // this gate's own copy
        baseColor = material.GetColor("_BaseColor");
    }

    void Update()
    {
        //Update the amount of base color depending of is hovered or placed and seated on slot

        // Seated = held by a slot, not by a hand.
        bool seated = grab.firstInteractorSelecting is XRSocketInteractor;

        float amount = 0f;
        if (grab.isSelected && !seated) amount = heldAmount;
        else if (HoveredByHand()) amount = hoverAmount;

        material.SetColor("_BaseColor", Color.Lerp(baseColor, Color.white, amount));
    }

    // True if a hand (not a slot) is in grab range.
    bool HoveredByHand()
    {
        foreach (var interactor in grab.interactorsHovering)
        {
            if (!(interactor is XRSocketInteractor)) return true;
        }
        return false;
    }
}