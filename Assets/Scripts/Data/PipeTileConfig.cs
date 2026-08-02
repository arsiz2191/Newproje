using UnityEngine;

namespace EcoIsland.Data
{
    [System.Serializable]
    public class PipeTileConfig
    {
        public string shape;             // "L", "I", "T"
        public int rotation;             // 0, 90, 180, 270
        public Vector2Int gridPosition;
        public bool isRotatable = true;
    }
}