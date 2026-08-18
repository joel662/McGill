using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(XRSimpleInteractable))]
public class NavigationTarget : MonoBehaviour
{
    [Tooltip("Display name shown when hovering over this object")]
    public string displayName;

    [Tooltip("Is this the main waystone object?")]
    public bool isWaystone = true;

    private NavigationTutorialController navigationController;
    private XRSimpleInteractable interactable;
    private Collider waystoneCollider;
    private bool hasBeenFound = false;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        waystoneCollider = GetComponent<Collider>();
        navigationController = FindObjectOfType<NavigationTutorialController>();

        if (interactable != null)
        {
            interactable.hoverEntered.AddListener(OnHoverEntered);
            interactable.hoverExited.AddListener(OnHoverExited);
        }

        if (string.IsNullOrEmpty(displayName))
            displayName = gameObject.name;
    }

    void OnEnable()
    {
        hasBeenFound = false;
        if (waystoneCollider != null)
            waystoneCollider.enabled = true;
    }

    // Called when XR controller ray hovers over this object; updates hover text and disables collider if waystone
    void OnHoverEntered(HoverEnterEventArgs args)
    {
        if (navigationController == null) return;

        navigationController.SetHoverText(displayName);

        if (isWaystone && !hasBeenFound)
        {
            hasBeenFound = true;
            if (waystoneCollider != null)
                waystoneCollider.enabled = false;
        }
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
