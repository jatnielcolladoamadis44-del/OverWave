using System.Collections;
using UnityEngine;

public class FryingPan : WeaponBase
{
    [Header("Pan Settings")]
    public float attackRange = 2.5f;
    public float knockbackForce = 20f;

    [Header("References")]
    public Camera playerCamera;
    public AudioClip panHitSound;
    public AudioClip panSwingSound;
    public ParticleSystem sparkEffect;

    private AudioSource _audio;
    private bool _isSwinging = false;

    private void Awake()
    {
        weaponName = "Sartén de la Muerte";
        rarity = WeaponRarity.Legendary;
        damage = 150f;
        fireRate = 0.8f;
        _audio = GetComponent<AudioSource>();
        if (playerCamera == null) playerCamera = Camera.main;
    }

    protected override void Update()
    {
        if (GameManager.Instance != null && (GameManager.Instance.isPaused || GameManager.Instance.isGameOver))
            return;
        if (!_isSwinging && Input.GetButtonDown("Fire1"))
            StartCoroutine(SwingAttack());
    }

    IEnumerator SwingAttack()
    {
        _isSwinging = true;
        if (_audio && panSwingSound) _audio.PlayOneShot(panSwingSound);
        yield return new WaitForSeconds(0.15f);
        Attack();
        yield return new WaitForSeconds(fireRate - 0.15f);
        _isSwinging = false;
    }

    public override void Attack()
    {
        Vector3 hitSphereCenter = playerCamera.transform.position + playerCamera.transform.forward * (attackRange * 0.5f);
        Collider[] hits = Physics.OverlapSphere(hitSphereCenter, attackRange * 0.6f);
        bool hitSomething = false;
        foreach (Collider col in hits)
        {
            EnemyHealth enemy = col.GetComponentInParent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
                Rigidbody rb = col.GetComponentInParent<Rigidbody>();
                if (rb != null)
                {
                    Vector3 dir = (col.transform.position - playerCamera.transform.position).normalized;
                    rb.AddForce(dir * knockbackForce, ForceMode.Impulse);
                }
                hitSomething = true;
            }
        }
        if (hitSomething)
        {
            if (_audio && panHitSound) _audio.PlayOneShot(panHitSound);
            sparkEffect?.Play();
            CameraShake.Instance?.Shake(0.3f, 0.4f);
        }
    }
}