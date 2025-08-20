using System.Collections.Generic;
using UnityEngine;
using Metro.Data;
using Metro.Simple;

namespace Metro.Simple
{
    /// <summary>
    /// Simplified map manager that doesn't rely on Unity UI
    /// </summary>
    public class SimpleMapManager : MonoBehaviour
    {
        [Header("Settings")]
        public float mapWidth = 10f;
        public float mapHeight = 8f;
        public GameObject stationIconPrefab;
        
        private List<SimpleStationIcon> stationIcons = new List<SimpleStationIcon>();
        private SimpleStationIcon selectedStation;
        
        private void Start()
        {
            InitializeMap();
        }
        
        private void Update()
        {
            HandleInput();
        }

        private void InitializeMap()
        {
            Debug.Log("🗺️ Initializing map...");
            var dataManager = DataManager.Instance;
            
            Debug.Log($"DataManager loaded {dataManager.Stations.Length} stations");
            Debug.Log($"DataManager loaded {dataManager.Factions.Length} factions");
            
            ClearStations();
            CreateStationIcons();
            
            Debug.Log($"✅ Created {stationIcons.Count} station icons");
            
            if (stationIcons.Count == 0)
            {
                Debug.LogWarning("⚠️ No station icons were created! Check data loading.");
            }
            else
            {
                Debug.Log("📍 Station positions:");
                foreach (var station in stationIcons)
                {
                    Debug.Log($"  - {station.StationData.name}: {station.transform.localPosition}");
                }
            }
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
            Debug.Log($"🏗️ Creating station icon for {stationData.name}");
            
            GameObject stationObj;
            
            if (stationIconPrefab != null)
            {
                stationObj = Instantiate(stationIconPrefab, transform);
            }
            else
            {
                stationObj = new GameObject($"Station_{stationData.id}");
                stationObj.transform.SetParent(transform);
            }
            
            var stationIcon = stationObj.GetComponent<SimpleStationIcon>();
            if (stationIcon == null)
            {
                stationIcon = stationObj.AddComponent<SimpleStationIcon>();
            }
            
            stationIcon.Initialize(stationData);
            stationIcon.OnStationClicked += OnStationIconClicked;
            
            PositionStationIcon(stationIcon, stationData);
            stationIcons.Add(stationIcon);
            
            // Debug markers removed - stations are now working properly
            
            Debug.Log($"✅ Created station {stationData.name} at position {stationObj.transform.localPosition}");
        }
        
        private void CreateDebugMarker(GameObject stationObj, StationData stationData)
        {
            // Create a simple cube as a debug marker
            var debugMarker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            debugMarker.name = $"DebugMarker_{stationData.id}";
            debugMarker.transform.SetParent(stationObj.transform);
            debugMarker.transform.localPosition = Vector3.zero;
            debugMarker.transform.localScale = Vector3.one * 0.3f;
            
            // Make it bright and visible
            var renderer = debugMarker.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.yellow;
            }
            
            Debug.Log($"🟡 Added debug marker for {stationData.name}");
        }

        private void PositionStationIcon(SimpleStationIcon stationIcon, StationData stationData)
        {
            var normalizedPos = stationData.GetNormalizedPosition();
            
            float worldX = (normalizedPos.x - 0.5f) * mapWidth;
            float worldY = (normalizedPos.y - 0.5f) * mapHeight;
            
            stationIcon.transform.localPosition = new Vector3(worldX, worldY, 0);
        }

        private void OnStationIconClicked(SimpleStationIcon stationIcon)
        {
            SelectStation(stationIcon);
        }

        private void SelectStation(SimpleStationIcon stationIcon)
        {
            if (selectedStation == stationIcon)
            {
                DeselectStation();
                return;
            }
            
            if (selectedStation != null)
            {
                selectedStation.SetSelected(false);
            }
            
            selectedStation = stationIcon;
            if (selectedStation != null)
            {
                selectedStation.SetSelected(true);
                Debug.Log($"Selected station: {selectedStation.StationData.name}");
            }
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

        private void DeselectStation()
        {
            if (selectedStation != null)
            {
                selectedStation.SetSelected(false);
                selectedStation = null;
                Debug.Log("Deselected station");
            }
        }

        private void CycleToNextStation()
        {
            if (stationIcons.Count == 0) return;
                
            int currentIndex = selectedStation != null ? stationIcons.IndexOf(selectedStation) : -1;
            int nextIndex = (currentIndex + 1) % stationIcons.Count;
            
            SelectStation(stationIcons[nextIndex]);
        }

        public List<SimpleStationIcon> GetAllStations()
        {
            return new List<SimpleStationIcon>(stationIcons);
        }

        public SimpleStationIcon GetSelectedStation()
        {
            return selectedStation;
        }
    }
}