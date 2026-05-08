using UnityEngine;
using UnityEngine.UI;

public class WeaponShopUI : MonoBehaviour
{
    [System.Serializable]
    public class WeaponProduct
    {
        public string weaponName;
        public int price;
        public GameObject weaponObject;
        public Button buyButton;
    }

    [Header("Интерфейс и Управление")]
    public GameObject shopPanel;
    public GameObject mobileJoystick;
    public Button closeButton;

    [Header("Товары")]
    public WeaponProduct[] products;
    private PlayerHealth player;
    private bool isShopOpen = false;

    void Start()
    {
        player = FindFirstObjectByType<PlayerHealth>();

        if (shopPanel != null) shopPanel.SetActive(false);

        foreach (var product in products)
        {
            product.buyButton.onClick.AddListener(() => TryBuyWeapon(product));
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(ToggleShop);
        }
    }

    void Update()
    {
        // Открытие по кнопке B (для ПК)
        if (Input.GetKeyDown(KeyCode.B)) ToggleShop();
    }

    public void ToggleShop()
    {
        isShopOpen = !isShopOpen;
        if (shopPanel != null) shopPanel.SetActive(isShopOpen);

        if (isShopOpen)
        {
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (mobileJoystick != null) mobileJoystick.SetActive(false);
        }
        else
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (mobileJoystick != null) mobileJoystick.SetActive(true);
        }
    }

    void TryBuyWeapon(WeaponProduct product)
    {
        if (player.coins >= product.price)
        {
            player.coins -= product.price;
            player.UpdateCoinsUI();
            player.SaveCoins(); // Сохранение после покупки

            foreach (var p in products) p.weaponObject.SetActive(false);
            product.weaponObject.SetActive(true);

            product.buyButton.interactable = false;
        }
    }
}