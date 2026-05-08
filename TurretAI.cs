using UnityEngine;

public class TurretAI : MonoBehaviour
{
    [Header("Характеристики")]
    public float damage = 2f;
    public float fireRate = 1f;
    public float range = 15f;

    [Header("Ссылки на объекты")]
    public Transform head;      
    public Transform firePoint; 

    [Header("Анимация и Эффекты")]
    public Animator anim;              
    public string shootTrigger = "Shoot"; 
    public ParticleSystem muzzleFlash; 
    public AudioClip shootSound;      

    private AudioSource audioSource;
    private ZombieAI currentTarget;
    private float nextFireTime;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        nextFireTime = Time.time + 1f / fireRate;
    }

    void Update()
    {
        if (currentTarget == null || currentTarget.health <= 0 || Vector3.Distance(transform.position, currentTarget.transform.position) > range)
        {
            FindNewTarget();
        }

        if (currentTarget != null)
        {

            Vector3 dir = currentTarget.transform.position - transform.position;
            dir.y = 0;
            Quaternion lookRotation = Quaternion.LookRotation(dir);
            head.rotation = Quaternion.Slerp(head.rotation, lookRotation, Time.deltaTime * 8f);


            if (Time.time >= nextFireTime)
            {
                Shoot();
                nextFireTime = Time.time + 1f / fireRate;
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
            if (zombie.health > 0)
            {
                float distanceToZombie = Vector3.Distance(transform.position, zombie.transform.position);
                if (distanceToZombie < shortestDistance && distanceToZombie <= range)
                {
                    shortestDistance = distanceToZombie;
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

            currentTarget.TakeDamage(damage);
        }
    }
}
