using UnityEngine;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 40;
    [SerializeField] private int contactDamage = 10;
    [SerializeField] private UnityEvent onDeath;

    public int CurrentHealth { get; private set; }

    private void Awake() => CurrentHealth = maxHealth;

    public void TakeDamage(int amount)
    {
        if (amount <= 0 || CurrentHealth <= 0) return;
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);

        if (CurrentHealth == 0)
        {
            onDeath?.Invoke();
            Destroy(gameObject);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        PlayerHealth player = collision.collider.GetComponentInParent<PlayerHealth>();
        if (player != null) player.TakeDamage(contactDamage);
    }
}