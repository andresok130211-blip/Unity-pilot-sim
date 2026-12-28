#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using PilotSimulator.Flight.Aircraft;
using UnityEditor;
using UnityEngine;

namespace PilotSimulator.EditorTools {
    /// <summary>
    /// Builds a hangar catalog from GLB assets already present in Assets/Models.
    /// This is metadata setup only; it does not create or alter flight physics.
    /// </summary>
    public static class AircraftCatalogBuilder {
        private const string ModelsRoot = "Assets/Models";
        private const string DefinitionsRoot = "Assets/Data/Aircraft";
        private const string CatalogPath = "Assets/Resources/AircraftCatalog.asset";

        [MenuItem("Tools/Pilot Simulator/Build Aircraft Catalog")]
        public static void Build() {
            EnsureFolder("Assets/Data");
            EnsureFolder(DefinitionsRoot);
            EnsureFolder("Assets/Resources");

            AircraftCatalog catalog = AssetDatabase.LoadAssetAtPath<AircraftCatalog>(CatalogPath);
            if (catalog == null) {
                catalog = ScriptableObject.CreateInstance<AircraftCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            var definitions = new List<AircraftDefinition>();
            string[] guids = AssetDatabase.FindAssets("t:GameObject", new[] { ModelsRoot });
            int foundModels = 0;
            int missingPrefabs = 0;

            foreach (string guid in guids) {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                string fileName = Path.GetFileNameWithoutExtension(assetPath);
                if (!IsAircraftModel(fileName)) continue;
                foundModels++;

                GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
                if (model == null) {
                    missingPrefabs++;
                    Debug.LogWarning("Aircraft model is present but Unity did not expose it as a GameObject: " + assetPath);
                    continue;
                }

                string id = NormalizeId(fileName);
                string definitionPath = DefinitionsRoot + "/" + id + ".asset";
                AircraftDefinition definition = AssetDatabase.LoadAssetAtPath<AircraftDefinition>(definitionPath);
                if (definition == null) {
                    definition = ScriptableObject.CreateInstance<AircraftDefinition>();
                    AssetDatabase.CreateAsset(definition, definitionPath);
                }

                definition.aircraftId = id;
                definition.displayName = DisplayName(fileName);
                definition.manufacturer = Manufacturer(fileName);
                definition.exteriorPrefab = model;
                definition.migrationNotes = "Generated from preserved GLB asset. Dimensions and flight-performance values remain unset until verified against source aircraft data.";
                EditorUtility.SetDirty(definition);
                definitions.Add(definition);
            }

            SerializedObject serializedCatalog = new SerializedObject(catalog);
            SerializedProperty list = serializedCatalog.FindProperty("aircraft");
            list.ClearArray();
            for (int i = 0; i < definitions.Count; i++) {
                list.InsertArrayElementAtIndex(i);
                list.GetArrayElementAtIndex(i).objectReferenceValue = definitions[i];
            }
            serializedCatalog.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("Aircraft catalog built. Models found: " + foundModels +
                      "; definitions added: " + definitions.Count +
                      "; models needing importer review: " + missingPrefabs +
                      ". No physics or flight parameters were changed.");
        }

        private static bool IsAircraftModel(string name) {
            string n = name.ToLowerInvariant();
            return n.Contains("a320") || n.Contains("a321") || n.Contains("a330") ||
                   n.Contains("a350") || n.Contains("a380") || n.Contains("a388") ||
                   n.Contains("a3st") || n.Contains("b737") || n.Contains("b748") ||
                   n.Contains("b767") || n.Contains("b77w") || n.Contains("b787") ||
                   n.Contains("crj200") || n.Contains("tu204") || n.Contains("evt ol") ||
                   n.Contains("evtol") || n.Contains("drone") || n.Contains("f16") ||
                   n.Contains("mig31") || n.Contains("su57") || n.Contains("typhoon");
        }

        private static string NormalizeId(string name) {
            return name.ToLowerInvariant().Replace("_nologo", "").Replace("_cockpit", "").Replace(" ", "_");
        }

        private static string DisplayName(string name) {
            string value = name.Replace("_nologo", "").Replace("_cockpit", "").Replace("_", " ");
            return value.ToUpperInvariant();
        }

        private static string Manufacturer(string name) {
            string n = name.ToLowerInvariant();
            if (n.StartsWith("a") && (n.StartsWith("a320") || n.StartsWith("a321") || n.StartsWith("a330") || n.StartsWith("a350") || n.StartsWith("a380") || n.StartsWith("a388") || n.StartsWith("a3st"))) return "Airbus";
            if (n.StartsWith("b737") || n.StartsWith("b748") || n.StartsWith("b767") || n.StartsWith("b77w") || n.StartsWith("b787")) return "Boeing";
            if (n.StartsWith("crj")) return "Bombardier";
            if (n.StartsWith("tu")) return "Tupolev";
            if (n.StartsWith("su")) return "Sukhoi";
            if (n.StartsWith("mig")) return "Mikoyan";
            if (n.StartsWith("f16")) return "Lockheed Martin";
            if (n.StartsWith("typhoon")) return "Eurofighter";
            return "Unspecified";
        }

        private static void EnsureFolder(string folder) {
            if (AssetDatabase.IsValidFolder(folder)) return;
            string parent = Path.GetDirectoryName(folder)?.Replace("\\", "/");
            string name = Path.GetFileName(folder);
            if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
#endif
