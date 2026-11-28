# Browser build

The WebGL demo opens Assets/Main Scene.unity, the actual character gameplay scene. Right-click a ground surface to move; Space toggles the follow camera. The action bar contains three independently timed ability slots.

EditorBuildSettings selects the Main Scene explicitly. BrowserWaterCompatibility replaces the unsupported water shader with Unity Standard using the existing material color for WebGL builds. Original scene geometry, navigation, animation, and ability code remain in the project.

Build using Unity 2022.3.62f1 and NativeBatchBuilder.Build, passing -demoOutput with the destination. The published browser export received the equivalent scene-selection and water-material correction without recompiling game logic.
