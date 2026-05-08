using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using YG;

[System.Serializable]
public class EnemyType
{
    public GameObject prefab;
    public int minWave;
    public int maxWave = 100;
    [Range(0, 100)]
    public float chance;
}

[System.Serializable]
public class BossType
{
    public GameObject prefab;
    public int appearWave;
}

public class WaveManager : MonoBehaviour
{
    public List<EnemyType> enemyTypes;
    public List<BossType> bossTypes;
    public Transform spawnPointsParent;
    public TextMeshProUGUI waveDisplay;
    public TextMeshProUGUI enemiesDisplay;
    public VictoryManager victoryManager;

    public int totalWaves = 100;

    [Header("Реклама")]
    public GameObject adWarningPanel;
    public TextMeshProUGUI adWarningText;
    private bool isFirstSessionLoad = true;

    private static float lastAdTime = 0f;
    private const float AD_COOLDOWN = 66f;

    public int currentWave = 0;
    public int baseEnemiesCount = 5;
    public float timeBetweenWaves = 8f;

    public int maxActiveEnemies = 30;
    private int currentActiveEnemies = 0;
    private int enemiesInReserve = 0;

    private List<Transform> spawnPoints = new List<Transform>();
    private int enemiesLeft = 0;
    private bool isWaveStarting = false;
    private bool isVictoryAchieved = false;

    private Dictionary<GameObject, Queue<GameObject>> poolDictionary = new Dictionary<GameObject, Queue<GameObject>>();

    void Start()
    {
        if (lastAdTime == 0f) lastAdTime = Time.unscaledTime;

        currentWave = PlayerPrefs.GetInt("SavedWave", 0);
        foreach (Transform child in spawnPointsParent) spawnPoints.Add(child);
        UpdateUI();
    }

    void Update()
    {
        if (isVictoryAchieved) return;

        if (enemiesLeft <= 0 && !isWaveStarting)
        {
            if (currentWave >= totalWaves)
            {
                isVictoryAchieved = true;
                YG2.SetLeaderboard("MaxWaves", currentWave);
                if (victoryManager != null) victoryManager.ShowStats(totalWaves, true);
                return;
            }
            StartCoroutine(NextWaveRoutine());
        }
    }

    IEnumerator NextWaveRoutine()
    {
        isWaveStarting = true;

        RepairAllObstacles();

        if (currentWave > 0)
        {
            PlayerPrefs.SetInt("SavedWave", currentWave);
            PlayerPrefs.Save();
            if (GameStats.Instance != null) GameStats.Instance.SaveStats();

            YG2.SetLeaderboard("MaxWaves", currentWave);

            if (!isFirstSessionLoad)
            {
                if (Time.unscaledTime - lastAdTime >= AD_COOLDOWN)
                {
                    Time.timeScale = 0f;
                    AudioListener.pause = true;

                    if (adWarningPanel != null && adWarningText != null)
                    {
                        adWarningPanel.SetActive(true);

                        for (int i = 2; i > 0; i--)
                        {
                            adWarningText.text = "Реклама через " + i;
                            yield return new WaitForSecondsRealtime(1f);
                        }
                        adWarningPanel.SetActive(false);
                    }

                    Time.timeScale = 1f;
                    AudioListener.pause = false;

                    YG2.InterstitialAdvShow();

                    lastAdTime = Time.unscaledTime;

                    yield return new WaitForSeconds(0.5f);
                }
            }
        }

        isFirstSessionLoad = false;
        currentWave++;

        if (currentWave > 1 && (currentWave - 1) % 10 == 0)
        {
            if (victoryManager != null) victoryManager.ShowStats(currentWave - 1, false);
            yield return new WaitUntil(() => Time.timeScale > 0);
        }

        bool isBossWave = (currentWave % 10 == 0);

        if (isBossWave)
        {
            UpdateUI("<color=red>ВОЛНА БОССА!</color>");
            yield return new WaitForSeconds(timeBetweenWaves);

            int minionsCount = baseEnemiesCount + currentWave;
            enemiesLeft = minionsCount + 1;
            enemiesInReserve = minionsCount;
            UpdateUI();

            SpawnSpecificBoss();
            currentActiveEnemies++;
            StartCoroutine(SpawnReserveRoutine());
        }
        else
        {
            UpdateUI("ПРИГОТОВЬТЕСЬ...");
            yield return new WaitForSeconds(timeBetweenWaves);

            int totalWaveEnemies = baseEnemiesCount + (currentWave * 5);
            enemiesLeft = totalWaveEnemies;
            enemiesInReserve = totalWaveEnemies;
            UpdateUI();

            StartCoroutine(SpawnReserveRoutine());
        }

        isWaveStarting = false;
    }

