using UnityEngine;
using UnityEngine.UI;
using Metro.Data;

namespace Metro.UI
{
    /// <summary>
    /// UI component for individual station icons on the map
    /// Handles visual representation and click interactions
    /// </summary>
    public class StationIcon : MonoBehaviour
    {
        [Header("Visual Settings")]
        public float selectedScale = 1.2f;
        public Color selectedTint = Color.white;
        
        private StationData stationData;
        private MapManager mapManager;
        private Button button;
        private Image image;
        private Color originalColor;
        private Vector3 originalScale;
        private bool isSelected = false;
        
        public StationData StationData => stationData;
        
        private void Awake()
        {
            button = GetComponent<Button>();
            image = GetComponent<Image>();
            originalScale = transform.localScale;
            
            if (button != null)
            {
                button.onClick.AddListener(OnButtonClicked);
            }
        }
        
        public void Initialize(StationData data, MapManager manager)
        {
            stationData = data;
            mapManager = manager;
            
            if (stationData != null)
            {
                Color factionColor = DataManager.Instance.GetFactionColor(stationData.factionId);
                Debug.Log($"🎨 Setting {stationData.name} UI color to {factionColor} (faction: {stationData.factionId})");
                
                if (image != null)
                {
                    image.color = factionColor;
                    originalColor = factionColor;
                    Debug.Log($"✅ Applied UI color to {stationData.name}");
                }
                else
                {
                    Debug.LogWarning($"⚠️ No Image component found for {stationData.name}");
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
                if (image != null)
                {
                    image.color = Color.Lerp(originalColor, selectedTint, 0.3f);
                }
            }
            else
            {
                transform.localScale = originalScale;
                if (image != null)
                {
                    image.color = originalColor;
                }
            }
        }
        
        private void OnButtonClicked()
        {
            if (mapManager != null)
            {
                mapManager.OnStationClicked(this);
            }
        }
        
        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(OnButtonClicked);
            }
        }
    }
}