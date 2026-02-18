using UnityEngine;
using System.Collections.Generic;

public class ContactManifoldGenerator
{
    private struct Face
    {
        public Vector3 normal;
        public List<Vector3> vertices;
        public Face(Vector3 n, List<Vector3> verts) { normal = n; vertices = verts; }
    }

    private List<Vector3> contactPoints = new List<Vector3>();
    private Vector3 collisionNormal;

    public int maxContactPoints = 2;

    public List<Vector3> GetContactManifold(PE_Collider colliderA, PE_Collider colliderB, Vector3 collisionNormal)
    {
        this.collisionNormal = collisionNormal;
        contactPoints.Clear();

        List<Face> facesA = BuildFacesFromCollider(colliderA);
        List<Face> facesB = BuildFacesFromCollider(colliderB);

        if (facesA.Count == 0 || facesB.Count == 0)
        {
            return contactPoints;
        }

        Face referenceFace = default;
        float maxDot = float.NegativeInfinity;
        foreach (var face in facesA)
        {
            float dot = Vector3.Dot(face.normal, collisionNormal);
            if (dot > maxDot)
            {
                maxDot = dot;
                referenceFace = new Face(face.normal, new List<Vector3>(face.vertices));
            }
        }

        Face incidentFace = default;
        float minDot = float.PositiveInfinity;
        Vector3 invNormal = -collisionNormal;
        foreach (var face in facesB)
        {
            float dot = Vector3.Dot(face.normal, invNormal);
            if (dot < minDot)
            {
                minDot = dot;
                incidentFace = new Face(face.normal, new List<Vector3>(face.vertices));
            }
        }

        List<Vector3> clipPolygon = new List<Vector3>(incidentFace.vertices);

        Vector3 refFaceCenter = Vector3.zero;
        foreach (Vector3 v in referenceFace.vertices)
        {
            refFaceCenter += v;
        }
        refFaceCenter /= referenceFace.vertices.Count;

        int refCount = referenceFace.vertices.Count;
        for (int i = 0; i < refCount; i++)
        {
            Vector3 v1 = referenceFace.vertices[i];
            Vector3 v2 = referenceFace.vertices[(i + 1) % refCount];

            Vector3 edgeDir = v2 - v1;

            Vector3 planeNormal = Vector3.Cross(referenceFace.normal, edgeDir);
            planeNormal.Normalize();

            if (Vector3.Dot(planeNormal, refFaceCenter - v1) > 0f)
            {
                planeNormal = -planeNormal;
            }
            float planeDist = Vector3.Dot(planeNormal, v1);

            List<Vector3> clipped = new List<Vector3>();
            int count = clipPolygon.Count;
            for (int j = 0; j < count; j++)
            {
                Vector3 A = clipPolygon[j];
                Vector3 B = clipPolygon[(j + 1) % count];

                float da = Vector3.Dot(planeNormal, A) - planeDist;
                float db = Vector3.Dot(planeNormal, B) - planeDist;

                bool isAInside = da <= 0f;
                bool isBInside = db <= 0f;

                if (isAInside)
                {
                    clipped.Add(A);
                }

                if (isAInside ^ isBInside)
                {
                    float t = da / (da - db);
                    Vector3 intersection = A + t * (B - A);
                    clipped.Add(intersection);
                }
            }

            clipPolygon = clipped;

            if (clipPolygon.Count == 0)
            {
                break;
            }
        }

        Vector3 refNormal = referenceFace.normal;
        Vector3 supportPos = colliderA.GetFurthestPointInDirection(refNormal);
        Vector3 supportNeg = colliderA.GetFurthestPointInDirection(-refNormal);

        float maxDepth = Vector3.Dot(refNormal, supportPos - supportNeg);

        float threshold = maxDepth ;

        foreach (Vector3 p in clipPolygon)
        {
            float penetration = -Vector3.Dot(refNormal, p - referenceFace.vertices[0]);

            if (penetration < threshold)
            {
                contactPoints.Add(p);
            }
        }

        /*if (contactPoints.Count > maxContactPoints)
        {
            contactPoints = ReduceContactPoints(contactPoints, maxContactPoints, collisionNormal);
        }*/

        return contactPoints;
    }
    private List<Vector3> ReduceContactPoints(List<Vector3> points, int maxPoints, Vector3 normal)
    {
        if (points.Count <= maxPoints)
            return points;

        Vector3 axisX = Vector3.Cross(normal, Vector3.up);
        if (axisX.sqrMagnitude < 1e-6f)
            axisX = Vector3.Cross(normal, Vector3.right);
        axisX.Normalize();
        Vector3 axisY = Vector3.Cross(normal, axisX);

        Vector3 avg = Vector3.zero;
        foreach (var p in points) avg += p;
        avg /= points.Count;

        List<Vector2> points2D = new List<Vector2>(points.Count);
        for (int i = 0; i < points.Count; i++)
        {
            Vector3 r = points[i] - avg;
            float x = Vector3.Dot(r, axisX);
            float y = Vector3.Dot(r, axisY);
            points2D.Add(new Vector2(x, y));
        }

        List<int> hullIndices = Compute2DHullIndices(points2D);


        if (hullIndices.Count <= maxPoints)
        {

            List<Vector3> result = new List<Vector3>();
            foreach (int idx in hullIndices)
            {
                Vector2 pt2 = points2D[idx];
                Vector3 p3 = avg + pt2.x * axisX + pt2.y * axisY;
                result.Add(p3);
            }
            return result;
        }
        else
        {
            List<Vector3> final4 = new List<Vector3>();
            int step = hullIndices.Count / maxPoints;
            for (int i = 0; i < hullIndices.Count && final4.Count < maxPoints; i += step)
            {
                int idx = hullIndices[i];
                Vector2 pt2 = points2D[idx];
                Vector3 p3 = avg + pt2.x * axisX + pt2.y * axisY;
                final4.Add(p3);
            }
            return final4;
        }
    }


