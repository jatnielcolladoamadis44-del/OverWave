using UnityEngine;

public class GunWeapon : WeaponBase
{
    [Header("Gun Settings")]
    public int maxAmmo = 30;
    public int currentAmmo;
    public float reloadTime = 1.8f;
    public float range = 100f;
    public float spread = 0.02f;
    public bool isAutomatic = false;

    [Header("References")]
    public Camera playerCamera;
    public ParticleSystem muzzleFlash;
    public AudioClip shootSound;
    public AudioClip reloadSound;
    public AudioClip emptySound;

    [Header("Impact")]
    public GameObject impactEffect;

    private bool _isReloading = false;
    private AudioSource _audio;

    private void Awake()
    {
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
        bool fireInput = isAutomatic ? Input.GetButton("Fire1") : Input.GetButtonDown("Fire1");
        if (fireInput && Time.time >= _nextFireTime)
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
        if (muzzleFlash != null) muzzleFlash.Play();        if (_audio && shootSound) _audio.PlayOneShot(shootSound);

        Vector3 direction = playerCamera.transform.forward;
        direction += new Vector3(Random.Range(-spread, spread), Random.Range(-spread, spread), Random.Range(-spread, spread));
        direction.Normalize();

        Ray ray = new Ray(playerCamera.transform.position, direction);
        if (Physics.Raycast(ray, out RaycastHit hit, range))
        {
            EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
            if (enemy != null) enemy.TakeDamage(damage);
            if (impactEffect) Instantiate(impactEffect, hit.point, Quaternion.LookRotation(hit.normal));
        }
        UIManager.Instance?.UpdateAmmo(currentAmmo, maxAmmo);
    }

    System.Collections.IEnumerator Reload()
    {
        _isReloading = true;
        UIManager.Instance?.ShowMessage("Recargando...");
        if (_audio && reloadSound) _audio.PlayOneShot(reloadSound);
        yield return new WaitForSeconds(reloadTime);
        currentAmmo = maxAmmo;
        _isReloading = false;
        UIManager.Instance?.UpdateAmmo(currentAmmo, maxAmmo);
    }
}