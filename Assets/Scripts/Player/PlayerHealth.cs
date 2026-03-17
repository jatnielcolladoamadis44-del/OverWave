using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance { get; private set; }

    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Regen")]
    public bool regenEnabled = true;
    public float regenDelay = 5f;
    public float regenRate = 5f;

    private float _lastDamageTime;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (regenEnabled && currentHealth < maxHealth && Time.time - _lastDamageTime > regenDelay)
        {
            currentHealth = Mathf.Min(currentHealth + regenRate * Time.deltaTime, maxHealth);
            UIManager.Instance?.UpdateHealthBar(currentHealth, maxHealth);
        }
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        _lastDamageTime = Time.time;
        UIManager.Instance?.UpdateHealthBar(currentHealth, maxHealth);
        UIManager.Instance?.ShowDamageFlash();
        if (currentHealth <= 0) Die();
    }

    public void Heal(float amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UIManager.Instance?.UpdateHealthBar(currentHealth, maxHealth);
    }

    void Die()
    {
        GameManager.Instance?.GameOver();
    }
}