# Troubleshooting Guide

## Compilation Errors Resolution

If you're experiencing compilation errors, this guide will help you resolve them.

### Common Issues and Solutions

#### 1. Unity Test Framework References
**Problem**: Errors related to `UnityEngine.TestTools`, `NUnit.Framework`, `[UnityTest]`, or `[Test]` attributes.

**Solution**: The problematic test files have been removed and replaced with manual validation scripts that don't require the Unity Test Framework package.

**Files Removed**:
- `IntegrationTests.cs`
- `ErrorHandlingTests.cs` 
- `UIScalingTests.cs`
- `TestRunner.cs`
- `StationInteractionTest.cs`
- `GameplayValidationTests.cs`
- `Metro.Tests.asmdef`

**Replacement Files**:
- `ManualTestRunner.cs` - Comprehensive manual testing
- `UIScalingValidator.cs` - UI scaling validation
- `ErrorHandlingValidator.cs` - Error handling validation
- `SystemValidator.cs` - System health validation

#### 2. TextMeshPro References
**Problem**: Errors related to `TMPro.TextMeshProUGUI` or TextMeshPro components.

**Solution**: The code now uses reflection to optionally check TextMeshPro components only if the package is installed.

#### 3. Missing Using Statements
**Problem**: Errors about missing `Image`, `Button`, or other UI components.

**Solution**: Added `using UnityEngine.UI;` to all files that use UI components.

#### 4. Assembly Definition Issues
**Problem**: Assembly reference errors or missing dependencies.

**Solution**: Removed the test-specific assembly definition. All scripts now use the main `Metro.Runtime.asmdef` assembly.

### How to Verify Everything Works

1. **Run Compilation Test**:
   - Add `CompilationTest` component to any GameObject
   - Right-click and select "Test Compilation" from context menu
   - Check console for success/failure messages

2. **Run Manual Tests**:
   - Add `ManualTestRunner` component to any GameObject
   - Right-click and select "Run All Tests" from context menu
   - View comprehensive test results in console

3. **Individual Validators**:
   - Add validator components (`UIScalingValidator`, `ErrorHandlingValidator`, `SystemValidator`)
   - Use their respective context menu options to run specific validations

### If You Still Have Errors

#### Check Unity Version
- Ensure you're using Unity 2020.3 LTS or later
- Some features may require specific Unity versions

#### Check Required Packages
The project requires these built-in Unity packages:
- Unity UI (com.unity.ugui)
- Unity 2D (for sprites and 2D rendering)

Optional packages:
- TextMeshPro (com.unity.textmeshpro) - for enhanced text rendering

#### Missing Components in Scene
If tests fail to find components:
1. Ensure you're running tests in the "Map" scene
2. Verify all required GameObjects exist:
   - Canvas with CanvasScaler
   - MapManager component
   - StationPanel component
   - TopBar component
   - DataManager (created automatically)

#### Data Files Missing
If data loading fails:
1. Ensure JSON files exist in `Assets/Resources/Data/`:
   - `factions.json`
   - `stations.json`
2. The system will create default data if files are missing

### Manual Verification Steps

1. **Play the Scene**:
   - Load the Map scene
   - Click on stations to verify interaction
   - Press ESC and Tab keys to test keyboard controls

2. **Check Console**:
   - Look for any error messages during scene load
   - Verify data loading messages appear

3. **Visual Inspection**:
   - Stations should appear on the map with faction colors
   - UI should scale properly when resizing game window
   - Station panel should appear when clicking stations

### Getting Help

If you continue to experience issues:

1. **Check Console Output**: Look for specific error messages
2. **Run CompilationTest**: This will identify specific compilation issues
3. **Check Unity Version**: Ensure compatibility
4. **Verify Scene Setup**: Make sure all required components exist

### Performance Notes

The validation scripts are designed to be lightweight and can run during development without impacting performance. For production builds, you may want to remove or disable the test components.

### Integration with Build Pipeline

The validation scripts can be integrated into your build pipeline:

1. Create a test scene with validator components
2. Use Unity's batch mode to run validations
3. Parse console output for test results
4. Fail the build if critical validations fail

Example batch command:
```bash
Unity -batchmode -quit -projectPath . -executeMethod Metro.Tests.CompilationTest.TestCompilation -logFile validation.log
```