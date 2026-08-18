using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class JoystickTutorialController : MonoBehaviour
{
    [Header("UI Panels & Text")]
    public GameObject mainMenuPanel;
    public GameObject joystickModulePanel;
    public GameObject navigationModuleButton;
    public TMP_Text instructionText;
    public Button joystickNextButton;
    public GameObject homeButtonGO;
    public Button homeButton;

    [Header("Bubble Module Spawning")]
    public GameObject bubblePrefab; // Drag your Bubble prefab here
    public Material[] bubbleMaterials; // Drag Color1, Color2, Color3, Color4 here
    public Transform[] bubbleSpawnPoints; // Optional preset locations around the user
    private List<GameObject> activeBubbles = new List<GameObject>();
    private int bubblesPopped = 0;

    [Header("Resizing Module")]
    public GameObject resizeObjectPrefab;
    public float minScale = 0.5f;
    public float maxScale = 2.5f;
    public float resizeSpeed = 2.0f;
    private List<GameObject> activeResizeObjects = new List<GameObject>();
    private GameObject currentHoveredResizeObject;
    private float resizingTimer = 0f;

    private enum TutorialState { Menu, IntroAndRay, BubblePopping, ObjectResizing, Completed }
    private TutorialState currentState = TutorialState.Menu;

    void Start()
    {
        if (joystickNextButton != null)
            joystickNextButton.onClick.AddListener(OnJoystickNextClicked);

        if (homeButton != null)
            homeButton.onClick.AddListener(ReturnToHome);

        if (homeButtonGO != null)
            homeButtonGO.SetActive(false);

        ShowMainMenu();
    }

    void Update()
    {
        if (currentState == TutorialState.ObjectResizing)
        {
            HandleThumbstickResize();
        }
    }

    public void OnJoystickNextClicked()
    {
        if (currentState == TutorialState.Menu)
        {
            if (navigationModuleButton != null)
                navigationModuleButton.SetActive(false);
            mainMenuPanel.SetActive(false);
            joystickModulePanel.SetActive(true);
            StartCoroutine(RunJoystickWorkflow());
        }
    }

    IEnumerator RunJoystickWorkflow()
    {
        currentState = TutorialState.IntroAndRay;
        if (instructionText != null)
            instructionText.text = "Welcome to the joystick tutorial, here you will learn how to use the controller.\nAngle the controller up and down, notice how the line moves out of the controller with your movement.";

        // Wait for the requested 15-second pause
        yield return new WaitForSeconds(15f);

        StartBubblePoppingPhase();
    }

    void StartBubblePoppingPhase()
    {
        currentState = TutorialState.BubblePopping;
        bubblesPopped = 0;
        if (instructionText != null)
            instructionText.text = "Look around and find the bubbles – Point the line at one of the bubbles in front of you – Once the line touches the bubble, Use your index finger to press on the trigger button and pop the bubble.";

        ClearBubbles();

        // Spawn 4 bubbles using Color1 to Color4 materials
        for (int i = 0; i < 4; i++)
        {
            Vector3 spawnPos = Vector3.forward * 2f + new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(0f, 1f), Random.Range(0f, 1.5f));
            if (bubbleSpawnPoints != null && i < bubbleSpawnPoints.Length && bubbleSpawnPoints[i] != null)
            {
                spawnPos = bubbleSpawnPoints[i].position;
            }

            if (bubblePrefab != null)
            {
                GameObject newBubble = Instantiate(bubblePrefab, spawnPos, Quaternion.identity);
                BubbleItem item = newBubble.GetComponent<BubbleItem>();
                if (item != null && bubbleMaterials != null && i < bubbleMaterials.Length)
                {
                    item.Initialize(bubbleMaterials[i]);
                }
                activeBubbles.Add(newBubble);
            }
        }
    }

    public void RegisterBubblePopped(GameObject bubbleObj)
    {
        if (currentState != TutorialState.BubblePopping) return;

        bubblesPopped++;

        if (bubblesPopped >= 4)
        {
            ClearBubbles();
            StartCoroutine(StartResizingPhase());
        }
    }

    IEnumerator StartResizingPhase()
    {
        currentState = TutorialState.ObjectResizing;
        if (instructionText != null)
            instructionText.text = "Look around to find the objects. Now point to an object in front of you – With your thumb, move the joystick to the left and right and see how the objects change in size.";

        SpawnResizeObjects();

        resizingTimer = 20f;
        while (resizingTimer > 0f)
        {
            resizingTimer -= Time.deltaTime;
            yield return null;
        }

        ClearResizeObjects();

        if (instructionText != null)
            instructionText.text = "Joystick module completed! You can return home.";
        currentState = TutorialState.Completed;

        Debug.Log("Tutorial completed. homeButtonGO is " + (homeButtonGO != null ? "assigned" : "NULL"));
        if (homeButtonGO != null)
            homeButtonGO.SetActive(true);
    }

    void SpawnResizeObjects()
    {
        ClearResizeObjects();

        if (resizeObjectPrefab == null || bubbleSpawnPoints == null) return;

        for (int i = 0; i < bubbleSpawnPoints.Length; i++)
        {
            if (bubbleSpawnPoints[i] == null) continue;
            GameObject obj = Instantiate(resizeObjectPrefab, bubbleSpawnPoints[i].position, Quaternion.identity);

            if (obj.GetComponent<Collider>() == null)
                obj.AddComponent<BoxCollider>();

            var interactable = obj.GetComponent<XRSimpleInteractable>();
            if (interactable == null)
                interactable = obj.AddComponent<XRSimpleInteractable>();

            interactable.hoverEntered.AddListener((args) => currentHoveredResizeObject = obj);
            interactable.hoverExited.AddListener((args) =>
            {
                if (currentHoveredResizeObject == obj)
                    currentHoveredResizeObject = null;
            });

            activeResizeObjects.Add(obj);
        }
    }

    void ClearResizeObjects()
    {
        foreach (GameObject obj in activeResizeObjects)
        {
            if (obj != null) Destroy(obj);
        }
        activeResizeObjects.Clear();
        currentHoveredResizeObject = null;
    }

    void HandleThumbstickResize()
    {
        if (currentHoveredResizeObject == null) return;

        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller, devices);

        float moveX = 0f;
        foreach (var device in devices)
        {
            Vector2 thumbstickValue;
            if (device.TryGetFeatureValue(CommonUsages.primary2DAxis, out thumbstickValue))
            {
                if (Mathf.Abs(thumbstickValue.x) > Mathf.Abs(moveX))
                    moveX = thumbstickValue.x;
            }
        }

        if (Mathf.Abs(moveX) > 0.1f)
        {
            float scaleChange = moveX * resizeSpeed * Time.deltaTime;
            Vector3 currentScale = currentHoveredResizeObject.transform.localScale;
            float newScale = Mathf.Clamp(currentScale.x + scaleChange, minScale, maxScale);
            currentHoveredResizeObject.transform.localScale = new Vector3(newScale, newScale, newScale);
        }
    }

    void ClearBubbles()
    {
        foreach (GameObject b in activeBubbles)
        {
            if (b != null) Destroy(b);
        }
        activeBubbles.Clear();
    }

    public void ShowMainMenu()
    {
        currentState = TutorialState.Menu;
        if (joystickModulePanel != null) joystickModulePanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (navigationModuleButton != null) navigationModuleButton.SetActive(true);
        if (homeButtonGO != null) homeButtonGO.SetActive(false);

        StopAllCoroutines();
        ClearBubbles();
        ClearResizeObjects();
    }

    public void ReturnToHome()
    {
        ShowMainMenu();
    }
}