using UnityEngine;
using UnityEngine.UI;
using Metro.Data;

namespace Metro.UI
{
    /// <summary>
    /// UI panel that displays detailed information about a selected station
    /// Shows station name, faction, defense, and action buttons
    /// </summary>
    public class StationPanel : MonoBehaviour
    {
        [Header("UI References")]
        public Text stationNameText;
        public Text factionNameText;
        public Text defenseText;
        public Button tradeButton;
        public Button scoutButton;
        public Button fortifyButton;
        public Button closeButton;
        
        private StationData currentStation;
        
        private void Awake()
        {
            // Set up button listeners
            if (tradeButton != null)
                tradeButton.onClick.AddListener(() => OnActionClicked("Trade"));
            
            if (scoutButton != null)
                scoutButton.onClick.AddListener(() => OnActionClicked("Scout"));
            
            if (fortifyButton != null)
                fortifyButton.onClick.AddListener(() => OnActionClicked("Fortify"));
            
            if (closeButton != null)
                closeButton.onClick.AddListener(Hide);
        }
        
        public void ShowStation(StationData stationData)
        {
            currentStation = stationData;
            
            if (currentStation != null)
            {
                UpdateStationInfo();
                gameObject.SetActive(true);
                Debug.Log($"📋 Showing station panel for {currentStation.name}");
            }
        }
        
        public void Hide()
        {
            gameObject.SetActive(false);
            currentStation = null;
            Debug.Log("📋 Hiding station panel");
        }
        
        private void UpdateStationInfo()
        {
            if (currentStation == null) return;
            
            // Update station name
            if (stationNameText != null)
            {
                stationNameText.text = currentStation.name;
            }
            
            // Update faction name
            if (factionNameText != null)
            {
                var faction = DataManager.Instance.GetFaction(currentStation.factionId);
                factionNameText.text = faction != null ? faction.name : "Unknown";
            }
            
            // Update defense value
            if (defenseText != null)
            {
                defenseText.text = $"Defense: {currentStation.defense}";
            }
        }
        
        private void OnActionClicked(string action)
        {
            if (currentStation != null)
            {
                Debug.Log($"🎯 {action} action requested for {currentStation.name}");
                // TODO: Implement actual action logic
                // For now, just log the action
            }
        }
        
        private void OnDestroy()
        {
            // Clean up button listeners
            if (tradeButton != null)
                tradeButton.onClick.RemoveAllListeners();
            
            if (scoutButton != null)
                scoutButton.onClick.RemoveAllListeners();
            
            if (fortifyButton != null)
                fortifyButton.onClick.RemoveAllListeners();
            
            if (closeButton != null)
                closeButton.onClick.RemoveAllListeners();
        }
    }
}