using System.Collections.Generic;
using UnityEngine;

public class WeaponHolder : MonoBehaviour
{
    public static WeaponHolder Instance { get; private set; }

    [Header("Setup")]
    public Transform weaponParent;
    public List<WeaponBase> startingWeapons = new List<WeaponBase>();

    private List<WeaponBase> _inventory = new List<WeaponBase>();
    private int _currentIndex = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        foreach (var w in startingWeapons)
            AddWeapon(w);
    }

    private void Update()
    {
        if (GameManager.Instance != null && (GameManager.Instance.isPaused || GameManager.Instance.isGameOver))
            return;
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f) SwitchWeapon(_currentIndex + 1);
        else if (scroll < 0f) SwitchWeapon(_currentIndex - 1);
        for (int i = 0; i < Mathf.Min(_inventory.Count, 9); i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) SwitchWeapon(i);
    }

    public void SwitchWeapon(int index)
    {
        if (_inventory.Count == 0) return;
        _inventory[_currentIndex].gameObject.SetActive(false);
        _currentIndex = (index + _inventory.Count) % _inventory.Count;
        _inventory[_currentIndex].gameObject.SetActive(true);
        UIManager.Instance?.UpdateWeaponName(_inventory[_currentIndex].weaponName, _inventory[_currentIndex].rarity);
    }

    public void AddWeapon(WeaponBase weapon)
    {
        WeaponBase newWeapon = Instantiate(weapon, weaponParent);
        newWeapon.gameObject.SetActive(false);
        _inventory.Add(newWeapon);
        SwitchWeapon(_inventory.Count - 1);
    }

    public WeaponBase GetCurrentWeapon()
    {
        if (_inventory.Count == 0) return null;
        return _inventory[_currentIndex];
    }
}