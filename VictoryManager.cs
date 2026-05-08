using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System;

public class VictoryManager : MonoBehaviour
{
    public GameObject statsPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI statsText;
    public Button continueButton;
    public Button restartButton;

    void Start()
    {
        if (statsPanel != null) statsPanel.SetActive(false);
        if (continueButton != null) continueButton.onClick.AddListener(ContinueGame);
        if (restartButton != null) restartButton.onClick.AddListener(RestartGame);
    }

    public void ShowStats(int wave, bool isVictory)
    {
        statsPanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (isVictory)
        {
            titleText.text = "ПОБЕДА! 100 ВОЛН ПРОЙДЕНО";
            continueButton.gameObject.SetActive(false);
            restartButton.gameObject.SetActive(true);
        }
        else
        {
            titleText.text = "СТАТИСТИКА: " + wave + " ВОЛН";
            continueButton.gameObject.SetActive(true);
            restartButton.gameObject.SetActive(false);
        }

        TimeSpan time = TimeSpan.FromSeconds(GameStats.Instance.timeTaken);
        string timeString = string.Format("{0:D2}:{1:D2}:{2:D2}", time.Hours, time.Minutes, time.Seconds);

        statsText.text =
            "НАНЕСЕНО УРОНА: " + Mathf.RoundToInt(GameStats.Instance.totalDamage) + "\n" +
            "УБИТО ЗОМБИ: " + GameStats.Instance.zombiesKilled + "\n" +
            "ПОТРАЧЕНО ДЕНЕГ: " + GameStats.Instance.moneySpent + "\n" +
            "СДЕЛАНО ВЫСТРЕЛОВ: " + GameStats.Instance.shotsFired + "\n" +
            "ВРЕМЯ В ИГРЕ: " + timeString;
    }

    public void ContinueGame()
    {
        statsPanel.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    public void RestartGame()
    {

        PlayerPrefs.DeleteAll();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
