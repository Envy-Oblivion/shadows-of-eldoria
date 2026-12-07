using UnityEngine;

public class ExperienceReward : MonoBehaviour
{
    [SerializeField] private int experienceAmount = 20;
    private bool granted;

    public void GrantTo(GameObject recipient)
    {
        if (granted || recipient == null) return;
        ExperienceSystem experience = recipient.GetComponentInParent<ExperienceSystem>();
        if (experience == null) return;
        experience.AddExperience(experienceAmount);
        granted = true;
    }
}