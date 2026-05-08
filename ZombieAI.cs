using UnityEngine;
using UnityEngine.UI;
using System;

public class ZombieAI : MonoBehaviour
{
    public int coinReward = 5;
    public Action OnDeath;
    public Action OnDeactivate;

    [Header("Настройки")]
    public float health = 50f;
    private float maxHealth;
    private float currentHealth;

    public float damage = 15f;
    private float currentDamage;

    public float speed = 2f;
    public float attackRange = 2.5f;
    public float attackCooldown = 1.5f;

    [Header("Интерфейс врага")]
    public Canvas hpCanvas;
    public Image hpFillImage;

    private Transform targetChurch;
    private ChurchHealth churchHealth;
    private Animator anim;

    private float lastAttackTime;
    private bool isDead = false;
    private bool isAttacking = false;

    void Awake()
    {
        anim = GetComponent<Animator>();
        maxHealth = health;
        currentDamage = damage;
    }

    void OnEnable()
    {
        isDead = false;
        isAttacking = false;
        currentHealth = maxHealth;

        if (hpCanvas != null) hpCanvas.enabled = false;
        GetComponent<Collider>().enabled = true;

        GameObject churchObj = GameObject.FindGameObjectWithTag("Church");
        if (churchObj != null)
        {
            targetChurch = churchObj.transform;
            churchHealth = churchObj.GetComponent<ChurchHealth>();
        }
    }

    void Update()
    {
        if (hpCanvas != null && hpCanvas.enabled && Camera.main != null)
        {
            hpCanvas.transform.LookAt(hpCanvas.transform.position + Camera.main.transform.rotation * Vector3.forward,
                                      Camera.main.transform.rotation * Vector3.up);
        }

        if (isDead || targetChurch == null) return;

        // Проверка препятствий перед собой
        RaycastHit hit;
        Vector3 origin = transform.position + Vector3.up * 1f; // Поднимаем луч на высоту тела
        if (Physics.Raycast(origin, transform.forward, out hit, attackRange))
        {
            if (hit.transform.TryGetComponent(out ObstacleHealth obstacle))
            {
                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    isAttacking = true;
                    anim.SetTrigger("Attack");
                    obstacle.TakeDamage(currentDamage);
                    lastAttackTime = Time.time;
                }
                return; // Останавливаем движение
            }
        }

        float distance = Vector3.Distance(transform.position, targetChurch.position);

        if (distance <= attackRange)
        {
            if (Time.time >= lastAttackTime + attackCooldown)
            {
                isAttacking = true;
                lastAttackTime = Time.time;
                anim.SetTrigger("Attack");
            }
        }
        else if (!isAttacking)
        {
            Vector3 direction = (targetChurch.position - transform.position).normalized;
            direction.y = 0;

            if (direction != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(direction);

            Vector3 targetPos = new Vector3(targetChurch.position.x, transform.position.y, targetChurch.position.z);
            transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
        }
    }

    public void HitPlayerEvent()
    {
        if (isDead || targetChurch == null) return;

        float distance = Vector3.Distance(transform.position, targetChurch.position);
        if (distance <= attackRange + 0.5f)
        {
            if (churchHealth != null) churchHealth.TakeDamage(currentDamage);
        }
    }

    public void FinishAttackEvent()
    {
        if (isDead) return;
        isAttacking = false;
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;
        currentHealth -= amount;

        if (hpCanvas != null)
        {
            hpCanvas.enabled = true;
            hpFillImage.fillAmount = currentHealth / maxHealth;
        }

        if (currentHealth <= 0) Die();
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (hpCanvas != null) hpCanvas.enabled = false;
        if (OnDeath != null) OnDeath.Invoke();

        if (BankManager.Instance != null) BankManager.Instance.AddMoney(coinReward);

        isAttacking = false;
        anim.SetTrigger("Die");
        GetComponent<Collider>().enabled = false;

        if (GameStats.Instance != null) GameStats.Instance.AddKill();

        Invoke(nameof(DeactivateRoutine), 5f);
    }

    private void DeactivateRoutine()
    {
        gameObject.SetActive(false);
        if (OnDeactivate != null) OnDeactivate.Invoke();
    }

    public void SetBossMultiplier(int multiplier)
    {
        maxHealth = health * multiplier;
        currentHealth = maxHealth;
        currentDamage = damage * multiplier;
    }
}