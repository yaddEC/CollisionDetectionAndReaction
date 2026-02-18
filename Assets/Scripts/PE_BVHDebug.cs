using UnityEngine;

public class PE_BVHDebug : MonoBehaviour
{
    public bool drawDebug = true;


    private PE_CollisionDetector collisionDetector;

    private void Awake()
    {
       
        collisionDetector = GetComponent<PE_CollisionDetector>();
    }

    private void OnDrawGizmos()
    {
        if (!drawDebug) return;

       
        if (collisionDetector == null)
            collisionDetector = GetComponent<PE_CollisionDetector>();

 
        var bvh = collisionDetector?.Bvh;
        if (bvh == null) return;

   
        DrawNode(bvh.Root, 0);
    }

    private void DrawNode(PE_BVHNode node, int depth)
    {
        if (node == null) return;

     
        Gizmos.color = node.IsLeaf ? node.Collider.collColor : Color.cyan;
        Gizmos.DrawWireCube(node.Bounds.center, node.Bounds.size);

        if (!node.IsLeaf)
        {
            DrawNode(node.Child1, depth + 1);
            DrawNode(node.Child2, depth + 1);
        }
    }
}
