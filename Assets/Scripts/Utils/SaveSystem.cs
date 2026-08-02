using System;
using System.IO;
using UnityEngine;

namespace EcoIsland.Utils
{
    /// <summary>
    /// Simple persistent save system using JSON.
    /// Stores user progress, stars, collection.
    /// </summary>
    public static class SaveSystem
    {
        private const string PROGRESS_FILE = "user_progress.json";
        private const string COLLECTION_FILE = "eko_collection.json";

        [Serializable]
        public class UserProgress
        {
            public int highestLevelUnlocked = 1;
            public int totalStars = 0;
            public System.Collections.Generic.Dictionary<int, int> levelStars = new System.Collections.Generic.Dictionary<int, int>();
            public string lastPlayed = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        }

        [Serializable]
        public class EkoCollection
        {
            public System.Collections.Generic.List<string> unlockedAnimals = new System.Collections.Generic.List<string>();
            public System.Collections.Generic.List<int> unlockedBiomes = new System.Collections.Generic.List<int>();
        }

        public static UserProgress LoadProgress()
        {
            string path = Path.Combine(Application.persistentDataPath, PROGRESS_FILE);
            if (File.Exists(path))
            {
                try
                {
                    string json = File.ReadAllText(path);
                    return JsonUtility.FromJson<UserProgress>(json);
                }
                catch
                {
                    Debug.LogWarning("Save corrupted, creating new.");
                }
            }
            return new UserProgress();
        }

        public static void SaveProgress(UserProgress progress)
        {
            string path = Path.Combine(Application.persistentDataPath, PROGRESS_FILE);
            string json = JsonUtility.ToJson(progress, true);
            File.WriteAllText(path, json);
            Debug.Log("[SaveSystem] Progress saved.");
        }

        public static void RecordLevelCompletion(int levelId, int stars)
        {
            var progress = LoadProgress();
            if (!progress.levelStars.ContainsKey(levelId))
                progress.levelStars[levelId] = stars;
            else
                progress.levelStars[levelId] = Mathf.Max(progress.levelStars[levelId], stars);

            progress.totalStars += stars;
            progress.highestLevelUnlocked = Mathf.Max(progress.highestLevelUnlocked, levelId + 1);

            SaveProgress(progress);
        }

        public static EkoCollection LoadCollection()
        {
            string path = Path.Combine(Application.persistentDataPath, COLLECTION_FILE);
            if (File.Exists(path))
            {
                try { return JsonUtility.FromJson<EkoCollection>(File.ReadAllText(path)); }
                catch { }
            }
            return new EkoCollection();
        }

        public static void UnlockAnimal(string animalId)
        {
            var col = LoadCollection();
            if (!col.unlockedAnimals.Contains(animalId))
            {
                col.unlockedAnimals.Add(animalId);
                string path = Path.Combine(Application.persistentDataPath, COLLECTION_FILE);
                File.WriteAllText(path, JsonUtility.ToJson(col, true));
            }
        }

        public static void UnlockBiome(int biomeIndex)
        {
            var col = LoadCollection();
            if (!col.unlockedBiomes.Contains(biomeIndex))
            {
                col.unlockedBiomes.Add(biomeIndex);
                string path = Path.Combine(Application.persistentDataPath, COLLECTION_FILE);
                File.WriteAllText(path, JsonUtility.ToJson(col, true));
            }
        }
    }
}