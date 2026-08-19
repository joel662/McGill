using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(XRSimpleInteractable))]
public class NavigationTarget : MonoBehaviour
{
    [Tooltip("Display name shown when hovering over this object")]
    public string displayName;

    private XRSimpleInteractable interactable;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();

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
        var controller = NavigationTutorialController.Instance;
        if (controller == null)
            controller = FindObjectOfType<NavigationTutorialController>();
        if (controller == null) return;

        controller.SetHoverText(displayName);
    }

    void OnHoverExited(HoverExitEventArgs args)
    {
        var controller = NavigationTutorialController.Instance;
        if (controller == null)
            controller = FindObjectOfType<NavigationTutorialController>();
        if (controller != null)
            controller.SetHoverText("");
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
