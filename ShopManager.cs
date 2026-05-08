using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    [Header("Мобильное управление")]
    public GameObject mobileJoystick;

    [Header("UI Магазина")]
    public GameObject shopPanel;
    private bool isShopOpen = false;

    [Header("Ссылки на игрока")]
    public PlayerHealth player;
    public Gun playerGun;

    [Header("1. Покупка Турелей (Макс 4)")]
    public GameObject[] turrets;
    public int turretPrice = 1000;
    public int turretsBought = 0;
    public Button turretButton;
    public TextMeshProUGUI turretText;

    [Header("2. Перезарядка (Макс 20)")]
    public int reloadPrice = 300;
    public int reloadUpgrades = 0;
    public Button reloadButton;
    public TextMeshProUGUI reloadText;

    [Header("3. Макс Здоровье (Макс 5)")]
    public int healthPrice = 500;
    public int healthUpgrades = 0;
    public Button healthButton;
    public TextMeshProUGUI healthText;

    [Header("4. Урон Турели (Макс 8)")]
    public int turretDamagePrice = 400;
    public float globalTurretDamage = 4f;
    public int damageUpgrades = 0;
    public Button damageButton;
    public TextMeshProUGUI damageText;

    [Header("5. Урон Игрока (Бесконечно)")]
    public int playerDamagePrice = 3000;
    public float damageAddedPerUpgrade = 5f;
    public int playerDamageUpgrades = 0;
    public Button playerDamageButton;
    public TextMeshProUGUI playerDamageText;

    void Start()
    {
        if (shopPanel != null) shopPanel.SetActive(false);
        LoadShop();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B)) ToggleShop();
    }

    public void ToggleShop()
    {
        isShopOpen = !isShopOpen;
        shopPanel.SetActive(isShopOpen);

        if (isShopOpen)
        {
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (mobileJoystick != null) mobileJoystick.SetActive(false);
            UpdateShopUI();
        }
        else
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (mobileJoystick != null) mobileJoystick.SetActive(true);
        }
    }

    public void BuyTurret()
    {
        if (turretsBought < 4 && player.coins >= turretPrice)
        {
            player.coins -= turretPrice;
            if (GameStats.Instance != null) GameStats.Instance.AddMoneySpent(turretPrice);

            turrets[turretsBought].SetActive(true);
            turrets[turretsBought].GetComponent<TurretAI>().damage = globalTurretDamage;
            turretsBought++;
            turretPrice = Mathf.RoundToInt(turretPrice * 1.5f);
            player.AddCoins(0);
            UpdateShopUI();
            SaveShop();
        }
    }

    public void UpgradeReload()
    {
        if (reloadUpgrades < 20 && player.coins >= reloadPrice)
        {
            player.coins -= reloadPrice;
            if (GameStats.Instance != null) GameStats.Instance.AddMoneySpent(reloadPrice);

            playerGun.reloadTime -= 0.2f;
            if (playerGun.reloadTime < 0.2f) playerGun.reloadTime = 0.2f;
            reloadUpgrades++;
            reloadPrice = Mathf.RoundToInt(reloadPrice * 1.5f);
            player.AddCoins(0);
            UpdateShopUI();
            SaveShop();
        }
    }

    public void UpgradeMaxHealth()
    {
        if (healthUpgrades < 5 && player.coins >= healthPrice)
        {
            player.coins -= healthPrice;
            if (GameStats.Instance != null) GameStats.Instance.AddMoneySpent(healthPrice);

            player.maxHealth += 100f;
            player.currentHealth += 100f;
            if (player.hpSlider != null) player.hpSlider.maxValue = player.maxHealth;
            healthUpgrades++;
            healthPrice = Mathf.RoundToInt(healthPrice * 2f);
            player.AddCoins(0);
            UpdateShopUI();
            SaveShop();
        }
    }

    public void UpgradeTurretDamage()
    {
        if (damageUpgrades < 8 && player.coins >= turretDamagePrice)
        {
            player.coins -= turretDamagePrice;
            if (GameStats.Instance != null) GameStats.Instance.AddMoneySpent(turretDamagePrice);

            globalTurretDamage += 1f;
            for (int i = 0; i < turretsBought; i++)
            {
                turrets[i].GetComponent<TurretAI>().damage = globalTurretDamage;
            }
            damageUpgrades++;
            turretDamagePrice = Mathf.RoundToInt(turretDamagePrice * 1.5f);
            player.AddCoins(0);
            UpdateShopUI();
            SaveShop();
        }
    }

    public void UpgradePlayerDamage()
    {
        if (player.coins >= playerDamagePrice)
        {
            player.coins -= playerDamagePrice;
            if (GameStats.Instance != null) GameStats.Instance.AddMoneySpent(playerDamagePrice);

            playerGun.damage += damageAddedPerUpgrade;
            playerDamageUpgrades++;
            playerDamagePrice = Mathf.RoundToInt(playerDamagePrice * 1.5f);

            player.AddCoins(0);
            UpdateShopUI();
            SaveShop();
        }
    }

    public void UpdateShopUI()
    {
        if (turretsBought >= 4) { turretText.text = "МАКС"; turretButton.interactable = false; }
        else { turretText.text = $"{turretsBought}/4\nЦена: {turretPrice}"; }

        if (reloadUpgrades >= 20) { reloadText.text = "МАКС"; reloadButton.interactable = false; }
        else { reloadText.text = $"{reloadUpgrades}/20\nЦена: {reloadPrice}"; }

        if (healthUpgrades >= 5) { healthText.text = "МАКС"; healthButton.interactable = false; }
        else { healthText.text = $"{healthUpgrades}/5\nЦена: {healthPrice}"; }

        if (damageUpgrades >= 8) { damageText.text = "МАКС"; damageButton.interactable = false; }
        else { damageText.text = $"{damageUpgrades}/8\nЦена: {turretDamagePrice}"; }

        if (playerDamageText != null)
        {
            playerDamageText.text = $"Куплено: {playerDamageUpgrades}\nЦена: {playerDamagePrice}";
            playerDamageButton.interactable = (player.coins >= playerDamagePrice);
        }
    }

    public void SaveShop()
    {
        PlayerPrefs.SetInt("Coins", player.coins);
        PlayerPrefs.SetInt("TurretsBought", turretsBought);
        PlayerPrefs.SetInt("TurretPrice", turretPrice);
        PlayerPrefs.SetInt("ReloadUpgrades", reloadUpgrades);
        PlayerPrefs.SetInt("ReloadPrice", reloadPrice);
        PlayerPrefs.SetInt("HealthUpgrades", healthUpgrades);
        PlayerPrefs.SetInt("HealthPrice", healthPrice);
        PlayerPrefs.SetInt("DamageUpgrades", damageUpgrades);
        PlayerPrefs.SetInt("TurretDamagePrice", turretDamagePrice);
        PlayerPrefs.SetInt("PlayerDamageUpgrades", playerDamageUpgrades);
        PlayerPrefs.SetInt("PlayerDamagePrice", playerDamagePrice);

        PlayerPrefs.SetFloat("GlobalTurretDamage", globalTurretDamage);
        PlayerPrefs.SetFloat("GunDamage", playerGun.damage);
        PlayerPrefs.SetFloat("GunReload", playerGun.reloadTime);
        PlayerPrefs.SetFloat("PlayerMaxHealth", player.maxHealth);

        PlayerPrefs.Save();
    }

    public void LoadShop()
    {
        if (!PlayerPrefs.HasKey("TurretsBought")) return;

        player.coins = PlayerPrefs.GetInt("Coins", 0);
        player.AddCoins(0);

        turretsBought = PlayerPrefs.GetInt("TurretsBought", 0);
        turretPrice = PlayerPrefs.GetInt("TurretPrice", 1000);
        reloadUpgrades = PlayerPrefs.GetInt("ReloadUpgrades", 0);
        reloadPrice = PlayerPrefs.GetInt("ReloadPrice", 300);
        healthUpgrades = PlayerPrefs.GetInt("HealthUpgrades", 0);
        healthPrice = PlayerPrefs.GetInt("HealthPrice", 500);
        damageUpgrades = PlayerPrefs.GetInt("DamageUpgrades", 0);
        turretDamagePrice = PlayerPrefs.GetInt("TurretDamagePrice", 400);
        playerDamageUpgrades = PlayerPrefs.GetInt("PlayerDamageUpgrades", 0);
        playerDamagePrice = PlayerPrefs.GetInt("PlayerDamagePrice", 3000);

        globalTurretDamage = PlayerPrefs.GetFloat("GlobalTurretDamage", 4f);
        playerGun.damage = PlayerPrefs.GetFloat("GunDamage", 10f);
        playerGun.reloadTime = PlayerPrefs.GetFloat("GunReload", 3f);

        player.maxHealth = PlayerPrefs.GetFloat("PlayerMaxHealth", 100f);
        player.currentHealth = player.maxHealth;
        if (player.hpSlider != null) player.hpSlider.maxValue = player.maxHealth;

        for (int i = 0; i < turretsBought; i++)
        {
            turrets[i].SetActive(true);
            turrets[i].GetComponent<TurretAI>().damage = globalTurretDamage;
        }

        UpdateShopUI();
    }
}