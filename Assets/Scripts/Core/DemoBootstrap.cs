using UnityEngine;
using EcoIsland.Core;
using EcoIsland.Data;

namespace EcoIsland
{
    /// <summary>
    /// Quick demo bootstrapper for editor testing.
    /// Attach to an empty GameObject in MainGame scene.
    /// Press keys 1,2,3 to load different levels.
    /// </summary>
    public class DemoBootstrap : MonoBehaviour
    {
        public LevelController levelController;

        [Header("Demo Settings")]
        public int startLevel = 1;

        void Start()
        {
            if (levelController == null)
            {
                levelController = FindObjectOfType<LevelController>();
                if (levelController == null)
                {
                    levelController = new GameObject("LevelController").AddComponent<LevelController>();
                }
            }

            // Auto load starting level
            levelController.LoadLevel(startLevel);

            Debug.Log("=== EKO-ADA DEMO ===");
            Debug.Log("Press 1 = Kirli Kumsal (Stage 1)");
            Debug.Log("Press 2 = Kurak Vadi (Stage 2)");
            Debug.Log("Press 3 = Karbon Kıyısı (Stage 3)");
            Debug.Log("Press R = Restart current level");
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                levelController.LoadLevel(1);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                levelController.LoadLevel(26);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                levelController.LoadLevel(71);
            }
            else if (Input.GetKeyDown(KeyCode.R))
            {
                levelController.RestartLevel();
            }
            else if (Input.GetKeyDown(KeyCode.N))
            {
                levelController.LoadNextLevel();
            }
        }
    }
}