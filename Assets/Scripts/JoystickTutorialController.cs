using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class JoystickTutorialController : MonoBehaviour
{
    public static JoystickTutorialController Instance { get; private set; }

    [Header("UI Panels & Text")]
    public GameObject mainMenuPanel;
    public GameObject joystickModulePanel;
    public TMP_Text instructionText;
    public Button joystickNextButton;
    public GameObject homeButtonGO;
    public Button homeButton;

    [Header("Bubble Module Spawning")]
    public GameObject bubblePrefab;
    public Material[] bubbleMaterials;
    public Transform[] bubbleSpawnPoints;

    [Header("Resizing Module")]
    public GameObject resizeObjectPrefab;
    public float minScale = 0.5f;
    public float maxScale = 2.5f;
    public float resizeSpeed = 2.0f;

    private enum TutorialState { Menu, IntroAndRay, BubblePopping, ObjectResizing, Completed }
    private TutorialState currentState = TutorialState.Menu;

    private List<GameObject> activeBubbles = new List<GameObject>();
    private List<GameObject> activeResizeObjects = new List<GameObject>();
    private List<InputDevice> cachedDevices = new List<InputDevice>();
    private GameObject currentHoveredResizeObject;
    private int bubblesPopped = 0;
    private float resizingTimer = 0f;
    private float deviceRefreshTimer = 0f;
    private const float DeviceRefreshInterval = 1f;

    private AudioSource audioSource;
    private AudioClip clipIntro;
    private AudioClip clipBubblePhase;
    private AudioClip clipResizePhase;
    private AudioClip clipCompleted;

    void Awake()
    {
        Instance = this;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.loop = false;

        clipIntro = Resources.Load<AudioClip>("Audio/joystick_intro");
        clipBubblePhase = Resources.Load<AudioClip>("Audio/joystick_bubbles");
        clipResizePhase = Resources.Load<AudioClip>("Audio/joystick_resize");
        clipCompleted = Resources.Load<AudioClip>("Audio/joystick_completed");
    }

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
            mainMenuPanel.SetActive(false);
            joystickModulePanel.SetActive(true);
            StartCoroutine(RunJoystickWorkflow());
        }
    }

    IEnumerator RunJoystickWorkflow()
    {
        currentState = TutorialState.IntroAndRay;
        SetInstructionText("Welcome to the joystick tutorial, here you will learn how to use the controller.\nAngle the controller up and down, notice how the line moves out of the controller with your movement.");

        yield return StartCoroutine(PlayAudioThenWait(clipIntro, 15f));

        StartBubblePoppingPhase();
    }

    void StartBubblePoppingPhase()
    {
        currentState = TutorialState.BubblePopping;
        bubblesPopped = 0;
        SetInstructionText("Look around and find the bubbles – Point the line at one of the bubbles in front of you – Once the line touches the bubble, Use your index finger to press on the trigger button and pop the bubble.");
        PlayAudio(clipBubblePhase);

        ClearBubbles();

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
                    item.Initialize(bubbleMaterials[i], this);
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
            StartCoroutine(WaitForAudioThenStartResizing());
        }
    }

    private IEnumerator WaitForAudioThenStartResizing()
    {
        yield return StartCoroutine(WaitForCurrentAudioToFinish());
        yield return StartCoroutine(StartResizingPhase());
    }

    IEnumerator StartResizingPhase()
    {
        currentState = TutorialState.ObjectResizing;
        SetInstructionText("Look around to find the objects. Now point to an object in front of you – With your thumb, move the joystick to the left and right and see how the objects change in size.");
        PlayAudio(clipResizePhase);

        cachedDevices.Clear();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller, cachedDevices);
        deviceRefreshTimer = DeviceRefreshInterval;

        SpawnResizeObjects();

        float audioLength = (clipResizePhase != null) ? clipResizePhase.length : 0f;
        resizingTimer = Mathf.Max(audioLength, 20f);
        while (resizingTimer > 0f)
        {
            resizingTimer -= Time.deltaTime;
            yield return null;
        }

        ClearResizeObjects();
        SetInstructionText("Joystick module completed! You can return home.");
        PlayAudio(clipCompleted);
        currentState = TutorialState.Completed;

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

        deviceRefreshTimer -= Time.deltaTime;
        if (deviceRefreshTimer <= 0f)
        {
            cachedDevices.Clear();
            InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller, cachedDevices);
            deviceRefreshTimer = DeviceRefreshInterval;
        }

        float moveX = 0f;
        foreach (var device in cachedDevices)
        {
            if (device.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 thumbstickValue))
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

    void SetInstructionText(string text)
    {
        if (instructionText != null)
            instructionText.text = text;
    }

    private void PlayAudio(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.clip = clip;
            audioSource.Play();
        }
    }

    private IEnumerator WaitForCurrentAudioToFinish()
    {
        if (audioSource != null)
        {
            while (audioSource.isPlaying)
                yield return null;
        }
    }

    private IEnumerator PlayAudioThenWait(AudioClip clip, float minimumTotalWait)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.clip = clip;
            audioSource.Play();
            float remaining = minimumTotalWait - clip.length;
            yield return new WaitForSeconds(clip.length);
            if (remaining > 0f)
                yield return new WaitForSeconds(remaining);
        }
        else
        {
            yield return new WaitForSeconds(minimumTotalWait);
        }
    }

    public void ShowMainMenu()
    {
        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();

        currentState = TutorialState.Menu;
        if (joystickModulePanel != null) joystickModulePanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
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
