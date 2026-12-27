using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using PilotSimulator.Audio;

namespace PilotSimulator.Editor {
    public static class RadioCueLibraryBuilder {
        private const string LibraryPath = "Assets/Resources/Audio/RadioCueLibrary.asset";
        private const string ClipFolder = "Assets/Audio/Original/";

        private struct CueMapping {
            public RadioCueId id;
            public string label;
            public string fileName;

            public CueMapping(RadioCueId cueId, string displayName, string audioFile) {
                id = cueId;
                label = displayName;
                fileName = audioFile;
            }
        }

        private static readonly CueMapping[] Mappings = {
            new CueMapping(RadioCueId.CopilotRotate, "Copilot — rotate", "copilot_rotate.wav"),
            new CueMapping(RadioCueId.CopilotOneHundred, "Copilot — one hundred", "copilot_one_hundred.wav"),
            new CueMapping(RadioCueId.AtcLanding, "ATC — landing", "atc_landing.wav"),
            new CueMapping(RadioCueId.PilotLanding, "Pilot — landing", "pilot_landing.wav"),
            new CueMapping(RadioCueId.PilotTaxi, "Pilot — taxi", "pilot_taxi.wav"),
            new CueMapping(RadioCueId.PilotTakeoff, "Pilot — takeoff", "pilot_takeoff.wav"),
            new CueMapping(RadioCueId.CopilotPositiveClimb, "Copilot — positive climb", "copilot_positive_climb.wav"),
            new CueMapping(RadioCueId.AtcWaitRunway, "ATC — wait runway", "atc_wait_runway.wav"),
            new CueMapping(RadioCueId.AtcTakeoff, "ATC — takeoff", "atc_takeoff.wav"),
            new CueMapping(RadioCueId.AtcGoAround, "ATC — go around", "atc_go_around.wav"),
            new CueMapping(RadioCueId.AtcApproach, "ATC — approach", "atc_approach.wav"),
            new CueMapping(RadioCueId.AtcTaxi, "ATC — taxi", "atc_taxi.wav"),
            new CueMapping(RadioCueId.AtcStop, "ATC — stop", "atc_stop.wav")
        };

        [MenuItem("Tools/Pilot Simulator/Build Radio Cue Library")]
        public static void Build() {
            EnsureFolder("Assets/Resources");
            EnsureFolder("Assets/Resources/Audio");

            RadioCueLibrary library = AssetDatabase.LoadAssetAtPath<RadioCueLibrary>(LibraryPath);
            if (library == null) {
                library = ScriptableObject.CreateInstance<RadioCueLibrary>();
                AssetDatabase.CreateAsset(library, LibraryPath);
            }

            List<RadioCueEntry> entries = new List<RadioCueEntry>();
            List<string> missing = new List<string>();

            for (int i = 0; i < Mappings.Length; i++) {
                CueMapping mapping = Mappings[i];
                string clipPath = ClipFolder + mapping.fileName;
                AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath);

                if (clip == null) missing.Add(mapping.fileName);
                entries.Add(new RadioCueEntry {
                    id = mapping.id,
                    displayName = mapping.label,
                    clip = clip
                });
            }

            Undo.RecordObject(library, "Build Pilot Simulator Radio Cue Library");
            library.ReplaceEntries(entries);
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Radio cue library updated. Entries: " + entries.Count +
                      ", clips found: " + (entries.Count - missing.Count) +
                      ", missing: " + missing.Count +
                      ". Asset: " + LibraryPath);

            if (missing.Count > 0) {
                Debug.LogWarning("Radio cue clips not found: " + string.Join(", ", missing.ToArray()));
            }
        }

        private static void EnsureFolder(string path) {
            if (AssetDatabase.IsValidFolder(path)) return;

            int separator = path.LastIndexOf('/');
            if (separator <= 0) return;

            string parent = path.Substring(0, separator);
            string folder = path.Substring(separator + 1);
            EnsureFolder(parent);
            if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, folder);
        }
    }
}
