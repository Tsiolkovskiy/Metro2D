using UnityEngine;
using Metro.UI;
using Metro.Simple;

/// <summary>
/// Automatically sets up the Metro Map MVP when the scene starts
/// This ensures the game works immediately when you press Play
/// </summary>
public class AutoSetup : MonoBehaviour
{
    [Header("Auto Setup")]
    public bool setupOnStart = true;
    public bool useUnityUI = true; // FORCE Unity UI system for buttons
    
    private void Awake()
    {
        Debug.Log("🚀 AUTO SETUP: Awake() called!");
    }
    
    private void Start()
    {
        Debug.Log("🚀 AUTO SETUP: Start() called!");
        Debug.Log($"setupOnStart = {setupOnStart}");
        
        // DESTROY any existing SimpleMapManager to prevent conflicts
        var simpleManager = FindObjectOfType<Metro.Simple.SimpleMapManager>();
        if (simpleManager != null)
        {
            Debug.Log("🗑️ DESTROYING SimpleMapManager to prevent conflicts!");
            DestroyImmediate(simpleManager.gameObject);
        }
        
        if (setupOnStart)
        {
            Debug.Log("🚀 AUTO SETUP: Setting up Metro Map MVP...");
            SetupGame();
        }
        else
        {
            Debug.LogWarning("⚠️ AUTO SETUP: setupOnStart is false, not running setup");
        }
        
        // Create test objects to verify script is running
        CreateTestCube();
        CreateTestCube2();
        
        Debug.Log("✅ Metro Map MVP setup complete!");
    }
    
    private void CreateTestCube()
    {
        var testCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        testCube.name = "TEST_CUBE_VISIBLE";
        testCube.transform.position = new Vector3(0, 0, 0);
        testCube.transform.localScale = Vector3.one * 2f;
        
        var renderer = testCube.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Color.red;
        }
        
        Debug.Log("🔴 Created RED TEST CUBE at (0,0,0) - you should see this!");
    }
    
    private void CreateTestCube2()
    {
        var testCube = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        testCube.name = "BLUE_SPHERE_TEST";
        testCube.transform.position = new Vector3(-3, 0, 0);
        testCube.transform.localScale = Vector3.one * 1.5f;
        
        var renderer = testCube.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Color.blue;
        }
        
        Debug.Log("🔵 Created BLUE SPHERE at (-3,0,0) from Start()!");
    }
    
    private void SetupGame()
    {
        Debug.Log($"🎮 useUnityUI = {useUnityUI}");
        
        // ALWAYS use Unity UI system for working buttons
        Debug.Log("🎨 FORCING Unity UI system with station panels and buttons");
        SetupUnityUI();
        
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
        // Ensure EventSystem exists for UI interactions
        SetupEventSystem();
        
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
    
    private void SetupEventSystem()
    {
        var eventSystem = FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
        if (eventSystem == null)
        {
            var eventSystemObj = new GameObject("EventSystem");
            eventSystem = eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            
            Debug.Log("✅ Created EventSystem for UI interactions");
        }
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
}