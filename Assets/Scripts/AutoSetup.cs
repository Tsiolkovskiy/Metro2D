using UnityEngine;
using Metro.UI;

/// <summary>
/// Automatically sets up the Metro Map MVP when the scene starts
/// This ensures the game works immediately when you press Play
/// </summary>
public class AutoSetup : MonoBehaviour
{
    [Header("Auto Setup")]
    public bool setupOnStart = true;
    public bool useUnityUI = true;
    
    private void Start()
    {
        if (setupOnStart)
        {
            Debug.Log("🚀 AUTO SETUP: Setting up Metro Map MVP...");
            SetupGame();
        }
    }
    
    private void SetupGame()
    {
        if (useUnityUI)
        {
            SetupUnityUI();
        }
        else
        {
            SetupSimpleSystem();
        }
        
        // Ensure camera is properly configured
        var camera = Camera.main;
        if (camera != null)
        {
            camera.orthographic = true;
            camera.orthographicSize = 6;
            camera.backgroundColor = new Color(0.1f, 0.1f, 0.2f, 1f);
            
            Debug.Log("✅ Configured camera for 2D view");
        }
        
        Debug.Log("🎮 Metro Map MVP is ready!");
        Debug.Log("📋 Instructions:");
        Debug.Log("   - Click on station icons to select them");
        Debug.Log("   - Station panel will show on the right");
        Debug.Log("   - Press ESC to deselect, Tab to cycle");
        Debug.Log("   - Resources shown in top bar");
        Debug.Log("   - Events shown in bottom feed");
    }
    
    private void SetupUnityUI()
    {
        // Check if we already have a UISetup component
        var uiSetup = FindObjectOfType<UISetup>();
        if (uiSetup == null)
        {
            var uiSetupObj = new GameObject("UISetup");
            uiSetup = uiSetupObj.AddComponent<UISetup>();
            uiSetup.setupOnStart = false; // We'll call it manually
            
            Debug.Log("✅ Created UISetup component");
        }
        
        // Setup the UI
        uiSetup.SetupUI();
        
        Debug.Log("✅ Unity UI system initialized");
    }
    
    private void SetupSimpleSystem()
    {
        // Fallback to simple system if Unity UI is not available
        var existingMapManager = FindObjectOfType<Metro.Simple.SimpleMapManager>();
        if (existingMapManager == null)
        {
            var mapManagerObj = new GameObject("SimpleMapManager");
            var mapManager = mapManagerObj.AddComponent<Metro.Simple.SimpleMapManager>();
            mapManager.mapWidth = 10f;
            mapManager.mapHeight = 8f;
            
            Debug.Log("✅ Created SimpleMapManager (fallback)");
        }
        
        Debug.Log("✅ Simple system initialized (fallback)");
    }
    
    [ContextMenu("Setup Game Now")]
    public void SetupGameFromMenu()
    {
        SetupGame();
    }
    
    [ContextMenu("Run Tests")]
    public void RunTests()
    {
        var testRunner = FindObjectOfType<SimpleTestRunner>();
        if (testRunner != null)
        {
            testRunner.RunAllTestsFromMenu();
        }
        else
        {
            Debug.LogWarning("No SimpleTestRunner found. Setup game first.");
        }
    }
    
    [ContextMenu("Show Status")]
    public void ShowStatus()
    {
        Debug.Log("📊 METRO MAP MVP STATUS");
        Debug.Log("======================");
        
        var mapManager = FindObjectOfType<SimpleMapManager>();
        var testRunner = FindObjectOfType<SimpleTestRunner>();
        var validator = FindObjectOfType<SimpleValidator>();
        var dataManager = Metro.Data.DataManager.Instance;
        
        Debug.Log($"MapManager: {(mapManager != null ? "✅" : "❌")}");
        Debug.Log($"TestRunner: {(testRunner != null ? "✅" : "❌")}");
        Debug.Log($"Validator: {(validator != null ? "✅" : "❌")}");
        Debug.Log($"DataManager: {(dataManager != null ? "✅" : "❌")}");
        
        if (mapManager != null)
        {
            var stations = mapManager.GetAllStations();
            Debug.Log($"Stations Created: {stations.Count}");
            
            if (stations.Count == 0)
            {
                Debug.LogWarning("⚠️ No stations visible! Check JSON data files in Resources/Data/");
            }
        }
        
        if (dataManager != null)
        {
            Debug.Log($"Factions Loaded: {dataManager.Factions.Length}");
            Debug.Log($"Stations Loaded: {dataManager.Stations.Length}");
        }
    }
    
    [ContextMenu("Setup Game Now")]
    public void SetupGameFromMenu()
    {
        SetupGame();
    }
    
    [ContextMenu("Run Tests")]
    public void RunTests()
    {
        var testRunner = FindObjectOfType<SimpleTestRunner>();
        if (testRunner != null)
        {
            testRunner.RunAllTestsFromMenu();
        }
        else
        {
            Debug.LogWarning("No SimpleTestRunner found. Setup game first.");
        }
    }
    
    [ContextMenu("Show Status")]
    public void ShowStatus()
    {
        Debug.Log("📊 METRO MAP MVP STATUS");
        Debug.Log("======================");
        
        var mapManager = FindObjectOfType<SimpleMapManager>();
        var testRunner = FindObjectOfType<SimpleTestRunner>();
        var validator = FindObjectOfType<SimpleValidator>();
        var dataManager = Metro.Data.DataManager.Instance;
        
        Debug.Log($"MapManager: {(mapManager != null ? "✅" : "❌")}");
        Debug.Log($"TestRunner: {(testRunner != null ? "✅" : "❌")}");
        Debug.Log($"Validator: {(validator != null ? "✅" : "❌")}");
        Debug.Log($"DataManager: {(dataManager != null ? "✅" : "❌")}");
        
        if (mapManager != null)
        {
            var stations = mapManager.GetAllStations();
            Debug.Log($"Stations Created: {stations.Count}");
            
            if (stations.Count == 0)
            {
                Debug.LogWarning("⚠️ No stations visible! Check JSON data files in Resources/Data/");
            }
        }
        
        if (dataManager != null)
        {
            Debug.Log($"Factions Loaded: {dataManager.Factions.Length}");
            Debug.Log($"Stations Loaded: {dataManager.Stations.Length}");
        }
    }
}