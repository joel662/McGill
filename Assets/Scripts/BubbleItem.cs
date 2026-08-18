using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(MeshRenderer))]
public class BubbleItem : MonoBehaviour
{
    private MeshRenderer meshRenderer;
    private ParticleSystem popParticleSystem;
    private JoystickTutorialController tutorialController;
    private bool isPopped = false;

    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        // Find the Particle System component in the children
        popParticleSystem = GetComponentInChildren<ParticleSystem>();
        tutorialController = FindObjectOfType<JoystickTutorialController>();

        if (popParticleSystem != null)
        {
            var main = popParticleSystem.main;
            main.playOnAwake = false;
        }
    }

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
        GetComponent<Collider>().enabled = true;
    }

    public void Pop()
    {
        if (isPopped) return;
        isPopped = true;

        // 1. Make material opaque
        if (meshRenderer != null && meshRenderer.material != null)
        {
            SetMaterialOpaque(meshRenderer.material, true);
        }

        // 2. Play the child particle system
        if (popParticleSystem != null)
        {
            popParticleSystem.gameObject.SetActive(true);
            popParticleSystem.Play();
        }

        // 3. Hide bubble mesh and disable collider immediately
        GetComponent<Collider>().enabled = false;
        if (meshRenderer != null) meshRenderer.enabled = false;

        // 4. Notify controller
        if (tutorialController != null)
        {
            tutorialController.RegisterBubblePopped(gameObject);
        }

        // 5. Destroy the bubble object after particles finish (3 seconds)
        Destroy(gameObject, 3f);
    }

    void SetMaterialOpaque(Material mat, bool opaque)
    {
        if (opaque)
        {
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
}