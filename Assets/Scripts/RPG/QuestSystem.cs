using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class QuestProgress
{
    public string questId;
    public int current;
    public bool completed;
}

public class QuestSystem : MonoBehaviour
{
    [SerializeField] private List<QuestProgress> quests = new List<QuestProgress>();
    [SerializeField] private UnityEvent<string> onQuestCompleted;

    public IReadOnlyList<QuestProgress> Quests => quests;

    public void StartQuest(string questId)
    {
        if (string.IsNullOrWhiteSpace(questId) || quests.Exists(q => q.questId == questId)) return;
        quests.Add(new QuestProgress { questId = questId, current = 0, completed = false });
    }

    public void AddProgress(string questId, int amount = 1, int targetAmount = 1)
    {
        QuestProgress quest = quests.Find(q => q.questId == questId);
        if (quest == null || quest.completed || amount <= 0) return;

        quest.current += amount;
        if (quest.current >= Mathf.Max(1, targetAmount))
        {
            quest.completed = true;
            onQuestCompleted?.Invoke(questId);
        }
    }

    public void Restore(List<QuestProgress> savedQuests)
    {
        quests = savedQuests ?? new List<QuestProgress>();
    }

    public bool IsCompleted(string questId)
    {
        QuestProgress quest = quests.Find(q => q.questId == questId);
        return quest != null && quest.completed;
    }
}