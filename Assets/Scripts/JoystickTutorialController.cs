using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using System.Collections;
using System.Collections.Generic;

public class JoystickTutorialController : MonoBehaviour
{
    [Header("UI Panels & Text")]
    public GameObject mainMenuPanel;
    public GameObject joystickModulePanel;
    public Text instructionText; // Transparent top-of-screen instruction text
    public Button joystickNextButton;
    public Button homeButton;

    [Header("Bubble Module")]
    public GameObject[] coloredBubbles; // Array of 4 colored bubbles
    public GameObject bubblePopParticlePrefab; // Particle effect spawned on bubble pop
    private int bubblesPopped = 0;

    [Header("Resizing Module")]
    public GameObject targetResizeObject; // The object to resize
    public float minScale = 0.5f;
    public float maxScale = 2.5f;
    public float resizeSpeed = 2.0f;
    private float resizingTimer = 0f;

    private enum TutorialState { Menu, IntroAndRay, BubblePopping, ObjectResizing, Completed }
    private TutorialState currentState = TutorialState.Menu;

    void Start()
    {
        if (joystickNextButton != null)
            joystickNextButton.onClick.AddListener(OnJoystickNextClicked);

        if (homeButton != null)
            homeButton.onClick.AddListener(ReturnToHome);

        ShowMainMenu();
    }

    void Update()
    {
        if (currentState == TutorialState.BubblePopping)
        {
            CheckForBubbleTriggerClick();
        }
        else if (currentState == TutorialState.ObjectResizing)
        {
            HandleThumbstickResize();
        }
    }

    public void OnJoystickNextClicked()
    {
        if (currentState == TutorialState.Menu)
        {
            mainMenuPanel.SetActive(false);
            joystickModulePanel.SetActive(true);
            StartCoroutine(RunJoystickWorkflow());
        }
    }

    IEnumerator RunJoystickWorkflow()
    {
        // State 1: Welcome & Raycast tracking demonstration
        currentState = TutorialState.IntroAndRay;
        if (instructionText != null)
            instructionText.text = "Welcome to the joystick tutorial, here you will learn how to use the controller.\nAngle the controller up and down, notice how the line moves out of the controller with your movement.";

        // Wait for the requested 15-second pause
        yield return new WaitForSeconds(15f);

        // State 2: Bubble Popping Phase
        currentState = TutorialState.BubblePopping;
        bubblesPopped = 0;
        if (instructionText != null)
            instructionText.text = "Look around and find the bubbles – Point the line at one of the bubbles in front of you – Once the line touches the bubble, Use your index finger to press on the trigger button and pop the bubble.";

        foreach (GameObject bubble in coloredBubbles)
        {
            if (bubble != null) bubble.SetActive(true);
        }
    }

    // Called when a bubble is successfully targeted and clicked
    public void PopBubble(GameObject bubbleObj)
    {
        if (currentState != TutorialState.BubblePopping) return;

        // Spawn particle effect if assigned
        if (bubblePopParticlePrefab != null)
        {
            Instantiate(bubblePopParticlePrefab, bubbleObj.transform.position, Quaternion.identity);
        }

        bubbleObj.SetActive(false);
        bubblesPopped++;

        if (bubblesPopped >= coloredBubbles.Length)
        {
            StartCoroutine(StartResizingPhase());
        }
    }

    void CheckForBubbleTriggerClick()
    {
        // Check input from right controller trigger
        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller | InputDeviceCharacteristics.Right, devices);

        if (devices.Count > 0)
        {
            float triggerValue;
            if (devices[0].TryGetFeatureValue(CommonUsages.trigger, out triggerValue) && triggerValue > 0.75f)
            {
                // Optional: Raycast casting from controller can be linked here to automatically invoke PopBubble if hitting a bubble collider
            }
        }
    }

    IEnumerator StartResizingPhase()
    {
        currentState = TutorialState.ObjectResizing;
        if (instructionText != null)
            instructionText.text = "Look around to find the object. Now point to the object in front of you – With your thumb, move the joystick to the left and right and see how the object changes in size.";

        if (targetResizeObject != null)
            targetResizeObject.SetActive(true);

        resizingTimer = 20f;
        while (resizingTimer > 0f)
        {
            resizingTimer -= Time.deltaTime;
            yield return null;
        }

        // Completion text after 20s
        if (instructionText != null)
            instructionText.text = "Joystick module completed! You can return home.";
        currentState = TutorialState.Completed;
    }

    void HandleThumbstickResize()
    {
        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller | InputDeviceCharacteristics.Right, devices);

        if (devices.Count > 0)
        {
            Vector2 thumbstickValue;
            if (devices[0].TryGetFeatureValue(CommonUsages.primary2DAxis, out thumbstickValue))
            {
                float moveX = thumbstickValue.x; // Left/Right movement

                if (Mathf.Abs(moveX) > 0.1f && targetResizeObject != null)
                {
                    float scaleChange = moveX * resizeSpeed * Time.deltaTime;
                    Vector3 currentScale = targetResizeObject.transform.localScale;
                    float newScale = Mathf.Clamp(currentScale.x + scaleChange, minScale, maxScale);
                    targetResizeObject.transform.localScale = new Vector3(newScale, newScale, newScale);
                }
            }
        }
    }

    public void ShowMainMenu()
    {
        currentState = TutorialState.Menu;
        if (joystickModulePanel != null) joystickModulePanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);

        StopAllCoroutines();
        if (targetResizeObject != null) targetResizeObject.SetActive(false);
        foreach (GameObject bubble in coloredBubbles)
        {
            if (bubble != null) bubble.SetActive(false);
        }
    }

    public void ReturnToHome()
    {
        ShowMainMenu();
    }
}