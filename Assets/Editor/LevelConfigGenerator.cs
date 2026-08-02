using UnityEngine;
using UnityEditor;
using EcoIsland.Data;

namespace EcoIsland.Editor
{
    /// <summary>
    /// Editor utility to auto-generate the three key LevelConfig assets.
    /// Tools > EcoIsland > Generate Sample LevelConfigs
    /// </summary>
    public class LevelConfigGenerator
    {
        [MenuItem("Tools/EcoIsland/Generate Sample LevelConfigs")]
        public static void GenerateSampleConfigs()
        {
            // LEVEL 1 - Stage 1
            LevelConfig level1 = ScriptableObject.CreateInstance<LevelConfig>();
            level1.levelId = 1;
            level1.stage = StageType.MinikCevreci;
            level1.biomeName = "Kirli Kumsal";
            level1.gridWidth = 1;
            level1.gridHeight = 1;
            level1.winCondition = WinCondition.TrashCollected;
            level1.requiredTrashCount = 3;
            level1.backgroundColor = new Color(0.65f, 0.65f, 0.65f);
            level1.successColor = new Color(0.66f, 0.9f, 0.81f);

            AssetDatabase.CreateAsset(level1, "Assets/Resources/LevelConfigs/LevelConfig_01.asset");

            // LEVEL 26 - Stage 2
            LevelConfig level26 = ScriptableObject.CreateInstance<LevelConfig>();
            level26.levelId = 26;
            level26.stage = StageType.DogaMimar;
            level26.biomeName = "Kurak Vadi";
            level26.gridWidth = 4;
            level26.gridHeight = 3;
            level26.winCondition = WinCondition.PipeCompleteAndRotate;
            level26.maxMoves = 12;
            level26.requiredPipeConnections = 4;
            level26.requiredWindAlignments = 2;
            level26.backgroundColor = new Color(0.95f, 0.85f, 0.6f);
            level26.successColor = new Color(0.4f, 0.75f, 0.55f);

            // Sample pipe tiles
            level26.pipeTiles.Add(new PipeTileConfig { shape = "L", rotation = 0, gridPosition = new Vector2Int(0, 1) });
            level26.pipeTiles.Add(new PipeTileConfig { shape = "I", rotation = 90, gridPosition = new Vector2Int(1, 1) });
            level26.pipeTiles.Add(new PipeTileConfig { shape = "T", rotation = 180, gridPosition = new Vector2Int(2, 1) });
            level26.pipeTiles.Add(new PipeTileConfig { shape = "L", rotation = 270, gridPosition = new Vector2Int(3, 1) });

            AssetDatabase.CreateAsset(level26, "Assets/Resources/LevelConfigs/LevelConfig_26.asset");

            // LEVEL 71 - Stage 3
            LevelConfig level71 = ScriptableObject.CreateInstance<LevelConfig>();
            level71.levelId = 71;
            level71.stage = StageType.EkoStratejist;
            level71.biomeName = "Karbon Kıyısı";
            level71.gridWidth = 5;
            level71.gridHeight = 5;
            level71.winCondition = WinCondition.CO2Zero;
            level71.maxMoves = 12;
            level71.targetCO2 = 0;
            level71.budgetEcoCoins = 150;

            // Cards
            level71.availableCards.Add(new GridCardData
            {
                id = "solar",
                cost = 30,
                co2Reduction = 10,
                gridOccupancy = new Vector2Int(2, 2),
                displayName = "Güneş Paneli",
                colorHint = new Color(1f, 0.85f, 0.2f)
            });
            level71.availableCards.Add(new GridCardData
            {
                id = "wind",
                cost = 40,
                co2Reduction = 15,
                gridOccupancy = new Vector2Int(1, 3),
                displayName = "Rüzgar Gülü",
                colorHint = new Color(0.4f, 0.75f, 0.95f)
            });
            level71.availableCards.Add(new GridCardData
            {
                id = "filter",
                cost = 50,
                co2Reduction = 20,
                gridOccupancy = new Vector2Int(1, 2),
                displayName = "Filtre Tesisi",
                colorHint = new Color(0.6f, 0.4f, 0.9f)
            });
            level71.availableCards.Add(new GridCardData
            {
                id = "forest",
                cost = 20,
                co2Reduction = 5,
                gridOccupancy = new Vector2Int(1, 1),
                displayName = "Orman",
                colorHint = new Color(0.3f, 0.75f, 0.35f)
            });

            level71.backgroundColor = new Color(0.5f, 0.5f, 0.55f);
            level71.successColor = new Color(0.4f, 0.85f, 0.5f);

            AssetDatabase.CreateAsset(level71, "Assets/Resources/LevelConfigs/LevelConfig_71.asset");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[EcoIsland Editor] Sample LevelConfig assets generated successfully under Resources/LevelConfigs/");
            EditorUtility.DisplayDialog("EcoIsland", "3 LevelConfig assets created:\n- LevelConfig_01\n- LevelConfig_26\n- LevelConfig_71", "OK");
        }

        [MenuItem("Tools/EcoIsland/Open Project Folder")]
        public static void OpenProjectFolder()
        {
            EditorUtility.RevealInFinder(Application.dataPath);
        }
    }
}