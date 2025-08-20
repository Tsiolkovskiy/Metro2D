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
        
        public void SetupButtonListeners()
        {
            Debug.Log("🔧 StationPanel SetupButtonListeners() - Setting up button listeners");
            
            // Set up button listeners
            if (tradeButton != null)
            {
                tradeButton.onClick.AddListener(() => OnActionClicked("Trade"));
                Debug.Log("✅ Trade button listener added");
            }
            else
            {
                Debug.LogError("❌ Trade button is NULL!");
            }
            
            if (scoutButton != null)
            {
                scoutButton.onClick.AddListener(() => OnActionClicked("Scout"));
                Debug.Log("✅ Scout button listener added");
            }
            else
            {
                Debug.LogError("❌ Scout button is NULL!");
            }
            
            if (fortifyButton != null)
            {
                fortifyButton.onClick.AddListener(() => OnActionClicked("Fortify"));
                Debug.Log("✅ Fortify button listener added");
            }
            else
            {
                Debug.LogError("❌ Fortify button is NULL!");
            }
            
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Hide);
                Debug.Log("✅ Close button listener added");
            }
            else
            {
                Debug.LogError("❌ Close button is NULL!");
            }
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
            Debug.Log($"🔥 BUTTON CLICKED: {action} button was pressed!");
            
            if (currentStation != null)
            {
                Debug.Log($"🎯 {action} action requested for {currentStation.name}");
                
                switch (action)
                {
                    case "Trade":
                        PerformTradeAction();
                        break;
                    case "Scout":
                        PerformScoutAction();
                        break;
                    case "Fortify":
                        PerformFortifyAction();
                        break;
                }
            }
            else
            {
                Debug.LogError("❌ No current station selected!");
            }
        }
        
        private void PerformTradeAction()
        {
            Debug.Log($"💰 PERFORMING TRADE ACTION with {currentStation.name}");
            
            // Update actual resources in TopBar
            var topBar = FindObjectOfType<TopBar>();
            if (topBar != null)
            {
                topBar.AddFood(2);  // Gain 2 food
                topBar.AddAmmo(-1); // Lose 1 ammo
                Debug.Log("✅ Updated TopBar resources: +2 Food, -1 Ammo");
            }
            else
            {
                Debug.LogError("❌ TopBar not found!");
            }
            
            // Also add to event feed
            var eventFeed = FindObjectOfType<EventFeed>();
            if (eventFeed != null)
            {
                eventFeed.AddEvent($"Traded with {currentStation.name}");
                eventFeed.AddResourceEvent("food", 2, true);
                eventFeed.AddResourceEvent("ammo", 1, false);
                Debug.Log("✅ Trade events added to EventFeed");
            }
            
            Debug.Log($"💰 Trade completed with {currentStation.name}");
        }
        
        private void PerformScoutAction()
        {
            Debug.Log($"🔍 PERFORMING SCOUT ACTION at {currentStation.name}");
            
            // Update actual resources in TopBar
            var topBar = FindObjectOfType<TopBar>();
            if (topBar != null)
            {
                topBar.AddAmmo(-1); // Costs 1 ammo to scout
                Debug.Log("✅ Updated TopBar resources: -1 Ammo for scouting");
            }
            
            // Add to event feed
            var eventFeed = FindObjectOfType<EventFeed>();
            if (eventFeed != null)
            {
                eventFeed.AddEvent($"Scouted area around {currentStation.name}");
                eventFeed.AddEvent("Found useful intel about nearby tunnels");
            }
            
            Debug.Log($"🔍 Scouted {currentStation.name} - discovered information");
        }
        
        private void PerformFortifyAction()
        {
            Debug.Log($"🛡️ PERFORMING FORTIFY ACTION at {currentStation.name}");
            
            // Update actual resources in TopBar
            var topBar = FindObjectOfType<TopBar>();
            if (topBar != null)
            {
                topBar.AddParts(-2); // Costs 2 parts to fortify
                Debug.Log("✅ Updated TopBar resources: -2 Parts for fortifying");
            }
            
            // Add to event feed
            var eventFeed = FindObjectOfType<EventFeed>();
            if (eventFeed != null)
            {
                eventFeed.AddEvent($"Fortified {currentStation.name}");
                eventFeed.AddResourceEvent("parts", 2, false);
                eventFeed.AddEvent($"{currentStation.name} defense increased!");
            }
            
            // Increase defense value
            currentStation.defense += 5;
            UpdateStationInfo(); // Refresh the display
            
            Debug.Log($"🛡️ Fortified {currentStation.name} - defense increased by 5");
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