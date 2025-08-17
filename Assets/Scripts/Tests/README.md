# Metro Map MVP - Integration Tests and Final Polish

This directory contains comprehensive validation systems for the Metro Map MVP Unity project that work without requiring the Unity Test Framework package.

## Test Coverage

### 1. Manual Test Runner (`ManualTestRunner.cs`)
- **Station Clicking and Panel Display**: Tests that clicking stations opens panels with correct information
- **UI Scaling**: Validates Canvas Scaler configuration and UI element positioning
- **Faction Colors**: Verifies all stations display correct faction colors from JSON data
- **Error Handling**: Tests graceful handling of missing sprites and data files
- **Comprehensive Reporting**: Provides detailed test results with pass/fail statistics

### 2. UI Scaling Validator (`UIScalingValidator.cs`)
- **Canvas Scaler Configuration**: Validates proper Canvas Scaler setup (1920x1080 reference)
- **Scaling Behavior**: Tests scale factors across multiple resolutions
- **Station Positioning**: Ensures station positions are reasonable and proportional
- **Text Readability**: Validates text components have appropriate font sizes
- **Extreme Aspect Ratios**: Tests ultrawide and portrait aspect ratios

### 3. Error Handling Validator (`ErrorHandlingValidator.cs`)
- **Invalid Data Handling**: Tests handling of null/invalid faction and station IDs
- **Data Validation**: Validates all loaded faction and station data integrity
- **Missing Component Handling**: Ensures components handle missing UI elements gracefully
- **Default Values**: Tests fallback systems and default color provision
- **Color String Parsing**: Validates faction color parsing with invalid inputs

### 4. System Validator (`SystemValidator.cs`)
- **Comprehensive Validation**: Complete system health check
- **Data Integrity**: Validates all loaded data is correct and complete
- **UI Component Validation**: Ensures all required UI components exist
- **Scene Setup Validation**: Verifies proper scene configuration
- **Real-time Monitoring**: Optional continuous validation during gameplay

## Requirements Coverage

### Requirement 2.4 - Faction Colors
- ✅ Tests that all stations display correct faction colors from JSON
- ✅ Validates color parsing handles invalid color strings gracefully
- ✅ Ensures default colors are provided for unknown factions

### Requirement 2.6 - Error Handling
- ✅ Tests graceful handling of missing JSON data files
- ✅ Validates system continues working with malformed data
- ✅ Ensures missing sprites don't crash the application
- ✅ Tests coordinate and defense value validation

### Requirement 4.3 - UI Scaling
- ✅ Tests UI scaling across multiple resolutions
- ✅ Validates Canvas Scaler configuration (1920x1080 reference)
- ✅ Ensures proportional scaling of all UI elements
- ✅ Tests extreme aspect ratios (ultrawide, portrait)

## How to Run Tests

### Method 1: Manual Test Runner
1. Add `ManualTestRunner` component to any GameObject in the scene
2. Configure test settings in the inspector (enable/disable specific test categories)
3. Right-click the component and select "Run All Tests" from context menu
4. View comprehensive results in the Console window

### Method 2: Individual Validators
1. **UI Scaling**: Add `UIScalingValidator` component and use "Validate UI Scaling" context menu
2. **Error Handling**: Add `ErrorHandlingValidator` component and use "Validate Error Handling" context menu
3. **System Health**: Add `SystemValidator` component and use "Validate System" context menu

### Method 3: Runtime Testing
1. Play the scene in Unity
2. Use the context menu options on validator components during runtime
3. Test specific scenarios like extreme aspect ratios or invalid color strings

### Method 4: Manual Interactive Testing
1. Play the scene in Unity
2. Click on stations to test interaction
3. Press ESC and Tab keys to test keyboard controls
4. Resize Game window to test UI scaling behavior

## Test Configuration

### Assembly Definitions
- `Metro.Runtime.asmdef`: Main runtime code assembly
- Tests use the main runtime assembly and don't require separate test assembly definitions

### Test Settings
- **Validation on Start**: Automatically run validation when scene starts
- **Continuous Validation**: Monitor system health during gameplay
- **Detailed Logging**: Enable comprehensive test result logging
- **Performance Tests**: Include performance monitoring in test runs

## Expected Results

### Passing Tests
- All stations should be clickable and display correct information
- UI should scale properly across all tested resolutions
- All faction colors should display correctly
- System should handle missing data gracefully
- No errors or exceptions during normal operation

### Performance Benchmarks
- Data loading: < 100ms
- UI creation: < 100ms
- Station interaction: < 50ms response time
- Memory usage: Stable during gameplay

## Troubleshooting

### Common Issues
1. **Tests fail to find components**: Ensure scene is properly set up with all required components
2. **Color mismatch errors**: Check faction JSON data for valid hex color codes
3. **UI scaling issues**: Verify Canvas Scaler is configured correctly
4. **Missing data errors**: Ensure JSON files exist in `Resources/Data/` folder

### Debug Tools
- Enable detailed logging in SystemValidator
- Use TestRunner for comprehensive system analysis
- Check Unity Console for detailed error messages
- Use Unity Profiler for performance analysis

## Integration with CI/CD

These validation scripts can be integrated with CI/CD systems by:

1. Creating a test scene with validator components
2. Using Unity's batch mode to run the scene and capture console output
3. Parsing console output for test results (✅ PASSED / ❌ FAILED markers)

```bash
# Example command line validation execution
Unity -batchmode -quit -projectPath . -executeMethod Metro.Tests.ManualTestRunner.RunAllTestsFromMenu -logFile validation.log
```

## Future Enhancements

- Add automated screenshot comparison for visual regression testing
- Implement load testing with large numbers of stations
- Add accessibility testing for UI components
- Create automated performance regression detection