using UnityEngine;
using Mirror;
using System.Collections.Generic;
using System;

namespace HappyIsland.Core
{
    [System.Serializable]
    public class Achievement
    {
        public string achievementID;
        public string displayNameKey;
        public string descriptionKey;
        public Sprite icon;
        public bool isUnlocked;
        public int currentProgress;
        public int targetProgress;
        public bool isIncremental;
        public string rewardType; // cosmetic, emote, title
        public string rewardID;
    }

    public class AchievementManager : NetworkBehaviour
    {
        public static AchievementManager Instance { get; private set; }

        [SerializeField] private List<Achievement> achievements = new List<Achievement>();
        
        [SyncVar(hook = nameof(OnPlayerDataChanged))]
        private string playerDataJson = "";

        private Dictionary<string, Achievement> achievementLookup = new Dictionary<string, Achievement>();
        private Dictionary<string, int> playerProgress = new Dictionary<string, int>();

        public event Action<Achievement> OnAchievementUnlocked;

        void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        void Start()
        {
            BuildLookup();
            LoadPlayerData();
        }

        void BuildLookup()
        {
            achievementLookup.Clear();
            foreach (var achievement in achievements)
            {
                if (!achievementLookup.ContainsKey(achievement.achievementID))
                {
                    achievementLookup.Add(achievement.achievementID, achievement);
                }
            }
        }

        void LoadPlayerData()
        {
            // Load from PlayerPrefs or server
            string savedData = PlayerPrefs.GetString("HappyIsland_Achievements", "");
            if (!string.IsNullOrEmpty(savedData))
            {
                DeserializePlayerData(savedData);
            }
        }

        public void UnlockAchievement(string achievementID)
        {
            if (!achievementLookup.TryGetValue(achievementID, out Achievement achievement))
                return;

            if (achievement.isUnlocked) return;

            achievement.isUnlocked = true;
            OnAchievementUnlocked?.Invoke(achievement);
            
            RpcShowAchievement(achievementID);
            SavePlayerData();
        }

        public void AddProgress(string achievementID, int amount = 1)
        {
            if (!achievementLookup.TryGetValue(achievementID, out Achievement achievement))
                return;

            if (achievement.isUnlocked) return;

            if (achievement.isIncremental)
            {
                achievement.currentProgress += amount;
                
                if (achievement.currentProgress >= achievement.targetProgress)
                {
                    UnlockAchievement(achievementID);
                }
                
                SavePlayerData();
            }
        }

        [ClientRpc]
        void RpcShowAchievement(string achievementID)
        {
            if (!achievementLookup.TryGetValue(achievementID, out Achievement achievement))
                return;

            string title = LocalizationManager.Instance?.GetText("achievement_unlocked") 
                ?? "Achievement Unlocked!";
            string achievementName = LocalizationManager.Instance?.GetText(achievement.displayNameKey) 
                ?? achievement.achievementID;

            Debug.Log($"{title}: {achievementName}");
            
            // Show UI notification
            // AchievementUI.Instance?.Show(achievement);
        }

        void SavePlayerData()
        {
            string data = SerializePlayerData();
            PlayerPrefs.SetString("HappyIsland_Achievements", data);
            PlayerPrefs.Save();

            if (isServer)
            {
                playerDataJson = data;
            }
        }

        void OnPlayerDataChanged(string oldValue, string newValue)
        {
            DeserializePlayerData(newValue);
        }

        string SerializePlayerData()
        {
            List<string> parts = new List<string>();
            foreach (var achievement in achievements)
            {
                string status = achievement.isUnlocked ? "1" : "0";
                string progress = achievement.currentProgress.ToString();
                parts.Add($"{achievement.achievementID}:{status}:{progress}");
            }
            return string.Join("|", parts);
        }

        void DeserializePlayerData(string data)
        {
            if (string.IsNullOrEmpty(data)) return;

            string[] parts = data.Split('|');
            foreach (var part in parts)
            {
                string[] values = part.Split(':');
                if (values.Length >= 3 && achievementLookup.TryGetValue(values[0], out Achievement achievement))
                {
                    achievement.isUnlocked = values[1] == "1";
                    int.TryParse(values[2], out achievement.currentProgress);
                }
            }
        }

        // Achievement Check Methods - called from game events
        public void CheckFirstNightSurvived(int dayNumber)
        {
            if (dayNumber >= 2)
            {
                UnlockAchievement("first_night");
            }
        }

        public void CheckCaveExplorer(int cavesVisited)
        {
            AddProgress("cave_explorer", cavesVisited);
        }

        public void CheckRecipesCooked(int recipes)
        {
            AddProgress("master_chef", recipes);
        }

        public void CheckSpeedRun(float gameTime)
        {
            if (gameTime <= 2400f) // 40 minutes
            {
                UnlockAchievement("speed_run");
            }
        }

        public void CheckBuilder(int structuresBuilt)
        {
            AddProgress("builder", structuresBuilt);
        }

        public void CheckItemsShared(int items)
        {
            AddProgress("team_player", items);
        }

        public void CheckRevives(int revives)
        {
            AddProgress("medic", revives);
        }

        public void CheckFullTeam(int playerCount)
        {
            if (playerCount >= 10)
            {
                UnlockAchievement("all_hands");
            }
        }

        public void CheckVeganWin(bool ateMeat)
        {
            if (!ateMeat)
            {
                UnlockAchievement("vegan_run");
            }
        }

        public void CheckPacifistWin(int enemiesKilled)
        {
            if (enemiesKilled == 0)
            {
                UnlockAchievement("pacifist");
            }
        }

        public void CheckNoDeathsWin(int deaths)
        {
            if (deaths == 0)
            {
                UnlockAchievement("no_deaths");
            }
        }

        public void CheckHardcoreWin(Core.Difficulty difficulty)
        {
            if (difficulty == Core.Difficulty.Hard)
            {
                UnlockAchievement("hardcore");
            }
        }

        public List<Achievement> GetAllAchievements()
        {
            return new List<Achievement>(achievements);
        }

        public List<Achievement> GetUnlockedAchievements()
        {
            return achievements.FindAll(a => a.isUnlocked);
        }
    }
}
