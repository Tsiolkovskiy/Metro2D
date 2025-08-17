# Requirements Document

## Introduction

This feature implements the foundational 2D Unity scene for a Metro 2033-inspired grand strategy game. The core functionality provides a single city map interface with clickable metro stations, displayed as a UI-driven overlay system rather than world-space 3D gameplay. The scene serves as the primary game interface where players can view the metro system, interact with stations, and access basic game information through a clean, "This Is the Police"-style UI.

## Requirements

### Requirement 1

**User Story:** As a player, I want to see a metro map as the main game interface, so that I can understand the game world and navigate between stations.

#### Acceptance Criteria

1. WHEN the game starts THEN the system SHALL display Scenes/Map.unity as the main scene
2. WHEN the Map scene loads THEN the system SHALL show a Canvas with Screen Space – Overlay mode
3. WHEN the Canvas is displayed THEN the system SHALL use Canvas Scaler with Scale With Screen Size set to 1920×1080
4. WHEN the map area is rendered THEN the system SHALL display Sprites/metro_map.png as the background image
5. IF the map background is missing THEN the system SHALL display a placeholder colored background

### Requirement 2

**User Story:** As a player, I want to see metro stations on the map, so that I can identify locations I can interact with.

#### Acceptance Criteria

1. WHEN the map loads THEN the system SHALL spawn station buttons using data from Resources/Data/stations.json
2. WHEN station data is loaded THEN the system SHALL position each station using normalized coordinates (0..1) within the MapArea
3. WHEN a station is spawned THEN the system SHALL use the StationIcon prefab with 28–36px button size
4. WHEN station icons are displayed THEN the system SHALL tint each icon based on faction color from Resources/Data/factions.json
5. WHEN the map displays THEN the system SHALL show 8–12 stations at their correct positions
6. IF station data is missing or invalid THEN the system SHALL log an error and continue with available data

### Requirement 3

**User Story:** As a player, I want to click on stations to get detailed information, so that I can make informed strategic decisions.

#### Acceptance Criteria

1. WHEN I click on a station icon THEN the system SHALL open the StationPanel UI
2. WHEN the StationPanel opens THEN the system SHALL display the station name, faction, and defense value
3. WHEN the StationPanel is shown THEN the system SHALL provide Trade, Scout, and Fortify buttons (stubbed functionality)
4. WHEN I click outside the StationPanel THEN the system SHALL close the panel
5. WHEN no station is selected THEN the StationPanel SHALL remain hidden

### Requirement 4

**User Story:** As a player, I want to see my current resources and game status, so that I can track my progress and make resource decisions.

#### Acceptance Criteria

1. WHEN the game interface loads THEN the system SHALL display a TopBar showing Ammo, Food, Meds, Parts, and Turn number
2. WHEN the TopBar is displayed THEN the system SHALL show starting values: Ammo=100, Food=50, Meds=25, Parts=30, Turn=1
3. WHEN resource values change THEN the TopBar SHALL update immediately to reflect new values
4. WHEN the turn advances THEN the Turn counter SHALL increment by 1

### Requirement 5

**User Story:** As a player, I want the game to run as a 2D UI application, so that I have a consistent interface experience without 3D navigation complexity.

#### Acceptance Criteria

1. WHEN the game runs THEN the system SHALL operate in 2D mode with UI-only gameplay
2. WHEN Unity displays warnings about missing cameras THEN the system SHALL maintain one default Camera for Unity compatibility
3. WHEN the game is played THEN all interactions SHALL occur through the UI overlay system
4. WHEN the project is built THEN the system SHALL NOT include any 3D world-space gameplay elements
5. IF 3D elements are accidentally included THEN the system SHALL ignore them and maintain UI-focused gameplay

### Requirement 6

**User Story:** As a player, I want to see an event feed for game activities, so that I can track what's happening in my game session.

#### Acceptance Criteria

1. WHEN the game interface loads THEN the system SHALL display an EventFeed at the bottom of the screen (optional for MVP)
2. WHEN game events occur THEN the system SHALL add text entries to the EventFeed
3. WHEN the EventFeed has content THEN the system SHALL display the last 5 events maximum
4. WHEN new events are added THEN older events SHALL be removed to maintain the 5-event limit