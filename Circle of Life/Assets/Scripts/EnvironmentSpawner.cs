
using UnityEngine;

public class EnvironmentSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject rockPrefab;
    public GameObject seaweedPrefab;
    public GameObject coralPrefab;

    [Header("Population")]
    public int rockCount = 100;
    public int seaweedCount = 250;
    public int coralCount = 80;

    [Header("Area")]
    public float spawnArea = 140f;

    void Start()
    {
        SpawnObjects(rockPrefab, rockCount, 0.5f, 3f);
        SpawnObjects(seaweedPrefab, seaweedCount, 0.5f, 2f);
        SpawnObjects(coralPrefab, coralCount, 0.5f, 1.5f);
    }

    void SpawnObjects(
        GameObject prefab,
        int count,
        float minScale,
        float maxScale)
    {
        if (prefab == null)
            return;

        for (int i = 0; i < count; i++)
        {
            Vector3 position = new Vector3(
                Random.Range(-spawnArea, spawnArea),
                0f,
                Random.Range(-spawnArea, spawnArea)
            );

            Quaternion rotation = Quaternion.Euler(
                0f,
                Random.Range(0f, 360f),
                0f
            );

            GameObject obj = Instantiate(
                prefab,
                position,
                rotation,
                transform
            );

            float scale = Random.Range(minScale, maxScale);

            obj.transform.localScale *= scale;
        }
    }
}
