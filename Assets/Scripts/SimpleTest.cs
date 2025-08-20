using UnityEngine;

/// <summary>
/// Simple test script to verify scripts are running
/// </summary>
public class SimpleTest : MonoBehaviour
{
    private void Awake()
    {
        Debug.Log("🟢 SimpleTest: Awake() called!");
    }
    
    private void Start()
    {
        Debug.Log("🟢 SimpleTest: Start() called!");
        
        // Create a big red cube that should be impossible to miss
        var testCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        testCube.name = "BIG_RED_CUBE";
        testCube.transform.position = Vector3.zero;
        testCube.transform.localScale = Vector3.one * 3f;
        
        var renderer = testCube.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = Color.red;
        }
        
        Debug.Log("🔴 Created BIG RED CUBE - if you don't see this, scripts aren't running!");
        
        // Also create a green sphere for good measure
        var testSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        testSphere.name = "GREEN_SPHERE";
        testSphere.transform.position = new Vector3(2, 0, 0);
        testSphere.transform.localScale = Vector3.one * 2f;
        
        var sphereRenderer = testSphere.GetComponent<Renderer>();
        if (sphereRenderer != null)
        {
            sphereRenderer.material.color = Color.green;
        }
        
        Debug.Log("🟢 Created GREEN SPHERE at (2,0,0)");
    }
}
