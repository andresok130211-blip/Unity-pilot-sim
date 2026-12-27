using System.Collections.Generic;
using UnityEngine;

namespace PilotSimulator.Airports {
    /// <summary>
    /// Draws the preserved airport path and polygon-outline data in Unity.
    /// This is deliberately visual-only: it does not create colliders or alter
    /// aircraft movement, contact rules, damage, or destruction.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AirportGeometryRenderer : MonoBehaviour {
        private const double EarthRadiusMetres = 6378137.0;
        private const double DegreesToRadians = System.Math.PI / 180.0;

        [SerializeField] private AirportLayoutDefinition layout;
        [SerializeField] private double originLongitude;
        [SerializeField] private double originLatitude;
        [SerializeField] private bool useLayoutOrigin = true;
        [SerializeField, Min(0.001f)] private float metresToUnityUnits = 1f;
        [SerializeField] private Material lineMaterial;
        [SerializeField] private Color runwaySurfaceColor = new Color(0.18f, 0.19f, 0.2f, 1f);
        [SerializeField] private Color taxiwayColor = new Color(0.92f, 0.78f, 0.24f, 1f);
        [SerializeField] private Color taxilaneColor = new Color(0.9f, 0.9f, 0.9f, 1f);
        [SerializeField] private Color apronColor = new Color(0.75f, 0.75f, 0.75f, 1f);
        [SerializeField] private Color buildingColor = new Color(0.3f, 0.75f, 0.95f, 1f);
        [SerializeField] private Color parkingColor = new Color(0.95f, 0.95f, 0.95f, 1f);

        private readonly List<GameObject> generated = new List<GameObject>();
        private Material runtimeMaterial;

        private void Start() {
            Rebuild();
        }

        private void OnDestroy() {
            ClearGenerated();
            if (runtimeMaterial != null) {
                if (Application.isPlaying) Destroy(runtimeMaterial);
                else DestroyImmediate(runtimeMaterial);
            }
        }

        [ContextMenu("Rebuild Airport Geometry")]
        public void Rebuild() {
            ClearGenerated();
            if (layout == null) {
                Debug.LogWarning("AirportGeometryRenderer: no airport layout assigned.", this);
                return;
            }

            DrawRunways(layout.runways);
            DrawPaths(layout.taxiways, "Taxiway", taxiwayColor);
            DrawPaths(layout.taxilanes, "Taxilane", taxilaneColor);
            DrawPaths(layout.parking, "Parking", parkingColor);
            DrawPolygons(layout.aprons, "Apron outline", apronColor);
            DrawPolygons(layout.terminals, "Terminal outline", buildingColor);
            DrawPolygons(layout.hangars, "Hangar outline", buildingColor);
        }

        private void DrawRunways(List<AirportRunway> runways) {
            if (runways == null) return;
            for (int i = 0; i < runways.Count; i++) {
                AirportRunway runway = runways[i];
                if (runway == null || runway.widthMetres <= 0f) continue;
                List<GeoCoordinate> thresholds = new List<GeoCoordinate>(2) {
                    runway.threshold1, runway.threshold2
                };
                string label = string.IsNullOrEmpty(runway.designation) ? i.ToString() : runway.designation;
                CreateLine("Runway " + label, thresholds, false, runway.widthMetres, runwaySurfaceColor);
            }
        }

        private void DrawPaths(List<AirportPath> paths, string prefix, Color color) {
            if (paths == null) return;
            for (int i = 0; i < paths.Count; i++) {
                AirportPath path = paths[i];
                if (path == null || path.points == null || path.points.Count < 2) continue;
                float width = path.widthMetres > 0f ? path.widthMetres : 2f;
                CreateLine(prefix + " " + i, path.points, false, width, color);
            }
        }

        private void DrawPolygons(List<AirportPolygon> polygons, string prefix, Color color) {
            if (polygons == null) return;
            for (int i = 0; i < polygons.Count; i++) {
                AirportPolygon polygon = polygons[i];
                if (polygon == null || polygon.outline == null || polygon.outline.Count < 3) continue;
                CreateLine(prefix + " " + i, polygon.outline, true, 1.5f, color);
            }
        }

        private void CreateLine(string objectName, List<GeoCoordinate> coordinates,
                                bool closed, float widthMetres, Color color) {
            GameObject child = new GameObject(objectName);
            child.transform.SetParent(transform, false);
            generated.Add(child);

            LineRenderer line = child.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = closed;
            line.positionCount = coordinates.Count;
            line.startWidth = Mathf.Max(0.15f, widthMetres * metresToUnityUnits);
            line.endWidth = line.startWidth;
            line.startColor = color;
            line.endColor = color;
            line.sharedMaterial = GetLineMaterial();
            line.numCapVertices = 2;
            line.numCornerVertices = 2;

            for (int i = 0; i < coordinates.Count; i++) {
                Vector3 local = Project(coordinates[i]);
                line.SetPosition(i, local);
            }
        }

        private Vector3 Project(GeoCoordinate coordinate) {
            double effectiveOriginLongitude = useLayoutOrigin ? layout.defaultOriginLongitude : originLongitude;
            double effectiveOriginLatitude = useLayoutOrigin ? layout.defaultOriginLatitude : originLatitude;
            double latitudeRadians = effectiveOriginLatitude * DegreesToRadians;
            double xMetres = (coordinate.longitude - effectiveOriginLongitude) * DegreesToRadians
                           * EarthRadiusMetres * System.Math.Cos(latitudeRadians);
            double zMetres = (coordinate.latitude - effectiveOriginLatitude) * DegreesToRadians
                           * EarthRadiusMetres;
            return new Vector3((float)(xMetres * metresToUnityUnits), 0f,
                               (float)(zMetres * metresToUnityUnits));
        }

        private Material GetLineMaterial() {
            if (lineMaterial != null) return lineMaterial;
            if (runtimeMaterial == null) {
                Shader shader = Shader.Find("Sprites/Default");
                if (shader != null) runtimeMaterial = new Material(shader);
            }
            return runtimeMaterial;
        }

        private void ClearGenerated() {
            for (int i = 0; i < generated.Count; i++) {
                if (generated[i] == null) continue;
                if (Application.isPlaying) Destroy(generated[i]);
                else DestroyImmediate(generated[i]);
            }
            generated.Clear();
        }
    }
}