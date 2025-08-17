# Implementation Plan

- [x] 1. Set up Unity project structure and data models


  - Create Unity 2D project with proper folder structure
  - Implement FactionData and StationData classes with JSON serialization
  - Create sample JSON files in Resources/Data/ folder
  - _Requirements: 1.1, 2.1, 2.2_

- [x] 2. Create core scene and canvas setup





  - Set up Scenes/Map.unity with Screen Space - Overlay Canvas
  - Configure Canvas Scaler for 1920×1080 reference resolution
  - Add MapArea Image component for background display
  - _Requirements: 1.1, 1.2, 1.3, 1.4_

- [x] 3. Implement data loading system


  - Write JSON loading functionality using Resources.Load and JsonUtility
  - Add data validation and error handling for missing or malformed files
  - Create unit tests for data loading and validation logic
  - _Requirements: 2.1, 2.6_

- [x] 4. Create StationIcon prefab and component


  - Design StationIcon prefab with Button component (28-36px size)
  - Implement StationIcon.cs script for click handling and visual feedback
  - Add faction color tinting functionality using Image.color
  - _Requirements: 2.2, 2.3, 2.4_

- [x] 5. Implement MapManager for station spawning


  - Write MapManager.cs to coordinate data loading and UI creation
  - Implement station icon instantiation using normalized coordinates
  - Add station positioning logic to convert 0-1 coordinates to screen space
  - _Requirements: 2.1, 2.2, 2.5_

- [x] 6. Create StationPanel UI component


  - Design StationPanel prefab with station info display layout
  - Implement StationPanel.cs for showing/hiding and data binding
  - Add Trade, Scout, Fortify buttons with stubbed click handlers
  - _Requirements: 3.1, 3.2, 3.3, 3.4, 3.5_

- [x] 7. Implement TopBar resource display


  - Create TopBar prefab with resource display elements
  - Write TopBar.cs script for resource value updates
  - Set initial resource values: Ammo=100, Food=50, Meds=25, Parts=30, Turn=1
  - _Requirements: 4.1, 4.2, 4.3, 4.4_

- [x] 8. Wire up station interaction system





  - Connect station icon clicks to StationPanel display
  - Implement station selection/deselection logic
  - Add click-outside-to-close functionality for panels
  - _Requirements: 3.1, 3.4, 3.5_

- [x] 9. Add EventFeed component (optional)



  - Create EventFeed prefab with vertical layout for text entries
  - Implement EventFeed.cs for adding and managing event messages
  - Add logic to maintain maximum of 5 visible events
  - _Requirements: 6.1, 6.2, 6.3, 6.4_

- [x] 10. Create sample data and test scene





  - Populate factions.json with Red Line, Reich, Hansa, Polis data
  - Create stations.json with 8-12 sample stations at various positions
  - Add metro_map.png sprite to Sprites folder or create placeholder
  - _Requirements: 2.5, 2.4_

- [x] 11. Implement 2D-only gameplay validation





  - Ensure all interactions work through UI overlay system
  - Verify no 3D world-space elements interfere with gameplay
  - Add default camera for Unity compatibility while maintaining UI focus
  - _Requirements: 5.1, 5.2, 5.3, 5.4, 5.5_

- [x] 12. Add integration tests and final polish







  - Write playmode tests for station clicking and panel display
  - Test UI scaling across different resolutions
  - Verify faction colors display correctly for all stations
  - Add error handling for missing sprites or data files
  - _Requirements: 2.4, 2.6, 4.3_