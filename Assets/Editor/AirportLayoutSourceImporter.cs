using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;
using PilotSimulator.Airports;

namespace PilotSimulator.Airports.Editor {
    /// <summary>
    /// Converts the preserved Godot literal-data files into native Unity
    /// AirportLayoutDefinition assets. It never executes GDScript.
    /// </summary>
    public static class AirportLayoutSourceImporter {
        private const string MenuPath = "Tools/Pilot Simulator/Import Offline Airport Layouts";
        private const string SourceFolder = "OriginalGodotReference/godot/airport_osm_layouts";
        private const string RunwaySource = "OriginalGodotReference/godot/airport_layout_data.gd";
        private const string OutputFolder = "Assets/Resources/Airports/Generated";
        private const string DatabaseAssetPath = "Assets/Resources/Airports/AirportLayoutDatabase.asset";

        [MenuItem("Tools/Pilot Simulator/Validate Offline Airport Sources")]
        public static void ValidateAll() {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string sourceRoot = Path.Combine(projectRoot, SourceFolder);
            string runwaySourcePath = Path.Combine(projectRoot, RunwaySource);

            if (!Directory.Exists(sourceRoot)) {
                Debug.LogError("Airport validation: source folder not found: " + sourceRoot);
                return;
            }

            Dictionary<string, object> runwayDatabase = new Dictionary<string, object>();
            if (File.Exists(runwaySourcePath)) {
                try {
                    runwayDatabase = AsDictionary(
                        LiteralDataParser.ParseConst(File.ReadAllText(runwaySourcePath), "DATA"));
                } catch (Exception ex) {
                    Debug.LogError("Airport validation: runway data could not be parsed. " + ex.Message);
                    return;
                }
            }

            string[] files = Directory.GetFiles(sourceRoot, "*.gd", SearchOption.TopDirectoryOnly);
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            int valid = 0;
            int failed = 0;
            int taxiways = 0;
            int taxilanes = 0;
            int parking = 0;
            int aprons = 0;
            int terminals = 0;
            int hangars = 0;
            int runways = 0;

            for (int i = 0; i < files.Length; i++) {
                string code = Path.GetFileNameWithoutExtension(files[i]).ToUpperInvariant();
                try {
                    Dictionary<string, object> data = AsDictionary(
                        LiteralDataParser.ParseConst(File.ReadAllText(files[i]), "DATA"));
                    List<AirportPath> airportTaxiways = ReadPaths(data, "taxiways", true);
                    List<AirportPath> airportTaxilanes = ReadPaths(data, "taxilanes", true);
                    List<AirportPath> airportParking = ReadPaths(data, "parking", false);
                    List<AirportPolygon> airportAprons = ReadPolygons(data, "aprons");
                    List<AirportPolygon> airportTerminals = ReadPolygons(data, "terminals");
                    List<AirportPolygon> airportHangars = ReadPolygons(data, "hangars");

                    object runwayRows;
                    if (runwayDatabase.TryGetValue(code, out runwayRows))
                        runways += ReadRunways(runwayRows).Count;

                    taxiways += airportTaxiways.Count;
                    taxilanes += airportTaxilanes.Count;
                    parking += airportParking.Count;
                    aprons += airportAprons.Count;
                    terminals += airportTerminals.Count;
                    hangars += airportHangars.Count;
                    valid++;
                } catch (Exception ex) {
                    failed++;
                    Debug.LogError("Airport source validation failed for " + code + ": " + ex.Message);
                }
            }

            Debug.Log("Airport source validation finished. Files: " + files.Length +
                      ", valid: " + valid + ", failed: " + failed +
                      ", taxiway paths: " + taxiways + ", taxilane paths: " + taxilanes +
                      ", parking paths: " + parking + ", aprons: " + aprons +
                      ", terminals: " + terminals + ", hangars: " + hangars +
                      ", runway records: " + runways +
                      ". No assets were created or modified.");
        }

