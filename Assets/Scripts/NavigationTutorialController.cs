using UnityEngine;
using UnityEngine.UI;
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
    public Collider waystoneCollider;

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

    // Called when the Next button is clicked to start the navigation tutorial
    public void OnNavigationNextClicked()
    {
        if (currentStep == NavigationStep.Menu)
        {
            mainMenuPanel.SetActive(false);
            navigationModulePanel.SetActive(true);
            StartCoroutine(RunNavigationWorkflow());
        }
    }

    // Main workflow coroutine that guides user through the navigation tutorial steps
    IEnumerator RunNavigationWorkflow()
    {
        currentStep = NavigationStep.Intro;
        SetInstructionText("Welcome to the navigation tutorial, here you will learn where to find the tools you will need for your artmaking experience.");

        yield return new WaitForSeconds(5f);

        currentStep = NavigationStep.FindWaystone;
        SetInstructionText("Turn your head and follow the arrow to find the waystone.");

        if (waystoneCanvas != null)
            waystoneCanvas.SetActive(true);

        SetHoverText("WayStone");
        SpawnArrows();
    }

    // Instantiates arrow UI prefabs to guide the player toward the waystone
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

    // Calculates angle to waystone and rotates arrows to point toward it; triggers OnWaystoneFound when player looks at waystone
    void UpdateArrowRotations()
    {
        if (waystoneCanvas == null || !waystoneCanvas.activeSelf || playerCamera == null) return;

        Vector3 toTarget = waystoneCanvas.transform.position - playerCamera.position;
        Vector3 forward = playerCamera.forward;
        toTarget.y = 0;
        forward.y = 0;

        float angle = Vector3.SignedAngle(forward, toTarget, Vector3.up);

        if (Mathf.Abs(angle) < hideArrowAngle)
        {
            OnWaystoneFound();
            return;
        }

        foreach (GameObject arrow in activeArrows)
        {
            if (arrow != null)
                arrow.transform.localRotation = Quaternion.Euler(0f, 0f, -angle);
        }
    }

    // Called when player looks at the waystone; clears arrows and disables collider so controller can reach buttons
    public void OnWaystoneFound()
    {
        if (currentStep != NavigationStep.FindWaystone) return;

        currentStep = NavigationStep.FindPaintbrush;
        ClearArrows();

        if (waystoneCollider != null)
            waystoneCollider.enabled = false;

        StartCoroutine(ShowInstructionAfterDelay("Look around and point the controller to the paintbrushes."));
    }

    // Called when player points at the paintbrush button on the waystone
    public void OnPaintbrushFound()
    {
        if (currentStep != NavigationStep.FindPaintbrush) return;
        StartCoroutine(TransitionToStep(NavigationStep.FindColourWheel,
            "Now, find the colour wheel and point to the colour wheel with your controller."));
    }

    // Called when player points at the colour wheel button on the waystone
    public void OnColourWheelFound()
    {
        if (currentStep != NavigationStep.FindColourWheel) return;
        StartCoroutine(TransitionToStep(NavigationStep.FindMusicPanel,
            "Now, point your controller to the music panel."));
    }

    // Called when player points at the music panel button on the waystone
    public void OnMusicPanelFound()
    {
        if (currentStep != NavigationStep.FindMusicPanel) return;
        CompleteNavigation();
    }

    // Waits before showing the next instruction text
    IEnumerator ShowInstructionAfterDelay(string instruction)
    {
        yield return new WaitForSeconds(1f);
        SetInstructionText(instruction);
    }

    // Waits before transitioning to the next step and updating instruction text
    IEnumerator TransitionToStep(NavigationStep nextStep, string instruction)
    {
        yield return new WaitForSeconds(1f);
        currentStep = nextStep;
        SetInstructionText(instruction);
    }

    // Updates the hover text display; defaults to "WayStone" when empty
    public void SetHoverText(string text)
    {
        if (hoverText != null)
            hoverText.text = string.IsNullOrEmpty(text) ? "WayStone" : text;
    }

    // Updates the instruction text display
    void SetInstructionText(string text)
    {
        if (instructionText != null)
            instructionText.text = text;
    }

    // Marks the navigation module as completed and shows the home button
    void CompleteNavigation()
    {
        currentStep = NavigationStep.Completed;
        SetInstructionText("Navigation module completed! You can return home.");

        if (homeButtonGO != null)
            homeButtonGO.SetActive(true);
    }

    // Destroys all active arrow instances and clears the list
    void ClearArrows()
    {
        foreach (GameObject arrow in activeArrows)
        {
            if (arrow != null) Destroy(arrow);
        }
        activeArrows.Clear();
    }

    // Resets the tutorial to the main menu state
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

        if (waystoneCollider != null)
            waystoneCollider.enabled = true;
    }

    // Returns to the main menu when home button is clicked
    public void ReturnToHome()
    {
        ShowMainMenu();
    }
}
