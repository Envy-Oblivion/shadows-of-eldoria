using UnityEngine;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 40;
    [SerializeField] private int contactDamage = 10;
    [SerializeField] private int experienceReward = 15;
    [SerializeField] private string itemDropId = "slime_gel";
    [SerializeField] private int itemDropAmount = 1;
    [SerializeField] private string questId = "forest_slimes";
    [SerializeField] private int questTargetAmount = 3;
    [SerializeField] private UnityEvent onDeath;

    public int CurrentHealth { get; private set; }

    private void Awake() => CurrentHealth = maxHealth;

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || CurrentHealth <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);

        if (CurrentHealth == 0)
        {
            AwardRewards();
            onDeath?.Invoke();
            Destroy(gameObject);
        }
    }

    private void AwardRewards()
    {
        ExperienceSystem xp = FindObjectOfType<ExperienceSystem>();
        if (xp != null) xp.AddExperience(experienceReward);

        InventorySystem inventory = FindObjectOfType<InventorySystem>();
        if (inventory != null && !string.IsNullOrWhiteSpace(itemDropId))
            inventory.AddItem(itemDropId, itemDropAmount);

        QuestSystem quests = FindObjectOfType<QuestSystem>();
        if (quests != null) quests.AddProgress(questId, 1, questTargetAmount);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        PlayerHealth player = collision.collider.GetComponentInParent<PlayerHealth>();
        if (player != null) player.TakeDamage(contactDamage);
    }
}