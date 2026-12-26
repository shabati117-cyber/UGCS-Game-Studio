using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace UGCS.World
{
    /// <summary>
    /// Builds a road mesh only from authored route points. It never invents route coordinates.
    /// Assign a road material and explicitly invoke Build Road Mesh From Route in the Inspector.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
    public sealed class UGCSVillageRoadMeshBuilder : MonoBehaviour
    {
        [SerializeField] private UGCSVillageRouteDefinition route;
        [SerializeField] private Material roadMaterial;
        [SerializeField, Min(1)] private int subdivisionsPerSegment = 8;
        [SerializeField, Min(0f)] private float surfaceOffset = 0.04f;

        [ContextMenu("Build Road Mesh From Route")]
        public void BuildRoadMeshFromRoute()
        {
            if (route == null)
            {
                Debug.LogError("[UGCS] Assign a Village Route Definition before building the road.", this);
                return;
            }

            if (route.points == null || route.points.Count < 2)
            {
                Debug.LogError("[UGCS] The route needs at least two authored points.", this);
                return;
            }

            if (roadMaterial == null)
            {
                Debug.LogError("[UGCS] Assign a road material before building the road.", this);
                return;
            }

            Mesh mesh = CreateRoadMesh(route);
            if (mesh == null || mesh.vertexCount < 4)
            {
                Debug.LogError("[UGCS] Road mesh generation failed. Check the route point data.", this);
                return;
            }

            MeshFilter filter = GetComponent<MeshFilter>();
            MeshCollider roadCollider = GetComponent<MeshCollider>();
            Mesh oldMesh = filter.sharedMesh;
            filter.sharedMesh = mesh;
            roadCollider.sharedMesh = null;
            roadCollider.sharedMesh = mesh;
            GetComponent<MeshRenderer>().sharedMaterial = roadMaterial;

#if UNITY_EDITOR
            if (oldMesh != null)
                DestroyImmediate(oldMesh);
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.EditorUtility.SetDirty(filter);
            UnityEditor.EditorUtility.SetDirty(roadCollider);
#else
            if (oldMesh != null)
                Destroy(oldMesh);
#endif
        }

        private Mesh CreateRoadMesh(UGCSVillageRouteDefinition definition)
        {
            var centers = new List<Vector3>();
            var widths = new List<float>();
            int count = definition.points.Count;
            int segmentCount = definition.loopRoute ? count : count - 1;

            for (int segment = 0; segment < segmentCount; segment++)
            {
                int a = segment;
                int b = (segment + 1) % count;
                Vector3 p0 = definition.points[Mathf.Max(a - 1, 0)].localPosition;
                Vector3 p1 = definition.points[a].localPosition;
                Vector3 p2 = definition.points[b].localPosition;
                Vector3 p3 = definition.points[definition.loopRoute ? (b + 1) % count : Mathf.Min(b + 1, count - 1)].localPosition;

                float w1 = Mathf.Max(0.1f, definition.points[a].roadWidth > 0f ? definition.points[a].roadWidth : definition.defaultRoadWidth);
                float w2 = Mathf.Max(0.1f, definition.points[b].roadWidth > 0f ? definition.points[b].roadWidth : definition.defaultRoadWidth);

                for (int step = 0; step < subdivisionsPerSegment; step++)
                {
                    float t = step / (float)subdivisionsPerSegment;
                    centers.Add(CatmullRom(p0, p1, p2, p3, t));
                    widths.Add(Mathf.Lerp(w1, w2, t));
                }
            }

            if (!definition.loopRoute)
            {
                centers.Add(definition.points[count - 1].localPosition);
                widths.Add(Mathf.Max(0.1f, definition.points[count - 1].roadWidth));
            }
            else if (centers.Count > 1)
            {
                centers.Add(centers[0]);
                widths.Add(widths[0]);
            }

            if (centers.Count < 2) return null;

            var vertices = new Vector3[centers.Count * 2];
            var uvs = new Vector2[vertices.Length];
            var triangles = new int[(centers.Count - 1) * 6];
            float distance = 0f;

            for (int i = 0; i < centers.Count; i++)
            {
                Vector3 tangent;
                if (i == 0) tangent = centers[1] - centers[0];
                else if (i == centers.Count - 1) tangent = centers[i] - centers[i - 1];
                else tangent = centers[i + 1] - centers[i - 1];

                tangent.y = 0f;
                if (tangent.sqrMagnitude < 0.0001f) tangent = Vector3.forward;
                tangent.Normalize();
                Vector3 side = Vector3.Cross(Vector3.up, tangent).normalized;
                float halfWidth = widths[i] * 0.5f;

                vertices[i * 2] = centers[i] - side * halfWidth + Vector3.up * surfaceOffset;
                vertices[i * 2 + 1] = centers[i] + side * halfWidth + Vector3.up * surfaceOffset;

                if (i > 0) distance += Vector3.Distance(centers[i - 1], centers[i]);
                uvs[i * 2] = new Vector2(0f, distance * 0.1f);
                uvs[i * 2 + 1] = new Vector2(1f, distance * 0.1f);

                if (i < centers.Count - 1)
                {
                    int tri = i * 6;
                    int v = i * 2;
                    triangles[tri] = v;
                    triangles[tri + 1] = v + 2;
                    triangles[tri + 2] = v + 1;
                    triangles[tri + 3] = v + 1;
                    triangles[tri + 4] = v + 2;
                    triangles[tri + 5] = v + 3;
                }
            }

            var mesh = new Mesh { name = "UGCS_Authored_Village_Road" };
            if (vertices.Length > 65535) mesh.indexFormat = IndexFormat.UInt32;
            mesh.vertices = vertices;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;
            return 0.5f * ((2f * p1) + (-p0 + p2) * t +
                           (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                           (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
        }
    }
}
