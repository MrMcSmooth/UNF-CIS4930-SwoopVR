using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Filtering;

[RequireComponent(typeof(XRGrabInteractable))]
public class PreventGrabStealing : MonoBehaviour,
    IXRSelectFilter, IXRHoverFilter
{
    private XRGrabInteractable grab;

    public bool canProcess => isActiveAndEnabled;

    private void Start()
    {
        grab = GetComponent<XRGrabInteractable>();

        grab.selectFilters.Add(this);
        grab.hoverFilters.Add(this);

        Debug.Log("PreventGrabStealing initialized!");
    }

    private void OnDestroy()
    {
        if (grab != null)
        {
            grab.selectFilters.Remove(this);
            grab.hoverFilters.Remove(this);
        }
    }

    public bool Process(
        IXRSelectInteractor interactor,
        IXRSelectInteractable interactable)
    {
        return !interactable.isSelected ||
            interactable.interactorsSelecting.Contains(interactor);
    }

    public bool Process(
        IXRHoverInteractor interactor,
        IXRHoverInteractable interactable)
    {
        if (interactable is IXRSelectInteractable selectable)
        {
            if (!selectable.isSelected)
                return true;

            return interactor is IXRSelectInteractor selecting &&
                selectable.interactorsSelecting.Contains(selecting);
        }

        return true;
    }
}