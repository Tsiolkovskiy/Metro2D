# Map Scene Setup

## Overview
This directory contains the Map.unity scene file which serves as the main game interface for the Metro 2033-inspired grand strategy game.

## Scene Structure
The Map.unity scene includes:

### Canvas (Screen Space - Overlay)
- **Render Mode**: Screen Space - Overlay for consistent UI rendering
- **Canvas Scaler**: Configured for 1920×1080 reference resolution
- **Scale Mode**: Scale With Screen Size for proper scaling across different resolutions

### MapArea
- **Component**: Image component for background display
- **Purpose**: Displays the metro map background (metro_map.png or placeholder)
- **Anchoring**: Full screen coverage with proper aspect ratio handling

### Main Camera
- **Purpose**: Unity compatibility (required by Unity but not used for gameplay)
- **Configuration**: Orthographic camera with default settings

## Requirements Fulfilled
This scene setup fulfills the following requirements:

- ✅ **Requirement 1.1**: Display Scenes/Map.unity as the main scene
- ✅ **Requirement 1.2**: Show Canvas with Screen Space – Overlay mode  
- ✅ **Requirement 1.3**: Use Canvas Scaler with Scale With Screen Size set to 1920×1080
- ✅ **Requirement 1.4**: Display metro_map.png as background image (with placeholder support)

## Usage
1. Open Map.unity in Unity Editor
2. The scene is ready for station icon placement and UI component integration
3. Use the SceneSetup.cs script for programmatic scene setup if needed
4. Use SceneValidator.cs to verify the scene meets all requirements

## Next Steps
- Add station icons using the StationIcon prefab
- Integrate TopBar, StationPanel, and EventFeed UI components
- Load station data and position icons according to JSON configuration