        private List<Face> BuildFacesFromCollider(PE_Collider collider)
    {
        List<Face> faces = new List<Face>();
        if (collider == null || collider.mesh == null || collider.mesh.sharedMesh == null)
            return faces;

        Mesh mesh = collider.mesh.sharedMesh;
        Vector3[] localVerts = mesh.vertices;
        int[] triangles = mesh.triangles;
        Transform t = collider.mesh.transform;

        Vector3[] worldVerts = new Vector3[localVerts.Length];
        for (int i = 0; i < localVerts.Length; i++)
        {
            worldVerts[i] = t.TransformPoint(localVerts[i]);
        }

        float normalEpsilon = 0.001f;
        float distEpsilon = 0.01f;

        var planeGroups = new List<(Vector3 planeNormal, float planeDist, List<Vector3> polygon)>();

        for (int i = 0; i < triangles.Length; i += 3)
        {
            Vector3 v1 = worldVerts[triangles[i]];
            Vector3 v2 = worldVerts[triangles[i + 1]];
            Vector3 v3 = worldVerts[triangles[i + 2]];

            Vector3 normal = Vector3.Cross(v2 - v1, v3 - v1).normalized;

            float planeDist = Vector3.Dot(normal, v1);

            bool merged = false;
            for (int k = 0; k < planeGroups.Count; k++)
            {
                var (grpNormal, grpDist, grpPolygon) = planeGroups[k];

                if (Vector3.Dot(grpNormal, normal) > 1.0f - normalEpsilon)
                {
                    if (Mathf.Abs(grpDist - planeDist) < distEpsilon)
                    {
                        grpPolygon.Add(v1);
                        grpPolygon.Add(v2);
                        grpPolygon.Add(v3);
                        planeGroups[k] = (grpNormal, grpDist, grpPolygon);
                        merged = true;
                        break;
                    }
                }
            }

            if (!merged)
            {
                var poly = new List<Vector3>() { v1, v2, v3 };
                planeGroups.Add((normal, planeDist, poly));
            }
        }

        foreach (var (planeNormal, planeDist, polyVerts) in planeGroups)
        {
            List<Vector3> hull = ComputeConvexHullOnPlane(polyVerts, planeNormal);

            faces.Add(new Face(planeNormal, hull));
        }

        return faces;
    }


