using System;
using UnityEngine;
using EcoIsland.Data;
using EcoIsland.Core;

namespace EcoIsland.Core
{
    /// <summary>
    /// Manages all game resources: CO2, Budget, Moves, Energy, Water.
    /// Also handles win condition evaluation.
    /// </summary>
    public class ResourceManager : MonoBehaviour
    {
        [Header("Current State")]
        public int CurrentCO2 { get; private set; }
        public int CurrentBudget { get; private set; }
        public int MovesLeft { get; private set; }
        public int CurrentEnergy { get; private set; }
        public int WaterDrops { get; private set; }

        [Header("Stage Settings")]
        public int MaxMoves = 0;
        public int TargetCO2 = 0;
        public int StartingBudget = 0;

        private LevelConfig currentLevelConfig;

        public bool IsStage3 => currentLevelConfig != null && currentLevelConfig.stage == StageType.EkoStratejist;

        public void Initialize(LevelConfig config, LevelData jsonData = null)
        {
            currentLevelConfig = config;

            if (jsonData != null && jsonData.initial_state != null)
            {
                CurrentCO2 = jsonData.initial_state.co2_level;
                CurrentBudget = jsonData.initial_state.budget_remaining;
                MovesLeft = jsonData.initial_state.moves_left;
            }
            else
            {
                CurrentCO2 = config.targetCO2 > 0 ? config.targetCO2 : 80;
                CurrentBudget = config.budgetEcoCoins;
                MovesLeft = config.maxMoves > 0 ? config.maxMoves : 999;
            }

            MaxMoves = MovesLeft;
            TargetCO2 = config.targetCO2;
            StartingBudget = CurrentBudget;
            CurrentEnergy = 0;
            WaterDrops = 0;

            // Broadcast initial values
            EventBus.CO2Changed(CurrentCO2);
            EventBus.BudgetChanged(CurrentBudget);
            EventBus.MovesChanged(MovesLeft);
        }

        public bool CanAfford(int cost)
        {
            return CurrentBudget >= cost;
        }

        public void SpendBudget(int amount)
        {
            if (!IsStage3) return;

            CurrentBudget = Mathf.Max(0, CurrentBudget - amount);
            EventBus.BudgetChanged(CurrentBudget);
        }

        public void AddCO2Reduction(int reduction)
        {
            if (!IsStage3) return;

            CurrentCO2 = Mathf.Max(0, CurrentCO2 - reduction);
            EventBus.CO2Changed(CurrentCO2);

            if (CurrentCO2 <= TargetCO2)
            {
                CheckWinCondition();
            }
        }

        public void ConsumeMove()
        {
            if (MovesLeft <= 0) return;

            MovesLeft--;
            EventBus.MovesChanged(MovesLeft);

            if (IsStage3 && MovesLeft <= 0)
            {
                if (CurrentCO2 > 0)
                    EventBus.LevelFailed();
                else
                    CheckWinCondition();
            }
        }

        public void AddEnergy(int amount)
        {
            CurrentEnergy += amount;
            if (CurrentEnergy >= 100)
            {
                CurrentEnergy = 100;
                EventBus.EnergyFull();
            }
        }

        public void AddWaterDrop()
        {
            WaterDrops++;
            if (WaterDrops >= 3 && currentLevelConfig.stage == StageType.MinikCevreci)
            {
                // For stage 1, 3 water drops trigger success
                EventBus.AllTrashCollected(); // reuse as soil complete
            }
        }

        public void CheckWinCondition()
        {
            if (currentLevelConfig == null) return;

            bool won = false;
            int stars = 1;

            switch (currentLevelConfig.winCondition)
            {
                case WinCondition.TrashCollected:
                    won = WaterDrops >= 3; // or external flag
                    stars = 3;
                    break;

                case WinCondition.PipeCompleteAndRotate:
                    // Handled externally via events; this is called manually
                    won = CurrentEnergy >= 100;
                    if (MovesLeft > 0)
                        stars = MovesLeft >= 12 ? 3 : MovesLeft >= 8 ? 2 : 1;
                    else
                        stars = 1;
                    break;

                case WinCondition.CO2Zero:
                    won = CurrentCO2 <= TargetCO2;
                    if (won)
                    {
                        int remainingBudget = CurrentBudget;
                        int remainingMoves = MovesLeft;

                        if (remainingBudget >= 100 && remainingMoves >= 8)
                            stars = 3;
                        else if (remainingBudget >= 50 && remainingMoves >= 4)
                            stars = 2;
                        else
                            stars = 1;
                    }
                    break;
            }

            if (won)
            {
                EventBus.LevelCompleted(stars);
                EventBus.ShowConfetti();
            }
        }

        public void ForceWinForTesting(int stars = 3)
        {
            EventBus.LevelCompleted(stars);
            EventBus.ShowConfetti();
        }
    }
}