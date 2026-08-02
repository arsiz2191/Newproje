using UnityEngine;

namespace EcoIsland.Data
{
    public enum WinCondition
    {
        TrashCollected,     // Aşama 1
        PipeCompleteAndRotate, // Aşama 2
        CO2Zero,            // Aşama 3
        AllAnimalsUnlocked  // Meta
    }
}