using System.Collections.Generic;
using UnityEngine;

public class ParticlePooler : MonoBehaviour
{
    public static ParticlePooler Instance;

    [Header("Pool Settings")]
    public GameObject particlePrefab;
    public int poolSize = 10;

    private Queue<GameObject> particlePool = new Queue<GameObject>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        InitializePool();
    }

    void InitializePool()
    {
        if (particlePrefab == null) return;

        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(particlePrefab, transform);
            obj.SetActive(false);
            particlePool.Enqueue(obj);
        }
    }

    public GameObject GetParticle(Vector3 position, Quaternion rotation)
    {
        GameObject obj;

        if (particlePool.Count > 0)
        {
            obj = particlePool.Dequeue();
        }
        else
        {
            // Expand pool dynamically if running out
            obj = Instantiate(particlePrefab, transform);
        }

        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.SetActive(true);

        // Auto-return to pool after duration
        StartCoroutine(ReturnToPoolRoutine(obj, 5f));

        return obj;
    }

    private System.Collections.IEnumerator ReturnToPoolRoutine(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (obj != null)
        {
            obj.SetActive(false);
            particlePool.Enqueue(obj);
        }
    }
}