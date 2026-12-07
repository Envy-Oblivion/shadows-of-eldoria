using UnityEngine;
using UnityEngine.Events;

public class BossHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 500;
    [SerializeField] private int secondPhaseThreshold = 50;
    [SerializeField] private UnityEvent<int, int> onHealthChanged;
    [SerializeField] private UnityEvent onSecondPhase;
    [SerializeField] private UnityEvent onDefeated;

    public int CurrentHealth { get; private set; }
    public bool InSecondPhase { get; private set; }

    private void Awake()
    {
        CurrentHealth = maxHealth;
        onHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || CurrentHealth <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        onHealthChanged?.Invoke(CurrentHealth, maxHealth);

        float healthPercent = (float)CurrentHealth / maxHealth * 100f;
        if (!InSecondPhase && healthPercent <= secondPhaseThreshold)
        {
            InSecondPhase = true;
            onSecondPhase?.Invoke();
        }

        if (CurrentHealth == 0)
        {
            onDefeated?.Invoke();
            Destroy(gameObject);
        }
    }
}