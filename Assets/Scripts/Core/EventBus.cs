using System;
using UnityEngine;

namespace EcoIsland.Core
{
    /// <summary>
    /// Lightweight event bus for the game (ScriptableObject or static for simplicity).
    /// Events flow between layers: Interaction → Resource → UI → LevelController.
    /// </summary>
    public static class EventBus
    {
        // Stage 1
        public static event Action<string> OnTrashDropped;          // type: plastic/glass/paper
        public static event Action OnAllTrashCollected;
        public static event Action<Vector2> OnSoilTouched;          // for water drops

        // Stage 2
        public static event Action OnPipeConnected;
        public static event Action<int> OnWindTurbineAligned;
        public static event Action OnEnergyBarFull;
        public static event Action OnTreePlanted;

        // Stage 3
        public static event Action<string, Vector2Int> OnCardPlaced; // cardId, cell
        public static event Action<int> OnCO2Changed;
        public static event Action<int> OnBudgetChanged;
        public static event Action<int> OnMovesChanged;

        // General
        public static event Action<int> OnLevelCompleted;           // stars earned
        public static event Action OnLevelFailed;
        public static event Action<string> OnAnimalUnlocked;        // animal id
        public static event Action OnBiomeUnlocked;

        // UI Feedback
        public static event Action<string> OnShowHint;
        public static event Action OnShowConfetti;

        public static void TrashDropped(string type) => OnTrashDropped?.Invoke(type);
        public static void AllTrashCollected() => OnAllTrashCollected?.Invoke();
        public static void SoilTouched(Vector2 pos) => OnSoilTouched?.Invoke(pos);

        public static void PipeConnected() => OnPipeConnected?.Invoke();
        public static void WindAligned(int count) => OnWindTurbineAligned?.Invoke(count);
        public static void EnergyFull() => OnEnergyBarFull?.Invoke();
        public static void TreePlanted() => OnTreePlanted?.Invoke();

        public static void CardPlaced(string id, Vector2Int cell) => OnCardPlaced?.Invoke(id, cell);
        public static void CO2Changed(int newValue) => OnCO2Changed?.Invoke(newValue);
        public static void BudgetChanged(int newValue) => OnBudgetChanged?.Invoke(newValue);
        public static void MovesChanged(int newValue) => OnMovesChanged?.Invoke(newValue);

        public static void LevelCompleted(int stars) => OnLevelCompleted?.Invoke(stars);
        public static void LevelFailed() => OnLevelFailed?.Invoke();
        public static void AnimalUnlocked(string animalId) => OnAnimalUnlocked?.Invoke(animalId);
        public static void BiomeUnlocked() => OnBiomeUnlocked?.Invoke();

        public static void ShowHint(string text) => OnShowHint?.Invoke(text);
        public static void ShowConfetti() => OnShowConfetti?.Invoke();

        // Optional: clear listeners on scene change
        public static void ClearAll()
        {
            OnTrashDropped = null;
            OnAllTrashCollected = null;
            OnSoilTouched = null;
            OnPipeConnected = null;
            OnWindTurbineAligned = null;
            OnEnergyBarFull = null;
            OnTreePlanted = null;
            OnCardPlaced = null;
            OnCO2Changed = null;
            OnBudgetChanged = null;
            OnMovesChanged = null;
            OnLevelCompleted = null;
            OnLevelFailed = null;
            OnAnimalUnlocked = null;
            OnBiomeUnlocked = null;
            OnShowHint = null;
            OnShowConfetti = null;
        }
    }
}