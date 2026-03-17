using UnityEngine;

public abstract class Item : MonoBehaviour
{
    public string itemName = "Item";
    public WeaponRarity rarity = WeaponRarity.Common;
    public float pickupRadius = 1.5f;
    public AudioClip pickupSound;

    public float bobHeight = 0.3f;
    public float bobSpeed = 2f;
    public float rotateSpeed = 90f;

    private Vector3 _startPos;

    protected virtual void Awake()
    {
        _startPos = transform.position;
    }

    protected virtual void Update()
    {
        float y = _startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, y, transform.position.z);
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);

        if (PlayerHealth.Instance == null) return;
        float dist = Vector3.Distance(transform.position, PlayerHealth.Instance.transform.position);
        if (dist <= pickupRadius) Pickup();
    }

    void Pickup()
    {
        UIManager.Instance?.ShowMessage($"¡Recogiste: {itemName}!");
        OnPickup();
        Destroy(gameObject);
    }

    protected abstract void OnPickup();
}

public class HealPack : Item
{
    public float healAmount = 30f;

    protected override void Awake()
    {
        base.Awake();
        itemName = "Botiquín";
        rarity = WeaponRarity.Common;
    }

    protected override void OnPickup()
    {
        PlayerHealth.Instance?.Heal(healAmount);
    }
}

public class AmmoPack : Item
{
    public int ammoAmount = 60;

    protected override void Awake()
    {
        base.Awake();
        itemName = "Munición";
        rarity = WeaponRarity.Common;
    }

    protected override void OnPickup()
    {
        GunWeapon gun = WeaponHolder.Instance?.GetCurrentWeapon() as GunWeapon;
        if (gun != null)
        {
            gun.currentAmmo = Mathf.Min(gun.currentAmmo + ammoAmount, gun.maxAmmo);
            UIManager.Instance?.UpdateAmmo(gun.currentAmmo, gun.maxAmmo);
        }
    }
}

public class WeaponDrop : Item
{
    public WeaponBase weaponPrefab;

    protected override void Awake()
    {
        base.Awake();
        if (weaponPrefab != null)
        {
            itemName = weaponPrefab.weaponName;
            rarity = weaponPrefab.rarity;
        }
    }

    protected override void OnPickup()
    {
        if (weaponPrefab != null)
            WeaponHolder.Instance?.AddWeapon(weaponPrefab);
    }
}