    public List<Vector3> ComputeConvexHullOnPlane(List<Vector3> points, Vector3 planeNormal)
    {
        if (points == null || points.Count < 3)
            return new List<Vector3>(points);

        planeNormal = planeNormal.normalized;

        Vector3 u, v, n = planeNormal;
        {
            Vector3 temp = Mathf.Abs(Vector3.Dot(n, Vector3.up)) < 0.99f ? Vector3.up : Vector3.right;
            u = Vector3.Cross(n, temp).normalized;
            v = Vector3.Cross(n, u);
        }

        Vector3 average = Vector3.zero;
        foreach (Vector3 p in points)
            average += p;
        average /= points.Count;

        var points2D = new List<Vector2>(points.Count);
        foreach (var p in points)
        {
            Vector3 r = p - average;
            float x = Vector3.Dot(r, u);
            float y = Vector3.Dot(r, v);
            points2D.Add(new Vector2(x, y));
        }

        List<int> hullIndices = Compute2DHullIndices(points2D);

        List<Vector3> hull3D = new List<Vector3>(hullIndices.Count);
        foreach (int idx in hullIndices)
        {
            Vector2 pt2 = points2D[idx];
            Vector3 p3 = average + pt2.x * u + pt2.y * v;
            hull3D.Add(p3);
        }

        return hull3D;
    }

    public static List<int> Compute2DHullIndices(List<Vector2> points2D)
    {
        List<int> hull = new List<int>();
        if (points2D.Count < 3)
        {
            for (int i = 0; i < points2D.Count; i++)
                hull.Add(i);
            return hull;
        }

        int leftmost = 0;
        for (int i = 1; i < points2D.Count; i++)
        {
            if (points2D[i].x < points2D[leftmost].x ||
               (Mathf.Abs(points2D[i].x - points2D[leftmost].x) < 1e-5f
                && points2D[i].y < points2D[leftmost].y))
            {
                leftmost = i;
            }
        }

        int start = leftmost;
        int current = start;
        do
        {
            hull.Add(current);
            if (hull.Count > 100)
                break;

            int next = (current + 1) % points2D.Count;
            for (int i = 0; i < points2D.Count; i++)
            {
                float cross = Cross2D(points2D[current], points2D[next], points2D[i]);
                if (cross < 0f)
                {
                    next = i;
                }
                else if (Mathf.Abs(cross) < 1e-5f)
                {
                    float distCurrentNext = (points2D[next] - points2D[current]).sqrMagnitude;
                    float distCurrentI = (points2D[i] - points2D[current]).sqrMagnitude;
                    if (distCurrentI > distCurrentNext)
                        next = i;
                }
            }

            current = next;
        }
        while (current != start);

        return hull;
    }

    public static float Cross2D(Vector2 p0, Vector2 p1, Vector2 p2)
    {
        return (p1.x - p0.x) * (p2.y - p0.y)
             - (p1.y - p0.y) * (p2.x - p0.x);
    }

    public static bool IsPointInConvexPolygon(Vector2 point, List<Vector2> points, List<int> hull)
    {

        for (int i = 0; i < hull.Count; i++)
        {
            Vector2 A = points[hull[i]];
            Vector2 B = points[hull[(i + 1) % hull.Count]];

            float cross = Cross2D(A, B, point);
            if (cross < 0f)
            {
                return false;
            }
        }
        return true;
    }
}
