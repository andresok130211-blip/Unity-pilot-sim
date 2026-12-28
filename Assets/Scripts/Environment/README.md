# Environment systems

## Weather and lighting

`WeatherLightingController.cs` provides a visual-only environment controller for Unity scenes.

Setup:
1. Add the component to the environment root.
2. Assign the directional Sun light.
3. Optionally assign a cloud-layer GameObject and preconfigured rain/snow ParticleSystems.
4. Optionally assign a skybox material.
5. Call `SetTimeOfDay(hours)` to set local scene time, `SetTimeAnimation(true, gameMinutesPerRealSecond)` to advance it, and `ApplyWeather(WeatherPreset)` to select a weather preset.

Presets: Clear, FewClouds, Overcast, Fog, Rain, Snow and Storm.

The controller adjusts sun rotation/intensity, ambient light and fog. Rain and snow particles are emitted only when corresponding ParticleSystem references are assigned. Cloud visuals are represented by an optional scene layer; this script does not generate cloud meshes or weather textures.

This system does not alter aircraft flight models, runway contact, collisions, damage or destruction. It is source code only until the scene references and particle systems are configured in Unity Editor and tested.

## Airport lighting

`AirportLightingController.cs` controls existing scene Light objects in five groups: runway edge, runway centerline, taxiway, approach and apron. Assign the corresponding Light arrays in the Inspector. By default it follows `WeatherLightingController.TimeOfDay` and switches the groups on during the configured night interval (19:00–06:00). If no weather controller is present, it uses the manual time value. `SetForceLightsOn(true)` is available for inspection/testing. The controller only enables/disables and sets intensity on assigned lights; it does not create runway geometry, lights or colliders. Changes are applied only when the day/night state changes.
