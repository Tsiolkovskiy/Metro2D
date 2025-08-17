using System;
using System.Collections.Generic;
using UnityEngine;

namespace Metro.Data
{
    [Serializable]
    public class StationData
    {
        public string id;
        public string name;
        public string factionId;
        public float x;
        public float y;
        public int defense;
        public Dictionary<string, int> produces = new Dictionary<string, int>();
        
        public Vector2 GetNormalizedPosition()
        {
            // Clamp coordinates to valid range and log warnings if needed
            float clampedX = Mathf.Clamp01(x);
            float clampedY = Mathf.Clamp01(y);
            
            if (x != clampedX)
            {
                Debug.LogWarning($"Station {name ?? id ?? "Unknown"} X coordinate {x} clamped to {clampedX}");
            }
            
            if (y != clampedY)
            {
                Debug.LogWarning($"Station {name ?? id ?? "Unknown"} Y coordinate {y} clamped to {clampedY}");
            }
            
            return new Vector2(clampedX, clampedY);
        }
        
        public int GetValidDefense()
        {
            int clampedDefense = Mathf.Clamp(defense, 0, 100);
            
            if (defense != clampedDefense)
            {
                Debug.LogWarning($"Station {name ?? id ?? "Unknown"} defense {defense} clamped to {clampedDefense}");
            }
            
            return clampedDefense;
        }
    }

    [Serializable]
    public class StationList
    {
        public StationData[] stations;
    }
}