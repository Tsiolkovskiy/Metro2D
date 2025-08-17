using UnityEngine;
using Metro.Data;
using Metro.Simple;

namespace Metro.Simple
{
    /// <summary>
    /// Simple validation system that works without UI dependencies
    /// Validates the core functionality of the simplified system
    /// </summary>
    public class SimpleValidator : MonoBehaviour
    {
        [Header("Validation Settings")]
        public bool validateOnStart = false;
        public bool logDetailedResults = true;
        
        private int totalValidations = 0;
        private int passedValidations = 0;
        private int failedValidations = 0;
        
        private void Start()
        {
            if (validateOnStart)
            {
                ValidateSystem();
            }
        }
        
        [ContextMenu("Validate System")]
        public void ValidateSystem()
        {
            Debug.Log("=== SIMPLE SYSTEM VALIDATION ===");
            
            totalValidations = 0;
            passedValidations = 0;
            failedValidations = 0;
            
            ValidateDataSystem();
            ValidateMapSystem();
            ValidateStationSystem();
            ValidateInteractionSystem();
            
            Debug.Log($"\n=== VALIDATION SUMMARY ===");
            Debug.Log($"Total Validations: {totalValidations}");
            Debug.Log($"Passed: {passedValidations}");
            Debug.Log($"Failed: {failedValidations}");
            Debug.Log($"Success Rate: {(passedValidations * 100f / totalValidations):F1}%");
            
            if (failedValidations == 0)
            {
                Debug.Log("🎉 ALL VALIDATIONS PASSED - System is working correctly!");
            }
            else
            {
                Debug.LogWarning($"⚠️ {failedValidations} validations failed - check logs above");
            }
        }
        
        private void ValidateDataSystem()
        {
            Debug.Log("\n--- Data System Validation ---");
            
            var dataManager = DataManager.Instance;
            LogValidation("DataManager", "Instance exists", dataManager != null);
            
            if (dataManager != null)
            {
                var factions = dataManager.Factions;
                var stations = dataManager.Stations;
                
                LogValidation("Factions", "Data loaded", factions != null && factions.Length > 0);
                LogValidation("Stations", "Data loaded", stations != null && stations.Length > 0);
                
                if (factions != null && factions.Length > 0)
                {
                    int validFactions = 0;
                    foreach (var faction in factions)
                    {
                        if (!string.IsNullOrEmpty(faction.id) && !string.IsNullOrEmpty(faction.name))
                        {
                            Color color = faction.GetColor();
                            if (color.a > 0)
                            {
                                validFactions++;
                            }
                        }
                    }
                    LogValidation("Faction Data", $"{validFactions}/{factions.Length} factions valid", validFactions == factions.Length);
                }
                
                if (stations != null && stations.Length > 0)
                {
                    int validStations = 0;
                    foreach (var station in stations)
                    {
                        if (!string.IsNullOrEmpty(station.id) && !string.IsNullOrEmpty(station.name))
                        {
                            var pos = station.GetNormalizedPosition();
                            if (pos.x >= 0 && pos.x <= 1 && pos.y >= 0 && pos.y <= 1)
                            {
                                validStations++;
                            }
                        }
                    }
                    LogValidation("Station Data", $"{validStations}/{stations.Length} stations valid", validStations == stations.Length);
                }
            }
        }
        
        private void ValidateMapSystem()
        {
            Debug.Log("\n--- Map System Validation ---");
            
            var mapManager = FindObjectOfType<SimpleMapManager>();
            LogValidation("MapManager", "Component exists", mapManager != null);
            
            if (mapManager != null)
            {
                var stations = mapManager.GetAllStations();
                LogValidation("Station Icons", "Created successfully", stations.Count > 0);
                
                if (stations.Count > 0)
                {
                    int positionedStations = 0;
                    foreach (var station in stations)
                    {
                        var pos = station.transform.position;
                        if (pos.x != 0 || pos.y != 0) // Not at origin
                        {
                            positionedStations++;
                        }
                    }
                    LogValidation("Station Positioning", $"{positionedStations}/{stations.Count} stations positioned", positionedStations > 0);
                }
            }
        }
        
