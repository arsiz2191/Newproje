using UnityEngine;

namespace EcoIsland.Data
{
    [System.Serializable]
    public class GridCardData
    {
        public string id;                // "solar", "wind", "forest", "filter"
        public int cost;
        public int co2Reduction;
        public Vector2Int gridOccupancy; // e.g. (2,2), (1,3)
        public string displayName;       // Localized if needed
        public Color colorHint = Color.green;
    }
}