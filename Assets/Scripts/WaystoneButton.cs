using UnityEngine;
using UnityEngine.EventSystems;

public class WaystoneButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public enum ButtonType { Paintbrush, ColourWheel, MusicPanel }

    [Tooltip("Which button this is")]
    public ButtonType buttonType;

    [Tooltip("Text to display when hovering over this button")]
    public string hoverDisplayName;

    private NavigationTutorialController navigationController;

    void Start()
    {
        navigationController = FindObjectOfType<NavigationTutorialController>();

        if (string.IsNullOrEmpty(hoverDisplayName))
            hoverDisplayName = gameObject.name;
    }

    // Called when XR controller points at this UI button; updates hover text and notifies controller of the found item
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (navigationController == null) return;

        navigationController.SetHoverText(hoverDisplayName);

        switch (buttonType)
        {
            case ButtonType.Paintbrush:
                navigationController.OnPaintbrushFound();
                break;
            case ButtonType.ColourWheel:
                navigationController.OnColourWheelFound();
                break;
            case ButtonType.MusicPanel:
                navigationController.OnMusicPanelFound();
                break;
        }
    }

    // Called when XR controller stops pointing at this button; clears hover text
    public void OnPointerExit(PointerEventData eventData)
    {
        if (navigationController != null)
            navigationController.SetHoverText("");
    }
}
