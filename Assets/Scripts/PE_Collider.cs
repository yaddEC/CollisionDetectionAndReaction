using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

[ExecuteAlways]
public class PE_Collider : MonoBehaviour
{
    public MeshFilter mesh;
    public Vector3 bounds;
    public Renderer Rrenderer;
    public Color collColor;
    public bool isCylinder;// just to check for the game, nothing else
    public List<PE_Collider> collidesWith;
    private bool onPlay = false;
    
    // Start is called before the first frame update
    void Awake()
    {
        onPlay=true;
        collColor = Color.blue;
        Rrenderer = GetComponent<Renderer>();

        mesh = GetComponent<MeshFilter>();
    }

    // Update is called once per frame

    void Update()
    {
      
    }


    public void OnDrawGizmos()
    {
        if (!onPlay) return;
        bounds = GetComponent<Renderer>().bounds.extents;
        Gizmos.matrix = Matrix4x4.identity;
        Gizmos.color = collColor;

        Gizmos.DrawWireCube(Rrenderer.bounds.center, bounds * 2);

    }

    public Vector3 GetFurthestPointInDirection(Vector3 direction)
    {
        List<Vector3> vertices = new List<Vector3>();
        mesh.mesh.GetVertices(vertices);

        Vector3 FurthestPoint = Vector3.zero;
        float maxDistance = float.MinValue;

        foreach (Vector3 vertex in vertices)
        {
            Vector3 worldVertex = mesh.transform.TransformPoint(vertex);

            float distance = Vector3.Dot(worldVertex, direction.normalized);

            if (distance > maxDistance)
            {
                FurthestPoint = worldVertex;
                
                maxDistance = distance;
            }
        }

        return FurthestPoint;
    }
}
