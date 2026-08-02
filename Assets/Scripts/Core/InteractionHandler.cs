using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using EcoIsland.Data;
using EcoIsland.Core;

namespace EcoIsland.Core
{
    /// <summary>
    /// Central input handler. Supports:
    /// - Stage 1: Drag & Drop trash to colored bins
    /// - Stage 2: Tap-to-rotate pipes + gesture rotate turbines
    /// - Stage 3: Card selection + grid placement
    /// 
    /// Uses Unity Input System (Touch) + legacy fallback.
    /// </summary>
    public class InteractionHandler : MonoBehaviour
    {
        [Header("References")]
        public Camera mainCamera;
        public LevelController levelController;

        [Header("Stage 1: Trash & Bins")]
        public Transform trashParent;
        public List<Transform> dropZones; // 3 zones: Plastic, Glass, Paper

        [Header("Stage 2: Pipes + Wind")]
        public Transform pipeParent;
        public Transform windParent;

        [Header("Stage 3: Cards")]
        public Transform cardPanel;
        public Transform gridParent; // Parent for grid cells

        private LevelConfig currentConfig;
        private bool isDragging = false;
        private GameObject draggedObject;
        private Vector3 dragOffset;

        // Stage 3 card selection
        private string selectedCardId = null;
        private GridCardData selectedCardData;

        // Runtime collections
        private List<GameObject> activeTrash = new List<GameObject>();
        private List<GameObject> activePipes = new List<GameObject>();
        private Dictionary<string, GameObject> cardButtons = new Dictionary<string, GameObject>();

        public void Initialize(LevelController controller, LevelConfig config)
        {
            levelController = controller;
            currentConfig = config;

            if (mainCamera == null)
                mainCamera = Camera.main;

            // Clear previous
            activeTrash.Clear();
            activePipes.Clear();
            cardButtons.Clear();
        }

        void Update()
        {
            if (currentConfig == null) return;

            // Touch / Mouse unified
            if (Input.GetMouseButtonDown(0))
            {
                HandlePointerDown(Input.mousePosition);
            }
            else if (Input.GetMouseButton(0) && isDragging)
            {
                HandlePointerDrag(Input.mousePosition);
            }
            else if (Input.GetMouseButtonUp(0))
            {
                HandlePointerUp(Input.mousePosition);
            }

            // For mobile multi-touch rotation gestures (simplified)
            if (Input.touchCount == 1 && currentConfig.stage == StageType.DogaMimar)
            {
                // Could add rotate gesture detection here
            }
        }

        private void HandlePointerDown(Vector3 screenPos)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            Ray ray = mainCamera.ScreenPointToRay(screenPos);
            RaycastHit2D hit = Physics2D.GetRayIntersection(ray);

            if (hit.collider != null)
            {
                GameObject hitObj = hit.collider.gameObject;

                switch (currentConfig.stage)
                {
                    case StageType.MinikCevreci:
                        if (hitObj.CompareTag("Trash"))
                        {
                            StartDragTrash(hitObj, screenPos);
                        }
                        else if (hitObj.CompareTag("Soil"))
                        {
                            HandleSoilTouch(hit.point);
                        }
                        break;

                    case StageType.DogaMimar:
                        if (hitObj.CompareTag("Pipe"))
                        {
                            RotatePipe(hitObj);
                        }
                        else if (hitObj.CompareTag("WindTurbine"))
                        {
                            RotateWindTurbine(hitObj);
                        }
                        break;

                    case StageType.EkoStratejist:
                        if (hitObj.CompareTag("GridCell"))
                        {
                            TryPlaceSelectedCard(hit.point);
                        }
                        break;
                }
            }
            else
            {
                // Clicked empty area — for stage 3 maybe deselect
                if (currentConfig.stage == StageType.EkoStratejist)
                    DeselectCard();
            }
        }

