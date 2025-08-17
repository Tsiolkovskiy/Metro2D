using UnityEngine;

namespace Metro.Data
{
    public class DataLoadTest : MonoBehaviour
    {
        [ContextMenu("Test Data Loading")]
        public void TestDataLoading()
        {
            var dataManager = DataManager.Instance;
            
            Debug.Log("=== Testing Data Loading ===");
            
            // Test factions
            Debug.Log($"Loaded {dataManager.Factions.Length} factions:");
            foreach (var faction in dataManager.Factions)
            {
                Debug.Log($"- {faction.name} ({faction.id}) - Color: {faction.color}");
            }
            
            // Test stations
            Debug.Log($"Loaded {dataManager.Stations.Length} stations:");
            foreach (var station in dataManager.Stations)
            {
                var faction = dataManager.GetFaction(station.factionId);
                string factionName = faction != null ? faction.name : "Unknown";
                Debug.Log($"- {station.name} ({station.id}) - Faction: {factionName} - Defense: {station.defense} - Pos: ({station.x}, {station.y})");
            }
            
            // Test color parsing
            Debug.Log("Testing faction colors:");
            foreach (var faction in dataManager.Factions)
            {
                Color color = dataManager.GetFactionColor(faction.id);
                Debug.Log($"- {faction.name}: {color}");
            }
        }
    }
}