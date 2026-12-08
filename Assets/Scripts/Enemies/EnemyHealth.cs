using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] GameObject robotExplosionVFX;
    [SerializeField] int startingHealth = 3;
    [SerializeField, Min(0)] int healthReward = 1;

    int currentHealth;
    GameManager gameManager;

    void Awake()
    {
        float multiplier = DifficultyDirector.Instance ? DifficultyDirector.Instance.HealthMultiplier : 1f;
        currentHealth = Mathf.Max(1, Mathf.CeilToInt(startingHealth * multiplier));
    }

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager) gameManager.AdjustEnemiesLeft(1);
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || currentHealth <= 0) return;
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            if (gameManager) gameManager.AdjustEnemiesLeft(-1);
            PlayerHealth player = FindFirstObjectByType<PlayerHealth>();
            if (player && healthReward > 0) player.Heal(healthReward);
            SelfDestruct();
        }
    }

    public void SelfDestruct()
    {
        if (robotExplosionVFX) Instantiate(robotExplosionVFX, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
