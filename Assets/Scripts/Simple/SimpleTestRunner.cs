using UnityEngine;
using System.Collections;
using Metro.Data;
using Metro.Simple;

namespace Metro.Simple
{
    /// <summary>
    /// Simple test runner that works without Unity UI
    /// Tests the basic functionality of the simplified system
    /// </summary>
    public class SimpleTestRunner : MonoBehaviour
    {
        [Header("Test Settings")]
        public bool runTestsOnStart = true;
        public bool logDetailedResults = true;
        
        private int totalTests = 0;
        private int passedTests = 0;
        private int failedTests = 0;
        
        private void Start()
        {
            if (runTestsOnStart)
            {
                StartCoroutine(RunAllTests());
            }
        }
        
        [ContextMenu("Run All Tests")]
        public void RunAllTestsFromMenu()
        {
            StartCoroutine(RunAllTests());
        }
        
        public IEnumerator RunAllTests()
        {
            Debug.Log("=== STARTING SIMPLE TEST SUITE ===");
            
            totalTests = 0;
            passedTests = 0;
            failedTests = 0;
            
            var startTime = Time.realtimeSinceStartup;
            
            // Test data loading
            TestDataLoading();
            yield return new WaitForSeconds(0.1f);
            
            // Test station creation
            TestStationCreation();
            yield return new WaitForSeconds(0.1f);
            
            // Test station interaction
            yield return StartCoroutine(TestStationInteraction());
            
            // Test faction colors
            TestFactionColors();
            yield return new WaitForSeconds(0.1f);
            
            var endTime = Time.realtimeSinceStartup;
            var totalTime = endTime - startTime;
            
            Debug.Log($"\n=== SIMPLE TEST SUITE COMPLETED ===");
            Debug.Log($"Total Tests: {totalTests}");
            Debug.Log($"Passed: {passedTests}");
            Debug.Log($"Failed: {failedTests}");
            Debug.Log($"Success Rate: {(passedTests * 100f / totalTests):F1}%");
            Debug.Log($"Total execution time: {totalTime:F2} seconds");
        }
        
        private void TestDataLoading()
        {
            Debug.Log("\n--- Testing Data Loading ---");
            
            var dataManager = DataManager.Instance;
            bool dataManagerExists = dataManager != null;
            LogTestResult("Data Manager", "Instance exists", dataManagerExists);
            
            if (dataManagerExists)
            {
                var factions = dataManager.Factions;
                var stations = dataManager.Stations;
                
                bool factionsLoaded = factions != null && factions.Length > 0;
                bool stationsLoaded = stations != null && stations.Length > 0;
                
                LogTestResult("Factions", $"Loaded {factions?.Length ?? 0} factions", factionsLoaded);
                LogTestResult("Stations", $"Loaded {stations?.Length ?? 0} stations", stationsLoaded);
            }
        }
        
        private void TestStationCreation()
        {
            Debug.Log("\n--- Testing Station Creation ---");
            
            var mapManager = FindObjectOfType<SimpleMapManager>();
            bool mapManagerExists = mapManager != null;
            LogTestResult("Map Manager", "Component exists", mapManagerExists);
            
            if (mapManagerExists)
            {
                var stations = mapManager.GetAllStations();
                bool stationsCreated = stations.Count > 0;
                LogTestResult("Station Icons", $"Created {stations.Count} station icons", stationsCreated);
                
                if (stationsCreated)
                {
                    int validStations = 0;
                    foreach (var station in stations)
                    {
                        if (station.StationData != null && !string.IsNullOrEmpty(station.StationData.name))
                        {
                            validStations++;
                        }
                    }
                    
                    bool allStationsValid = validStations == stations.Count;
                    LogTestResult("Station Data", $"{validStations}/{stations.Count} stations have valid data", allStationsValid);
                }
            }
        }
        
        private IEnumerator TestStationInteraction()
        {
            Debug.Log("\n--- Testing Station Interaction ---");
            
            var mapManager = FindObjectOfType<SimpleMapManager>();
            if (mapManager == null)
            {
                LogTestResult("Station Interaction", "MapManager not found", false);
                yield break;
            }
            
            var stations = mapManager.GetAllStations();
            if (stations.Count == 0)
            {
                LogTestResult("Station Interaction", "No stations found", false);
                yield break;
            }
            
            // Test station selection
            var firstStation = stations[0];
            var initialSelected = mapManager.GetSelectedStation();
            
            // Simulate click
            firstStation.OnStationClicked?.Invoke(firstStation);
            yield return new WaitForSeconds(0.1f);
            
            var newSelected = mapManager.GetSelectedStation();
            bool stationSelected = newSelected == firstStation;
            LogTestResult("Station Selection", "Station can be selected", stationSelected);
            
            // Test deselection
            if (stationSelected)
            {
                firstStation.OnStationClicked?.Invoke(firstStation); // Click again to deselect
                yield return new WaitForSeconds(0.1f);
                
                var afterDeselect = mapManager.GetSelectedStation();
                bool stationDeselected = afterDeselect == null;
                LogTestResult("Station Deselection", "Station can be deselected", stationDeselected);
            }
        }
        
        private void TestFactionColors()
        {
            Debug.Log("\n--- Testing Faction Colors ---");
            
            var dataManager = DataManager.Instance;
            if (dataManager == null)
            {
                LogTestResult("Faction Colors", "DataManager not found", false);
                return;
            }
            
            var factions = dataManager.Factions;
            int validColors = 0;
            
            foreach (var faction in factions)
            {
                Color color = faction.GetColor();
                if (color.a > 0 && (color.r > 0 || color.g > 0 || color.b > 0))
                {
                    validColors++;
                }
            }
            
            bool allColorsValid = validColors == factions.Length;
            LogTestResult("Faction Colors", $"{validColors}/{factions.Length} factions have valid colors", allColorsValid);
            
            // Test station colors
            var mapManager = FindObjectOfType<SimpleMapManager>();
            if (mapManager != null)
            {
                var stations = mapManager.GetAllStations();
                int stationsWithColors = 0;
                
                foreach (var station in stations)
                {
                    var renderer = station.GetComponent<Renderer>();
                    if (renderer != null && renderer.material != null)
                    {
                        Color stationColor = renderer.material.color;
                        if (stationColor.a > 0)
                        {
                            stationsWithColors++;
                        }
                    }
                }
                
                bool allStationsColored = stationsWithColors == stations.Count;
                LogTestResult("Station Colors", $"{stationsWithColors}/{stations.Count} stations have colors", allStationsColored);
            }
        }
        
        private void LogTestResult(string category, string testName, bool passed)
        {
            totalTests++;
            if (passed)
            {
                passedTests++;
                if (logDetailedResults)
                    Debug.Log($"✅ {category} - {testName}: PASSED");
            }
            else
            {
                failedTests++;
                Debug.LogError($"❌ {category} - {testName}: FAILED");
            }
        }
    }
}