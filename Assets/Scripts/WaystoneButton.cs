using UnityEngine;
using UnityEngine.EventSystems;

public class WaystoneButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public enum ButtonType { Waystone, Paintbrush, ColourWheel, MusicPanel }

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

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (navigationController != null)
        {
            navigationController.SetHoverText(hoverDisplayName);

            switch (buttonType)
            {
                case ButtonType.Waystone:
                    navigationController.OnWaystoneFound();
                    break;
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
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (navigationController != null)
        {
            navigationController.SetHoverText("");
        }
    }
}
