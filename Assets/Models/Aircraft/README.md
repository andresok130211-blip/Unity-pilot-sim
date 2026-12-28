# Imported aircraft GLB models

Aircraft source models are stored under this folder for Unity import through the Unity glTFast package (com.unity.cloud.gltfast, version 6.21.0).

## Models transferred and hash-verified

The following original model files have been copied without changing their binary contents:

- B737_nologo.glb
- B787_nologo.glb
- A320_nologo.glb
- A350_nologo.glb
- A380_nologo.glb
- EVTOL_nologo.glb
- drone_nologo.glb
- Fighters/su57.glb (Su-57 fighter model)

For every file above, including the Su-57 fighter model, the source and destination Git blob SHA values were compared and matched exactly. This verifies a byte-for-byte transfer.

Unity glTFast supports importing glTF/GLB files from the Assets folder into native Unity assets. The GLB files are now in the project, but Unity Editor has not yet been run here, so prefab generation, material conversion, model scale/orientation and in-scene appearance still require validation.

Keep original model files unmodified until their import and visual quality have been checked. Do not overwrite or replace the source Godot assets.
