using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using EcoIsland.Core;

namespace EcoIsland.UI
{
    /// <summary>
    /// Stage 3 (10-15 yaş) - Full strategic UI: CO2 meter, Budget, Moves, Card panel
    /// </summary>
    public class Stage3UI : MonoBehaviour
    {
        [Header("Top Status Bar")]
        public Slider co2Slider;
        public Text co2Text;
        public Text budgetText;
        public Text movesText;
        public Image movesWarning;

        [Header("Panels")]
        public GameObject cardSelectionPanel;
        public GameObject winPanel;
        public GameObject failPanel;

        [Header("Grid Visual")]
        public RectTransform gridContainer;
        public GameObject gridCellPrefab; // Optional: used for runtime grid

        private int currentCO2 = 80;
        private int maxCO2 = 80;

        void OnEnable()
        {
            EventBus.OnCO2Changed += UpdateCO2;
            EventBus.OnBudgetChanged += UpdateBudget;
            EventBus.OnMovesChanged += UpdateMoves;
            EventBus.OnLevelCompleted += ShowWinPanel;
            EventBus.OnLevelFailed += ShowFailPanel;
            EventBus.OnCardPlaced += OnCardPlacedFeedback;
        }

        void OnDisable()
        {
            EventBus.OnCO2Changed -= UpdateCO2;
            EventBus.OnBudgetChanged -= UpdateBudget;
            EventBus.OnMovesChanged -= UpdateMoves;
            EventBus.OnLevelCompleted -= ShowWinPanel;
            EventBus.OnLevelFailed -= ShowFailPanel;
            EventBus.OnCardPlaced -= OnCardPlacedFeedback;
        }

        void Start()
        {
            if (co2Slider) 
            {
                co2Slider.minValue = 0;
                co2Slider.maxValue = 100;
            }
            if (winPanel) winPanel.SetActive(false);
            if (failPanel) failPanel.SetActive(false);
            if (movesWarning) movesWarning.gameObject.SetActive(false);
        }

        private void UpdateCO2(int newValue)
        {
            currentCO2 = newValue;

            if (co2Slider)
            {
                float normalized = Mathf.Clamp01((float)newValue / maxCO2);
                co2Slider.value = (1 - normalized) * 100f; // reverse so green = low CO2
            }

            if (co2Text)
            {
                co2Text.text = $"CO₂: {newValue}";
                co2Text.color = newValue <= 20 ? Color.green : newValue <= 50 ? new Color(1f, 0.7f, 0f) : Color.red;
            }

            // Dynamic background hint
            if (newValue <= 0)
            {
                // LevelController will call win
            }
        }

        private void UpdateBudget(int newBudget)
        {
            if (budgetText)
                budgetText.text = $"Eco-Coin: {newBudget}";
        }

        private void UpdateMoves(int moves)
        {
            if (movesText)
            {
                movesText.text = $"Hamle: {moves}";
                movesText.color = moves <= 3 ? Color.red : Color.white;
            }

            if (movesWarning)
                movesWarning.gameObject.SetActive(moves <= 3);
        }

        private void OnCardPlacedFeedback(string cardId, Vector2Int cell)
        {
            // Flash feedback on placed card
            Debug.Log($"[Stage3UI] Card {cardId} placed at {cell}");
            // Could animate grid cell highlight
        }

        private void ShowWinPanel(int stars)
        {
            if (winPanel)
            {
                winPanel.SetActive(true);
                // Populate stars or badge here
            }
        }

        private void ShowFailPanel()
        {
            if (failPanel)
            {
                failPanel.SetActive(true);
            }
        }

        // Called from UI buttons
        public void OnRetryClicked()
        {
            if (winPanel) winPanel.SetActive(false);
            if (failPanel) failPanel.SetActive(false);

            if (levelController != null)
                levelController.RestartLevel();
        }

        public void OnNextLevelClicked()
        {
            if (winPanel) winPanel.SetActive(false);

            if (levelController != null)
                levelController.LoadNextLevel();
        }

        // Optional reference for UI buttons
        public LevelController levelController;
    }
}