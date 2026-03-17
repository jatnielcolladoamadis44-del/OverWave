using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Drop")]
    public GameObject[] dropPrefabs;
    [Range(0f, 1f)]
    public float dropChance = 0.4f;

    [Header("Score")]
    public int scoreValue = 100;

    [Header("VFX")]
    public GameObject deathEffect;

    private bool _isDead = false;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (_isDead) return;
        currentHealth -= amount;
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        if (_isDead) return;
        _isDead = true;
        ScoreManager.Instance?.AddScore(scoreValue);
        if (dropPrefabs.Length > 0 && Random.value <= dropChance)
        {
            int idx = Random.Range(0, dropPrefabs.Length);
            Instantiate(dropPrefabs[idx], transform.position + Vector3.up * 0.5f, Quaternion.identity);
        }
        if (deathEffect) Instantiate(deathEffect, transform.position, Quaternion.identity);
        WaveManager.Instance?.OnEnemyDied();
        Destroy(gameObject);
    }
}