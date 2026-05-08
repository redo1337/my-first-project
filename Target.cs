using UnityEngine;

public class Target : MonoBehaviour
{
    public float health = 50f;

    // Эту функцию будет вызывать скрипт Gun
    public void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        // Здесь можно спавнить обломки или просто удалять объект
        Debug.Log(gameObject.name + " уничтожен!");
        Destroy(gameObject);
    }
}