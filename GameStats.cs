using UnityEngine;

public class GameStats : MonoBehaviour
{
    public static GameStats Instance;

    public float totalDamage;
    public int zombiesKilled;
    public int moneySpent;
    public int shotsFired;
    public float timeTaken;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        LoadStats();
    }

    void Update()
    {
        timeTaken += Time.deltaTime;
    }

    public void AddDamage(float amount) { totalDamage += amount; }
    public void AddKill() { zombiesKilled++; }
    public void AddMoneySpent(int amount) { moneySpent += amount; }
    public void AddShot() { shotsFired++; }

    public void SaveStats()
    {
        PlayerPrefs.SetFloat("TotalDamage", totalDamage);
        PlayerPrefs.SetInt("ZombiesKilled", zombiesKilled);
        PlayerPrefs.SetInt("MoneySpent", moneySpent);
        PlayerPrefs.SetInt("ShotsFired", shotsFired);
        PlayerPrefs.SetFloat("TimeTaken", timeTaken);
        PlayerPrefs.Save();
    }

    public void LoadStats()
    {
        totalDamage = PlayerPrefs.GetFloat("TotalDamage", 0f);
        zombiesKilled = PlayerPrefs.GetInt("ZombiesKilled", 0);
        moneySpent = PlayerPrefs.GetInt("MoneySpent", 0);
        shotsFired = PlayerPrefs.GetInt("ShotsFired", 0);
        timeTaken = PlayerPrefs.GetFloat("TimeTaken", 0f);
    }
}
