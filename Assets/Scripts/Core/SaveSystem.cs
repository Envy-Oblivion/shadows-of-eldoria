using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class GameSaveData
{
    public int playerLevel = 1;
    public int playerXp;
    public int playerHealth = 100;
    public float playerX;
    public float playerY;
    public List<InventoryStack> inventory = new List<InventoryStack>();
    public List<QuestProgress> quests = new List<QuestProgress>();
}

public class SaveSystem : MonoBehaviour
{
    private const string SaveFileName = "eldoria_save.json";
    private string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

    public void SaveGame()
    {
        GameSaveData data = new GameSaveData();
        ExperienceSystem xp = FindObjectOfType<ExperienceSystem>();
        PlayerHealth health = FindObjectOfType<PlayerHealth>();
        InventorySystem inventory = FindObjectOfType<InventorySystem>();
        QuestSystem questSystem = FindObjectOfType<QuestSystem>();
        Transform player = health != null ? health.transform : null;

        if (xp != null) { data.playerLevel = xp.Level; data.playerXp = xp.CurrentXp; }
        if (health != null) data.playerHealth = health.CurrentHealth;
        if (player != null) { data.playerX = player.position.x; data.playerY = player.position.y; }
        if (inventory != null) data.inventory = inventory.CreateSaveCopy();
        if (questSystem != null)
        {
            foreach (QuestProgress q in questSystem.Quests)
                data.quests.Add(new QuestProgress { questId = q.questId, current = q.current, completed = q.completed });
        }

        try
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
            Debug.Log("SHADOWS OF ELDORIA: game saved.");
        }
        catch (Exception e) { Debug.LogError("Save failed: " + e.Message); }
    }

    public GameSaveData LoadGame()
    {
        if (!File.Exists(SavePath)) return null;
        try { return JsonUtility.FromJson<GameSaveData>(File.ReadAllText(SavePath)); }
        catch (Exception e) { Debug.LogError("Load failed: " + e.Message); return null; }
    }

    public void LoadGameAndApply()
    {
        GameSaveData data = LoadGame();
        if (data == null) return;

        ExperienceSystem xp = FindObjectOfType<ExperienceSystem>();
        PlayerHealth health = FindObjectOfType<PlayerHealth>();
        InventorySystem inventory = FindObjectOfType<InventorySystem>();
        QuestSystem quests = FindObjectOfType<QuestSystem>();

        if (xp != null) xp.RestoreProgress(data.playerLevel, data.playerXp);
        if (health != null) health.RestoreHealth(data.playerHealth);
        if (inventory != null) inventory.Restore(data.inventory);
        if (quests != null) quests.Restore(data.quests);

        if (health != null)
            health.transform.position = new Vector3(data.playerX, data.playerY, health.transform.position.z);
    }

    public bool HasSave() => File.Exists(SavePath);
}