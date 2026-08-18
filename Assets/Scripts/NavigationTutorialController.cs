using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class NavigationTutorialController : MonoBehaviour
{
    [Header("UI Panels & Text")]
    public GameObject mainMenuPanel;
    public GameObject navigationModulePanel;
    public TMP_Text instructionText;
    public TMP_Text hoverText;
    public Button navigationNextButton;
    public GameObject homeButtonGO;
    public Button homeButton;

    [Header("Navigation Target")]
    public GameObject waystoneCanvas;

    [Header("Waystone Buttons")]
    public GameObject paintbrushButton;
    public GameObject colourWheelButton;
    public GameObject musicPanelButton;

    [Header("Arrow Visual Cues")]
    public RectTransform arrowContainer;
    public GameObject arrowUIPrefab;
    public int arrowCount = 1;
    public float arrowSpacing = 80f;
    public float hideArrowAngle = 30f;

    [Header("References")]
    public Transform playerCamera;

    private enum NavigationStep { Menu, Intro, FindWaystone, FindPaintbrush, FindColourWheel, FindMusicPanel, Completed }
    private NavigationStep currentStep = NavigationStep.Menu;

    private List<GameObject> activeArrows = new List<GameObject>();

    void Start()
    {
        if (navigationNextButton != null)
            navigationNextButton.onClick.AddListener(OnNavigationNextClicked);

        if (homeButton != null)
            homeButton.onClick.AddListener(ReturnToHome);

        if (homeButtonGO != null)
            homeButtonGO.SetActive(false);

        if (playerCamera == null)
            playerCamera = Camera.main?.transform;

        if (hoverText != null)
            hoverText.text = "";

        ShowMainMenu();
    }

    void Update()
    {
        if (currentStep == NavigationStep.FindWaystone)
        {
            UpdateArrowRotations();
        }
    }

    public void OnNavigationNextClicked()
    {
        if (currentStep == NavigationStep.Menu)
        {
            mainMenuPanel.SetActive(false);
            navigationModulePanel.SetActive(true);
            StartCoroutine(RunNavigationWorkflow());
        }
    }

    IEnumerator RunNavigationWorkflow()
    {
        // Step 1: Intro
        currentStep = NavigationStep.Intro;
        if (instructionText != null)
            instructionText.text = "Welcome to the navigation tutorial, here you will learn where to find the tools you will need for your artmaking experience.";

        yield return new WaitForSeconds(5f);

        // Step 2: Find Waystone with arrow
        currentStep = NavigationStep.FindWaystone;
        if (instructionText != null)
            instructionText.text = "Turn your head and follow the arrow to find the waystone.";

        if (waystoneCanvas != null)
            waystoneCanvas.SetActive(true);

        if (hoverText != null)
            hoverText.text = "WayStone";

        SpawnArrows();
    }

    void SpawnArrows()
    {
        ClearArrows();
        if (arrowUIPrefab == null || arrowContainer == null) return;

        for (int i = 0; i < arrowCount; i++)
        {
            GameObject arrow = Instantiate(arrowUIPrefab, arrowContainer);
            float offset = (i - (arrowCount - 1) / 2f) * arrowSpacing;
            arrow.transform.localPosition = new Vector3(offset, 0f, 0f);
            activeArrows.Add(arrow);
        }
    }

    void UpdateArrowRotations()
    {
        if (waystoneCanvas == null || !waystoneCanvas.activeSelf) return;
        if (playerCamera == null) return;

        Vector3 toTarget = waystoneCanvas.transform.position - playerCamera.position;
        Vector3 forward = playerCamera.forward;

        toTarget.y = 0;
        forward.y = 0;

        float angle = Vector3.SignedAngle(forward, toTarget, Vector3.up);
        bool isLookingAtTarget = Mathf.Abs(angle) < hideArrowAngle;

        if (isLookingAtTarget)
        {
            OnWaystoneFound();
            return;
        }

        foreach (GameObject arrow in activeArrows)
        {
            if (arrow == null) continue;
            arrow.transform.localRotation = Quaternion.Euler(0f, 0f, -angle);
        }
    }

    public void OnWaystoneFound()
    {
        if (currentStep != NavigationStep.FindWaystone) return;

        currentStep = NavigationStep.FindPaintbrush;
        ClearArrows();

        if (hoverText != null)
            hoverText.text = "WayStone";

        StartCoroutine(GoToPaintbrushStep());
    }

    IEnumerator GoToPaintbrushStep()
    {
        yield return new WaitForSeconds(1f);

        if (instructionText != null)
            instructionText.text = "Look around and point the controller to the paintbrushes.";
    }

    public void OnPaintbrushFound()
    {
        if (currentStep != NavigationStep.FindPaintbrush) return;

        StartCoroutine(GoToColourWheelStep());
    }

    IEnumerator GoToColourWheelStep()
    {
        yield return new WaitForSeconds(1f);

        currentStep = NavigationStep.FindColourWheel;
        if (instructionText != null)
            instructionText.text = "Now, find the colour wheel and point to the colour wheel with your controller.";
    }

    public void OnColourWheelFound()
    {
        if (currentStep != NavigationStep.FindColourWheel) return;

        StartCoroutine(GoToMusicPanelStep());
    }

    IEnumerator GoToMusicPanelStep()
    {
        yield return new WaitForSeconds(1f);

        currentStep = NavigationStep.FindMusicPanel;
        if (instructionText != null)
            instructionText.text = "Now, point your controller to the music panel.";
    }

    public void OnMusicPanelFound()
    {
        if (currentStep != NavigationStep.FindMusicPanel) return;

        CompleteNavigation();
    }

    public void SetHoverText(string text)
    {
        if (hoverText != null)
        {
            hoverText.text = string.IsNullOrEmpty(text) ? "WayStone" : text;
        }
    }

    void CompleteNavigation()
    {
        currentStep = NavigationStep.Completed;

        if (instructionText != null)
            instructionText.text = "Navigation module completed! You can return home.";

        if (hoverText != null)
            hoverText.text = "";

        if (homeButtonGO != null)
            homeButtonGO.SetActive(true);
    }

    void ClearArrows()
    {
        foreach (GameObject arrow in activeArrows)
        {
            if (arrow != null) Destroy(arrow);
        }
        activeArrows.Clear();
    }

    public void ShowMainMenu()
    {
        currentStep = NavigationStep.Menu;

        if (navigationModulePanel != null) navigationModulePanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (homeButtonGO != null) homeButtonGO.SetActive(false);
        if (hoverText != null) hoverText.text = "";

        StopAllCoroutines();
        ClearArrows();

        if (waystoneCanvas != null)
            waystoneCanvas.SetActive(false);
    }

    public void ReturnToHome()
    {
        ShowMainMenu();
    }
}
