using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Metro.UI
{
    /// <summary>
    /// UI component that displays a scrolling feed of game events
    /// Maintains a maximum of 5 visible events
    /// </summary>
    public class EventFeed : MonoBehaviour
    {
        [Header("UI References")]
        public Transform eventContainer;
        public GameObject eventTextPrefab;
        
        [Header("Settings")]
        public int maxEvents = 5;
        public float eventDisplayTime = 10f;
        
        private List<GameObject> eventObjects = new List<GameObject>();
        private Queue<string> eventQueue = new Queue<string>();
        
        private void Start()
        {
            // Add some initial events for testing
            AddEvent("Game started");
            AddEvent("Metro map loaded");
        }
        
        public void AddEvent(string eventText)
        {
            Debug.Log($"📰 Event: {eventText}");
            
            eventQueue.Enqueue(eventText);
            
            // Remove old events if we exceed the maximum
            while (eventQueue.Count > maxEvents)
            {
                eventQueue.Dequeue();
            }
            
            RefreshEventDisplay();
        }
        
        private void RefreshEventDisplay()
        {
            // Clear existing event objects
            foreach (var eventObj in eventObjects)
            {
                if (eventObj != null)
                {
                    DestroyImmediate(eventObj);
                }
            }
            eventObjects.Clear();
            
            // Create new event objects from the queue
            foreach (var eventText in eventQueue)
            {
                CreateEventObject(eventText);
            }
        }
        
        private void CreateEventObject(string eventText)
        {
            GameObject eventObj;
            
            if (eventTextPrefab != null && eventContainer != null)
            {
                eventObj = Instantiate(eventTextPrefab, eventContainer);
            }
            else
            {
                // Create a basic text object if no prefab is assigned
                eventObj = CreateBasicEventText(eventText);
            }
            
            // Set the text content
            var textComponent = eventObj.GetComponent<Text>();
            if (textComponent != null)
            {
                textComponent.text = eventText;
            }
            
            eventObjects.Add(eventObj);
        }
        
        private GameObject CreateBasicEventText(string eventText)
        {
            var eventObj = new GameObject("EventText");
            eventObj.transform.SetParent(eventContainer != null ? eventContainer : transform, false);
            
            var text = eventObj.AddComponent<Text>();
            text.text = eventText;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 14;
            text.color = Color.white;
            
            // Add layout element for proper sizing
            var layoutElement = eventObj.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = 20;
            
            return eventObj;
        }
        
        public void ClearEvents()
        {
            eventQueue.Clear();
            RefreshEventDisplay();
            Debug.Log("📰 Cleared all events");
        }
        
        // Convenience methods for common event types
        public void AddStationEvent(string stationName, string action)
        {
            AddEvent($"{stationName}: {action}");
        }
        
        public void AddResourceEvent(string resourceType, int amount, bool gained = true)
        {
            string verb = gained ? "gained" : "lost";
            AddEvent($"{verb} {amount} {resourceType}");
        }
        
        public void AddTurnEvent(int turnNumber)
        {
            AddEvent($"Turn {turnNumber} begins");
        }
    }
}