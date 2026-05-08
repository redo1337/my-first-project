using UnityEngine;
using TMPro;

public class BankManager : MonoBehaviour
{
    public static BankManager Instance;

    [Header("Настройки")]
    public int storedMoney = 0;
    public TextMeshPro bankText;

    void Awake()
    {
        Instance = this;
        UpdateUI();
    }

    public void AddMoney(int amount)
    {
        storedMoney += amount;
        UpdateUI();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && storedMoney > 0)
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.AddCoins(storedMoney);
                storedMoney = 0;
                UpdateUI();
            }
        }
    }

    private void UpdateUI()
    {
        if (bankText != null)
            bankText.text = $"БАНК: {storedMoney}";
    }
}