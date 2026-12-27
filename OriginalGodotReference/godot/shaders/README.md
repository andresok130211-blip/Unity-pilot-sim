# Original Godot shader archive

This directory preserves the original Godot shader source files from the source repository.

## Integrity

- 273 files with `.gdshader` or `.gdshaderinc` extensions were transferred.
- The source and destination Git blob SHA values were compared for every file.
- All 273 of 273 hashes match exactly.
- The files preserve the original source directory structure under `OriginalGodotReference/godot/`.

## Important

These are Godot shader-language sources, not Unity ShaderLab shaders or Shader Graph assets. Unity does not compile them as native Unity materials. They are preserved as reference material for later recreation of the visual effects in Unity.

The archive includes aircraft paint and surface materials, cockpit glass and instruments, runway and taxiway surfaces, airport lighting, terminal materials, clouds and sky, atmosphere, weather, water, shadows, engine effects and post-processing.

Do not modify this reference archive when creating Unity-native replacements. Put any converted Unity shaders in the corresponding `Assets/` folders and retain the source files here unchanged.
