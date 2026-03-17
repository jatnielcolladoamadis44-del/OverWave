using UnityEngine;

public enum WeaponRarity { Common, Uncommon, Rare, Epic, Legendary }

public abstract class WeaponBase : MonoBehaviour
{
    [Header("Info")]
    public string weaponName = "Weapon";
    public WeaponRarity rarity = WeaponRarity.Common;

    [Header("Stats")]
    public float damage = 20f;
    public float fireRate = 0.5f;

    protected float _nextFireTime;

    protected virtual void Update()
    {
        if (GameManager.Instance != null && (GameManager.Instance.isPaused || GameManager.Instance.isGameOver))
            return;
        if (Input.GetButton("Fire1") && Time.time >= _nextFireTime)
        {
            _nextFireTime = Time.time + fireRate;
            Attack();
        }
    }

    public abstract void Attack();
}