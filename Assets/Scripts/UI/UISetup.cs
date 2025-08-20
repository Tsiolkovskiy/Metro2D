using UnityEngine;
using UnityEngine.UI;

namespace Metro.UI
{
    /// <summary>
    /// Automatically sets up the Unity UI structure for the Metro Map
    /// Creates Canvas, MapArea, TopBar, StationPanel, and EventFeed
    /// </summary>
    public class UISetup : MonoBehaviour
    {
        [Header("Setup Options")]
        public bool setupOnStart = true;
        public bool createMapBackground = true;
        
        [Header("UI Settings")]
        public Vector2 referenceResolution = new Vector2(1920, 1080);
        public Color backgroundColor = new Color(0.1f, 0.1f, 0.2f, 1f);
        
        private void Start()
        {
            if (setupOnStart)
            {
                SetupUI();
            }
        }
        
        [ContextMenu("Setup UI")]
        public void SetupUI()
        {
            Debug.Log("🎨 Setting up Unity UI structure...");
            
            // Create or find Canvas
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                canvas = CreateCanvas();
            }
            
            // Setup Canvas Scaler
            SetupCanvasScaler(canvas);
            
            // Create UI components
            CreateMapArea(canvas.transform);
            CreateTopBar(canvas.transform);
            CreateStationPanel(canvas.transform);
            CreateEventFeed(canvas.transform);
            
            // Setup MapManager
            SetupMapManager(canvas);
            
            Debug.Log("✅ Unity UI structure created successfully!");
        }
        
        private Canvas CreateCanvas()
        {
            var canvasObj = new GameObject("Canvas");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            
            // Add GraphicRaycaster for UI interactions
            canvasObj.AddComponent<GraphicRaycaster>();
            
            Debug.Log("✅ Created Canvas with Screen Space - Overlay");
            return canvas;
        }
        
