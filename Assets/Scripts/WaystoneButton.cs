using UnityEngine;
using UnityEngine.EventSystems;

public class WaystoneButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public enum ButtonType { Paintbrush, ColourWheel, MusicPanel }

    [Tooltip("Which button this is")]
    public ButtonType buttonType;

    [Tooltip("Text to display when hovering over this button")]
    public string hoverDisplayName;

    void Start()
    {
        if (string.IsNullOrEmpty(hoverDisplayName))
            hoverDisplayName = gameObject.name;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        var controller = NavigationTutorialController.Instance;
        if (controller == null)
            controller = FindObjectOfType<NavigationTutorialController>();
        if (controller == null) return;

        controller.SetHoverText(hoverDisplayName);

        switch (buttonType)
        {
            case ButtonType.Paintbrush:
                controller.OnPaintbrushFound();
                break;
            case ButtonType.ColourWheel:
                controller.OnColourWheelFound();
                break;
            case ButtonType.MusicPanel:
                controller.OnMusicPanelFound();
                break;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        var controller = NavigationTutorialController.Instance;
        if (controller == null)
            controller = FindObjectOfType<NavigationTutorialController>();
        if (controller != null)
            controller.SetHoverText("");
    }
}
