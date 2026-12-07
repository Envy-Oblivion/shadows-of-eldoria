using UnityEngine;
using UnityEngine.Events;

public class ExperienceSystem : MonoBehaviour
{
    [SerializeField] private int level = 1;
    [SerializeField] private int currentXp;
    [SerializeField] private int baseXpToNextLevel = 100;
    [SerializeField] private float xpGrowth = 1.35f;
    [SerializeField] private UnityEvent<int> onLevelUp;

    public int Level => level;
    public int CurrentXp => currentXp;
    public int XpToNextLevel => Mathf.RoundToInt(baseXpToNextLevel * Mathf.Pow(xpGrowth, level - 1));

    public void AddExperience(int amount)
    {
        if (amount <= 0) return;
        currentXp += amount;

        while (currentXp >= XpToNextLevel)
        {
            currentXp -= XpToNextLevel;
            level++;
            onLevelUp?.Invoke(level);
        }
    }

    public void RestoreProgress(int savedLevel, int savedXp)
    {
        level = Mathf.Max(1, savedLevel);
        currentXp = Mathf.Max(0, savedXp);
        while (currentXp >= XpToNextLevel)
        {
            currentXp -= XpToNextLevel;
            level++;
        }
    }
}