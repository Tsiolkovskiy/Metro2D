using UnityEngine;
using Metro.Simple;

namespace Metro.Simple
{
    /// <summary>
    /// Simple scene setup that creates the basic game structure without UI dependencies
    /// </summary>
    public class SimpleSceneSetup : MonoBehaviour
    {
        [Header("Setup Options")]
        public bool setupOnStart = true;
        public bool createCamera = true;
        public bool createMapManager = true;
        public bool createTestRunner = true;
        
        [Header("Map Settings")]
        public float mapWidth = 10f;
        public float mapHeight = 8f;
        
        private void Start()
        {
            if (setupOnStart)
            {
                SetupScene();
            }
        }
        
        [ContextMenu("Setup Scene")]
        public void SetupScene()
        {
            Debug.Log("Setting up simple scene...");
            
            if (createCamera)
            {
                SetupCamera();
            }
            
            if (createMapManager)
            {
                SetupMapManager();
            }
            
            if (createTestRunner)
            {
                SetupTestRunner();
            }
            
            Debug.Log("Simple scene setup complete!");
        }
        
        private void SetupCamera()
        {
            var existingCamera = FindObjectOfType<Camera>();
            if (existingCamera == null)
            {
                var cameraObj = new GameObject("Main Camera");
                var camera = cameraObj.AddComponent<Camera>();
                camera.tag = "MainCamera";
                camera.transform.position = new Vector3(0, 0, -10);
                camera.orthographic = true;
                camera.orthographicSize = 6;
                camera.backgroundColor = new Color(0.1f, 0.1f, 0.2f, 1f);
                
                Debug.Log("✅ Created main camera");
            }
            else
            {
                Debug.Log("✅ Camera already exists");
            }
        }
        
        private void SetupMapManager()
        {
            var existingMapManager = FindObjectOfType<SimpleMapManager>();
            if (existingMapManager == null)
            {
                var mapManagerObj = new GameObject("MapManager");
                var mapManager = mapManagerObj.AddComponent<SimpleMapManager>();
                mapManager.mapWidth = mapWidth;
                mapManager.mapHeight = mapHeight;
                
                Debug.Log("✅ Created SimpleMapManager");
            }
            else
            {
                Debug.Log("✅ SimpleMapManager already exists");
            }
        }
        
        private void SetupTestRunner()
        {
            var existingTestRunner = FindObjectOfType<SimpleTestRunner>();
            if (existingTestRunner == null)
            {
                var testRunnerObj = new GameObject("TestRunner");
                var testRunner = testRunnerObj.AddComponent<SimpleTestRunner>();
                testRunner.runTestsOnStart = false; // Don't auto-run, let user decide
                
                Debug.Log("✅ Created SimpleTestRunner");
            }
            else
            {
                Debug.Log("✅ SimpleTestRunner already exists");
            }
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
                Debug.LogWarning("No SimpleTestRunner found. Run Setup Scene first.");
            }
        }
        
        [ContextMenu("Clear Scene")]
        public void ClearScene()
        {
            var mapManager = FindObjectOfType<SimpleMapManager>();
            if (mapManager != null)
            {
                DestroyImmediate(mapManager.gameObject);
                Debug.Log("Removed MapManager");
            }
            
            var testRunner = FindObjectOfType<SimpleTestRunner>();
            if (testRunner != null)
            {
                DestroyImmediate(testRunner.gameObject);
                Debug.Log("Removed TestRunner");
            }
            
            Debug.Log("Scene cleared");
        }
    }
}