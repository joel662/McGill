using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(XRSimpleInteractable))]
public class NavigationTarget : MonoBehaviour
{
    [Tooltip("Display name shown when hovering over this object")]
    public string displayName;

    private NavigationTutorialController navigationController;
    private XRSimpleInteractable interactable;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        navigationController = FindObjectOfType<NavigationTutorialController>();

        if (interactable != null)
        {
            interactable.hoverEntered.AddListener(OnHoverEntered);
            interactable.hoverExited.AddListener(OnHoverExited);
        }

        if (string.IsNullOrEmpty(displayName))
            displayName = gameObject.name;
    }

    void OnHoverEntered(HoverEnterEventArgs args)
    {
        if (navigationController == null) return;

        navigationController.SetHoverText(displayName);
    }

    // Called when XR controller ray stops hovering; clears the hover text
    void OnHoverExited(HoverExitEventArgs args)
    {
        if (navigationController != null)
            navigationController.SetHoverText("");
    }

    void OnDestroy()
    {
        if (interactable != null)
        {
            interactable.hoverEntered.RemoveListener(OnHoverEntered);
            interactable.hoverExited.RemoveListener(OnHoverExited);
        }
    }
}
