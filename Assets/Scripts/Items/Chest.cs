using System.Collections;
using UnityEngine;

public class Chest : MonoBehaviour
{
    [Header("Loot Table")]
    public LootEntry[] lootTable;

    [Header("Interaction")]
    public float interactRange = 3f;
    public KeyCode interactKey = KeyCode.E;

    [Header("VFX")]
    public ParticleSystem openEffect;
    public AudioClip openSound;
    public GameObject interactPromptObject;

    private bool _opened = false;
    private AudioSource _audio;

    private void Awake()
    {
        _audio = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (_opened) return;
        if (PlayerHealth.Instance == null) return;

        float dist = Vector3.Distance(transform.position, PlayerHealth.Instance.transform.position);
        if (interactPromptObject != null)
            interactPromptObject.SetActive(dist <= interactRange);

        if (dist <= interactRange && Input.GetKeyDown(interactKey))
            StartCoroutine(OpenChest());
    }

    IEnumerator OpenChest()
    {
        _opened = true;
        if (interactPromptObject) interactPromptObject.SetActive(false);
        if (_audio && openSound) _audio.PlayOneShot(openSound);
        openEffect?.Play();
        yield return new WaitForSeconds(0.5f);

        LootEntry chosen = PickLoot();
        if (chosen != null && chosen.itemPrefab != null)
        {
            Vector3 spawnPos = transform.position + Vector3.up * 0.5f;
            Instantiate(chosen.itemPrefab, spawnPos, Quaternion.identity);
            UIManager.Instance?.ShowRarityMessage(chosen.itemName, chosen.rarity);
        }
        yield return new WaitForSeconds(15f);
        Destroy(gameObject);
    }

    LootEntry PickLoot()
    {
        if (lootTable == null || lootTable.Length == 0) return null;
        float total = 0f;
        foreach (var entry in lootTable) total += entry.weight;
        float roll = Random.Range(0f, total);
        float cumulative = 0f;
        foreach (var entry in lootTable)
        {
            cumulative += entry.weight;
            if (roll <= cumulative) return entry;
        }
        return lootTable[lootTable.Length - 1];
    }
}

[System.Serializable]
public class LootEntry
{
    public string itemName;
    public GameObject itemPrefab;
    public WeaponRarity rarity;
    [Range(0f, 100f)]
    public float weight = 50f;
}