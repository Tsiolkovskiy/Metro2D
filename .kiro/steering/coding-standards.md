# Coding Standards

## Unity Configuration
- Unity 2D project
- UGUI for all UI components
- TextMeshPro optional (can use standard Unity Text)

## Code Organization
- Namespaces: Metro.UI, Metro.Map, Metro.Data
- Scripts are clean, single-responsibility
- Business logic separated from UI button lambdas

## Data Loading
- Data from Resources/Data/*.json via TextAsset + JsonUtility
- Error handling for missing or malformed data files

## Testing
- Use Unity Test Framework for playmode tests of UI wiring
- Test data loading and UI interactions

## Architecture Principles
- Clear separation of concerns
- Data models separate from UI components
- Manager classes coordinate between systems