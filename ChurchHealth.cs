using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChurchHealth : MonoBehaviour
{
    [Header("Настройки")]
    public float maxHealth = 1000f;
    private float currentHealth;

    [Header("Интерфейс")]
    public Slider hpSlider;

    void Start()
    {
        currentHealth = maxHealth;
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHealth;
            hpSlider.value = currentHealth;
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if (hpSlider != null)
            hpSlider.value = currentHealth;

        if (currentHealth <= 0)
        {
            // Перезагрузка сцены = старт текущей волны заново
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}