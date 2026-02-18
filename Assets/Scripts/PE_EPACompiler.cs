using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public struct CollisionPoints
{
    public Vector3 Normal;
    public float PenetrationDepth;
    public List<Vector3> points;
}

public class PE_EPACompiler
{
    int maxIteration = 500;
    float accuracy = 0.001f;

    public CollisionPoints EPACompile(List<Vector3> simplex, PE_Collider colliderA, PE_Collider colliderB)
    {
        int iteration = 0;
        List<Vector3> polytope = new List<Vector3>(simplex.ToArray());

        List<int> faces = new List<int>{
            0, 1, 2,
            0, 3, 1,
            0, 2, 3,
            1, 3, 2
        };
        
        List<Vector4> normals;
        int minFace;
        (normals, minFace) = GetFaceNormals(polytope, faces);

        Vector3 minNormal = new Vector3();
        float minDistance = float.MaxValue;
        float lastMinDistance = 0f;

        while (minDistance == float.MaxValue && iteration < maxIteration)
        {
            Vector4 vec4 = normals[minFace];
            minNormal = new Vector3(vec4.x, vec4.y, vec4.z);
            minDistance = normals[minFace].w;
            lastMinDistance = minDistance;

            Vector3 support = Support(colliderA, colliderB, minNormal);
            float sDistance = Vector3.Dot(minNormal, support);

            if (Mathf.Abs(sDistance - minDistance) > accuracy)
            {
                minDistance = float.MaxValue;

                List<(int, int)> uniqueEdges = new List<(int, int)>();

                for (int i = 0; i < normals.Count; i++)
                {
                    if (Vector3.Dot(normals[i], support) > 0)
                    {
                        int f = i * 3;

                        AddIfUniqueEdge(uniqueEdges, faces, f, f + 1);
                        AddIfUniqueEdge(uniqueEdges, faces, f + 1, f + 2);
                        AddIfUniqueEdge(uniqueEdges, faces, f + 2, f);

                        faces.RemoveRange(f, 3);
                        normals.RemoveAt(i);

                        i--;
                    }
                }

                List<int> newFaces = new List<int>();
                foreach ((int, int) edge in uniqueEdges)
                {
                    newFaces.Add(edge.Item1);
                    newFaces.Add(edge.Item2);
                    newFaces.Add(polytope.Count);
                }

                polytope.Add(support);

                List<Vector4> newNormals;
                int newMinFace;
                (newNormals, newMinFace) = GetFaceNormals(polytope, newFaces);

                float oldMinDistance = float.MaxValue;
                for (int i = 0; i < normals.Count; i++)
                {
                    if (normals[i].w < oldMinDistance)
                    {
                        oldMinDistance = normals[i].w;
                        minFace = i;
                    }
                }

                if (newNormals[newMinFace].w < oldMinDistance)
                {
                    minFace = newMinFace + normals.Count;
                }

                faces.AddRange(newFaces);
                normals.AddRange(newNormals);
            }

            iteration++;
        }

        if (minDistance == float.MaxValue) minDistance = lastMinDistance;

        CollisionPoints points;
        if (Vector3.Dot(minNormal.normalized, (colliderA.transform.position - colliderB.transform.position).normalized) < 0)
            points.Normal = -minNormal;
        else
            points.Normal = minNormal;

        //points.PointColliderA = colliderA.GetFurthestPointInDirection(points.Normal);
        //points.PointColliderB = colliderB.GetFurthestPointInDirection(-points.Normal);
        points.points = new List<Vector3>();
        points.PenetrationDepth = minDistance ;

        return points;
    }

    (List<Vector4>, int) GetFaceNormals(List<Vector3> polytope, List<int> faces)
    {
        List<Vector4> normals = new List<Vector4>();
        int minTriangle = 0;
        float minDistance = float.MaxValue;

        for (int i = 0; i<faces.Count; i += 3)
        {
            Vector3 a = polytope[faces[i]];
            Vector3 b = polytope[faces[i + 1]];
            Vector3 c = polytope[faces[i + 2]];

            Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
            float distance = Vector3.Dot(normal, a);

            if (distance< 0)
            {
                normal *= -1;
                distance *= -1;
            }

            normals.Add(new Vector4(normal.x, normal.y, normal.z, distance));

            if (distance < minDistance)
            {
                minTriangle = i / 3;
                minDistance = distance;
            }
        }

        return (normals, minTriangle);
    }

    void AddIfUniqueEdge(List<(int, int)> edges, List<int> faces, int a, int b)
    {
        (int, int) edge = new(faces[b], faces[a]);

        if (edges.Contains(edge))
        {
            edges.Remove(edge);
        }
        else
        {
            edges.Add(new(faces[a], faces[b]));
        }
    }

    Vector3 Support(PE_Collider colliderA, PE_Collider colliderB, Vector3 normal)
    {
        return colliderA.GetFurthestPointInDirection(normal) - colliderB.GetFurthestPointInDirection(-normal);
    }
}
