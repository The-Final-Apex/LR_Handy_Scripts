using System.Collections.Generic;
using UnityEngine;

public class AchievementManager : MonoBehaviour
{
    [System.Serializable]
    public class Achievement
    {
        public string id;
        public string title;
        public string description;
        public bool isHidden;
        public bool isUnlocked;
        public Sprite icon;
        
        // Trigger conditions
        public AchievementType type;
        public int requiredValue;
        public int currentValue;
    }

    public enum AchievementType
    {
        StoryProgress,  // Reach certain event
        ChoicesMade,    // Make specific choices
        SecretsFound,   // Find hidden content
        TimePlayed,     // Play for X minutes
        DialogRead      // Read X lines of dialog
    }

    [SerializeField] private List<Achievement> achievements = new List<Achievement>();
    [SerializeField] private GameObject achievementPopupPrefab;
    [SerializeField] private Transform popupParent;
    
    private static AchievementManager instance;
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAchievements();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void LoadAchievements()
    {
        foreach (Achievement ach in achievements)
        {
            ach.isUnlocked = PlayerPrefs.GetInt("ACH_" + ach.id, 0) == 1;
            ach.currentValue = PlayerPrefs.GetInt("ACH_VAL_" + ach.id, 0);
        }
    }
    
    void SaveAchievement(Achievement ach)
    {
        PlayerPrefs.SetInt("ACH_" + ach.id, ach.isUnlocked ? 1 : 0);
        PlayerPrefs.SetInt("ACH_VAL_" + ach.id, ach.currentValue);
        PlayerPrefs.Save();
    }
    
    public void ProgressAchievement(string id, int amount = 1)
    {
        Achievement ach = achievements.Find(a => a.id == id);
        if (ach == null || ach.isUnlocked) return;
        
        ach.currentValue += amount;
        
        if (ach.currentValue >= ach.requiredValue)
        {
            UnlockAchievement(ach);
        }
        
        SaveAchievement(ach);
    }
    
    public void UnlockAchievement(string id)
    {
        Achievement ach = achievements.Find(a => a.id == id);
        if (ach != null && !ach.isUnlocked)
        {
            UnlockAchievement(ach);
        }
    }
    
    private void UnlockAchievement(Achievement ach)
    {
        ach.isUnlocked = true;
        ShowAchievementPopup(ach);
        SaveAchievement(ach);
        
        Debug.Log($"Achievement Unlocked: {ach.title} - {ach.description}");
    }
    
    private void ShowAchievementPopup(Achievement ach)
    {
        if (achievementPopupPrefab == null || popupParent == null) return;
        
        GameObject popup = Instantiate(achievementPopupPrefab, popupParent);
        AchievementPopup popupScript = popup.GetComponent<AchievementPopup>();
        
        if (popupScript != null)
        {
            popupScript.ShowAchievement(ach);
        }
        
        Destroy(popup, 3f); // Auto-destroy after 3 seconds
    }
    
    // Helper methods for common achievements
    public void RecordEventProgress(int eventPos)
    {
        // Example: Unlock when reaching certain events
        if (eventPos == 10) ProgressAchievement("first_major_event");
        if (eventPos == 25) ProgressAchievement("halfway_story");
        if (eventPos == 50) ProgressAchievement("story_complete");
    }
    
    public void RecordChoiceMade(string choiceId)
    {
        // Example: Unlock for specific choices
        if (choiceId == "trust_akane") ProgressAchievement("trust_friend");
        if (choiceId == "investigate_library") ProgressAchievement("curious_mind");
    }
    
    public void RecordSecretFound(string secretId)
    {
        // Example: Hidden secrets
        ProgressAchievement("secret_finder", 1);
    }
    
    // For use in your Scene03Events script
    public static void Unlock(string id) => instance?.UnlockAchievement(id);
    public static void Progress(string id, int amount = 1) => instance?.ProgressAchievement(id, amount);
}
