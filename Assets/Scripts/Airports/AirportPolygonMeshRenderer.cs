using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace PilotSimulator.Airports {
    /// <summary>
    /// Builds lightweight visual meshes from simple airport polygons.
    /// Aprons become flat filled surfaces; terminals and hangars become
    /// low-detail extruded blocks. No colliders or flight logic are created.
    /// Polygon holes and self-intersections are intentionally unsupported.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AirportPolygonMeshRenderer : MonoBehaviour {
        [SerializeField] private AirportLayoutDefinition layout;
        [SerializeField] private double originLongitude;
        [SerializeField] private double originLatitude;
        [SerializeField] private bool useLayoutOrigin = true;
        [SerializeField, Min(0.001f)] private float metresToUnityUnits = 1f;
        [SerializeField, Min(0f)] private float apronSurfaceOffset = 0.035f;
        [SerializeField, Min(0.1f)] private float fallbackBuildingHeightMetres = 8f;
        [SerializeField] private Material apronMaterial;
        [SerializeField] private Material buildingMaterial;
        [SerializeField] private Color apronColor = new Color(0.34f, 0.35f, 0.36f, 1f);
        [SerializeField] private Color buildingColor = new Color(0.62f, 0.65f, 0.68f, 1f);
        [Header("Building facade details (visual only)")]
        [SerializeField] private bool drawFacadeWindows = true;
        [SerializeField] private Material windowMaterial;
        [SerializeField] private Color windowColor = new Color(0.16f, 0.34f, 0.46f, 1f);
        [SerializeField, Min(2f)] private float windowSpacingMetres = 9f;
        [SerializeField, Min(0.2f)] private float windowWidthMetres = 2.2f;
        [SerializeField, Min(0.2f)] private float windowHeightMetres = 1.5f;
        [SerializeField, Min(0.1f)] private float windowVerticalSpacingMetres = 3f;
        [SerializeField, Min(0f)] private float facadeInsetMetres = 0.035f;

        private readonly List<GameObject> generated = new List<GameObject>();
        private Material runtimeApronMaterial;
        private Material runtimeBuildingMaterial;
        private Material runtimeWindowMaterial;
        private const double EarthRadiusMetres = 6378137.0;
        private const double DegreesToRadians = System.Math.PI / 180.0;

        private void Start() { Rebuild(); }

        private void OnDestroy() {
            ClearGenerated();
            DestroyRuntimeMaterial(runtimeApronMaterial);
            DestroyRuntimeMaterial(runtimeBuildingMaterial);
            DestroyRuntimeMaterial(runtimeWindowMaterial);
        }

        [ContextMenu("Rebuild Airport Polygon Meshes")]
        public void Rebuild() {
            ClearGenerated();
            if (layout == null) {
                Debug.LogWarning("AirportPolygonMeshRenderer: no airport layout assigned.", this);
                return;
            }
            BuildPolygons(layout.aprons, "Apron", false);
            BuildPolygons(layout.terminals, "Terminal", true);
            BuildPolygons(layout.hangars, "Hangar", true);
        }

        private void BuildPolygons(List<AirportPolygon> polygons, string prefix, bool extrude) {
            if (polygons == null) return;
            for (int i = 0; i < polygons.Count; i++) {
                AirportPolygon polygon = polygons[i];
                if (polygon == null || polygon.outline == null || polygon.outline.Count < 3) continue;
                List<Vector3> points = new List<Vector3>(polygon.outline.Count);
                for (int p = 0; p < polygon.outline.Count; p++) points.Add(Project(polygon.outline[p]));
                RemoveDuplicateClosingPoint(points);
                if (points.Count < 3) continue;

                List<int> triangles;
                if (!TryTriangulate(points, out triangles)) {
                    Debug.LogWarning(prefix + " polygon " + i + " (" + polygon.label +
                        ") could not be triangulated; skipped. Check for self-intersections or holes.", this);
                    continue;
                }

                float height = extrude
                    ? Mathf.Max(0.1f, polygon.heightMetres > 0f
                        ? polygon.heightMetres : fallbackBuildingHeightMetres) * metresToUnityUnits
                    : Mathf.Max(0f, apronSurfaceOffset * metresToUnityUnits);
                Mesh mesh = CreatePolygonMesh(points, triangles, height, extrude);
                GameObject child = new GameObject(prefix + " mesh " +
                    (string.IsNullOrEmpty(polygon.label) ? i.ToString() : polygon.label));
                child.transform.SetParent(transform, false);
                generated.Add(child);
                MeshFilter filter = child.AddComponent<MeshFilter>();
                filter.sharedMesh = mesh;
                MeshRenderer renderer = child.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = extrude ? GetBuildingMaterial() : GetApronMaterial();
                if (extrude && drawFacadeWindows) BuildFacadeWindows(points, height, child.transform, prefix, i);
            }
        }

        private Mesh CreatePolygonMesh(List<Vector3> points, List<int> topTriangles,
                                       float height, bool extrude) {
            Mesh mesh = new Mesh();
            mesh.name = extrude ? "Airport building polygon" : "Airport apron polygon";
            List<Vector3> vertices = new List<Vector3>();
            List<int> indices = new List<int>();

            // Determine polygon winding so top faces point upward and
            // extruded side faces point outward. Keep one face per surface:
            // duplicating opposite triangles on shared vertices cancels normals.
            float signedArea = 0f;
            for (int i = 0; i < points.Count; i++) {
                Vector3 a = points[i], b = points[(i + 1) % points.Count];
                signedArea += a.x * b.z - b.x * a.z;
            }
            bool reverse = signedArea > 0f;
            for (int i = 0; i < points.Count; i++) {
                Vector3 v = points[i];
                v.y += height;
                vertices.Add(v);
            }
            for (int i = 0; i < topTriangles.Count; i += 3) {
                int a = topTriangles[i], b = topTriangles[i + 1], c = topTriangles[i + 2];
                if (reverse) { indices.Add(c); indices.Add(b); indices.Add(a); }
                else { indices.Add(a); indices.Add(b); indices.Add(c); }
            }

            if (extrude) {
                for (int i = 0; i < points.Count; i++) {
                    int next = (i + 1) % points.Count;
                    int baseIndex = vertices.Count;
                    vertices.Add(points[i]);
                    vertices.Add(points[next]);
                    Vector3 topA = points[i]; topA.y += height;
                    Vector3 topB = points[next]; topB.y += height;
                    vertices.Add(topA);
                    vertices.Add(topB);
                    if (reverse) {
                        indices.Add(baseIndex); indices.Add(baseIndex + 1); indices.Add(baseIndex + 2);
                        indices.Add(baseIndex + 1); indices.Add(baseIndex + 3); indices.Add(baseIndex + 2);
                    } else {
                        indices.Add(baseIndex); indices.Add(baseIndex + 2); indices.Add(baseIndex + 1);
                        indices.Add(baseIndex + 1); indices.Add(baseIndex + 2); indices.Add(baseIndex + 3);
                    }
                }
            }

            mesh.SetVertices(vertices);
            mesh.SetTriangles(indices, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }


        private void BuildFacadeWindows(List<Vector3> points, float buildingHeight,
                                        Transform parent, string prefix, int polygonIndex) {
            if (buildingHeight < windowHeightMetres * metresToUnityUnits + 0.5f) return;
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            float spacing = Mathf.Max(2f, windowSpacingMetres) * metresToUnityUnits;
            float paneWidth = Mathf.Min(windowWidthMetres * metresToUnityUnits, spacing * 0.65f);
            float paneHeight = windowHeightMetres * metresToUnityUnits;
            float verticalStep = Mathf.Max(windowVerticalSpacingMetres * metresToUnityUnits,
                                           paneHeight + 0.3f * metresToUnityUnits);
            float inset = Mathf.Max(0.005f, facadeInsetMetres * metresToUnityUnits);
            float signedArea = 0f;
            for (int i = 0; i < points.Count; i++) {
                Vector3 a = points[i], b = points[(i + 1) % points.Count];
                signedArea += a.x * b.z - b.x * a.z;
            }
            bool positiveWinding = signedArea > 0f;
            int rows = Mathf.Clamp(Mathf.FloorToInt((buildingHeight - 1.2f * metresToUnityUnits) /
                                                    verticalStep), 1, 8);
            for (int edge = 0; edge < points.Count; edge++) {
                Vector3 a = points[edge], b = points[(edge + 1) % points.Count];
                Vector3 direction = b - a;
                direction.y = 0f;
                float edgeLength = direction.magnitude;
                if (edgeLength < paneWidth * 1.5f) continue;
                direction.Normalize();
                Vector3 outward = positiveWinding
                    ? new Vector3(direction.z, 0f, -direction.x)
                    : new Vector3(-direction.z, 0f, direction.x);
                int columns = Mathf.Clamp(Mathf.FloorToInt(edgeLength / spacing), 1, 80);
                float usedWidth = (columns - 1) * spacing;
                float startOffset = (edgeLength - usedWidth) * 0.5f;
                for (int row = 0; row < rows; row++) {
                    float y = metresToUnityUnits + row * verticalStep;
                    if (y + paneHeight > buildingHeight - 0.25f * metresToUnityUnits) break;
                    for (int column = 0; column < columns; column++) {
                        Vector3 center = a + direction * (startOffset + column * spacing);
                        center += Vector3.up * y + outward * inset;
                        int baseIndex = vertices.Count;
                        Vector3 left = direction * (paneWidth * 0.5f);
                        Vector3 up = Vector3.up * paneHeight;
                        vertices.Add(center - left);
                        vertices.Add(center + left);
                        vertices.Add(center - left + up);
                        vertices.Add(center + left + up);
                        if (positiveWinding) {
                            triangles.Add(baseIndex); triangles.Add(baseIndex + 2); triangles.Add(baseIndex + 1);
                            triangles.Add(baseIndex + 1); triangles.Add(baseIndex + 2); triangles.Add(baseIndex + 3);
                        } else {
                            triangles.Add(baseIndex); triangles.Add(baseIndex + 1); triangles.Add(baseIndex + 2);
                            triangles.Add(baseIndex + 1); triangles.Add(baseIndex + 3); triangles.Add(baseIndex + 2);
                        }
                    }
                }
            }
            if (vertices.Count == 0) return;
            Mesh mesh = new Mesh();
            mesh.name = prefix + " facade windows " + polygonIndex;
            if (vertices.Count > 65535) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            GameObject detail = new GameObject(prefix + " facade windows " + polygonIndex);
            detail.transform.SetParent(parent, false);
            generated.Add(detail);
            MeshFilter filter = detail.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;
            MeshRenderer renderer = detail.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = GetWindowMaterial();
        }

        private Material GetWindowMaterial() {
            if (windowMaterial != null) return windowMaterial;
            if (runtimeWindowMaterial == null)
                runtimeWindowMaterial = CreateRuntimeMaterial("Airport Facade Glass", windowColor);
            return runtimeWindowMaterial;
        }

        private static void RemoveDuplicateClosingPoint(List<Vector3> points) {
            if (points.Count > 2 && (points[0] - points[points.Count - 1]).sqrMagnitude < 0.000001f)
                points.RemoveAt(points.Count - 1);
        }

        // Ear clipping for simple, non-self-intersecting polygons projected to XZ.
        private static bool TryTriangulate(List<Vector3> points, out List<int> triangles) {
            triangles = new List<int>();
            int count = points.Count;
            if (count < 3) return false;
            float area = 0f;
            for (int i = 0; i < count; i++) {
                Vector3 a = points[i], b = points[(i + 1) % count];
                area += a.x * b.z - b.x * a.z;
            }
            if (Mathf.Abs(area) < 0.0001f) return false;
            float orientation = area > 0f ? 1f : -1f;
            List<int> remaining = new List<int>();
            for (int i = 0; i < count; i++) remaining.Add(i);

            int guard = count * count;
            while (remaining.Count > 3 && guard-- > 0) {
                bool clipped = false;
                for (int i = 0; i < remaining.Count; i++) {
                    int prev = remaining[(i - 1 + remaining.Count) % remaining.Count];
                    int current = remaining[i];
                    int next = remaining[(i + 1) % remaining.Count];
                    if (Cross2(points[prev], points[current], points[next]) * orientation <= 0.00001f)
                        continue;
                    bool contains = false;
                    for (int j = 0; j < remaining.Count; j++) {
                        int candidate = remaining[j];
                        if (candidate == prev || candidate == current || candidate == next) continue;
                        if (PointInTriangle(points[candidate], points[prev], points[current],
                                            points[next], orientation)) {
                            contains = true;
                            break;
                        }
                    }
                    if (contains) continue;
                    triangles.Add(prev); triangles.Add(current); triangles.Add(next);
                    remaining.RemoveAt(i);
                    clipped = true;
                    break;
                }
                if (!clipped) return false;
            }
            if (remaining.Count != 3) return false;
            triangles.Add(remaining[0]); triangles.Add(remaining[1]); triangles.Add(remaining[2]);
            return true;
        }

        private static float Cross2(Vector3 a, Vector3 b, Vector3 c) {
            return (b.x - a.x) * (c.z - a.z) - (b.z - a.z) * (c.x - a.x);
        }

        private static bool PointInTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c,
                                            float orientation) {
            const float epsilon = 0.00001f;
            float ab = Cross2(a, b, p) * orientation;
            float bc = Cross2(b, c, p) * orientation;
            float ca = Cross2(c, a, p) * orientation;
            return ab >= -epsilon && bc >= -epsilon && ca >= -epsilon;
        }

        private Vector3 Project(GeoCoordinate coordinate) {
            double longitude = useLayoutOrigin ? layout.defaultOriginLongitude : originLongitude;
            double latitude = useLayoutOrigin ? layout.defaultOriginLatitude : originLatitude;
            double latitudeRadians = latitude * DegreesToRadians;
            double x = (coordinate.longitude - longitude) * DegreesToRadians *
                       EarthRadiusMetres * System.Math.Cos(latitudeRadians);
            double z = (coordinate.latitude - latitude) * DegreesToRadians * EarthRadiusMetres;
            return new Vector3((float)(x * metresToUnityUnits), 0f,
                               (float)(z * metresToUnityUnits));
        }

        private Material GetApronMaterial() {
            if (apronMaterial != null) return apronMaterial;
            if (runtimeApronMaterial == null)
                runtimeApronMaterial = CreateRuntimeMaterial("Airport Apron", apronColor);
            return runtimeApronMaterial;
        }

        private Material GetBuildingMaterial() {
            if (buildingMaterial != null) return buildingMaterial;
            if (runtimeBuildingMaterial == null)
                runtimeBuildingMaterial = CreateRuntimeMaterial("Airport Buildings", buildingColor);
            return runtimeBuildingMaterial;
        }

        private static Material CreateRuntimeMaterial(string materialName, Color color) {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader == null) return null;
            Material material = new Material(shader);
            material.name = materialName;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
            return material;
        }

        private void ClearGenerated() {
            for (int i = 0; i < generated.Count; i++) {
                GameObject item = generated[i];
                if (item == null) continue;
                MeshFilter filter = item.GetComponent<MeshFilter>();
                if (filter != null && filter.sharedMesh != null) {
                    if (Application.isPlaying) Destroy(filter.sharedMesh);
                    else DestroyImmediate(filter.sharedMesh);
                }
                if (Application.isPlaying) Destroy(item);
                else DestroyImmediate(item);
            }
            generated.Clear();
        }

        private void DestroyRuntimeMaterial(Material material) {
            if (material == null) return;
            if (Application.isPlaying) Destroy(material);
            else DestroyImmediate(material);
        }
    }
}