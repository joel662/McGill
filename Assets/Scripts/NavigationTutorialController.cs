using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class NavigationTutorialController : MonoBehaviour
{
    public static NavigationTutorialController Instance { get; private set; }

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
    public GameObject arrowCanvas;
    public float hideArrowAngle = 30f;

    [Header("References")]
    public Transform playerCamera;

    private enum NavigationStep { Menu, Intro, FindWaystone, FindPaintbrush, FindColourWheel, FindMusicPanel, Completed }
    private NavigationStep currentStep = NavigationStep.Menu;

    private Transform arrowCanvasTransform;
    private WaitForSeconds waitOneSecond;

    private AudioSource audioSource;
    private AudioClip clipIntro;
    private AudioClip clipFindWaystone;
    private AudioClip clipFindPaintbrush;
    private AudioClip clipFindColourWheel;
    private AudioClip clipFindMusicPanel;
    private AudioClip clipCompleted;

    void Awake()
    {
        Instance = this;

        waitOneSecond = new WaitForSeconds(1f);

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        audioSource.loop = false;

        clipIntro = Resources.Load<AudioClip>("Audio/navigation_intro");
        clipFindWaystone = Resources.Load<AudioClip>("Audio/navigation_waystone");
        clipFindPaintbrush = Resources.Load<AudioClip>("Audio/navigation_paintbrush");
        clipFindColourWheel = Resources.Load<AudioClip>("Audio/navigation_colourwheel");
        clipFindMusicPanel = Resources.Load<AudioClip>("Audio/navigation_musicpanel");
        clipCompleted = Resources.Load<AudioClip>("Audio/navigation_completed");
    }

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

        if (arrowCanvas != null)
        {
            arrowCanvasTransform = arrowCanvas.transform;
            arrowCanvas.SetActive(false);
        }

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
        currentStep = NavigationStep.Intro;
        SetInstructionText("Welcome to the navigation tutorial, here you will learn where to find the tools you will need for your artmaking experience.");

        yield return StartCoroutine(PlayAudioThenWait(clipIntro, 5f));

        currentStep = NavigationStep.FindWaystone;
        SetInstructionText("Turn your head and follow the arrow to find the waystone.");
        PlayAudio(clipFindWaystone);

        if (waystoneCanvas != null)
            waystoneCanvas.SetActive(true);

        SetHoverText("WayStone");
        ShowArrow();
    }

    void ShowArrow()
    {
        if (arrowCanvas != null)
            arrowCanvas.SetActive(true);
    }

    void HideArrow()
    {
        if (arrowCanvas != null)
            arrowCanvas.SetActive(false);
    }

    void UpdateArrowRotations()
    {
        if (waystoneCanvas == null || !waystoneCanvas.activeSelf || playerCamera == null) return;
        if (arrowCanvasTransform == null) return;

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

        // Snap to left (-90) or right (90) based on which side the waystone is
        float direction = angle > 0 ? -90f : 90f;
        arrowCanvasTransform.localRotation = Quaternion.Euler(0f, 0f, direction);
    }

    public void OnWaystoneFound()
    {
        if (currentStep != NavigationStep.FindWaystone) return;

        currentStep = NavigationStep.FindPaintbrush;
        HideArrow();

        if (waystoneCollider != null)
            waystoneCollider.enabled = false;

        StartCoroutine(WaitForAudioThenShowInstruction(
            clipFindPaintbrush,
            "Look around and point the controller to the paintbrushes."));
    }

    public void OnPaintbrushFound()
    {
        if (currentStep != NavigationStep.FindPaintbrush) return;
        currentStep = NavigationStep.FindColourWheel;
        StartCoroutine(WaitForAudioThenShowInstruction(
            clipFindColourWheel,
            "Now, find the colour wheel and point to the colour wheel with your controller."));
    }

    public void OnColourWheelFound()
    {
        if (currentStep != NavigationStep.FindColourWheel) return;
        currentStep = NavigationStep.FindMusicPanel;
        StartCoroutine(WaitForAudioThenShowInstruction(
            clipFindMusicPanel,
            "Now, point your controller to the music panel."));
    }

    public void OnMusicPanelFound()
    {
        if (currentStep != NavigationStep.FindMusicPanel) return;
        StartCoroutine(WaitForAudioThenComplete());
    }

    private IEnumerator WaitForAudioThenComplete()
    {
        yield return StartCoroutine(WaitForCurrentAudioToFinish());
        CompleteNavigation();
    }

    private IEnumerator WaitForAudioThenShowInstruction(AudioClip nextClip, string instruction)
    {
        yield return StartCoroutine(WaitForCurrentAudioToFinish());
        yield return waitOneSecond;
        SetInstructionText(instruction);
        PlayAudio(nextClip);
    }

    public void SetHoverText(string text)
    {
        if (hoverText != null)
            hoverText.text = string.IsNullOrEmpty(text) ? "WayStone" : text;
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

    void CompleteNavigation()
    {
        currentStep = NavigationStep.Completed;
        SetInstructionText("Navigation module completed! You can return home.");
        PlayAudio(clipCompleted);

        if (homeButtonGO != null)
            homeButtonGO.SetActive(true);
    }

    public void ShowMainMenu()
    {
        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();

        currentStep = NavigationStep.Menu;

        if (navigationModulePanel != null) navigationModulePanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (homeButtonGO != null) homeButtonGO.SetActive(false);
        if (hoverText != null) hoverText.text = "";

        StopAllCoroutines();
        HideArrow();

        if (waystoneCanvas != null)
            waystoneCanvas.SetActive(false);

        if (waystoneCollider != null)
            waystoneCollider.enabled = true;
    }

    public void ReturnToHome()
    {
        ShowMainMenu();
    }
}
