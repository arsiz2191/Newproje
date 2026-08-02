using UnityEngine;
using System.Collections;
using EcoIsland.Data;
using EcoIsland.Models;
using EcoIsland.Utils;

namespace EcoIsland.Core
{
    /// <summary>
    /// Main orchestrator for a single level.
    /// Loads config + JSON, initializes managers, handles stage-specific flows.
    /// </summary>
    public class LevelController : MonoBehaviour
    {
        [Header("References")]
        public ResourceManager resourceManager;
        public GridManager gridManager;
        public InteractionHandler interactionHandler;

        [Header("Current Level")]
        public int currentLevelId = 1;
        public LevelConfig currentConfig;
        public LevelData currentJsonData;

        [Header("Stage-Specific Visuals (assign in inspector)")]
        public GameObject stage1Root;
        public GameObject stage2Root;
        public GameObject stage3Root;

        private bool levelCompleted = false;

        void Awake()
        {
            if (resourceManager == null)
                resourceManager = GetComponent<ResourceManager>() ?? gameObject.AddComponent<ResourceManager>();
            if (gridManager == null)
                gridManager = GetComponent<GridManager>() ?? gameObject.AddComponent<GridManager>();
            if (interactionHandler == null)
                interactionHandler = GetComponent<InteractionHandler>() ?? gameObject.AddComponent<InteractionHandler>();
        }

        void Start()
        {
            // Auto-start level 1 for demo
            LoadLevel(currentLevelId);
        }

        public void LoadLevel(int levelId)
        {
            currentLevelId = levelId;
            levelCompleted = false;

            // Load both data sources
            currentConfig = LevelDataLoader.LoadLevelConfig(levelId);
            currentJsonData = LevelDataLoader.LoadLevelJson(levelId);

            Debug.Log($"[LevelController] Loading Level {levelId} | Stage: {currentConfig.stage}");

            // Reset managers
            resourceManager.Initialize(currentConfig, currentJsonData);

            // Configure grid
            gridManager.Initialize(currentConfig, currentJsonData);

            // Configure interaction
            interactionHandler.Initialize(this, currentConfig);

            // Activate correct stage visuals
            ActivateStageVisuals(currentConfig.stage);

            // Stage-specific setup
            switch (currentConfig.stage)
            {
                case StageType.MinikCevreci:
                    SetupStage1();
                    break;
                case StageType.DogaMimar:
                    SetupStage2();
                    break;
                case StageType.EkoStratejist:
                    SetupStage3();
                    break;
            }

            // Subscribe to events
            SubscribeToEvents();

            EventBus.ShowHint($"Level {levelId} loaded. Stage: {currentConfig.stage}");
        }

        private void ActivateStageVisuals(StageType stage)
        {
            if (stage1Root) stage1Root.SetActive(stage == StageType.MinikCevreci);
            if (stage2Root) stage2Root.SetActive(stage == StageType.DogaMimar);
            if (stage3Root) stage3Root.SetActive(stage == StageType.EkoStratejist);
        }

        private void SetupStage1()
        {
            // Trash items from JSON or config
            if (currentJsonData.trash_items != null)
            {
                foreach (var trash in currentJsonData.trash_items)
                {
                    interactionHandler.SpawnTrash(trash.type, new Vector2(trash.x, trash.y));
                }
            }
            else
            {
                // Fallback demo trash
                interactionHandler.SpawnTrash("plastic", new Vector2(0.3f, 0.4f));
                interactionHandler.SpawnTrash("glass", new Vector2(0.55f, 0.35f));
                interactionHandler.SpawnTrash("paper", new Vector2(0.72f, 0.5f));
            }

            // Setup drop zones (visual bins)
            interactionHandler.SetupDropZones();
        }

        private void SetupStage2()
        {
            // Pipe tiles
            if (currentJsonData.pipe_tiles != null)
            {
                foreach (var pipe in currentJsonData.pipe_tiles)
                {
                    gridManager.PlacePipeTile(pipe.shape, pipe.rotation, new Vector2Int(pipe.position[0], pipe.position[1]));
                }
            }

            // Wind turbines
            interactionHandler.SetupWindTurbines(currentJsonData.wind_turbines > 0 ? currentJsonData.wind_turbines : 2);
        }

        private void SetupStage3()
        {
            // Grid is already initialized
            gridManager.GenerateGrid();

            // Place factories
            if (currentJsonData.initial_state != null && currentJsonData.initial_state.factory_cells != null)
            {
                foreach (var cell in currentJsonData.initial_state.factory_cells)
                {
                    gridManager.PlaceFactory(new Vector2Int(cell[0], cell[1]));
                }
            }

            // Populate card panel
            interactionHandler.PopulateCardPanel(currentConfig.availableCards.Count > 0 
                ? currentConfig.availableCards 
                : currentJsonData.placeable_cards?.ConvertAll(c => new GridCardData 
                { 
                    id = c.id, 
                    cost = c.cost, 
                    co2Reduction = c.co2_reduction, 
                    gridOccupancy = new Vector2Int(c.grid_occupancy[0], c.grid_occupancy[1]) 
                }) ?? new System.Collections.Generic.List<GridCardData>());
        }

