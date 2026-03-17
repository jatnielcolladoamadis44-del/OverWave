using UnityEngine;

public class Shotgun : WeaponBase
{
    [Header("Shotgun Settings")]
    public int pelletsPerShot = 8;
    public float spreadAngle = 12f;
    public float range = 30f;
    public int maxAmmo = 8;
    public int currentAmmo;
    public float reloadTime = 2.5f;

    [Header("References")]
    public Camera playerCamera;
    public ParticleSystem muzzleFlash;
    public AudioClip shootSound;
    public AudioClip reloadSound;
    public GameObject impactEffect;

    private bool _isReloading = false;
    private AudioSource _audio;

    private void Awake()
    {
        weaponName = "Escopeta Recortada";
        rarity = WeaponRarity.Rare;
        damage = 15f;
        fireRate = 1.0f;
        currentAmmo = maxAmmo;
        _audio = GetComponent<AudioSource>();
        if (playerCamera == null) playerCamera = Camera.main;
    }

    protected override void Update()
    {
        if (_isReloading) return;
        if (currentAmmo <= 0 || Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(Reload());
            return;
        }
        if (Input.GetButtonDown("Fire1") && Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + fireRate;
            Attack();
        }
        UIManager.Instance?.UpdateAmmo(currentAmmo, maxAmmo);
    }

    public override void Attack()
    {
        if (currentAmmo <= 0) return;
        currentAmmo--;
        muzzleFlash?.Play();
        if (_audio && shootSound) _audio.PlayOneShot(shootSound);
        CameraShake.Instance?.Shake(0.15f, 0.25f);

        for (int i = 0; i < pelletsPerShot; i++)
        {
            Vector3 dir = playerCamera.transform.forward;
            dir += Random.insideUnitSphere * Mathf.Tan(spreadAngle * Mathf.Deg2Rad);
            dir.Normalize();
            if (Physics.Raycast(playerCamera.transform.position, dir, out RaycastHit hit, range))
            {
                EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
                if (enemy != null) enemy.TakeDamage(damage);
                if (impactEffect) Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
            }
        }
    }

    System.Collections.IEnumerator Reload()
    {
        _isReloading = true;
        UIManager.Instance?.ShowMessage("Recargando escopeta...");
        if (_audio && reloadSound) _audio.PlayOneShot(reloadSound);
        yield return new WaitForSeconds(reloadTime);
        currentAmmo = maxAmmo;
        _isReloading = false;
    }
}