        private void SetupCanvasScaler(Canvas canvas)
        {
            var scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler == null)
            {
                scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            }
            
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = referenceResolution;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            
            Debug.Log($"✅ Setup Canvas Scaler with reference resolution {referenceResolution}");
        }
        
        private void CreateMapArea(Transform parent)
        {
            var mapAreaObj = new GameObject("MapArea");
            mapAreaObj.transform.SetParent(parent, false);
            
            var rectTransform = mapAreaObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = new Vector2(0, 100);
            rectTransform.offsetMax = new Vector2(0, -80);
            
            // Try to load background image first
            var backgroundTexture = Metro.Core.ImageManager.GetBackground("metro_map");
            if (backgroundTexture != null)
            {
                var rawImage = mapAreaObj.AddComponent<RawImage>();
                rawImage.texture = backgroundTexture;
                Debug.Log("🖼️ Applied background image to MapArea");
            }
            else if (createMapBackground)
            {
                var image = mapAreaObj.AddComponent<Image>();
                image.color = backgroundColor;
                Debug.Log("✅ Created MapArea with color background");
            }
            else
            {
                Debug.Log("✅ Created MapArea (no background)");
            }
        }
        
        private void CreateTopBar(Transform parent)
        {
            var topBarObj = new GameObject("TopBar");
            topBarObj.transform.SetParent(parent, false);
            
            var rectTransform = topBarObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0, 1);
            rectTransform.anchorMax = new Vector2(1, 1);
            rectTransform.offsetMin = new Vector2(0, -80);
            rectTransform.offsetMax = Vector2.zero;
            
            // Add background
            var image = topBarObj.AddComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.3f, 0.8f);
            
            // Add horizontal layout
            var layout = topBarObj.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 20;
            layout.padding = new RectOffset(20, 20, 10, 10);
            layout.childControlWidth = false;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            
            // Add TopBar component
            var topBar = topBarObj.AddComponent<TopBar>();
            
            // Create resource text elements
            CreateResourceText(topBarObj.transform, "AmmoText", topBar, "ammoText");
            CreateResourceText(topBarObj.transform, "FoodText", topBar, "foodText");
            CreateResourceText(topBarObj.transform, "MedsText", topBar, "medsText");
            CreateResourceText(topBarObj.transform, "PartsText", topBar, "partsText");
            CreateResourceText(topBarObj.transform, "TurnText", topBar, "turnText");
            
            Debug.Log("✅ Created TopBar with resource displays");
        }
        
        private void CreateResourceText(Transform parent, string name, TopBar topBar, string fieldName)
        {
            var textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);
            
            var text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 16;
            text.color = Color.white;
            text.text = name.Replace("Text", ": 0");
            
            var rectTransform = textObj.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(100, 30);
            
            // Use reflection to set the field
            var field = typeof(TopBar).GetField(fieldName);
            if (field != null)
            {
                field.SetValue(topBar, text);
            }
        }
        
        private void CreateStationPanel(Transform parent)
        {
            var panelObj = new GameObject("StationPanel");
            panelObj.transform.SetParent(parent, false);
            
            var rectTransform = panelObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(1, 0.5f);
            rectTransform.anchorMax = new Vector2(1, 0.5f);
            rectTransform.pivot = new Vector2(1, 0.5f);
            rectTransform.sizeDelta = new Vector2(300, 400);
            rectTransform.anchoredPosition = new Vector2(-20, 0);
            
            // Add background
            var image = panelObj.AddComponent<Image>();
            image.color = new Color(0.1f, 0.1f, 0.2f, 0.9f);
            
            // Add StationPanel component
            var stationPanel = panelObj.AddComponent<StationPanel>();
            
            // Create panel content
            CreateStationPanelContent(panelObj.transform, stationPanel);
            
            // Start hidden
            panelObj.SetActive(false);
            
            Debug.Log("✅ Created StationPanel");
        }
        
        private void CreateStationPanelContent(Transform parent, StationPanel stationPanel)
        {
            Debug.Log("🔧 Creating StationPanel content and connecting buttons...");
            
            // Create vertical layout
            var layout = parent.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 10;
            layout.padding = new RectOffset(20, 20, 20, 20);
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            
            // Station name
            var nameText = CreatePanelText(parent, "StationName", "Station Name", 18);
            stationPanel.stationNameText = nameText;
            Debug.Log("✅ Connected station name text");
            
            // Faction name
            var factionText = CreatePanelText(parent, "FactionName", "Faction", 14);
            stationPanel.factionNameText = factionText;
            Debug.Log("✅ Connected faction name text");
            
            // Defense value
            var defenseText = CreatePanelText(parent, "DefenseValue", "Defense: 0", 14);
            stationPanel.defenseText = defenseText;
            Debug.Log("✅ Connected defense text");
            
            // Action buttons
            stationPanel.tradeButton = CreatePanelButton(parent, "TradeButton", "Trade");
            Debug.Log($"✅ Created and connected Trade button: {stationPanel.tradeButton != null}");
            
            stationPanel.scoutButton = CreatePanelButton(parent, "ScoutButton", "Scout");
            Debug.Log($"✅ Created and connected Scout button: {stationPanel.scoutButton != null}");
            
            stationPanel.fortifyButton = CreatePanelButton(parent, "FortifyButton", "Fortify");
            Debug.Log($"✅ Created and connected Fortify button: {stationPanel.fortifyButton != null}");
            
            stationPanel.closeButton = CreatePanelButton(parent, "CloseButton", "Close");
            Debug.Log($"✅ Created and connected Close button: {stationPanel.closeButton != null}");
            
            Debug.Log("🎯 StationPanel content creation complete - all buttons connected!");
            
            // NOW setup button listeners after all buttons are created
            stationPanel.SetupButtonListeners();
        }
        
        private Text CreatePanelText(Transform parent, string name, string text, int fontSize)
        {
            var textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);
            
            var textComponent = textObj.AddComponent<Text>();
            textComponent.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComponent.fontSize = fontSize;
            textComponent.color = Color.white;
            textComponent.text = text;
            
            var layoutElement = textObj.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = fontSize + 5;
            
            return textComponent;
        }
        
        private Button CreatePanelButton(Transform parent, string name, string text)
        {
            var buttonObj = new GameObject(name);
            buttonObj.transform.SetParent(parent, false);
            
            var image = buttonObj.AddComponent<Image>();
            
            // Try to load button icon, fallback to colored background
            var iconName = text.ToLower() + "_icon";
            var buttonSprite = Metro.Core.ImageManager.GetUIIcon(iconName);
            if (buttonSprite != null)
            {
                image.sprite = buttonSprite;
                Debug.Log($"🖼️ Applied {text} button icon");
            }
            else
            {
                // Fallback to colored background
                image.color = new Color(0.3f, 0.3f, 0.4f, 1f);
                Debug.Log($"🎨 Using color fallback for {text} button");
            }
            
            var button = buttonObj.AddComponent<Button>();
            
            // Create button text
            var textObj = new GameObject("Text");
            textObj.transform.SetParent(buttonObj.transform, false);
            
            var textComponent = textObj.AddComponent<Text>();
            textComponent.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            textComponent.fontSize = 14;
            textComponent.color = Color.white;
            textComponent.text = text;
            textComponent.alignment = TextAnchor.MiddleCenter;
            
            var textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            
            var layoutElement = buttonObj.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = 30;
            
            return button;
        }
        
        private void CreateEventFeed(Transform parent)
        {
            var feedObj = new GameObject("EventFeed");
            feedObj.transform.SetParent(parent, false);
            
            var rectTransform = feedObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0, 0);
            rectTransform.anchorMax = new Vector2(1, 0);
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = new Vector2(0, 100);
            
            // Add background
            var image = feedObj.AddComponent<Image>();
            image.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
            
            // Add vertical layout
            var layout = feedObj.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 2;
            layout.padding = new RectOffset(10, 10, 5, 5);
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            
            // Add EventFeed component
            var eventFeed = feedObj.AddComponent<EventFeed>();
            eventFeed.eventContainer = feedObj.transform;
            
            Debug.Log("✅ Created EventFeed");
        }
        
        private void SetupMapManager(Canvas canvas)
        {
            Debug.Log("🔧 Setting up MapManager...");
            
            // Find or create MapManager
            var mapManager = FindObjectOfType<MapManager>();
            if (mapManager == null)
            {
                var mapManagerObj = new GameObject("MapManager");
                mapManager = mapManagerObj.AddComponent<MapManager>();
                Debug.Log("✅ Created new MapManager");
            }
            else
            {
                Debug.Log("✅ Found existing MapManager");
            }
            
            // Connect UI references
            var mapArea = canvas.transform.Find("MapArea");
            if (mapArea != null)
            {
                mapManager.mapArea = mapArea.GetComponent<RectTransform>();
                Debug.Log("✅ Connected MapArea to MapManager");
            }
            else
            {
                Debug.LogError("❌ MapArea not found!");
            }
            
            var stationPanel = canvas.transform.Find("StationPanel");
            if (stationPanel != null)
            {
                mapManager.stationPanel = stationPanel.GetComponent<StationPanel>();
                Debug.Log("✅ Connected StationPanel to MapManager");
            }
            else
            {
                Debug.LogError("❌ StationPanel not found!");
            }
            
            var topBar = canvas.transform.Find("TopBar");
            if (topBar != null)
            {
                mapManager.topBar = topBar.GetComponent<TopBar>();
                Debug.Log("✅ Connected TopBar to MapManager");
            }
            else
            {
                Debug.LogError("❌ TopBar not found!");
            }
            
            Debug.Log("✅ MapManager setup complete with UI references");
        }
    }
}