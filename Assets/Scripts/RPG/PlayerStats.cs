using UnityEngine;
using UnityEngine.Events;

public class PlayerStats : MonoBehaviour
{
    [Header("Base attributes")]
    [SerializeField] private int strength = 5;
    [SerializeField] private int vitality = 5;
    [SerializeField] private int agility = 5;
    [SerializeField] private int intelligence = 5;
    [SerializeField] private UnityEvent onStatsChanged;

    public int Strength => strength;
    public int Vitality => vitality;
    public int Agility => agility;
    public int Intelligence => intelligence;
    public int AttackPower => 10 + strength * 2;
    public int MaxHealth => 100 + vitality * 10;
    public float MoveSpeedBonus => agility * 0.02f;
    public int ManaCapacity => 50 + intelligence * 8;

    public void AddAttribute(string attribute, int amount = 1)
    {
        if (amount <= 0) return;
        switch (attribute.ToLowerInvariant())
        {
            case "strength": strength += amount; break;
            case "vitality": vitality += amount; break;
            case "agility": agility += amount; break;
            case "intelligence": intelligence += amount; break;
            default: return;
        }
        onStatsChanged?.Invoke();
    }
}