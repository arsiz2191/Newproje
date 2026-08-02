using System;
using System.IO;
using UnityEngine;
using EcoIsland.Models;
using EcoIsland.Data;

namespace EcoIsland.Utils
{
    public static class LevelDataLoader
    {
        private const string LEVELS_PATH = "levels/";

        /// <summary>
        /// Loads JSON level data from StreamingAssets.
        /// </summary>
        public static LevelData LoadLevelJson(int levelId)
        {
            string fileName = $"level_{levelId}.json";
            string fullPath = Path.Combine(Application.streamingAssetsPath, LEVELS_PATH, fileName);

            if (!File.Exists(fullPath))
            {
                Debug.LogWarning($"[LevelDataLoader] JSON not found at {fullPath}. Falling back to default.");
                return CreateDefaultLevelData(levelId);
            }

            try
            {
                string json = File.ReadAllText(fullPath);
                LevelData data = JsonUtility.FromJson<LevelData>(json);
                return data;
            }
            catch (Exception e)
            {
                Debug.LogError($"[LevelDataLoader] Failed to parse {fileName}: {e}");
                return CreateDefaultLevelData(levelId);
            }
        }

        /// <summary>
        /// Loads a LevelConfig ScriptableObject from Resources.
        /// </summary>
        public static LevelConfig LoadLevelConfig(int levelId)
        {
            string path = $"LevelConfigs/LevelConfig_{levelId:D2}";
            LevelConfig config = Resources.Load<LevelConfig>(path);

            if (config == null)
            {
                Debug.LogWarning($"[LevelDataLoader] LevelConfig_{levelId:D2} not found in Resources. Creating runtime default.");
                config = ScriptableObject.CreateInstance<LevelConfig>();
                config.levelId = levelId;
                config.stage = levelId <= 10 ? StageType.MinikCevreci :
                              levelId <= 40 ? StageType.DogaMimar : StageType.EkoStratejist;
            }

            return config;
        }

        private static LevelData CreateDefaultLevelData(int levelId)
        {
            LevelData defaultData = new LevelData
            {
                level_id = levelId,
                stage_type = levelId <= 10 ? "MinikCevreci" : levelId <= 40 ? "DogaMimar" : "EkoStratejist",
                biome = levelId == 1 ? "KirliKumsal" : levelId == 26 ? "KurakVadi" : "KarbonKiyisi",
                grid_size = levelId == 71 ? new[] { 5, 5 } : new[] { 1, 1 }
            };

            if (levelId == 1)
            {
                defaultData.trash_items = new System.Collections.Generic.List<LevelData.TrashItemData>
                {
                    new LevelData.TrashItemData { type = "plastic", x = 0.25f, y = 0.4f },
                    new LevelData.TrashItemData { type = "glass", x = 0.55f, y = 0.35f },
                    new LevelData.TrashItemData { type = "paper", x = 0.75f, y = 0.55f }
                };
            }
            else if (levelId == 71)
            {
                defaultData.initial_state = new LevelData.InitialState
                {
                    co2_level = 80,
                    budget_remaining = 150,
                    moves_left = 12,
                    factory_cells = new System.Collections.Generic.List<int[]> { new[] { 0, 2 }, new[] { 4, 4 } }
                };

                defaultData.placeable_cards = new System.Collections.Generic.List<LevelData.PlaceableCard>
                {
                    new LevelData.PlaceableCard { id = "solar", cost = 30, co2_reduction = 10, grid_occupancy = new[] { 2, 2 }, type = "solar" },
                    new LevelData.PlaceableCard { id = "wind", cost = 40, co2_reduction = 15, grid_occupancy = new[] { 1, 3 }, type = "wind" },
                    new LevelData.PlaceableCard { id = "filter", cost = 50, co2_reduction = 20, grid_occupancy = new[] { 1, 2 }, type = "filter" },
                    new LevelData.PlaceableCard { id = "forest", cost = 20, co2_reduction = 5, grid_occupancy = new[] { 1, 1 }, type = "forest" }
                };

                defaultData.win_conditions = new LevelData.WinConditions { target_co2 = 0, required_cards_placed = 3, max_moves = 12 };
            }

            return defaultData;
        }
    }
}