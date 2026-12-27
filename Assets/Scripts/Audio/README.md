# Radio and cockpit audio

The original WAV cues have been transferred to `Assets/Audio/Original/` and
hash-checked against the Godot source files.

## Unity playback layer

- `RadioCueLibrary.cs` defines 13 typed radio/cockpit cue identifiers and a
  ScriptableObject library.
- `RadioAudioController.cs` plays a selected cue through an AudioSource. It
  does not schedule ATC decisions or change flight state.
- `Assets/Editor/RadioCueLibraryBuilder.cs` adds the Unity Editor command
  **Tools → Pilot Simulator → Build Radio Cue Library**. It scans the imported
  WAV files and creates/updates
  `Assets/Resources/Audio/RadioCueLibrary.asset`.

After the WAV assets have been imported by Unity, run the editor command once,
then assign the generated library to a RadioAudioController in a scene. Other
gameplay systems can request a cue by calling `Play(RadioCueId)`.

The library contains these cues: copilot rotate, copilot one hundred, ATC
landing, pilot landing, pilot taxi, pilot takeoff, copilot positive climb, ATC
wait runway, ATC takeoff, ATC go-around, ATC approach, ATC taxi and ATC stop.

This layer only plays explicitly requested audio. It does not modify aircraft
physics, landing logic, ATC traffic rules or destruction behaviour. Unity Editor
has not yet been run in this environment, so the asset-generation command and
scene wiring remain to be verified.