        [MenuItem(MenuPath)]
        public static void ImportAll() {
            string projectRoot = Directory.GetParent(Application.dataPath).FullName;
            string sourceRoot = Path.Combine(projectRoot, SourceFolder);
            string runwaySourcePath = Path.Combine(projectRoot, RunwaySource);

            if (!Directory.Exists(sourceRoot)) {
                Debug.LogError("Airport import: source folder not found: " + sourceRoot);
                return;
            }

            Dictionary<string, object> runwayDatabase = new Dictionary<string, object>();
            if (File.Exists(runwaySourcePath)) {
                try {
                    runwayDatabase = AsDictionary(
                        LiteralDataParser.ParseConst(File.ReadAllText(runwaySourcePath), "DATA"));
                } catch (Exception ex) {
                    Debug.LogError("Airport import: runway data could not be parsed. " + ex.Message);
                    return;
                }
            } else {
                Debug.LogWarning("Airport import: runway source not found; layouts will be imported without runway records.");
            }

            Directory.CreateDirectory(Path.Combine(projectRoot, OutputFolder));
            AssetDatabase.Refresh();
            string[] files = Directory.GetFiles(sourceRoot, "*.gd", SearchOption.TopDirectoryOnly);
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);

            int imported = 0;
            int failed = 0;
            int totalTaxiways = 0;
            int totalTaxilanes = 0;
            int totalRunways = 0;
            List<AirportLayoutDefinition> importedAssets = new List<AirportLayoutDefinition>();

            for (int i = 0; i < files.Length; i++) {
                string file = files[i];
                string code = Path.GetFileNameWithoutExtension(file).ToUpperInvariant();
                try {
                    Dictionary<string, object> data = AsDictionary(
                        LiteralDataParser.ParseConst(File.ReadAllText(file), "DATA"));

                    AirportLayoutDefinition asset = ScriptableObject.CreateInstance<AirportLayoutDefinition>();
                    asset.icaoCode = code;
                    asset.airportName = code;
                    asset.sourceRetrievedDate = GetString(data, "retrieved");
                    asset.sourceTimestamp = GetString(data, "osm_base");

                    asset.taxiways = ReadPaths(data, "taxiways", true);
                    asset.taxilanes = ReadPaths(data, "taxilanes", true);
                    asset.parking = ReadPaths(data, "parking", false);
                    asset.aprons = ReadPolygons(data, "aprons");
                    asset.terminals = ReadPolygons(data, "terminals");
                    asset.hangars = ReadPolygons(data, "hangars");
                    asset.gates = ReadNamedPoints(data, "gates");
                    asset.holdingPoints = ReadNamedPoints(data, "holding");
                    asset.windsocks = ReadNamedPoints(data, "windsocks");

                    object runwayRows;
                    if (runwayDatabase.TryGetValue(code, out runwayRows)) {
                        asset.runways = ReadRunways(runwayRows);
                    }

                    SetDefaultOrigin(asset);
                    asset.attributionAndNotes =
                        "Offline airport layout derived from OpenStreetMap data. " +
                        "See OriginalGodotReference/godot/OSM_AIRPORT_DATA_LICENSE.md for attribution and license terms. " +
                        "Runway geometry is from the preserved OurAirports public-domain export. " +
                        "Imported as visual data only; this importer does not alter flight physics.";

                    string assetPath = OutputFolder + "/" + code + ".asset";
                    AssetDatabase.DeleteAsset(assetPath);
                    AssetDatabase.CreateAsset(asset, assetPath);
                    importedAssets.Add(asset);

                    imported++;
                    totalTaxiways += asset.taxiways.Count;
                    totalTaxilanes += asset.taxilanes.Count;
                    totalRunways += asset.runways.Count;
                } catch (Exception ex) {
                    failed++;
                    Debug.LogError("Airport import failed for " + code + ": " + ex.Message);
                }
            }