        private void SubscribeToEvents()
        {
            EventBus.ClearAll(); // safety

            EventBus.OnLevelCompleted += HandleLevelCompleted;
            EventBus.OnLevelFailed += HandleLevelFailed;
            EventBus.OnAnimalUnlocked += HandleAnimalUnlocked;

            if (currentConfig.stage == StageType.MinikCevreci)
            {
                EventBus.OnAllTrashCollected += HandleStage1Complete;
            }
            else if (currentConfig.stage == StageType.DogaMimar)
            {
                EventBus.OnEnergyBarFull += HandleStage2EnergyFull;
            }
            else if (currentConfig.stage == StageType.EkoStratejist)
            {
                EventBus.OnCardPlaced += HandleCardPlaced;
                EventBus.OnCO2Changed += HandleCO2Changed;
            }
        }

        private void Unsubscribe()
        {
            EventBus.OnLevelCompleted -= HandleLevelCompleted;
            EventBus.OnLevelFailed -= HandleLevelFailed;
            EventBus.OnAnimalUnlocked -= HandleAnimalUnlocked;
            EventBus.OnAllTrashCollected -= HandleStage1Complete;
            EventBus.OnEnergyBarFull -= HandleStage2EnergyFull;
            EventBus.OnCardPlaced -= HandleCardPlaced;
            EventBus.OnCO2Changed -= HandleCO2Changed;
        }

        // === Stage handlers ===

        private void HandleStage1Complete()
        {
            Debug.Log("[LevelController] Stage 1 complete: Watering soil");
            // Simulate watering animation
            StartCoroutine(WaterSoilRoutine());
        }

        private IEnumerator WaterSoilRoutine()
        {
            for (int i = 0; i < 3; i++)
            {
                EventBus.SoilTouched(new Vector2(0.5f, 0.5f));
                resourceManager.AddWaterDrop();
                yield return new WaitForSeconds(0.6f);
            }

            // Final success
            resourceManager.CheckWinCondition();
        }

        private void HandleStage2EnergyFull()
        {
            Debug.Log("[LevelController] Energy full - allow tree planting");
            // In real game: enable tree planting mode on grid
            interactionHandler.EnableTreePlantingMode();
        }

        private void HandleCardPlaced(string cardId, Vector2Int cell)
        {
            GridCardData card = currentConfig.availableCards.Find(c => c.id == cardId);
            if (card == null && currentJsonData.placeable_cards != null)
            {
                // fallback from json
                var jsonCard = currentJsonData.placeable_cards.Find(c => c.id == cardId);
                if (jsonCard != null)
                    card = new GridCardData { id = jsonCard.id, cost = jsonCard.cost, co2Reduction = jsonCard.co2_reduction };
            }

            if (card != null && resourceManager.CanAfford(card.cost))
            {
                resourceManager.SpendBudget(card.cost);
                resourceManager.AddCO2Reduction(card.co2Reduction);
                resourceManager.ConsumeMove();

                gridManager.PlaceCard(cardId, cell, card.gridOccupancy);

                // Check win
                resourceManager.CheckWinCondition();
            }
            else
            {
                Debug.LogWarning("Cannot place card - not enough budget or invalid");
                // InteractionHandler should have prevented this
            }
        }

        private void HandleCO2Changed(int newCO2)
        {
            if (newCO2 <= 0 && !levelCompleted)
            {
                levelCompleted = true;
                resourceManager.CheckWinCondition();
            }
        }

        private void HandleLevelCompleted(int stars)
        {
            levelCompleted = true;
            Debug.Log($"[LevelController] LEVEL {currentLevelId} COMPLETE! Stars: {stars}");

            // Unlock animal example
            string animal = currentLevelId == 1 ? "turtle" : currentLevelId == 26 ? "desert_fox" : "whale";
            EventBus.AnimalUnlocked(animal);

            // Example: unlock biome every 10 levels
            if (currentLevelId % 10 == 0)
                EventBus.BiomeUnlocked();

            // TODO: Save progress
            // SaveSystem.SaveLevelProgress(currentLevelId, stars);
        }

        private void HandleLevelFailed()
        {
            Debug.LogWarning($"[LevelController] Level {currentLevelId} FAILED");
            // Show retry panel, etc.
        }

        private void HandleAnimalUnlocked(string animalId)
        {
            Debug.Log($"[LevelController] NEW ANIMAL UNLOCKED: {animalId}");
            // Save to Eko-Koleksiyon
        }

        public void RestartLevel()
        {
            Unsubscribe();
            LoadLevel(currentLevelId);
        }

        public void LoadNextLevel()
        {
            Unsubscribe();
            LoadLevel(currentLevelId + 1);
        }

        void OnDestroy()
        {
            Unsubscribe();
        }
    }
}