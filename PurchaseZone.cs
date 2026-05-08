using UnityEngine;
using TMPro;

[System.Serializable]
public class PurchaseItem
{
    public string itemName;
    public int cost;
    public GameObject[] objectsToEnable;
}

public class PurchaseZone : MonoBehaviour
{
    [Header("Список товаров (появляются по очереди)")]
    public PurchaseItem[] items;

    [Header("UI")]
    public TextMeshPro priceText;

    private int currentIndex = 0;

    private void Start()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (priceText != null)
        {
            if (currentIndex < items.Length)
            {
                priceText.text = $"{items[currentIndex].itemName}\n{items[currentIndex].cost}$";
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (currentIndex >= items.Length) return;

        if (other.CompareTag("Player"))
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();

            // Проверка наличия средств на текущий товар
            if (player != null && player.coins >= items[currentIndex].cost)
            {
                // Списание средств
                player.coins -= items[currentIndex].cost;
                player.UpdateCoinsUI();
                player.SaveCoins();

                // Включение объектов текущего товара
                foreach (GameObject obj in items[currentIndex].objectsToEnable)
                {
                    if (obj != null)
                    {
                        obj.SetActive(true);
                        // Если это препятствие, помечаем его как купленное для WaveManager
                        if (obj.TryGetComponent(out ObstacleHealth oh)) oh.MarkAsPurchased();
                    }
                }

                // Переход к следующему товару
                currentIndex++;

                // Если товары закончились — отключаем триггер
                if (currentIndex >= items.Length)
                {
                    gameObject.SetActive(false);
                }
                else
                {
                    // Обновляем текст под следующий товар
                    UpdateUI();
                }
            }
        }
    }
}