using UnityEngine;
using YG;

public class CyborgTester : MonoBehaviour
{
    public GameObject cyborgPrefab;
    public Transform spawnPoint;

    private void OnEnable()
    {
        YG2.onRewardAdv += OnRewardFinish; 
        YG2.onOpenAnyAdv += PauseGame;        
        YG2.onCloseAnyAdv += ResumeGame;     
    }

    private void OnDisable()
    {
        YG2.onRewardAdv -= OnRewardFinish;
        YG2.onOpenAnyAdv -= PauseGame;
        YG2.onCloseAnyAdv -= ResumeGame;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            CallCyborgAd();
        }
    }

    public void CallCyborgAd()
    {
        YG2.RewardedAdvShow("CyborgReward");
    }

    private void OnRewardFinish(string rewardId)
    {
        if (rewardId == "CyborgReward" && cyborgPrefab != null && spawnPoint != null)
        {
            Instantiate(cyborgPrefab, spawnPoint.position + spawnPoint.forward * 2f, spawnPoint.rotation);
            Debug.Log("Помощник прибыл! Жить ему 60 секунд.");
        }
    }

    private void PauseGame()
    {
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}