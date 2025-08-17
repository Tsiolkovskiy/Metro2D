# Design Document

## Overview

The Metro Map MVP is a Unity 2D application that presents a strategic map interface using UGUI (Unity GUI) components. The design follows a single-screen layout with the metro map as the central focus, surrounded by UI panels for station information and resource tracking. The system uses a data-driven approach where station positions and faction information are loaded from JSON files, allowing for easy modification without code changes.

The architecture emphasizes clean separation between data models, UI components, and game logic, following Unity best practices for 2D UI applications.

## Architecture

### Core Systems

**Data Layer**
- `FactionData` and `StationData` classes serve as data transfer objects (DTOs)
- JSON files in `Resources/Data/` provide configuration data
- `JsonUtility` handles serialization/deserialization
- Data validation ensures graceful handling of malformed files

**UI Layer**
- Canvas with Screen Space - Overlay for consistent rendering across resolutions
- Canvas Scaler ensures proper scaling on different screen sizes
- Modular UI components (TopBar, StationPanel, EventFeed) for maintainability
- Event-driven communication between UI elements

**Game Logic Layer**
- `MapManager` coordinates between data and UI systems
- Station interaction logic separated from UI presentation
- Resource management through centralized game state

### Scene Structure

```
Map.unity
├── Canvas (Screen Space - Overlay)
│   ├── MapArea (Image - metro_map.png)
│   ├── TopBar (HorizontalLayoutGroup)
│   │   ├── AmmoDisplay
│   │   ├── FoodDisplay
│   │   ├── MedsDisplay
│   │   ├── PartsDisplay
│   │   └── TurnDisplay
│   ├── StationPanel (Initially inactive)
│   │   ├── StationInfo
│   │   └── ActionButtons
│   └── EventFeed (VerticalLayoutGroup)
├── StationIconContainer (Empty GameObject)
└── Main Camera (for Unity compatibility)
```

## Components and Interfaces

### Data Models

**FactionData.cs**
```csharp
namespace Metro.Data
{
    [System.Serializable]
    public class FactionData
    {
        public string id;
        public string name;
        public string color;
        public Dictionary<string, int> relations;
    }

    [System.Serializable]
    public class FactionList
    {
        public FactionData[] factions;
    }
}
```

**StationData.cs**
```csharp
namespace Metro.Data
{
    [System.Serializable]
    public class StationData
    {
        public string id;
        public string name;
        public string factionId;
        public float x;
        public float y;
        public int defense;
        public Dictionary<string, int> produces;
    }

    [System.Serializable]
    public class StationList
    {
        public StationData[] stations;
    }
}
```

### UI Components

**MapManager.cs**
- Loads JSON data on scene start
- Instantiates station icons at calculated positions
- Handles station selection and panel management
- Coordinates faction color application

**StationIcon.cs**
- Manages individual station button behavior
- Applies faction-based color tinting
- Handles click events and visual feedback
- Stores reference to station data

**StationPanel.cs**
- Displays selected station information
- Manages action button states (Trade, Scout, Fortify)
- Handles panel show/hide animations
- Provides interface for future action implementations

**TopBar.cs**
- Displays current resource values
- Updates resource displays when values change
- Manages turn counter
- Provides interface for resource modifications

### Interfaces

**IStationInteraction**
```csharp
namespace Metro.Map
{
    public interface IStationInteraction
    {
        void OnStationSelected(StationData station);
        void OnStationDeselected();
        void OnActionRequested(string action, string stationId);
    }
}
```

## Data Models

### JSON File Structure

**Resources/Data/factions.json**
- Contains faction definitions with id, name, color, and relations
- Color values in hex format (#RRGGBB)
- Relations stored as key-value pairs with other faction IDs

**Resources/Data/stations.json**
- Contains station definitions with position, ownership, and properties
- Normalized coordinates (0-1) for resolution-independent positioning
- Optional production values for future economic features

### Runtime Data Management

**Data Loading Process**
1. `MapManager.Start()` loads JSON files using `Resources.Load<TextAsset>()`
2. `JsonUtility.FromJson()` deserializes data into C# objects
3. Validation checks ensure required fields are present
4. Missing or invalid data logs warnings but doesn't crash the application

**Memory Management**
- JSON data loaded once at scene start
- Station and faction data cached in memory for quick access
- UI elements created dynamically based on data

## Error Handling

### Data Validation
- Check for required JSON files in Resources/Data/
- Validate station coordinates are within 0-1 range
- Ensure faction IDs referenced by stations exist
- Provide default values for missing optional fields

### Runtime Error Recovery
- Missing sprite assets fall back to colored rectangles
- Invalid station positions clamped to valid ranges
- Unknown faction IDs default to neutral color
- UI panels handle null data gracefully

### User Feedback
- Console warnings for data issues during development
- Visual indicators for missing assets in builds
- Graceful degradation maintains playability

## Testing Strategy

### Unit Tests
- Data loading and validation logic
- Coordinate transformation calculations
- Faction color parsing and application
- Station data integrity checks

### Integration Tests
- UI component initialization
- Station icon creation and positioning
- Panel show/hide functionality
- Resource display updates

### Playmode Tests
- Scene loading and setup
- Station click interactions
- Panel navigation flow
- Cross-resolution compatibility

### Manual Testing Checklist
- Verify station positions match expected layout
- Confirm faction colors display correctly
- Test station selection and panel display
- Validate resource displays show correct values
- Check UI scaling on different resolutions