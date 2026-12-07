using UnityEngine;
using UnityEngine.Events;

public class QuestGiver : MonoBehaviour
{
    [SerializeField] private string questId = "forest_slimes";
    [SerializeField] private string questTitle = "A Trouble in the Forest";
    [TextArea] [SerializeField] private string description = "Defeat the creatures threatening the forest path.";
    [SerializeField] private UnityEvent onQuestAccepted;

    public string QuestTitle => questTitle;
    public string Description => description;

    public bool OfferQuest(QuestSystem questSystem)
    {
        if (questSystem == null || string.IsNullOrWhiteSpace(questId)) return false;
        questSystem.StartQuest(questId);
        onQuestAccepted?.Invoke();
        return true;
    }
}