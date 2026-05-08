using UnityEngine;
using UnityEngine.SceneManagement;

public class CheatManager : MonoBehaviour
{
    [Header("Кнопки управления (Клавиатура)")]
    public KeyCode addMoneyKey = KeyCode.Alpha1; // Кнопка 1
    public KeyCode resetGameKey = KeyCode.Alpha0; // Кнопка 0

    void Update()
    {
        // 1. Добавление 20 000 монет на цифру 1
        if (Input.GetKeyDown(addMoneyKey))
        {
            PlayerHealth player = FindFirstObjectByType<PlayerHealth>();
            if (player != null)
            {
                player.AddCoins(20000);
                Debug.Log("<color=green>ЧИТ:</color> Добавлено 20 000 монет!");
            }
        }

        // 2. Полный сброс (Волны до 1, деньги до 0, очистка сцены) на цифру 0
        if (Input.GetKeyDown(resetGameKey))
        {
            ResetProgress();
        }
    }

    private void ResetProgress()
    {
        // Сброс денег в памяти, если игрок существует на сцене
        PlayerHealth player = FindFirstObjectByType<PlayerHealth>();
        if (player != null)
        {
            player.coins = 0;
            player.UpdateCoinsUI();
        }

        // Обнуление сохранений (Деньги и Волны)
        PlayerPrefs.SetInt("SavedCoins", 0);
        PlayerPrefs.SetInt("SavedWave", 0);

        // Очистка статистики для лидербордов (если используется GameStats)
        if (GameStats.Instance != null)
        {
            PlayerPrefs.SetInt("TotalKills", 0);
            PlayerPrefs.SetInt("TotalMoneySpent", 0);
        }

        PlayerPrefs.Save();

        Debug.Log("<color=red>ЧИТ:</color> Прогресс сброшен. Перезагрузка...");

        // Перезагрузка сцены уничтожит всех заспавненных мобов, вернет препятствия 
        // в исходное состояние и сбросит триггеры покупок.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}