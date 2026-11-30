using UnityEngine;

public class NPCHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float respawnDelay = 3f; // lets you keep testing attacks without resetting Play mode

    private float currentHealth;
    private bool isDefeated;

    public float HealthFraction => maxHealth > 0f ? currentHealth / maxHealth : 0f;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (isDefeated) return;

        currentHealth -= amount;
        Debug.Log($"{name} took {amount} damage. HP: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            isDefeated = true;
            Debug.Log($"{name} defeated. Respawning in {respawnDelay}s.");
            Invoke(nameof(Respawn), respawnDelay);
        }
    }

    private void Respawn()
    {
        currentHealth = maxHealth;
        isDefeated = false;
        Debug.Log($"{name} respawned with {currentHealth} HP.");
    }
}
