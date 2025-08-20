using UnityEngine;
using Metro.Data;
using Metro.SimpleUI;

namespace Metro.Simple
{
    /// <summary>
    /// Simplified station icon that doesn't rely on Unity UI
    /// </summary>
    public class SimpleStationIcon : MonoBehaviour
    {
        [Header("Visual Settings")]
        public float hoverScale = 1.1f;
        public float selectedScale = 1.2f;
        
        private StationData stationData;
        private Color originalColor;
        private Vector3 originalScale;
        private bool isSelected = false;
        private Renderer iconRenderer;
        
        public System.Action<SimpleStationIcon> OnStationClicked;
        public StationData StationData => stationData;

        private void Awake()
        {
            originalScale = transform.localScale;
            SetupRenderer();
        }
        
        private void SetupRenderer()
        {
            iconRenderer = GetComponent<Renderer>();
            if (iconRenderer == null)
            {
                iconRenderer = gameObject.AddComponent<MeshRenderer>();
                var meshFilter = gameObject.AddComponent<MeshFilter>();
                meshFilter.mesh = CreateCircleMesh();
                
                // Use a more compatible shader that should work in most Unity versions
                var shader = Shader.Find("Unlit/Color");
                if (shader == null)
                {
                    shader = Shader.Find("Standard");
                }
                if (shader == null)
                {
                    shader = Shader.Find("Legacy Shaders/Diffuse");
                }
                
                var material = new Material(shader);
                iconRenderer.material = material;
                
                Debug.Log($"Station icon using shader: {shader.name}");
            }
            
            // Make stations larger and more visible
            transform.localScale = Vector3.one * 0.8f;
            originalScale = transform.localScale;
            
            // Add collider for mouse interaction
            var collider = GetComponent<Collider>();
            if (collider == null)
            {
                var sphereCollider = gameObject.AddComponent<SphereCollider>();
                sphereCollider.radius = 0.6f;
            }
        }

        public void Initialize(StationData data)
        {
            stationData = data;
            
            if (stationData != null)
            {
                Color factionColor = DataManager.Instance.GetFactionColor(stationData.factionId);
                Debug.Log($"🎨 Setting {stationData.name} color to {factionColor} (faction: {stationData.factionId})");
                
                if (iconRenderer != null)
                {
                    iconRenderer.material.color = factionColor;
                    originalColor = factionColor;
                    Debug.Log($"✅ Applied color to renderer for {stationData.name}");
                }
                else
                {
                    Debug.LogWarning($"⚠️ No renderer found for {stationData.name}");
                }
                
                gameObject.name = $"Station_{stationData.id}";
            }
        }

        public void SetSelected(bool selected)
        {
            isSelected = selected;
            
            if (selected)
            {
                transform.localScale = originalScale * selectedScale;
                if (iconRenderer != null)
                {
                    iconRenderer.material.color = Color.Lerp(originalColor, Color.white, 0.3f);
                }
            }
            else
            {
                transform.localScale = originalScale;
                if (iconRenderer != null)
                {
                    iconRenderer.material.color = originalColor;
                }
            }
        }
        
        private void OnMouseDown()
        {
            OnStationClicked?.Invoke(this);
        }
        
        private Mesh CreateCircleMesh()
        {
            // Create a simple circle mesh for the station icon
            int segments = 16;
            var mesh = new Mesh();
            var vertices = new Vector3[segments + 1];
            var triangles = new int[segments * 3];
            var uvs = new Vector2[segments + 1];
            
            vertices[0] = Vector3.zero;
            uvs[0] = new Vector2(0.5f, 0.5f);
            
            for (int i = 0; i < segments; i++)
            {
                float angle = i * 2f * Mathf.PI / segments;
                vertices[i + 1] = new Vector3(Mathf.Cos(angle) * 0.5f, Mathf.Sin(angle) * 0.5f, 0);
                uvs[i + 1] = new Vector2(Mathf.Cos(angle) * 0.5f + 0.5f, Mathf.Sin(angle) * 0.5f + 0.5f);
                
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = (i + 1) % segments + 1;
            }
            
            mesh.vertices = vertices;
            mesh.triangles = triangles;
            mesh.uv = uvs;
            mesh.RecalculateNormals();
            
            return mesh;
        }
    }
}