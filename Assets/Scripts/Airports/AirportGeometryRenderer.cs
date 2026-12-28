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
        [SerializeField] private Color taxiwayPavementColor = new Color(0.25f, 0.26f, 0.27f, 1f);
        [SerializeField] private Color taxilanePavementColor = new Color(0.31f, 0.32f, 0.33f, 1f);
        [SerializeField, Min(0.1f)] private float taxiwayCenterlineWidthMetres = 0.45f;
        [SerializeField] private Color taxilaneColor = new Color(0.9f, 0.9f, 0.9f, 1f);
        [SerializeField] private Color apronColor = new Color(0.75f, 0.75f, 0.75f, 1f);
        [SerializeField] private Color buildingColor = new Color(0.3f, 0.75f, 0.95f, 1f);
        [SerializeField] private Color parkingColor = new Color(0.95f, 0.95f, 0.95f, 1f);
        [Header("Apron stand and navigation markers (visual only)")]
        [SerializeField] private bool drawAirportPointMarkers = true;
        [SerializeField] private Color gateMarkerColor = new Color(0.2f, 0.95f, 1f, 1f);
        [SerializeField] private Color holdingPointColor = new Color(1f, 0.72f, 0.12f, 1f);
        [SerializeField] private Color windsockMarkerColor = new Color(1f, 0.3f, 0.2f, 1f);
        [SerializeField, Min(0.5f)] private float pointMarkerRadiusMetres = 3f;
        [Header("Runway markings (visual only)")]
        [SerializeField] private bool drawRunwayMarkings = true;
        [SerializeField] private Color runwayMarkingColor = Color.white;
        [SerializeField, Min(0.1f)] private float markingWidthMetres = 0.9f;
        [SerializeField, Min(1f)] private float centerlineDashLengthMetres = 18f;
        [SerializeField, Min(0.5f)] private float centerlineGapMetres = 12f;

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
            DrawTaxiwayPaths(layout.taxiways, "Taxiway", taxiwayPavementColor, taxiwayColor);
            DrawTaxiwayPaths(layout.taxilanes, "Taxilane", taxilanePavementColor, taxilaneColor);
            DrawParkingStandPaths(layout.parking);
            DrawPolygons(layout.aprons, "Apron outline", apronColor);
            DrawPolygons(layout.terminals, "Terminal outline", buildingColor);
            DrawPolygons(layout.hangars, "Hangar outline", buildingColor);\n            if (drawAirportPointMarkers) DrawAirportPointMarkers();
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
                if (drawRunwayMarkings) DrawRunwayMarkings(runway, label);
            }
        }


        private void DrawRunwayMarkings(AirportRunway runway, string label) {
            Vector3 start = Project(runway.threshold1);
            Vector3 end = Project(runway.threshold2);
            Vector3 direction = end - start;
            direction.y = 0f;
            float length = direction.magnitude;
            if (length < 20f) return;
            direction.Normalize();
            Vector3 side = new Vector3(-direction.z, 0f, direction.x);
            float halfWidth = runway.widthMetres * metresToUnityUnits * 0.5f;
            float markWidth = markingWidthMetres * metresToUnityUnits;
            float inset = Mathf.Min(8f * metresToUnityUnits, length * 0.08f);

            CreateLocalMarking("Runway " + label + " threshold A",
                start + direction * inset - side * halfWidth * 0.82f,
                start + direction * inset + side * halfWidth * 0.82f, markWidth);
            CreateLocalMarking("Runway " + label + " threshold B",
                end - direction * inset - side * halfWidth * 0.82f,
                end - direction * inset + side * halfWidth * 0.82f, markWidth);

            float dash = centerlineDashLengthMetres * metresToUnityUnits;
            float gap = centerlineGapMetres * metresToUnityUnits;
            float cursor = inset * 2f;
            int index = 0;
            while (cursor < length - inset * 2f && index < 500) {
                float segment = Mathf.Min(dash, length - inset * 2f - cursor);
                CreateLocalMarking("Runway " + label + " centerline " + index,
                    start + direction * cursor, start + direction * (cursor + segment),
                    markWidth * 0.65f);
                cursor += dash + gap;
                index++;
            }

            float aimDistance = Mathf.Min(300f, length * 0.22f) * metresToUnityUnits;
            float barLength = Mathf.Min(45f, runway.widthMetres * 0.22f) * metresToUnityUnits;
            float lateral = Mathf.Min(runway.widthMetres * 0.22f, 12f) * metresToUnityUnits;
            for (int sign = -1; sign <= 1; sign += 2) {
                Vector3 near = start + direction * aimDistance + side * lateral * sign;
                CreateLocalMarking("Runway " + label + " aiming near " + sign,
                    near - side * barLength * 0.5f, near + side * barLength * 0.5f, markWidth * 1.4f);
                Vector3 far = end - direction * aimDistance + side * lateral * sign;
                CreateLocalMarking("Runway " + label + " aiming far " + sign,
                    far - side * barLength * 0.5f, far + side * barLength * 0.5f, markWidth * 1.4f);
            }
        }

        private void CreateLocalMarking(string objectName, Vector3 start, Vector3 end, float width) {
            CreateColoredLocalMarking(objectName, start, end, width, runwayMarkingColor);
        }

        private void CreateColoredLocalMarking(string objectName, Vector3 start, Vector3 end,
                                                float width, Color color) {
            GameObject child = new GameObject(objectName);
            child.transform.SetParent(transform, false);
            generated.Add(child);
            LineRenderer line = child.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.positionCount = 2;
            line.SetPosition(0, start);
            line.SetPosition(1, end);
            line.startWidth = Mathf.Max(0.05f, width);
            line.endWidth = line.startWidth;
            line.startColor = color;
            line.endColor = color;
            line.sharedMaterial = GetLineMaterial();
            line.numCapVertices = 1;
        }

        private void DrawParkingStandPaths(List<AirportPath> paths) {
            if (paths == null) return;
            for (int i = 0; i < paths.Count; i++) {
                AirportPath path = paths[i];
                if (path == null || path.points == null || path.points.Count < 2) continue;
                CreateLine("Parking lead-in " + i, path.points, false,
                    path.widthMetres > 0f ? path.widthMetres : 1.2f, parkingColor);

                // A short transverse stop bar marks the end of each stand lead-in.
                Vector3 previous = Project(path.points[path.points.Count - 2]);
                Vector3 end = Project(path.points[path.points.Count - 1]);
                Vector3 direction = end - previous;
                direction.y = 0f;
                if (direction.sqrMagnitude < 0.01f) continue;
                direction.Normalize();
                Vector3 side = new Vector3(-direction.z, 0f, direction.x);
                float halfBar = Mathf.Max(2f, path.widthMetres * 1.5f) * metresToUnityUnits;
                CreateLocalMarking("Parking stop bar " + i, end - side * halfBar,
                    end + side * halfBar, Mathf.Max(0.25f, metresToUnityUnits * 0.35f));
            }
        }

        private void DrawAirportPointMarkers() {
            DrawPointMarkers(layout.gates, "Gate", gateMarkerColor, pointMarkerRadiusMetres, false);
            DrawPointMarkers(layout.holdingPoints, "Holding point", holdingPointColor,
                pointMarkerRadiusMetres * 1.4f, false);
            DrawPointMarkers(layout.windsocks, "Windsock", windsockMarkerColor,
                pointMarkerRadiusMetres, true);
        }

        private void DrawPointMarkers(List<AirportNamedPoint> points, string prefix,
                                      Color color, float radiusMetres, bool vertical) {
            if (points == null) return;
            for (int i = 0; i < points.Count; i++) {
                AirportNamedPoint point = points[i];
                if (point == null) continue;
                Vector3 center = Project(point.position);
                center.y += 0.12f * metresToUnityUnits;
                float radius = radiusMetres * metresToUnityUnits;
                string label = string.IsNullOrEmpty(point.label) ? i.ToString() : point.label;
                if (vertical) {
                    Vector3 top = center + Vector3.up * (5f * metresToUnityUnits);
                    CreateColoredLocalMarking(prefix + " pole " + label, center, top,
                        Mathf.Max(0.12f, 0.18f * metresToUnityUnits), color);
                    Vector3 sockEnd = top + Vector3.forward * (2.5f * metresToUnityUnits);
                    CreateColoredLocalMarking(prefix + " sleeve " + label, top, sockEnd,
                        Mathf.Max(0.2f, 0.45f * metresToUnityUnits), color);
                } else {
                    CreateCircleMarker(prefix + " marker " + label, center, radius,
                        color, Mathf.Max(0.12f, 0.2f * metresToUnityUnits));
                    Vector3 across = Vector3.right * radius * 1.35f;
                    CreateColoredLocalMarking(prefix + " cross " + label,
                        center - across, center + across,
                        Mathf.Max(0.12f, 0.18f * metresToUnityUnits), color);
                }
            }
        }

        private void CreateCircleMarker(string objectName, Vector3 center, float radius,
                                        Color color, float width) {
            const int segments = 20;
            GameObject child = new GameObject(objectName);
            child.transform.SetParent(transform, false);
            generated.Add(child);
            LineRenderer line = child.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = segments;
            line.startWidth = width;
            line.endWidth = width;
            line.startColor = color;
            line.endColor = color;
            line.sharedMaterial = GetLineMaterial();
            for (int i = 0; i < segments; i++) {
                float angle = (Mathf.PI * 2f * i) / segments;
                line.SetPosition(i, center + new Vector3(Mathf.Cos(angle) * radius,
                    0f, Mathf.Sin(angle) * radius));
            }
        }

        private void DrawTaxiwayPaths(List<AirportPath> paths, string prefix,
                                      Color pavementColor, Color centerlineColor) {
            if (paths == null) return;
            for (int i = 0; i < paths.Count; i++) {
                AirportPath path = paths[i];
                if (path == null || path.points == null || path.points.Count < 2) continue;

                float width = path.widthMetres > 0f ? path.widthMetres : 12f;
                // Broad dark band represents pavement; the narrow colored line
                // represents the taxiway centerline, not the full pavement.
                CreateLine(prefix + " pavement " + i, path.points, false, width, pavementColor);
                CreateLine(prefix + " centerline " + i, path.points, false,
                    taxiwayCenterlineWidthMetres, centerlineColor);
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