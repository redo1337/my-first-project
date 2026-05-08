using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Настройки")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Регенерация")]
    public float regenDelay = 10f; // Ожидание после получения урона
    public float regenRate = 1f;   // ХП в секунду
    private float lastDamageTime;
    private float regenTimer;

    [Header("Экономика")]
    public int coins = 0;
    public TextMeshProUGUI coinsText;

    [Header("Интерфейс")]
    public Slider hpSlider;
    public Image fillImage;

    void Awake()
    {
        // Загрузка сохраненных данных
        coins = PlayerPrefs.GetInt("SavedCoins", 0);
    }

    void Start()
    {
        currentHealth = maxHealth;
        if (hpSlider != null) hpSlider.maxValue = maxHealth;

        UpdateUI();
        UpdateCoinsUI();
    }

    void Update()
    {
        // Логика авторегенерации
        if (currentHealth < maxHealth && Time.time >= lastDamageTime + regenDelay)
        {
            regenTimer += Time.deltaTime;

            if (regenTimer >= 1f)
            {
                currentHealth += regenRate;
                if (currentHealth > maxHealth) currentHealth = maxHealth;

                regenTimer = 0f;
                UpdateUI();
            }
        }
    }

    // Получение урона
    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        lastDamageTime = Time.time;
        UpdateUI();

        if (currentHealth <= 0) Die();
    }

    // Начисление монет и сохранение
    public void AddCoins(int amount)
    {
        coins += amount;
        UpdateCoinsUI();
        SaveCoins();
    }

    // Сохранение баланса
    public void SaveCoins()
    {
        PlayerPrefs.SetInt("SavedCoins", coins);
        PlayerPrefs.Save();
    }

    // Обновление полоски здоровья
    void UpdateUI()
    {
        if (hpSlider != null) hpSlider.value = currentHealth;
        if (fillImage != null)
        {
            fillImage.color = Color.Lerp(Color.red, Color.green, currentHealth / maxHealth);
        }
    }

    // Публичный метод обновления текста монет
    public void UpdateCoinsUI()
    {
        if (coinsText != null)
        {
            coinsText.text = coins.ToString();
        }
    }

    // Логика смерти
    void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}