        private void ValidateStationSystem()
        {
            Debug.Log("\n--- Station System Validation ---");
            
            var stationIcons = FindObjectsOfType<SimpleStationIcon>();
            LogValidation("Station Icons", "Found in scene", stationIcons.Length > 0);
            
            if (stationIcons.Length > 0)
            {
                int validIcons = 0;
                int coloredIcons = 0;
                
                foreach (var icon in stationIcons)
                {
                    if (icon.StationData != null)
                    {
                        validIcons++;
                        
                        var renderer = icon.GetComponent<Renderer>();
                        if (renderer != null && renderer.material != null)
                        {
                            Color color = renderer.material.color;
                            if (color.a > 0 && (color.r > 0 || color.g > 0 || color.b > 0))
                            {
                                coloredIcons++;
                            }
                        }
                    }
                }
                
                LogValidation("Station Data", $"{validIcons}/{stationIcons.Length} icons have data", validIcons == stationIcons.Length);
                LogValidation("Station Colors", $"{coloredIcons}/{stationIcons.Length} icons have colors", coloredIcons == stationIcons.Length);
            }
        }
        
        private void ValidateInteractionSystem()
        {
            Debug.Log("\n--- Interaction System Validation ---");
            
            var mapManager = FindObjectOfType<SimpleMapManager>();
            if (mapManager == null)
            {
                LogValidation("Interaction System", "MapManager required", false);
                return;
            }
            
            var stations = mapManager.GetAllStations();
            if (stations.Count == 0)
            {
                LogValidation("Interaction System", "Stations required", false);
                return;
            }
            
            // Test selection capability
            var firstStation = stations[0];
            var initialSelected = mapManager.GetSelectedStation();
            
            // Simulate selection
            firstStation.OnStationClicked?.Invoke(firstStation);
            var newSelected = mapManager.GetSelectedStation();
            
            bool selectionWorks = newSelected == firstStation;
            LogValidation("Station Selection", "Can select stations", selectionWorks);
            
            if (selectionWorks)
            {
                // Test deselection
                firstStation.OnStationClicked?.Invoke(firstStation);
                var afterDeselect = mapManager.GetSelectedStation();
                bool deselectionWorks = afterDeselect == null;
                LogValidation("Station Deselection", "Can deselect stations", deselectionWorks);
            }
            
            // Test that stations have click handlers
            int stationsWithHandlers = 0;
            foreach (var station in stations)
            {
                if (station.OnStationClicked != null)
                {
                    stationsWithHandlers++;
                }
            }
            LogValidation("Click Handlers", $"{stationsWithHandlers}/{stations.Count} stations have handlers", stationsWithHandlers == stations.Count);
        }
        
        private void LogValidation(string category, string description, bool passed)
        {
            totalValidations++;
            if (passed)
            {
                passedValidations++;
                if (logDetailedResults)
                    Debug.Log($"✅ {category}: {description} - PASSED");
            }
            else
            {
                failedValidations++;
                Debug.LogError($"❌ {category}: {description} - FAILED");
            }
        }
        
        [ContextMenu("Quick Health Check")]
        public void QuickHealthCheck()
        {
            Debug.Log("=== QUICK HEALTH CHECK ===");
            
            var dataManager = DataManager.Instance;
            var mapManager = FindObjectOfType<SimpleMapManager>();
            var stationIcons = FindObjectsOfType<SimpleStationIcon>();
            
            Debug.Log($"DataManager: {(dataManager != null ? "✅" : "❌")}");
            Debug.Log($"MapManager: {(mapManager != null ? "✅" : "❌")}");
            Debug.Log($"Station Icons: {stationIcons.Length} found");
            
            if (dataManager != null)
            {
                Debug.Log($"Factions: {dataManager.Factions.Length}");
                Debug.Log($"Stations: {dataManager.Stations.Length}");
            }
            
            if (mapManager != null)
            {
                var stations = mapManager.GetAllStations();
                Debug.Log($"Created Stations: {stations.Count}");
                Debug.Log($"Selected Station: {(mapManager.GetSelectedStation()?.StationData?.name ?? "None")}");
            }
        }
    }
}