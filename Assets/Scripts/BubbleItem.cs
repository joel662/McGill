using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(MeshRenderer))]
public class BubbleItem : MonoBehaviour
{
    private MeshRenderer meshRenderer;
    private Material bubbleMaterial;
    private ParticleSystem popParticleSystem;
    private JoystickTutorialController tutorialController;
    private Collider bubbleCollider;
    private bool isPopped;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        bubbleCollider = GetComponent<Collider>();
        popParticleSystem = GetComponentInChildren<ParticleSystem>();

        if (popParticleSystem != null)
        {
            var main = popParticleSystem.main;
            main.playOnAwake = false;
        }
    }

    public void Initialize(Material mat, JoystickTutorialController controller)
    {
        tutorialController = controller;
        isPopped = false;
        if (meshRenderer != null)
        {
            meshRenderer.enabled = true;
            if (mat != null)
            {
                meshRenderer.material = mat;
                bubbleMaterial = meshRenderer.material;
            }
        }
        if (bubbleCollider != null)
            bubbleCollider.enabled = true;
    }

    // Pops the bubble: plays particle effect, hides mesh, notifies controller, and destroys after delay
    public void Pop()
    {
        if (isPopped) return;
        isPopped = true;

        if (bubbleMaterial != null)
            SetMaterialOpaque(bubbleMaterial);

        if (popParticleSystem != null)
        {
            popParticleSystem.gameObject.SetActive(true);
            popParticleSystem.Play();
        }

        if (bubbleCollider != null)
            bubbleCollider.enabled = false;

        if (meshRenderer != null)
            meshRenderer.enabled = false;

        if (tutorialController != null)
            tutorialController.RegisterBubblePopped(gameObject);

        Destroy(gameObject, 3f);
    }

    void OnDestroy()
    {
        if (bubbleMaterial != null)
            Destroy(bubbleMaterial);
    }

    void SetMaterialOpaque(Material mat)
    {
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
        mat.SetInt("_ZWrite", 1);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.DisableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = -1;

        Color c = mat.color;
        c.a = 1f;
        mat.color = c;
    }
}
