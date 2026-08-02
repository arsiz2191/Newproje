using UnityEngine;
using UnityEngine.UI;
using EcoIsland.Core;

namespace EcoIsland.UI
{
    /// <summary>
    /// Stage 1 (3-5 yaş) - Zero text, full screen tactile UI.
    /// Only visual feedback: color transitions, particles, hand icon.
    /// </summary>
    public class Stage1UI : MonoBehaviour
    {
        [Header("Visual Elements (No Text)")]
        public Image background;
        public ParticleSystem confetti;
        public GameObject handIcon;
        public GameObject waterDropIcon;

        [Header("References")]
        public LevelController levelController;

        private bool tutorialShown = false;

        void OnEnable()
        {
            EventBus.OnShowConfetti += PlayConfetti;
            EventBus.OnSoilTouched += ShowWaterDrop;
            EventBus.OnAnimalUnlocked += ShowNewAnimal;
        }

        void OnDisable()
        {
            EventBus.OnShowConfetti -= PlayConfetti;
            EventBus.OnSoilTouched -= ShowWaterDrop;
            EventBus.OnAnimalUnlocked -= ShowNewAnimal;
        }

        void Start()
        {
            if (background != null)
                background.color = new Color(0.65f, 0.65f, 0.65f); // dirty gray

            // Show hand icon only first time
            if (!tutorialShown && handIcon != null)
            {
                handIcon.SetActive(true);
                Invoke(nameof(HideHandIcon), 4f);
                tutorialShown = true;
            }
        }

        private void PlayConfetti()
        {
            if (confetti != null) confetti.Play();

            // Transition background to clean green
            if (background != null)
            {
                StartCoroutine(TransitionBackground());
            }
        }

        private System.Collections.IEnumerator TransitionBackground()
        {
            Color start = background.color;
            Color target = new Color(0.66f, 0.9f, 0.81f);
            float t = 0;

            while (t < 1f)
            {
                t += Time.deltaTime * 0.8f;
                background.color = Color.Lerp(start, target, t);
                yield return null;
            }
        }

        private void ShowWaterDrop(Vector2 pos)
        {
            if (waterDropIcon != null)
            {
                GameObject drop = Instantiate(waterDropIcon, waterDropIcon.transform.parent);
                drop.transform.position = Camera.main.WorldToScreenPoint(pos);
                Destroy(drop, 1.2f);
            }
        }

        private void HideHandIcon()
        {
            if (handIcon != null) handIcon.SetActive(false);
        }

        private void ShowNewAnimal(string animalId)
        {
            // Spawn cute floating animal icon (placeholder)
            Debug.Log($"[Stage1UI] Animal unlocked visual: {animalId}");
            // Could instantiate a small sprite that swims/walks
        }
    }
}