    void RepairAllObstacles()
    {
        ObstacleHealth[] allObstacles = Resources.FindObjectsOfTypeAll<ObstacleHealth>();
        foreach (var obstacle in allObstacles)
        {
            if (obstacle.WasPurchased() && !obstacle.gameObject.activeInHierarchy)
            {
                obstacle.gameObject.SetActive(true);
            }
        }
    }

    IEnumerator SpawnReserveRoutine()
    {
        while (enemiesInReserve > 0)
        {
            if (currentActiveEnemies < maxActiveEnemies)
            {
                SpawnRandomEnemy();
                enemiesInReserve--;
                currentActiveEnemies++;
            }
            yield return new WaitForSeconds(1f);
        }
    }

    private GameObject SpawnFromPool(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(prefab))
        {
            poolDictionary[prefab] = new Queue<GameObject>();
        }

        if (poolDictionary[prefab].Count > 0)
        {
            GameObject obj = poolDictionary[prefab].Dequeue();
            obj.transform.position = position;
            obj.transform.rotation = rotation;
            obj.SetActive(true);
            return obj;
        }
        else
        {
            GameObject obj = Instantiate(prefab, position, rotation);
            ZombieAI zombieAI = obj.GetComponent<ZombieAI>();

            if (zombieAI != null)
            {
                zombieAI.OnDeath += EnemyDestroyed;
                zombieAI.OnDeactivate += () =>
                {
                    if (poolDictionary.ContainsKey(prefab))
                        poolDictionary[prefab].Enqueue(obj);
                };
            }
            return obj;
        }
    }

    void SpawnSpecificBoss()
    {
        if (bossTypes.Count == 0) return;

        BossType specificBoss = bossTypes.Find(b => b.appearWave == currentWave);
        GameObject bossPrefabToSpawn = null;

        if (specificBoss != null) bossPrefabToSpawn = specificBoss.prefab;
        else bossPrefabToSpawn = bossTypes[bossTypes.Count - 1].prefab;

        Transform randomPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];
        GameObject newBoss = SpawnFromPool(bossPrefabToSpawn, randomPoint.position, randomPoint.rotation);

        ZombieAI bossAI = newBoss.GetComponent<ZombieAI>();
        int bossMultiplier = Mathf.Max(1, currentWave / 10);
        bossAI.SetBossMultiplier(bossMultiplier);
    }

    void SpawnRandomEnemy()
    {
        List<EnemyType> availableEnemies = enemyTypes.FindAll(e => e.minWave <= currentWave && currentWave <= e.maxWave);
        if (availableEnemies.Count == 0) return;

        float totalChance = 0f;
        foreach (EnemyType enemy in availableEnemies) totalChance += enemy.chance;

        float randomValue = Random.Range(0f, totalChance);
        float cumulative = 0f;
        GameObject prefabToSpawn = availableEnemies[0].prefab;

        foreach (EnemyType enemy in availableEnemies)
        {
            cumulative += enemy.chance;
            if (randomValue <= cumulative)
            {
                prefabToSpawn = enemy.prefab;
                break;
            }
        }

        Transform randomPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];
        SpawnFromPool(prefabToSpawn, randomPoint.position, randomPoint.rotation);
    }

    void EnemyDestroyed()
    {
        if (GameStats.Instance != null) GameStats.Instance.AddKill();
        enemiesLeft--;
        currentActiveEnemies--;
        UpdateUI();
    }

    void UpdateUI(string message = "")
    {
        if (message != "") waveDisplay.text = message;
        else waveDisplay.text = "ВОЛНА: " + currentWave;
        enemiesDisplay.text = "ВРАГОВ: " + enemiesLeft;
    }
}