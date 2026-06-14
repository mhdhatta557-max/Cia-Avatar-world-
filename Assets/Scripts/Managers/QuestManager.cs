using UnityEngine;
using System.Collections.Generic;

public class QuestManager : MonoBehaviour {
    public static QuestManager Instance { get; private set; }

    private Dictionary<string, Quest> allQuests = new Dictionary<string, Quest>();
    private Dictionary<string, Quest> activeQuests = new Dictionary<string, Quest>();
    private HashSet<string> completedQuests = new HashSet<string>();

    void Awake() {
        if (Instance == null) {
            Instance = this;
        }
    }

    void Start() {
        LoadQuests();
    }

    public void LoadQuests() {
        // Load quests from resources
    }

    public void StartQuest(string questId) {
        if (allQuests.TryGetValue(questId, out Quest quest)) {
            activeQuests[questId] = quest;
        }
    }

    public void CompleteQuest(string questId) {
        if (activeQuests.TryGetValue(questId, out Quest quest)) {
            completedQuests.Add(questId);
            activeQuests.Remove(questId);
        }
    }

    public bool IsQuestCompleted(string questId) => completedQuests.Contains(questId);

    public void SaveQuestProgress() {
        PlayerPrefs.Save();
    }

    public void LoadQuestProgress() {
        // Load quest progress
    }
}

[System.Serializable]
public class Quest {
    public string questId;
    public string questName;
    public int rewardXP;
    public int rewardGold;
}
