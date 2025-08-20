using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Metro.Data;

namespace Metro.UI
{
    /// <summary>
    /// Main manager for the metro map UI system
    /// Coordinates between data loading, station creation, and UI panels
    /// </summary>
    public class MapManager : MonoBehaviour
    {
        [Header("UI References")]
        public RectTransform mapArea;
        public GameObject stationIconPrefab;
        public StationPanel stationPanel;
        public TopBar topBar;
        
        [Header("Settings")]
        public float mapWidth = 1920f;
        public float mapHeight = 1080f;
        
        private List<StationIcon> stationIcons = new List<StationIcon>();
        private StationIcon selectedStation;
        
        private void Start()
        {
            InitializeMap();
        }
        
        private void InitializeMap()
        {
            Debug.Log("🗺️ Initializing Unity UI map...");
            
            // Load data
            var dataManager = DataManager.Instance;
            Debug.Log($"DataManager loaded {dataManager.Stations.Length} stations");
            Debug.Log($"DataManager loaded {dataManager.Factions.Length} factions");
            
            // Clear existing stations
            ClearStations();
            
            // Create station icons
            CreateStationIcons();
            
            // Initialize UI panels
            if (stationPanel != null)
            {
                stationPanel.gameObject.SetActive(false);
            }
            
            Debug.Log($"✅ Created {stationIcons.Count} station icons");
        }
        
        private void ClearStations()
        {
            foreach (var station in stationIcons)
            {
                if (station != null)
                {
                    DestroyImmediate(station.gameObject);
                }
            }
            stationIcons.Clear();
        }
        
        private void CreateStationIcons()
        {
            var stations = DataManager.Instance.Stations;
            
            foreach (var stationData in stations)
            {
                CreateStationIcon(stationData);
            }
        }
        
        private void CreateStationIcon(StationData stationData)
        {
            Debug.Log($"🏗️ Creating UI station icon for {stationData.name}");
            
            GameObject stationObj;
            
            if (stationIconPrefab != null)
            {
                stationObj = Instantiate(stationIconPrefab, mapArea);
            }
            else
            {
                // Create a basic UI button if no prefab is assigned
                stationObj = CreateBasicStationButton(stationData);
            }
            
            var stationIcon = stationObj.GetComponent<StationIcon>();
            if (stationIcon == null)
            {
                stationIcon = stationObj.AddComponent<StationIcon>();
            }
            
            stationIcon.Initialize(stationData, this);
            
            PositionStationIcon(stationIcon, stationData);
            stationIcons.Add(stationIcon);
            
            Debug.Log($"✅ Created UI station {stationData.name} at position {stationObj.transform.localPosition}");
        }
        
        private GameObject CreateBasicStationButton(StationData stationData)
        {
            var stationObj = new GameObject($"Station_{stationData.id}");
            stationObj.transform.SetParent(mapArea, false);
            
            // Add Image component for visual
            var image = stationObj.AddComponent<Image>();
            
            // Try to load station icon, fallback to color if no image
            var stationSprite = Metro.Core.ImageManager.GetStationIcon(stationData.factionId);
            if (stationSprite != null)
            {
                image.sprite = stationSprite;
                Debug.Log($"🖼️ Applied station image for {stationData.name}");
            }
            else
            {
                // Fallback to colored square
                image.color = DataManager.Instance.GetFactionColor(stationData.factionId);
                Debug.Log($"🎨 Using color fallback for {stationData.name}");
            }
            
            // Add Button component for interaction
            var button = stationObj.AddComponent<Button>();
            
            // Set size
            var rectTransform = stationObj.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(48, 48); // Slightly larger for images
            
            return stationObj;
        }
        
        private void PositionStationIcon(StationIcon stationIcon, StationData stationData)
        {
            var normalizedPos = stationData.GetNormalizedPosition();
            var rectTransform = stationIcon.GetComponent<RectTransform>();
            
            if (mapArea != null)
            {
                // Convert normalized position to anchored position within the map area
                var mapRect = mapArea.rect;
                float worldX = (normalizedPos.x - 0.5f) * mapRect.width;
                float worldY = (normalizedPos.y - 0.5f) * mapRect.height;
                
                rectTransform.anchoredPosition = new Vector2(worldX, worldY);
            }
            else
            {
                // Fallback to screen space positioning
                float worldX = (normalizedPos.x - 0.5f) * mapWidth;
                float worldY = (normalizedPos.y - 0.5f) * mapHeight;
                
                rectTransform.anchoredPosition = new Vector2(worldX, worldY);
            }
        }
        
        public void OnStationClicked(StationIcon stationIcon)
        {
            SelectStation(stationIcon);
        }
        
        private void SelectStation(StationIcon stationIcon)
        {
            if (selectedStation == stationIcon)
            {
                DeselectStation();
                return;
            }
            
            // Deselect previous station
            if (selectedStation != null)
            {
                selectedStation.SetSelected(false);
            }
            
            // Select new station
            selectedStation = stationIcon;
            if (selectedStation != null)
            {
                selectedStation.SetSelected(true);
                ShowStationPanel(selectedStation.StationData);
                Debug.Log($"Selected station: {selectedStation.StationData.name}");
            }
        }
        
        private void DeselectStation()
        {
            if (selectedStation != null)
            {
                selectedStation.SetSelected(false);
                selectedStation = null;
                HideStationPanel();
                Debug.Log("Deselected station");
            }
        }
        
        private void ShowStationPanel(StationData stationData)
        {
            if (stationPanel != null)
            {
                stationPanel.ShowStation(stationData);
            }
        }
        
        private void HideStationPanel()
        {
            if (stationPanel != null)
            {
                stationPanel.Hide();
            }
        }
        
        private void Update()
        {
            HandleInput();
        }
        
        private void HandleInput()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                DeselectStation();
            }
            
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                CycleToNextStation();
            }
        }
        
        private void CycleToNextStation()
        {
            if (stationIcons.Count == 0) return;
                
            int currentIndex = selectedStation != null ? stationIcons.IndexOf(selectedStation) : -1;
            int nextIndex = (currentIndex + 1) % stationIcons.Count;
            
            SelectStation(stationIcons[nextIndex]);
        }
        
        public List<StationIcon> GetAllStations()
        {
            return new List<StationIcon>(stationIcons);
        }
        
        public StationIcon GetSelectedStation()
        {
            return selectedStation;
        }
    }
}