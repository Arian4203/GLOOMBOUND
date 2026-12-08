using Cinemachine;
using StarterAssets;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Range(1, 20)]
    [SerializeField] int startingHealth = 5;
    [SerializeField] CinemachineVirtualCamera deathVirtualCamera;
    [SerializeField] Transform weaponCamera;
    [SerializeField] Image[] shieldBars;
    [SerializeField] GameObject gameOverContainer;
    [SerializeField] int maximumHealth = 10;

    int currentHealth;
    int gameOverVirtualCameraPriority = 20;
    bool isDead;

    public int CurrentHealth => currentHealth;
    public int MaximumHealth => maximumHealth;

    void Awake()
    {
        currentHealth = Mathf.Clamp(startingHealth, 1, maximumHealth);
        AdjustShieldUI();
    }

    public void TakeDamage(int amount)
    {
        if (isDead || amount <= 0) return;
        currentHealth = Mathf.Max(0, currentHealth - amount);
        AdjustShieldUI();
        if (currentHealth <= 0) PlayerGameOver();
    }

    public void Heal(int amount)
    {
        if (isDead || amount <= 0) return;
        currentHealth = Mathf.Min(maximumHealth, currentHealth + amount);
        AdjustShieldUI();
    }

    void PlayerGameOver()
    {
        if (isDead) return;
        isDead = true;
        if (weaponCamera) weaponCamera.parent = null;
        if (deathVirtualCamera) deathVirtualCamera.Priority = gameOverVirtualCameraPriority;
        if (gameOverContainer) gameOverContainer.SetActive(true);
        StarterAssetsInputs inputs = FindFirstObjectByType<StarterAssetsInputs>();
        if (inputs) inputs.SetCursorState(false);
        ThirdPersonShooterController.LockCursor(false);
        // Keep the player object alive so UI, camera and restart logic remain valid.
        foreach (MonoBehaviour behaviour in GetComponents<MonoBehaviour>())
            if (behaviour != this) behaviour.enabled = false;
    }

    void AdjustShieldUI()
    {
        if (shieldBars == null) return;
        for (int i = 0; i < shieldBars.Length; i++)
            if (shieldBars[i]) shieldBars[i].gameObject.SetActive(i < currentHealth);
    }
}
