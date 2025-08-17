using UnityEngine;
using Metro.UI;
using Metro.Data;

namespace Metro.Tests
{
    /// <summary>
    /// Simple test script to verify Unity UI functionality
    /// </summary>
    public class UITest : MonoBehaviour
    {
        [Header("Test Options")]
        public bool runTestsOnStart = false;
        
        private void Start()
        {
            if (runTestsOnStart)
            {
                RunUITests();
            }
        }
        
        [ContextMenu("Run UI Tests")]
        public void RunUITests()
        {
            Debug.Log("🧪 Running Unity UI Tests...");
            
            TestDataLoading();
            TestUIComponents();
            TestStationCreation();
            
            Debug.Log("✅ Unity UI Tests completed!");
        }
        
        private void TestDataLoading()
        {
            Debug.Log("🧪 Testing data loading...");
            
            var dataManager = DataManager.Instance;
            
            if (dataManager.Factions.Length > 0)
            {
                Debug.Log($"✅ Loaded {dataManager.Factions.Length} factions");
                
                foreach (var faction in dataManager.Factions)
                {
                    var color = faction.GetColor();
                    Debug.Log($"  - {faction.name}: {color}");
                }
            }
            else
            {
                Debug.LogError("❌ No factions loaded!");
            }
            
            if (dataManager.Stations.Length > 0)
            {
                Debug.Log($"✅ Loaded {dataManager.Stations.Length} stations");
                
                foreach (var station in dataManager.Stations)
                {
                    var pos = station.GetNormalizedPosition();
                    Debug.Log($"  - {station.name}: {pos} (faction: {station.factionId})");
                }
            }
            else
            {
                Debug.LogError("❌ No stations loaded!");
            }
        }
        
        private void TestUIComponents()
        {
            Debug.Log("🧪 Testing UI components...");
            
            var canvas = FindObjectOfType<Canvas>();
            if (canvas != null)
            {
                Debug.Log($"✅ Found Canvas: {canvas.renderMode}");
            }
            else
            {
                Debug.LogWarning("⚠️ No Canvas found");
            }
            
            var mapManager = FindObjectOfType<MapManager>();
            if (mapManager != null)
            {
                Debug.Log("✅ Found MapManager");
            }
            else
            {
                Debug.LogWarning("⚠️ No MapManager found");
            }
            
            var topBar = FindObjectOfType<TopBar>();
            if (topBar != null)
            {
                Debug.Log($"✅ Found TopBar - Ammo: {topBar.Ammo}, Food: {topBar.Food}");
            }
            else
            {
                Debug.LogWarning("⚠️ No TopBar found");
            }
            
            var stationPanel = FindObjectOfType<StationPanel>();
            if (stationPanel != null)
            {
                Debug.Log("✅ Found StationPanel");
            }
            else
            {
                Debug.LogWarning("⚠️ No StationPanel found");
            }
            
            var eventFeed = FindObjectOfType<EventFeed>();
            if (eventFeed != null)
            {
                Debug.Log("✅ Found EventFeed");
                eventFeed.AddEvent("UI Test completed successfully!");
            }
            else
            {
                Debug.LogWarning("⚠️ No EventFeed found");
            }
        }
        
        private void TestStationCreation()
        {
            Debug.Log("🧪 Testing station creation...");
            
            var stationIcons = FindObjectsOfType<StationIcon>();
            
            if (stationIcons.Length > 0)
            {
                Debug.Log($"✅ Found {stationIcons.Length} station icons");
                
                foreach (var icon in stationIcons)
                {
                    if (icon.StationData != null)
                    {
                        Debug.Log($"  - {icon.StationData.name}: Position {icon.transform.position}");
                    }
                }
            }
            else
            {
                Debug.LogWarning("⚠️ No station icons found");
            }
        }
        
        [ContextMenu("Test Station Selection")]
        public void TestStationSelection()
        {
            var stationIcons = FindObjectsOfType<StationIcon>();
            if (stationIcons.Length > 0)
            {
                var mapManager = FindObjectOfType<MapManager>();
                if (mapManager != null)
                {
                    Debug.Log($"🧪 Testing station selection with {stationIcons[0].StationData.name}");
                    mapManager.OnStationClicked(stationIcons[0]);
                }
            }
        }
    }
}