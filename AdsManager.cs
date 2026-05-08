using UnityEngine;
using UnityEngine.Events;
using YG;

public class AdsManager : MonoBehaviour
{
    public static AdsManager Instance;

    [Header("Событие при успешном просмотре (Помощник)")]
    public UnityEvent onAssistantRewarded;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void OnEnable()
    {
        YG2.onRewardAdv += Rewarded;
    }

    void OnDisable()
    {
        YG2.onRewardAdv -= Rewarded;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C) && Time.timeScale > 0f)
        {
            ShowRewardedAssistant();
        }
    }
    public void ShowInterstitial()
    {
        YG2.InterstitialAdvShow(); 
    }
    public void ShowRewardedAssistant()
    {
        YG2.RewardedAdvShow("assistant");
    }

    void Rewarded(string id)
    {
        if (id == "assistant")
        {
            if (onAssistantRewarded != null) onAssistantRewarded.Invoke();
        }
    }
}