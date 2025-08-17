using UnityEngine;

namespace Metro.SimpleUI
{
    /// <summary>
    /// Simple button replacement that doesn't rely on Unity UI
    /// </summary>
    public class SimpleButton : MonoBehaviour
    {
        [Header("Visual")]
        public Color normalColor = Color.white;
        public Color hoverColor = Color.gray;
        public Color pressedColor = new Color(0.3f, 0.3f, 0.3f, 1f);
        
        [Header("Settings")]
        public bool interactable = true;
        
        public System.Action onClick;
        
        private Renderer buttonRenderer;
        private bool isHovered = false;
        private bool isPressed = false;
        
        private void Start()
        {
            buttonRenderer = GetComponent<Renderer>();
            if (buttonRenderer == null)
            {
                buttonRenderer = gameObject.AddComponent<MeshRenderer>();
                var meshFilter = gameObject.AddComponent<MeshFilter>();
                // Create a simple quad mesh
                meshFilter.mesh = CreateQuadMesh();
                
                // Create a simple material
                var material = new Material(Shader.Find("Sprites/Default"));
                material.color = normalColor;
                buttonRenderer.material = material;
            }
        }
        
        private void OnMouseEnter()
        {
            if (!interactable) return;
            isHovered = true;
            UpdateVisual();
        }
        
        private void OnMouseExit()
        {
            if (!interactable) return;
            isHovered = false;
            isPressed = false;
            UpdateVisual();
        }
        
        private void OnMouseDown()
        {
            if (!interactable) return;
            isPressed = true;
            UpdateVisual();
        }
        
        private void OnMouseUp()
        {
            if (!interactable) return;
            if (isPressed && isHovered)
            {
                onClick?.Invoke();
            }
            isPressed = false;
            UpdateVisual();
        }
        
        private void UpdateVisual()
        {
            if (buttonRenderer == null) return;
            
            Color targetColor = normalColor;
            if (isPressed)
                targetColor = pressedColor;
            else if (isHovered)
                targetColor = hoverColor;
            
            buttonRenderer.material.color = targetColor;
        }
        
        private Mesh CreateQuadMesh()
        {
            var mesh = new Mesh();
            mesh.vertices = new Vector3[]
            {
                new Vector3(-0.5f, -0.5f, 0),
                new Vector3(0.5f, -0.5f, 0),
                new Vector3(0.5f, 0.5f, 0),
                new Vector3(-0.5f, 0.5f, 0)
            };
            mesh.triangles = new int[] { 0, 1, 2, 0, 2, 3 };
            mesh.uv = new Vector2[]
            {
                new Vector2(0, 0),
                new Vector2(1, 0),
                new Vector2(1, 1),
                new Vector2(0, 1)
            };
            mesh.RecalculateNormals();
            return mesh;
        }
    }
}