            Directory.CreateDirectory(Path.Combine(projectRoot, "Assets/Resources/Airports"));
            AirportLayoutDatabase database = AssetDatabase.LoadAssetAtPath<AirportLayoutDatabase>(DatabaseAssetPath);
            if (database == null) {
                database = ScriptableObject.CreateInstance<AirportLayoutDatabase>();
                AssetDatabase.CreateAsset(database, DatabaseAssetPath);
            }
            database.ReplaceAll(importedAssets);
            EditorUtility.SetDirty(database);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Airport import finished. Imported: " + imported +
                      ", failed: " + failed +
                      ", taxiway paths: " + totalTaxiways +
                      ", taxilane paths: " + totalTaxilanes +
                      ", runway records: " + totalRunways +
                      ". Output: " + OutputFolder);
        }

        private static List<AirportPath> ReadPaths(Dictionary<string, object> data,
                                                   string key, bool hasWidthAndSurface) {
            List<AirportPath> result = new List<AirportPath>();
            object raw;
            if (!data.TryGetValue(key, out raw)) return result;

            List<object> rows = AsList(raw);
            for (int i = 0; i < rows.Count; i++) {
                List<object> row = AsList(rows[i]);
                if (row.Count < (hasWidthAndSurface ? 4 : 2)) continue;

                AirportPath path = new AirportPath();
                path.label = AsString(row[0]);
                if (hasWidthAndSurface) {
                    path.widthMetres = AsFloat(row[1]);
                    path.surface = AsString(row[2]);
                    path.points = ReadCoordinates(row[3]);
                } else {
                    path.widthMetres = 0f;
                    path.surface = string.Empty;
                    path.points = ReadCoordinates(row[1]);
                }

                if (path.points.Count >= 2) result.Add(path);
            }
            return result;
        }

        private static List<AirportPolygon> ReadPolygons(Dictionary<string, object> data, string key) {
            List<AirportPolygon> result = new List<AirportPolygon>();
            object raw;
            if (!data.TryGetValue(key, out raw)) return result;

            List<object> rows = AsList(raw);
            for (int i = 0; i < rows.Count; i++) {
                List<object> row = AsList(rows[i]);
                AirportPolygon polygon = new AirportPolygon();

                // Aprons are stored as a plain coordinate ring. Terminals and
                // hangars are [name, height, coordinate ring] records.
                if (row.Count > 0 && row[0] is List<object>) {
                    polygon.label = key == "aprons" ? "Apron" : key;
                    polygon.heightMetres = 0f;
                    polygon.outline = ReadCoordinates(row);
                } else if (row.Count >= 3) {
                    polygon.label = AsString(row[0]);
                    polygon.heightMetres = AsFloat(row[1]);
                    polygon.outline = ReadCoordinates(row[2]);
                }

                if (polygon.outline != null && polygon.outline.Count >= 3) result.Add(polygon);
            }
            return result;
        }

        private static List<AirportNamedPoint> ReadNamedPoints(Dictionary<string, object> data, string key) {
            List<AirportNamedPoint> result = new List<AirportNamedPoint>();
            object raw;
            if (!data.TryGetValue(key, out raw)) return result;

            List<object> rows = AsList(raw);
            for (int i = 0; i < rows.Count; i++) {
                List<object> row = AsList(rows[i]);
                if (row.Count < 3) continue;

                AirportNamedPoint point = new AirportNamedPoint();
                point.label = AsString(row[0]);
                point.position = new GeoCoordinate(AsDouble(row[1]), AsDouble(row[2]));
                result.Add(point);
            }
            return result;
        }

        private static List<AirportRunway> ReadRunways(object raw) {
            List<AirportRunway> result = new List<AirportRunway>();
            List<object> rows = AsList(raw);
            for (int i = 0; i < rows.Count; i++) {
                List<object> row = AsList(rows[i]);
                if (row.Count < 10) continue;

                // OurAirports source order: designation, length, width, surface,
                // lat1, lon1, heading1, lat2, lon2, heading2.
                AirportRunway runway = new AirportRunway();
                runway.designation = AsString(row[0]);
                runway.lengthMetres = AsFloat(row[1]);
                runway.widthMetres = AsFloat(row[2]);
                runway.surface = AsString(row[3]);
                runway.threshold1 = new GeoCoordinate(AsDouble(row[5]), AsDouble(row[4]));
                runway.threshold1HeadingDegrees = AsFloat(row[6]);
                runway.threshold2 = new GeoCoordinate(AsDouble(row[8]), AsDouble(row[7]));
                runway.threshold2HeadingDegrees = AsFloat(row[9]);
                result.Add(runway);
            }
            return result;
        }

        private static List<GeoCoordinate> ReadCoordinates(object raw) {
            List<GeoCoordinate> result = new List<GeoCoordinate>();
            List<object> rows = AsList(raw);
            for (int i = 0; i < rows.Count; i++) {
                List<object> pair = AsList(rows[i]);
                if (pair.Count < 2) continue;
                // OSM files store coordinate pairs as [longitude, latitude].
                result.Add(new GeoCoordinate(AsDouble(pair[0]), AsDouble(pair[1])));
            }
            return result;
        }

        private static void SetDefaultOrigin(AirportLayoutDefinition asset) {
            bool hasPoint = false;
            double minLon = 0, maxLon = 0, minLat = 0, maxLat = 0;

            Action<GeoCoordinate> include = delegate(GeoCoordinate p) {
                if (!hasPoint) {
                    minLon = maxLon = p.longitude;
                    minLat = maxLat = p.latitude;
                    hasPoint = true;
                } else {
                    minLon = Math.Min(minLon, p.longitude);
                    maxLon = Math.Max(maxLon, p.longitude);
                    minLat = Math.Min(minLat, p.latitude);
                    maxLat = Math.Max(maxLat, p.latitude);
                }
            };

            IncludePaths(asset.taxiways, include);
            IncludePaths(asset.taxilanes, include);
            IncludePaths(asset.parking, include);
            IncludePolygons(asset.aprons, include);
            IncludePolygons(asset.terminals, include);
            IncludePolygons(asset.hangars, include);
            IncludePoints(asset.gates, include);
            IncludePoints(asset.holdingPoints, include);
            IncludePoints(asset.windsocks, include);

            for (int i = 0; i < asset.runways.Count; i++) {
                include(asset.runways[i].threshold1);
                include(asset.runways[i].threshold2);
            }

            if (hasPoint) {
                asset.defaultOriginLongitude = (minLon + maxLon) * 0.5;
                asset.defaultOriginLatitude = (minLat + maxLat) * 0.5;
            }
        }

        private static void IncludePaths(List<AirportPath> paths, Action<GeoCoordinate> include) {
            for (int i = 0; i < paths.Count; i++)
                for (int j = 0; j < paths[i].points.Count; j++) include(paths[i].points[j]);
        }

        private static void IncludePolygons(List<AirportPolygon> polygons, Action<GeoCoordinate> include) {
            for (int i = 0; i < polygons.Count; i++)
                for (int j = 0; j < polygons[i].outline.Count; j++) include(polygons[i].outline[j]);
        }

        private static void IncludePoints(List<AirportNamedPoint> points, Action<GeoCoordinate> include) {
            for (int i = 0; i < points.Count; i++) include(points[i].position);
        }

        private static string GetString(Dictionary<string, object> data, string key) {
            object value;
            return data.TryGetValue(key, out value) ? AsString(value) : string.Empty;
        }

        private static string AsString(object value) {
            return value == null ? string.Empty : Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        private static float AsFloat(object value) {
            return (float)AsDouble(value);
        }

        private static double AsDouble(object value) {
            if (value == null) return 0.0;
            return Convert.ToDouble(value, CultureInfo.InvariantCulture);
        }

        private static List<object> AsList(object value) {
            List<object> list = value as List<object>;
            if (list == null) throw new FormatException("Expected an array in airport source data.");
            return list;
        }

        private static Dictionary<string, object> AsDictionary(object value) {
            Dictionary<string, object> dictionary = value as Dictionary<string, object>;
            if (dictionary == null) throw new FormatException("Expected a dictionary in airport source data.");
            return dictionary;
        }

        /// <summary>
        /// Small parser for the literal-only subset used in the preserved Godot
        /// data files: dictionaries, arrays, strings, numbers, booleans and null.
        /// It deliberately does not interpret or execute GDScript expressions.
        /// </summary>
        private sealed class LiteralDataParser {
            private readonly string source;
            private int position;

            private LiteralDataParser(string text) {
                source = text ?? string.Empty;
            }

            public static object ParseConst(string text, string constantName) {
                LiteralDataParser parser = new LiteralDataParser(text);
                string marker = "const " + constantName;
                int markerIndex = parser.source.IndexOf(marker, StringComparison.Ordinal);
                if (markerIndex < 0) throw new FormatException("Constant not found: " + constantName);

                int assignment = parser.source.IndexOf(":=", markerIndex, StringComparison.Ordinal);
                if (assignment < 0) throw new FormatException("Constant assignment not found: " + constantName);
                parser.position = assignment + 2;
                return parser.ParseValue();
            }

            private object ParseValue() {
                SkipIgnored();
                if (position >= source.Length) throw Error("Unexpected end of file.");

                char current = source[position];
                if (current == '{') return ParseDictionary();
                if (current == '[') return ParseArray();
                if (current == '"' || current == '\'') return ParseString();
                return ParseAtom();
            }

            private Dictionary<string, object> ParseDictionary() {
                position++;
                Dictionary<string, object> result = new Dictionary<string, object>();
                while (true) {
                    SkipIgnored();
                    if (position >= source.Length) throw Error("Unclosed dictionary.");
                    if (source[position] == '}') {
                        position++;
                        return result;
                    }

                    string key;
                    if (source[position] == '"' || source[position] == '\'') key = ParseString();
                    else key = ParseIdentifier();

                    SkipIgnored();
                    if (position >= source.Length || source[position] != ':')
                        throw Error("Expected ':' after dictionary key.");
                    position++;
                    result[key] = ParseValue();

                    SkipIgnored();
                    if (position < source.Length && source[position] == ',') {
                        position++;
                        continue;
                    }
                    if (position < source.Length && source[position] == '}') continue;
                    throw Error("Expected ',' or '}' in dictionary.");
                }
            }

            private List<object> ParseArray() {
                position++;
                List<object> result = new List<object>();
                while (true) {
                    SkipIgnored();
                    if (position >= source.Length) throw Error("Unclosed array.");
                    if (source[position] == ']') {
                        position++;
                        return result;
                    }

                    result.Add(ParseValue());
                    SkipIgnored();
                    if (position < source.Length && source[position] == ',') {
                        position++;
                        continue;
                    }
                    if (position < source.Length && source[position] == ']') continue;
                    throw Error("Expected ',' or ']' in array.");
                }
            }

            private string ParseString() {
                char quote = source[position++];
                System.Text.StringBuilder builder = new System.Text.StringBuilder();
                while (position < source.Length) {
                    char current = source[position++];
                    if (current == quote) return builder.ToString();
                    if (current == '\\' && position < source.Length) {
                        char escaped = source[position++];
                        switch (escaped) {
                            case 'n': builder.Append('\n'); break;
                            case 'r': builder.Append('\r'); break;
                            case 't': builder.Append('\t'); break;
                            case '\\': builder.Append('\\'); break;
                            case '"': builder.Append('"'); break;
                            case '\'': builder.Append('\''); break;
                            default: builder.Append(escaped); break;
                        }
                    } else {
                        builder.Append(current);
                    }
                }
                throw Error("Unclosed string.");
            }

            private object ParseAtom() {
                string atom = ParseIdentifier();
                if (atom == "true") return true;
                if (atom == "false") return false;
                if (atom == "null") return null;

                double number;
                if (double.TryParse(atom, NumberStyles.Float, CultureInfo.InvariantCulture, out number))
                    return number;
                throw Error("Unsupported literal: " + atom);
            }

            private string ParseIdentifier() {
                int start = position;
                while (position < source.Length) {
                    char c = source[position];
                    if (char.IsLetterOrDigit(c) || c == '_' || c == '.' || c == '+' || c == '-')
                        position++;
                    else
                        break;
                }
                if (position == start) throw Error("Expected a literal or identifier.");
                return source.Substring(start, position - start);
            }

            private void SkipIgnored() {
                while (position < source.Length) {
                    if (char.IsWhiteSpace(source[position])) {
                        position++;
                        continue;
                    }
                    if (source[position] == '#') {
                        while (position < source.Length && source[position] != '\n') position++;
                        continue;
                    }
                    break;
                }
            }

            private FormatException Error(string message) {
                return new FormatException(message + " At character " + position + ".");
            }
        }
    }
}