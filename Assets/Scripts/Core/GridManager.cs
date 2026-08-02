using System.Collections.Generic;
using UnityEngine;
using EcoIsland.Data;
using EcoIsland.Models;

namespace EcoIsland.Core
{
    /// <summary>
    /// Handles grid state for Stage 2 (pipes) and Stage 3 (cards + factories).
    /// Uses 2D array for logical state. Visuals handled by separate Tilemap / SpriteRenderers.
    /// </summary>
    public class GridManager : MonoBehaviour
    {
        [Header("Grid Settings")]
        public int width = 5;
        public int height = 5;
        public Vector2 cellSize = new Vector2(80, 80);

        private CellState[,] grid;
        private LevelConfig config;

        // Stage 2 Pipe tracking
        private List<Vector2Int> connectedPipePath = new List<Vector2Int>();

        // Stage 3
        private List<Vector2Int> factoryCells = new List<Vector2Int>();
        private Dictionary<Vector2Int, PlacedCard> placedCards = new Dictionary<Vector2Int, PlacedCard>();

        public bool IsInitialized { get; private set; }

        public void Initialize(LevelConfig levelConfig, LevelData jsonData)
        {
            config = levelConfig;

            if (jsonData != null && jsonData.grid_size != null && jsonData.grid_size.Length >= 2)
            {
                width = jsonData.grid_size[0];
                height = jsonData.grid_size[1];
            }
            else
            {
                width = levelConfig.gridWidth > 0 ? levelConfig.gridWidth : 5;
                height = levelConfig.gridHeight > 0 ? levelConfig.gridHeight : 5;
            }

            grid = new CellState[width, height];
            ResetGrid();

            IsInitialized = true;
            Debug.Log($"[GridManager] Grid initialized: {width}x{height} for stage {levelConfig.stage}");
        }

        public void ResetGrid()
        {
            for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                grid[x, y] = new CellState
                {
                    isEmpty = true,
                    isFactory = false,
                    pollution = 0
                };
            }
            placedCards.Clear();
            factoryCells.Clear();
            connectedPipePath.Clear();
        }

        public void GenerateGrid()
        {
            // Called for Stage 3 - visual grid generation happens here or in UI
            Debug.Log($"[GridManager] Generating visual grid {width}x{height}");
            // In real project: instantiate GridCell prefabs
        }

        // === STAGE 2: PIPES ===

        public bool PlacePipeTile(string shape, int rotation, Vector2Int pos)
        {
            if (!IsValidCell(pos)) return false;

            grid[pos.x, pos.y].isEmpty = false;
            grid[pos.x, pos.y].pipeShape = shape;
            grid[pos.x, pos.y].pipeRotation = rotation;

            // Simple connection check
            bool connected = CheckPipeConnectivity(pos);
            if (connected)
            {
                connectedPipePath.Add(pos);
                EventBus.PipeConnected();
            }

            return true;
        }

        private bool CheckPipeConnectivity(Vector2Int pos)
        {
            // Very simplified pipe logic: check adjacent cells
            // In full game: implement real BFS path from source to target
            int connections = 0;

            Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            foreach (var dir in dirs)
            {
                Vector2Int neighbor = pos + dir;
                if (IsValidCell(neighbor) && !grid[neighbor.x, neighbor.y].isEmpty && grid[neighbor.x, neighbor.y].pipeShape != null)
                    connections++;
            }

            return connections >= 1; // at least touching one
        }

        public bool TryRotatePipeAt(Vector2Int pos)
        {
            if (!IsValidCell(pos) || string.IsNullOrEmpty(grid[pos.x, pos.y].pipeShape))
                return false;

            grid[pos.x, pos.y].pipeRotation = (grid[pos.x, pos.y].pipeRotation + 90) % 360;

            // Re-evaluate connectivity
            bool stillConnected = CheckPipeConnectivity(pos);
            return stillConnected;
        }

        // === STAGE 3: CARDS + FACTORIES ===

        public void PlaceFactory(Vector2Int pos)
        {
            if (!IsValidCell(pos)) return;

            grid[pos.x, pos.y].isFactory = true;
            grid[pos.x, pos.y].pollution = 5; // +5 CO2 per move
            factoryCells.Add(pos);

            Debug.Log($"[GridManager] Factory placed at {pos}");
        }

        public bool CanPlaceCardAt(Vector2Int origin, Vector2Int size)
        {
            for (int x = 0; x < size.x; x++)
            {
                for (int y = 0; y < size.y; y++)
                {
                    Vector2Int cell = origin + new Vector2Int(x, y);
                    if (!IsValidCell(cell) || !grid[cell.x, cell.y].isEmpty || grid[cell.x, cell.y].isFactory)
                        return false;
                }
            }
            return true;
        }

        public bool PlaceCard(string cardId, Vector2Int origin, Vector2Int size)
        {
            if (!CanPlaceCardAt(origin, size))
            {
                Debug.LogWarning($"Cannot place {cardId} at {origin}");
                return false;
            }

            for (int x = 0; x < size.x; x++)
            for (int y = 0; y < size.y; y++)
            {
                Vector2Int cell = origin + new Vector2Int(x, y);
                grid[cell.x, cell.y].isEmpty = false;
                grid[cell.x, cell.y].placedCardId = cardId;
            }

            placedCards[origin] = new PlacedCard
            {
                cardId = cardId,
                origin = origin,
                size = size
            };

            EventBus.CardPlaced(cardId, origin);
            return true;
        }

        public void RemoveCardAt(Vector2Int origin)
        {
            if (placedCards.TryGetValue(origin, out var card))
            {
                for (int x = 0; x < card.size.x; x++)
                for (int y = 0; y < card.size.y; y++)
                {
                    Vector2Int cell = origin + new Vector2Int(x, y);
                    if (IsValidCell(cell))
                    {
                        grid[cell.x, cell.y].isEmpty = true;
                        grid[cell.x, cell.y].placedCardId = null;
                    }
                }
                placedCards.Remove(origin);
            }
        }

        // === Utility ===

        public bool IsValidCell(Vector2Int pos)
        {
            return pos.x >= 0 && pos.x < width && pos.y >= 0 && pos.y < height;
        }

        public CellState GetCell(Vector2Int pos)
        {
            if (!IsValidCell(pos)) return null;
            return grid[pos.x, pos.y];
        }

        public List<Vector2Int> GetAllEmptyCells()
        {
            var list = new List<Vector2Int>();
            for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                if (grid[x, y].isEmpty) list.Add(new Vector2Int(x, y));
            return list;
        }

        [System.Serializable]
        public class CellState
        {
            public bool isEmpty = true;
            public bool isFactory = false;
            public int pollution = 0;
            public string pipeShape;
            public int pipeRotation;
            public string placedCardId;
        }

        [System.Serializable]
        public class PlacedCard
        {
            public string cardId;
            public Vector2Int origin;
            public Vector2Int size;
        }
    }
}