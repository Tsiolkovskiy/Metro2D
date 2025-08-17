using UnityEngine;

namespace Metro.SimpleUI
{
    /// <summary>
    /// Simple text display that doesn't rely on Unity UI
    /// Uses TextMesh for 3D text display
    /// </summary>
    public class SimpleText : MonoBehaviour
    {
        [Header("Text Settings")]
        public string text = "Sample Text";
        public Color color = Color.white;
        public int fontSize = 12;
        
        private TextMesh textMesh;
        
        private void Start()
        {
            SetupTextMesh();
        }
        
        private void SetupTextMesh()
        {
            textMesh = GetComponent<TextMesh>();
            if (textMesh == null)
            {
                textMesh = gameObject.AddComponent<TextMesh>();
            }
            
            var meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer == null)
            {
                meshRenderer = gameObject.AddComponent<MeshRenderer>();
            }
            
            // Set up the text mesh
            textMesh.text = text;
            textMesh.color = color;
            textMesh.fontSize = fontSize;
            textMesh.anchor = TextAnchor.MiddleCenter;
            
            // Create a simple material for the text
            var material = new Material(Shader.Find("GUI/Text Shader"));
            material.color = color;
            meshRenderer.material = material;
        }
        
        public void SetText(string newText)
        {
            text = newText;
            if (textMesh != null)
            {
                textMesh.text = text;
            }
        }
        
        public void SetColor(Color newColor)
        {
            color = newColor;
            if (textMesh != null)
            {
                textMesh.color = color;
                var meshRenderer = GetComponent<MeshRenderer>();
                if (meshRenderer != null && meshRenderer.material != null)
                {
                    meshRenderer.material.color = color;
                }
            }
        }
    }
}