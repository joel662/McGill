using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(MeshRenderer))]
public class BubbleItem : MonoBehaviour
{
    private MeshRenderer meshRenderer;
    private ParticleSystem popParticleSystem;
    private JoystickTutorialController tutorialController;
    private Collider bubbleCollider;
    private bool isPopped = false;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        bubbleCollider = GetComponent<Collider>();
        popParticleSystem = GetComponentInChildren<ParticleSystem>();
        tutorialController = FindObjectOfType<JoystickTutorialController>();

        if (popParticleSystem != null)
        {
            var main = popParticleSystem.main;
            main.playOnAwake = false;
        }
    }

    // Sets up the bubble with the given material and enables rendering/collision
    public void Initialize(Material mat)
    {
        isPopped = false;
        if (meshRenderer != null)
        {
            meshRenderer.enabled = true;
            if (mat != null)
            {
                meshRenderer.material = mat;
                SetMaterialOpaque(meshRenderer.material, false);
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

        if (meshRenderer != null && meshRenderer.material != null)
            SetMaterialOpaque(meshRenderer.material, true);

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

    // Changes material to opaque rendering mode for the pop effect
    void SetMaterialOpaque(Material mat, bool opaque)
    {
        if (!opaque) return;

        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
        mat.SetInt("_ZWrite", 1);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.DisableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = -1;

        Color c = mat.color;
        c.a = 1.0f;
        mat.color = c;
    }
}
