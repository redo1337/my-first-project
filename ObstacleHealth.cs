using UnityEngine;

public class ObstacleHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    private bool isPurchased = false;

    void OnEnable()
    {
        currentHealth = maxHealth;
    }

    public void MarkAsPurchased() => isPurchased = true;
    public bool WasPurchased() => isPurchased;

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }
}