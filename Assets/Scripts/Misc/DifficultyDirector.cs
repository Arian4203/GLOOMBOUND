using UnityEngine;

/// <summary>Scales enemy health and damage gently as the campaign advances.</summary>
public class DifficultyDirector : MonoBehaviour
{
    public static DifficultyDirector Instance { get; private set; }
    [SerializeField, Range(1, 10)] int currentLevel = 1;
    [SerializeField] float healthIncreasePerLevel = 0.18f;
    [SerializeField] float damageIncreasePerLevel = 0.12f;

    public int CurrentLevel => currentLevel;
    public float HealthMultiplier => 1f + (currentLevel - 1) * healthIncreasePerLevel;
    public float DamageMultiplier => 1f + (currentLevel - 1) * damageIncreasePerLevel;

    void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetLevel(int level) => currentLevel = Mathf.Clamp(level, 1, 10);
}
