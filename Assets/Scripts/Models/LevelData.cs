using System;
using System.Collections.Generic;
using UnityEngine;

namespace EcoIsland.Models
{
    [Serializable]
    public class LevelData
    {
        public int level_id;
        public string stage_type;        // "MinikCevreci", "DogaMimar", "EkoStratejist"
        public string biome;
        public int[] grid_size;          // [width, height]

        public InitialState initial_state;
        public List<PlaceableCard> placeable_cards;
        public WinConditions win_conditions;
        public VisualLayers visual_layers;

        // Stage 1 specific
        public List<TrashItemData> trash_items;

        // Stage 2 specific
        public List<PipeData> pipe_tiles;
        public int wind_turbines;

        [Serializable]
        public class InitialState
        {
            public int co2_level;
            public int budget_remaining;
            public int moves_left;
            public List<int[]> factory_cells;
        }

        [Serializable]
        public class PlaceableCard
        {
            public string id;
            public int cost;
            public int co2_reduction;
            public int[] grid_occupancy;  // [w, h]
            public string type;           // solar, wind, forest, filter
        }

        [Serializable]
        public class WinConditions
        {
            public int target_co2;
            public int required_cards_placed;
            public int max_moves;
        }

        [Serializable]
        public class VisualLayers
        {
            public float pollution_overlay_opacity;
            public string success_transition_color_hex;
        }

        [Serializable]
        public class TrashItemData
        {
            public string type;      // "plastic", "glass", "paper"
            public float x, y;       // normalized or world pos
        }

        [Serializable]
        public class PipeData
        {
            public string shape;     // L, I, T
            public int rotation;
            public int[] position;   // [x,y]
        }
    }
}