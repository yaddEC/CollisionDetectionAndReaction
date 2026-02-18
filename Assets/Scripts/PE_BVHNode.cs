using UnityEngine;


public class PE_BVHNode
{
    public bool IsLeaf;

    public Bounds Bounds;

    public PE_BVHNode Child1;
    public PE_BVHNode Child2;

    public PE_Collider Collider;

    public PE_BVHNode Parent;
}
