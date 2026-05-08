using UnityEngine;

public class CyborgAI : MonoBehaviour
{
    [Header("Настройки стрельбы")]
    public float damage = 5f;
    public float fireRate = 0.5f;
    public float range = 20f;

    [Header("Ссылки на объекты")]
    public Transform head;
    public Transform firePoint;

    [Header("Эффекты и Звук")]
    public Animator anim;
    public string shootTrigger = "Shoot";
    public ParticleSystem muzzleFlash;
    public AudioClip shootSound;

    private AudioSource audioSource;
    private ZombieAI currentTarget;
    private float nextFireTime;
    private Gun playerGun;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerGun = p.GetComponentInChildren<Gun>();

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (currentTarget == null || !currentTarget.gameObject.activeInHierarchy ||
            Vector3.Distance(transform.position, currentTarget.transform.position) > range)
        {
            FindNewTarget();
        }

        if (currentTarget != null)
        {
            Vector3 dir = currentTarget.transform.position - transform.position;
            dir.y = 0;
            if (dir != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(dir);
                head.rotation = Quaternion.Slerp(head.rotation, lookRotation, Time.deltaTime * 5f);
            }

            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + fireRate;
            }
        }
    }

    void FindNewTarget()
    {
        ZombieAI[] allZombies = FindObjectsOfType<ZombieAI>();
        float shortestDistance = Mathf.Infinity;
        ZombieAI nearestZombie = null;

        foreach (ZombieAI zombie in allZombies)
        {
            if (zombie.gameObject.activeInHierarchy)
            {
                float distance = Vector3.Distance(transform.position, zombie.transform.position);
                if (distance < shortestDistance && distance <= range)
                {
                    shortestDistance = distance;
                    nearestZombie = zombie;
                }
            }
        }
        currentTarget = nearestZombie;
    }

    void Shoot()
    {
        if (currentTarget != null)
        {
            if (anim != null) anim.SetTrigger(shootTrigger);
            if (muzzleFlash != null) muzzleFlash.Play();
            if (audioSource != null && shootSound != null) audioSource.PlayOneShot(shootSound);

            float currentDamage = damage;
            if (playerGun != null) currentDamage = playerGun.damage * 1.5f;

            currentTarget.TakeDamage(currentDamage);
        }
    }
}