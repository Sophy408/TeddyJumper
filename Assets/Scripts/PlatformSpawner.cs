using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject platformPrefab;
    public GameObject breakablePlatformPrefab;
    public GameObject movingPlatformPrefab;
    public GameObject enemyPrefab;
    [Header("Horizontal range")]
    public float spawnWidth = 4.5f;

    [Header("Vertical spacing (base)")]
    public float baseMinStepY = 2.0f;
    public float baseMaxStepY = 3.0f;

    [Header("Difficulty scaling (Abstand & Höhe)")]
    public float maxExtraStepY = 1.5f;
    public float difficultyHeight = 80f;

    [Header("Spawn chance (Lücken bei großer Höhe)")]
    [Tooltip("Minimale Spawn-Chance ganz oben. 0.4 = 40% der Plattformen bleiben übrig.")]
    [Range(0f, 1f)]
    public float minSpawnChance = 0.4f;

    [Header("Breakable chance")]
    public float breakChanceStart = 0.0f;
    public float breakChanceMax = 0.4f;

    [Header("Moving chance")]
    public float movingChanceStart = 0.0f;
    public float movingChanceMax = 0.3f;

    [Header("Enemy settings")]
    [Tooltip("Ab welcher Höhe können Enemies erscheinen")]
    public float enemyStartHeight = 20f;
    [Tooltip("Maximale Spawn-Chance für Enemies oben")]
    [Range(0f, 1f)]
    public float enemyChanceMax = 0.25f;

    [Header("Ahead settings")]
    public int aheadCount = 10;

    float highestY;

    void Start()
    {
        GameObject startPlatform = GameObject.FindWithTag("Platform");
        if (startPlatform != null)
        {
            highestY = startPlatform.transform.position.y;
        }
        else
        {
            highestY = 0f;
        }

        for (int i = 0; i < aheadCount; i++)
        {
            SpawnNext(easy: i < 4);
        }
    }

    void Update()
    {
        Camera cam = Camera.main;
        if (!cam) return;

        float camTop = cam.transform.position.y + cam.orthographicSize;

        while (highestY < camTop + aheadCount * baseMinStepY)
        {
            SpawnNext();
        }
    }

    void SpawnNext(bool easy = false)
    {
        float t = Mathf.InverseLerp(0f, difficultyHeight, highestY);

        float minStep = baseMinStepY + maxExtraStepY * t;
        float maxStep = baseMaxStepY + maxExtraStepY * t;

        float stepY = easy ? baseMinStepY : Random.Range(minStep, maxStep);
        highestY += stepY;

        float breakChance = Mathf.Lerp(breakChanceStart, breakChanceMax, t);
        float movingChance = Mathf.Lerp(movingChanceStart, movingChanceMax, t);

        GameObject prefabToUse = platformPrefab;

        if (!easy)
        {
            float r = Random.value;

            if (movingPlatformPrefab != null && r < movingChance)
            {
                prefabToUse = movingPlatformPrefab;
            }
            else if (breakablePlatformPrefab != null && r < movingChance + breakChance)
            {
                prefabToUse = breakablePlatformPrefab;
            }
        }

        float x = Random.Range(-spawnWidth, spawnWidth);
        Vector3 pos = new Vector3(x, highestY, 0f);

        GameObject platformInstance = Instantiate(prefabToUse, pos, Quaternion.identity);

        if (!easy && enemyPrefab != null && highestY >= enemyStartHeight)
        {
            float enemyT = Mathf.InverseLerp(enemyStartHeight, difficultyHeight, highestY);
            float enemyChance = Mathf.Lerp(0f, enemyChanceMax, enemyT);

            bool canHaveEnemy = (prefabToUse == platformPrefab || prefabToUse == movingPlatformPrefab);

            if (canHaveEnemy && Random.value < enemyChance)
            {
                Vector3 enemyPos = pos + Vector3.up * 1.0f;
                GameObject enemyInstance = Instantiate(enemyPrefab, enemyPos, Quaternion.identity);
                enemyInstance.transform.SetParent(platformInstance.transform);
            }
        }
    }
}
