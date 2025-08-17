using System;
using System.Collections.Generic;
using UnityEngine;

namespace Metro.Data
{
    [Serializable]
    public class FactionData
    {
        public string id;
        public string name;
        public string color;
        public Dictionary<string, int> relations = new Dictionary<string, int>();
        
        public Color GetColor()
        {
            // Handle null or empty color strings
            if (string.IsNullOrEmpty(color))
            {
                Debug.LogWarning($"Faction {name ?? id ?? "Unknown"} has null/empty color, using default");
                return new Color(0.7f, 0.7f, 0.7f, 1f); // Neutral gray
            }
            
            // Try to parse the color string
            if (ColorUtility.TryParseHtmlString(color, out Color parsedColor))
            {
                // Ensure alpha is set to 1 for visibility
                parsedColor.a = 1f;
                return parsedColor;
            }
            
            // If parsing fails, log warning and return default
            Debug.LogWarning($"Faction {name ?? id ?? "Unknown"} has invalid color '{color}', using default");
            return new Color(0.7f, 0.7f, 0.7f, 1f); // Neutral gray
        }
    }

    [Serializable]
    public class FactionList
    {
        public FactionData[] factions;
    }
}