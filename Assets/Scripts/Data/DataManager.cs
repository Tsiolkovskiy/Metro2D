using System.Collections.Generic;
using UnityEngine;

namespace Metro.Data
{
    public class DataManager : MonoBehaviour
    {
        private static DataManager _instance;
        public static DataManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<DataManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("DataManager");
                        _instance = go.AddComponent<DataManager>();
                        DontDestroyOnLoad(go);
                    }
                }
                return _instance;
            }
        }

        [SerializeField] private FactionList factionList;
        [SerializeField] private StationList stationList;
        
        private Dictionary<string, FactionData> factionDict = new Dictionary<string, FactionData>();
        private Dictionary<string, StationData> stationDict = new Dictionary<string, StationData>();

        public FactionData[] Factions => factionList?.factions ?? new FactionData[0];
        public StationData[] Stations => stationList?.stations ?? new StationData[0];

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
                LoadData();
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }

        private void LoadData()
        {
            LoadFactions();
            LoadStations();
            BuildDictionaries();
        }

        private void LoadFactions()
        {
            try
            {
                TextAsset factionJson = Resources.Load<TextAsset>("Data/factions");
                if (factionJson != null)
                {
                    if (string.IsNullOrEmpty(factionJson.text))
                    {
                        Debug.LogWarning("Factions JSON file is empty");
                        factionList = new FactionList { factions = new FactionData[0] };
                        return;
                    }
                    
                    factionList = JsonUtility.FromJson<FactionList>(factionJson.text);
                    
                    if (factionList == null)
                    {
                        Debug.LogError("Failed to parse factions JSON - result is null");
                        factionList = new FactionList { factions = new FactionData[0] };
                        return;
                    }
                    
                    if (factionList.factions == null)
                    {
                        Debug.LogWarning("Factions array is null in JSON, creating empty array");
                        factionList.factions = new FactionData[0];
                    }
                    
                    Debug.Log($"Loaded {factionList.factions.Length} factions");
                }
                else
                {
                    Debug.LogWarning("Factions JSON file not found in Resources/Data/ - creating default factions");
                    CreateDefaultFactions();
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error loading factions: {e.Message}");
                Debug.LogError($"Stack trace: {e.StackTrace}");
                CreateDefaultFactions();
            }
        }

        private void LoadStations()
        {
            try
            {
                TextAsset stationJson = Resources.Load<TextAsset>("Data/stations");
                if (stationJson != null)
                {
                    if (string.IsNullOrEmpty(stationJson.text))
                    {
                        Debug.LogWarning("Stations JSON file is empty");
                        stationList = new StationList { stations = new StationData[0] };
                        return;
                    }
                    
                    stationList = JsonUtility.FromJson<StationList>(stationJson.text);
                    
                    if (stationList == null)
                    {
                        Debug.LogError("Failed to parse stations JSON - result is null");
                        stationList = new StationList { stations = new StationData[0] };
                        return;
                    }
                    
                    if (stationList.stations == null)
                    {
                        Debug.LogWarning("Stations array is null in JSON, creating empty array");
                        stationList.stations = new StationData[0];
                    }
                    
                    Debug.Log($"Loaded {stationList.stations.Length} stations");
                }
                else
                {
                    Debug.LogWarning("Stations JSON file not found in Resources/Data/ - creating default stations");
                    CreateDefaultStations();
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error loading stations: {e.Message}");
                Debug.LogError($"Stack trace: {e.StackTrace}");
                CreateDefaultStations();
            }
        }

        private void BuildDictionaries()
        {
            factionDict.Clear();
            foreach (var faction in Factions)
            {
                if (!string.IsNullOrEmpty(faction.id))
                {
                    factionDict[faction.id] = faction;
                }
            }

            stationDict.Clear();
            foreach (var station in Stations)
            {
                if (!string.IsNullOrEmpty(station.id))
                {
                    stationDict[station.id] = station;
                    
                    // Validate station data
                    if (station.x < 0 || station.x > 1 || station.y < 0 || station.y > 1)
                    {
                        Debug.LogWarning($"Station {station.name} has invalid coordinates ({station.x}, {station.y}). Should be 0-1 range.");
                    }
                    
                    if (station.defense < 0 || station.defense > 100)
                    {
                        Debug.LogWarning($"Station {station.name} has invalid defense value {station.defense}. Should be 0-100 range.");
                        station.defense = Mathf.Clamp(station.defense, 0, 100);
                    }
                }
            }
        }

        public FactionData GetFaction(string factionId)
        {
            if (string.IsNullOrEmpty(factionId))
                return null;
                
            factionDict.TryGetValue(factionId, out FactionData faction);
            return faction;
        }

        public StationData GetStation(string stationId)
        {
            if (string.IsNullOrEmpty(stationId))
                return null;
                
            stationDict.TryGetValue(stationId, out StationData station);
            return station;
        }

        public Color GetFactionColor(string factionId)
        {
            var faction = GetFaction(factionId);
            if (faction != null)
            {
                return faction.GetColor();
            }
            
            // Default color for unknown factions (neutral gray)
            return new Color(0.7f, 0.7f, 0.7f, 1f);
        }
        
        private void CreateDefaultFactions()
        {
            Debug.Log("Creating default factions as fallback");
            factionList = new FactionList
            {
                factions = new FactionData[]
                {
                    new FactionData
                    {
                        id = "red",
                        name = "Red Line",
                        color = "#B03A48"
                    },
                    new FactionData
                    {
                        id = "reich",
                        name = "Fourth Reich",
                        color = "#2E2E2E"
                    },
                    new FactionData
                    {
                        id = "hansa",
                        name = "Hansa",
                        color = "#C0A36E"
                    },
                    new FactionData
                    {
                        id = "polis",
                        name = "Polis",
                        color = "#3A6EA5"
                    }
                }
            };
        }
        
        private void CreateDefaultStations()
        {
            Debug.Log("Creating default stations as fallback");
            stationList = new StationList
            {
                stations = new StationData[]
                {
                    new StationData
                    {
                        id = "test1",
                        name = "Test Station 1",
                        factionId = "red",
                        x = 0.3f,
                        y = 0.4f,
                        defense = 30
                    },
                    new StationData
                    {
                        id = "test2",
                        name = "Test Station 2",
                        factionId = "hansa",
                        x = 0.7f,
                        y = 0.6f,
                        defense = 45
                    }
                }
            };
        }
    }
}