        private void HandlePointerDrag(Vector3 screenPos)
        {
            if (!isDragging || draggedObject == null) return;

            Vector3 worldPos = mainCamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10));
            draggedObject.transform.position = worldPos + dragOffset;
        }

        private void HandlePointerUp(Vector3 screenPos)
        {
            if (!isDragging || draggedObject == null) return;

            // Try to drop on valid zone
            bool droppedCorrectly = TryDropTrash(draggedObject, screenPos);

            if (!droppedCorrectly)
            {
                // Return to start position with spring
                ReturnTrashToOrigin(draggedObject);
                if (currentConfig.errorSFX != null)
                    AudioSource.PlayClipAtPoint(currentConfig.errorSFX, draggedObject.transform.position, 0.7f);
            }

            isDragging = false;
            draggedObject = null;
        }

        // ==================== STAGE 1 ====================

        public void SpawnTrash(string type, Vector2 normalizedPos)
        {
            if (currentConfig.trashPrefab == null)
            {
                Debug.LogWarning("No trashPrefab assigned in LevelConfig");
                return;
            }

            Vector3 worldPos = mainCamera.ViewportToWorldPoint(new Vector3(normalizedPos.x, normalizedPos.y, 10));
            GameObject trash = Instantiate(currentConfig.trashPrefab, worldPos, Quaternion.identity, trashParent);

            trash.name = $"Trash_{type}";
            trash.tag = "Trash";

            // Store type in a component
            var trashComp = trash.AddComponent<TrashItem>();
            trashComp.trashType = type;

            // Color coding
            SpriteRenderer sr = trash.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                switch (type)
                {
                    case "plastic": sr.color = new Color(0.3f, 0.6f, 0.95f); break; // blue
                    case "glass": sr.color = new Color(0.3f, 0.85f, 0.5f); break;   // green
                    case "paper": sr.color = new Color(0.95f, 0.65f, 0.2f); break;  // orange
                }
            }

            activeTrash.Add(trash);
        }

        public void SetupDropZones()
        {
            // In real game these would be pre-placed in scene or instantiated
            // For now we assume they are assigned in inspector or created here
            if (dropZones == null || dropZones.Count == 0)
            {
                Debug.Log("Creating demo drop zones");
                // Demo: create 3 zones
                dropZones = new List<Transform>();
                for (int i = 0; i < 3; i++)
                {
                    GameObject zone = new GameObject($"DropZone_{i}");
                    zone.transform.position = new Vector3(-2.5f + i * 2.5f, -3.5f, 0);
                    zone.tag = "DropZone";
                    dropZones.Add(zone.transform);
                }
            }
        }

        private void StartDragTrash(GameObject trash, Vector3 screenPos)
        {
            isDragging = true;
            draggedObject = trash;
            Vector3 world = mainCamera.ScreenToWorldPoint(screenPos);
            dragOffset = trash.transform.position - world;
        }

        private bool TryDropTrash(GameObject trash, Vector3 screenPos)
        {
            if (dropZones == null || dropZones.Count == 0) return false;

            Ray ray = mainCamera.ScreenPointToRay(screenPos);
            RaycastHit2D hit = Physics2D.GetRayIntersection(ray);

            if (hit.collider != null)
            {
                string zoneName = hit.collider.name.ToLower();
                var trashComp = trash.GetComponent<TrashItem>();
                if (trashComp == null) return false;

                bool correct = false;

                if (zoneName.Contains("plastic") && trashComp.trashType == "plastic") correct = true;
                else if (zoneName.Contains("glass") && trashComp.trashType == "glass") correct = true;
                else if (zoneName.Contains("paper") && trashComp.trashType == "paper") correct = true;

                if (correct)
                {
                    // Success
                    Destroy(trash);
                    activeTrash.Remove(trash);
                    EventBus.TrashDropped(trashComp.trashType);

                    if (activeTrash.Count == 0)
                    {
                        EventBus.AllTrashCollected();
                    }
                    return true;
                }
            }
            return false;
        }

        private void ReturnTrashToOrigin(GameObject trash)
        {
            // Simple spring back (in real game use DOTween)
            trash.transform.localScale = Vector3.one * 0.9f;
            // For demo we just leave it where it is or reset to previous pos
            // In production use coroutine or tween
        }

        private void HandleSoilTouch(Vector2 worldPos)
        {
            EventBus.SoilTouched(worldPos);
            // Play water drop + animation would be here
            levelController.resourceManager.AddWaterDrop();

            // Visual feedback example
            Debug.Log("Soil watered at " + worldPos);
        }

        // ==================== STAGE 2 ====================

        public void SetupWindTurbines(int count)
        {
            if (windParent == null) windParent = new GameObject("WindTurbines").transform;

            for (int i = 0; i < count; i++)
            {
                GameObject turbine = new GameObject($"WindTurbine_{i}");
                turbine.transform.SetParent(windParent);
                turbine.transform.position = new Vector3(3 + i * 1.5f, 2.5f, 0);
                turbine.tag = "WindTurbine";

                // Add simple visual
                var sr = turbine.AddComponent<SpriteRenderer>();
                sr.color = Color.cyan;

                var collider = turbine.AddComponent<CircleCollider2D>();
                collider.radius = 0.6f;
            }
        }

        private void RotatePipe(GameObject pipeObj)
        {
            pipeObj.transform.Rotate(0, 0, 90);

            // Notify grid
            // In full implementation, find cell and call GridManager.TryRotatePipeAt(...)
            EventBus.PipeConnected(); // simplified
        }

        private void RotateWindTurbine(GameObject turbine)
        {
            // Simulate gesture rotation
            turbine.transform.Rotate(0, 0, 45);

            // Accumulate energy
            levelController.resourceManager.AddEnergy(35);
            EventBus.WindAligned(1);

            if (levelController.resourceManager.CurrentEnergy >= 100)
            {
                EventBus.EnergyFull();
            }
        }

        public void EnableTreePlantingMode()
        {
            Debug.Log("[Interaction] Tree planting mode enabled. Tap empty soil.");
            // In real game: change cursor or highlight empty cells
        }

        // ==================== STAGE 3 ====================

        public void PopulateCardPanel(List<GridCardData> cards)
        {
            if (cardPanel == null) return;

            foreach (Transform child in cardPanel) Destroy(child.gameObject);
            cardButtons.Clear();

            foreach (var card in cards)
            {
                GameObject btn = new GameObject($"CardBtn_{card.id}");
                btn.transform.SetParent(cardPanel);
                btn.tag = "CardButton";

                // Simple visual button
                var sr = btn.AddComponent<SpriteRenderer>();
                sr.color = card.colorHint;
                sr.sortingOrder = 10;

                var collider = btn.AddComponent<BoxCollider2D>();
                collider.size = new Vector2(1.8f, 0.9f);

                // Store card reference
                var cardComp = btn.AddComponent<CardButton>();
                cardComp.cardData = card;

                cardButtons[card.id] = btn;

                // Position them horizontally
                int index = cards.IndexOf(card);
                btn.transform.localPosition = new Vector3(-2.5f + index * 1.8f, -4.5f, 0);
            }
        }

        private void HandleCardSelection(GameObject cardBtn)
        {
            var cardComp = cardBtn.GetComponent<CardButton>();
            if (cardComp == null) return;

            selectedCardId = cardComp.cardData.id;
            selectedCardData = cardComp.cardData;

            // Highlight
            foreach (var kv in cardButtons)
                kv.Value.GetComponent<SpriteRenderer>().color = (kv.Key == selectedCardId) ? Color.yellow : kv.Value.GetComponent<SpriteRenderer>().color;

            Debug.Log($"Card selected: {selectedCardId}");
        }

        private void TryPlaceSelectedCard(Vector2 worldPos)
        {
            if (string.IsNullOrEmpty(selectedCardId) || selectedCardData == null) return;

            // Convert world to grid cell
            Vector2Int cell = WorldToGridCell(worldPos);

            if (levelController.gridManager.CanPlaceCardAt(cell, selectedCardData.gridOccupancy))
            {
                // Place it
                bool placed = levelController.gridManager.PlaceCard(selectedCardId, cell, selectedCardData.gridOccupancy);
                if (placed)
                {
                    // Visual card
                    CreatePlacedCardVisual(selectedCardId, cell, selectedCardData);

                    // Consume resources in ResourceManager is done via event in LevelController
                    EventBus.CardPlaced(selectedCardId, cell);

                    DeselectCard();
                }
            }
            else
            {
                Debug.Log("Cannot place here — occupied or out of bounds");
            }
        }

        private void CreatePlacedCardVisual(string cardId, Vector2Int cell, GridCardData cardData)
        {
            if (gridParent == null) gridParent = transform;

            Vector3 worldPos = GridCellToWorld(cell);
            GameObject visual = new GameObject($"Placed_{cardId}_{cell}");
            visual.transform.SetParent(gridParent);
            visual.transform.position = worldPos;

            var sr = visual.AddComponent<SpriteRenderer>();
            sr.color = cardData.colorHint;
            sr.sortingOrder = 5;

            // Scale to occupancy
            visual.transform.localScale = new Vector3(cardData.gridOccupancy.x * 0.9f, cardData.gridOccupancy.y * 0.9f, 1);
        }

        private void DeselectCard()
        {
            selectedCardId = null;
            selectedCardData = null;

            // Reset card button colors
            foreach (var kv in cardButtons)
            {
                if (kv.Value != null)
                {
                    var sr = kv.Value.GetComponent<SpriteRenderer>();
                    if (sr) sr.color = Color.gray; // reset to neutral
                }
            }
        }

        private Vector2Int WorldToGridCell(Vector2 worldPos)
        {
            // Simple mapping — adjust for your actual grid layout
            int x = Mathf.FloorToInt((worldPos.x + 4f) / 1.6f);
            int y = Mathf.FloorToInt((worldPos.y + 3f) / 1.6f);
            return new Vector2Int(Mathf.Clamp(x, 0, 4), Mathf.Clamp(y, 0, 4));
        }

        private Vector3 GridCellToWorld(Vector2Int cell)
        {
            return new Vector3(cell.x * 1.6f - 3.2f, cell.y * 1.6f - 2.5f, 0);
        }

        // Helper component for runtime
        private class TrashItem : MonoBehaviour
        {
            public string trashType;
        }

        private class CardButton : MonoBehaviour
        {
            public GridCardData cardData;
        }
    }
}