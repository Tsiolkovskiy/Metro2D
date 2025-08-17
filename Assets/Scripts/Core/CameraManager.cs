using UnityEngine;

namespace Metro.Core
{
    /// <summary>
    /// Manages camera setup for 2D-only gameplay
    /// Ensures Unity compatibility while maintaining UI focus
    /// Requirements: 5.2, 5.3, 5.4
    /// </summary>
    public class CameraManager : MonoBehaviour
    {
        [Header("Camera Configuration")]
        [SerializeField] private bool createCameraIfMissing = true;
        [SerializeField] private bool enforceUIOnlySettings = true;
        
        [Header("Camera Settings")]
        [SerializeField] private Color backgroundColor = Color.black;
        [SerializeField] private float orthographicSize = 5f;
        [SerializeField] private Vector3 cameraPosition = new Vector3(0, 0, -10);
        
        private Camera managedCamera;
        
        private void Awake()
        {
            SetupCamera();
        }
        
        private void Start()
        {
            ValidateCameraSetup();
        }
        
        /// <summary>
        /// Set up camera for 2D-only UI gameplay
        /// </summary>
        private void SetupCamera()
        {
            // Find or create main camera
            managedCamera = Camera.main;
            
            if (managedCamera == null && createCameraIfMissing)
            {
                CreateDefaultCamera();
            }
            
            if (managedCamera != null && enforceUIOnlySettings)
            {
                ConfigureCameraForUIOnly();
            }
        }
        
        /// <summary>
        /// Create a default camera for Unity compatibility
        /// </summary>
        private void CreateDefaultCamera()
        {
            GameObject cameraObj = new GameObject("Main Camera");
            managedCamera = cameraObj.AddComponent<Camera>();
            managedCamera.tag = "MainCamera";
            
            // Set as child of this manager for organization
            cameraObj.transform.SetParent(transform);
            
            Debug.Log("Created default Main Camera for Unity compatibility");
        }
        
        /// <summary>
        /// Configure camera to not interfere with UI-only gameplay
        /// </summary>
        private void ConfigureCameraForUIOnly()
        {
            if (managedCamera == null) return;
            
            // Configure for 2D UI-only rendering
            managedCamera.clearFlags = CameraClearFlags.SolidColor;
            managedCamera.backgroundColor = backgroundColor;
            managedCamera.cullingMask = 0; // Don't render any 3D objects
            managedCamera.orthographic = true;
            managedCamera.orthographicSize = orthographicSize;
            
            // Set clipping planes
            managedCamera.nearClipPlane = 0.3f;
            managedCamera.farClipPlane = 1000f;
            
            // Position camera away from UI
            managedCamera.transform.position = cameraPosition;
            managedCamera.transform.rotation = Quaternion.identity;
            
            // Ensure camera doesn't interfere with UI
            managedCamera.depth = -100; // Render before UI cameras
            
            Debug.Log("Configured Main Camera for UI-only gameplay");
        }
        
        /// <summary>
        /// Validate camera setup meets requirements
        /// </summary>
        private void ValidateCameraSetup()
        {
            if (managedCamera == null)
            {
                Debug.LogWarning("No Main Camera found - Unity may show warnings");
                return;
            }
            
            bool isValid = true;
            
            // Check culling mask
            if (managedCamera.cullingMask != 0)
            {
                Debug.LogWarning("Main Camera culling mask is not 0 - may render unwanted 3D elements");
                isValid = false;
            }
            
            // Check orthographic mode
            if (!managedCamera.orthographic)
            {
                Debug.LogWarning("Main Camera is not orthographic - recommended for 2D gameplay");
                isValid = false;
            }
            
            // Check clear flags
            if (managedCamera.clearFlags != CameraClearFlags.SolidColor)
            {
                Debug.LogWarning("Main Camera clear flags not set to SolidColor - may cause rendering issues");
                isValid = false;
            }
            
            if (isValid)
            {
                Debug.Log("✅ Camera setup validated for 2D-only gameplay");
            }
        }
        
        /// <summary>
        /// Force camera reconfiguration
        /// </summary>
        [ContextMenu("Reconfigure Camera")]
        public void ReconfigureCamera()
        {
            SetupCamera();
            ValidateCameraSetup();
        }
        
        /// <summary>
        /// Get the managed camera
        /// </summary>
        public Camera GetManagedCamera()
        {
            return managedCamera;
        }
        
        /// <summary>
        /// Check if camera is properly configured for UI-only gameplay
        /// </summary>
        public bool IsCameraConfiguredForUIOnly()
        {
            if (managedCamera == null) return false;
            
            return managedCamera.orthographic &&
                   managedCamera.cullingMask == 0 &&
                   managedCamera.clearFlags == CameraClearFlags.SolidColor;
        }
        
        private void OnValidate()
        {
            // Update camera settings when values change in inspector
            if (Application.isPlaying && managedCamera != null)
            {
                ConfigureCameraForUIOnly();
            }
        }
    }
}