using UnityEngine;
using System.Collections;

public class Gun : MonoBehaviour
{
    [Header("Основные характеристики")]
    public float damage = 10f;
    public float fireRate = 0.2f;
    public float range = 100f;
    public bool isAutomatic = true;

    [Header("Настройки дробовика")]
    public bool isShotgun = false;
    public int pelletsCount = 8;
    public float spreadAngle = 5f;

    [Header("Перезарядка и патроны")]
    public int maxAmmo = 30;
    private int currentAmmo;
    public float reloadTime = 2f;
    private bool isReloading = false;

    [Header("Ссылки и Эффекты")]
    public Camera fpsCam;
    public ParticleSystem muzzleFlash;
    public AudioClip shootSound;
    public AudioClip reloadSound;

    [Header("Анимации")]
    public Animator anim;
    public string shootTrigger = "Shoot";   // Название триггера выстрела в Animator
    public string reloadTrigger = "Reload"; // Название триггера перезарядки в Animator

    private AudioSource audioSource;
    private float nextTimeToFire = 0f;

    void Start()
    {
        if (fpsCam == null) fpsCam = Camera.main;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        // Попытка автоматически найти аниматор, если он не назначен
        if (anim == null) anim = GetComponent<Animator>();

        currentAmmo = maxAmmo;
    }

    void OnEnable()
    {
        isReloading = false;
    }

    void Update()
    {
        if (isReloading) return;

        if (currentAmmo <= 0 || Input.GetKeyDown(KeyCode.R))
        {
            if (currentAmmo < maxAmmo)
            {
                StartCoroutine(Reload());
            }
            return;
        }

        if (isAutomatic)
        {
            if (Input.GetButton("Fire1") && Time.time >= nextTimeToFire)
            {
                nextTimeToFire = Time.time + fireRate;
                Shoot();
            }
        }
        else
        {
            if (Input.GetButtonDown("Fire1") && Time.time >= nextTimeToFire)
            {
                nextTimeToFire = Time.time + fireRate;
                Shoot();
            }
        }
    }

    IEnumerator Reload()
    {
        isReloading = true;

        if (anim != null) anim.SetTrigger(reloadTrigger);

        if (audioSource != null && reloadSound != null)
            audioSource.PlayOneShot(reloadSound);

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = maxAmmo;
        isReloading = false;
    }

    void Shoot()
    {
        currentAmmo--;

        // Анимация и эффекты
        if (anim != null) anim.SetTrigger(shootTrigger);
        if (muzzleFlash != null) muzzleFlash.Play();
        if (audioSource != null && shootSound != null) audioSource.PlayOneShot(shootSound);

        if (isShotgun)
        {
            for (int i = 0; i < pelletsCount; i++)
            {
                Vector3 spread = fpsCam.transform.forward
                               + fpsCam.transform.right * Random.Range(-spreadAngle, spreadAngle) / 100f
                               + fpsCam.transform.up * Random.Range(-spreadAngle, spreadAngle) / 100f;

                FireRaycast(spread.normalized);
            }
        }
        else
        {
            FireRaycast(fpsCam.transform.forward);
        }
    }

    void FireRaycast(Vector3 direction)
    {
        RaycastHit hit;
        if (Physics.Raycast(fpsCam.transform.position, direction, out hit, range))
        {
            if (hit.transform.TryGetComponent(out ZombieAI zombie))
            {
                zombie.TakeDamage(damage);
            }
        }
    }
}