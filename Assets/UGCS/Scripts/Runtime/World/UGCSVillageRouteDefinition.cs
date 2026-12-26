using System;
using System.Collections.Generic;
using UnityEngine;

namespace UGCS.World
{
    [CreateAssetMenu(fileName = "VillageRoute", menuName = "UGCS/World/Village Route Definition")]
    public sealed class UGCSVillageRouteDefinition : ScriptableObject
    {
        [Serializable]
        public sealed class RoutePoint
        {
            public string label = "Route point";
            public Vector3 localPosition;
            [Min(0f)] public float roadWidth = 4f;
            public bool isStop;
        }

        [Serializable]
        public sealed class Landmark
        {
            public string landmarkName;
            public LandmarkKind kind;
            public Vector3 localPosition;
            [TextArea] public string visualNotes;
        }

        public enum LandmarkKind
        {
            Mosque,
            StoneHouse,
            ModernHouse,
            Terraces,
            LargeTree,
            UtilityPole,
            WaterPipe,
            RockFormation,
            ValleyEdge,
            Other
        }

        [Header("Reference provenance")]
        [Tooltip("Enable only after points have been traced from the user's actual marked route image.")]
        public bool tracedFromUserReference;
        public string referenceDescription = "الهجر بني الطربي - route reference pending";
        [TextArea] public string tracingNotes;

        [Header("Route")]
        public List<RoutePoint> points = new List<RoutePoint>();
        public bool loopRoute;
        [Min(0.1f)] public float defaultRoadWidth = 4f;

        [Header("Village landmarks")]
        public List<Landmark> landmarks = new List<Landmark>();

        public bool Validate(out string report)
        {
            var issues = new List<string>();
            if (points == null || points.Count < 2)
                issues.Add("Add at least two traced route points.");
            else
            {
                for (int i = 0; i < points.Count; i++)
                {
                    if (points[i] == null)
                    {
                        issues.Add("Route point " + i + " is null.");
                        continue;
                    }
                    if (points[i].roadWidth <= 0f)
                        issues.Add("Route point " + i + " has a non-positive road width.");
                    if (i > 0 && points[i - 1] != null &&
                        Vector3.Distance(points[i - 1].localPosition, points[i].localPosition) < 0.05f)
                        issues.Add("Route points " + (i - 1) + " and " + i + " are almost identical.");
                }
            }

            if (!tracedFromUserReference)
                issues.Add("Route is not marked as traced from the user's actual reference; do not use it as the final village road.");
            if (landmarks == null || landmarks.Count == 0)
                issues.Add("No village landmarks have been authored.");

            report = issues.Count == 0
                ? "Route data checks passed. This does not replace visual comparison with the source reference or in-game testing."
                : string.Join("\n", issues);
            return issues.Count == 0;
        }
    }
}
