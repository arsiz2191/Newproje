using UnityEngine;
using UnityEngine.UI;
using EcoIsland.Core;

namespace EcoIsland.UI
{
    /// <summary>
    /// Stage 2 (6-9 yaş) - Minimal UI: 3-star system, move counter, energy bar
    /// </summary>
    public class Stage2UI : MonoBehaviour
    {
        [Header("HUD")]
        public GameObject starsContainer;
        public Image[] starImages; // 3 stars
        public Text movesText;
        public Slider energySlider;

        [Header("Visuals")]
        public GameObject pipeCompleteIndicator;
        public GameObject treePlantPrompt;

        private int currentStars = 0;

        void OnEnable()
        {
            EventBus.OnWindTurbineAligned += UpdateEnergy;
            EventBus.OnEnergyBarFull += OnEnergyFull;
            EventBus.OnLevelCompleted += UpdateFinalStars;
            EventBus.OnMovesChanged += UpdateMoves;
        }

        void OnDisable()
        {
            EventBus.OnWindTurbineAligned -= UpdateEnergy;
            EventBus.OnEnergyBarFull -= OnEnergyFull;
            EventBus.OnLevelCompleted -= UpdateFinalStars;
            EventBus.OnMovesChanged -= UpdateMoves;
        }

        void Start()
        {
            if (energySlider) energySlider.value = 0;
            if (pipeCompleteIndicator) pipeCompleteIndicator.SetActive(false);
            if (treePlantPrompt) treePlantPrompt.SetActive(false);
        }

        private void UpdateMoves(int moves)
        {
            if (movesText) movesText.text = $"Hamle: {moves}";
        }

        private void UpdateEnergy(int count)
        {
            if (energySlider)
            {
                float progress = Mathf.Clamp01(count / 3f); // assuming 3 alignments needed
                energySlider.value = Mathf.Lerp(energySlider.value, progress * 100f, 0.3f);
            }
        }

        private void OnEnergyFull()
        {
            if (pipeCompleteIndicator) pipeCompleteIndicator.SetActive(true);
            if (treePlantPrompt) treePlantPrompt.SetActive(true);

            // Auto hide after 2 seconds
            Invoke(nameof(HideTreePrompt), 2.5f);
        }

        private void HideTreePrompt()
        {
            if (treePlantPrompt) treePlantPrompt.SetActive(false);
        }

        private void UpdateFinalStars(int stars)
        {
            currentStars = stars;

            if (starImages != null)
            {
                for (int i = 0; i < starImages.Length; i++)
                {
                    if (starImages[i] != null)
                    {
                        starImages[i].color = (i < stars) ? Color.yellow : Color.gray;
                        if (i < stars) starImages[i].transform.localScale = Vector3.one * 1.2f;
                    }
                }
            }
        }
    }
}