using UnityEngine;
using System.Collections.Generic;

namespace EcoIsland.Data
{
    [CreateAssetMenu(fileName = "LevelConfig_", menuName = "EcoIsland/Level Config")]
    public class LevelConfig : ScriptableObject
    {
        [Header("Meta")]
        public int levelId = 1;
        public StageType stage = StageType.MinikCevreci;
        public string biomeName = "Kirli Kumsal";

        [Header("Oyun Alanı")]
        public int gridWidth = 1;
        public int gridHeight = 1;
        public Vector2Int gridCellSize = new Vector2Int(120, 120); // visual size

        [Header("Hedefler")]
        public WinCondition winCondition = WinCondition.TrashCollected;
        public int maxMoves = 0;              // 0 = unlimited (Stage 1)
        public int targetCO2 = 0;             // only Stage 3
        public int budgetEcoCoins = 0;        // only Stage 3

        [Header("Aşama 1: Çöp")]
        public int requiredTrashCount = 3;
        public GameObject trashPrefab;

        [Header("Aşama 2: Boru + Rüzgar")]
        public List<PipeTileConfig> pipeTiles = new List<PipeTileConfig>();
        public int requiredPipeConnections = 4;
        public int requiredWindAlignments = 2;

        [Header("Aşama 3: Kartlar")]
        public List<GridCardData> availableCards = new List<GridCardData>();

        [Header("Görsel & Ses")]
        public Color backgroundColor = new Color(0.6f, 0.6f, 0.6f);
        public Color successColor = new Color(0.66f, 0.9f, 0.81f); // #A8E6CF
        public AudioClip successSFX;
        public AudioClip errorSFX;

        [Header("Ekstra")]
        public int starsRequiredForNextBiome = 10;
    }
}