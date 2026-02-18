using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PE_BVH
{

    private PE_BVHNode _root;
    public PE_BVHNode Root => _root;



    public void Insert(PE_Collider collider)
    {

        PE_BVHNode leafNode = new PE_BVHNode
        {
            IsLeaf = true,
            Collider = collider,
            Bounds = collider.Rrenderer.bounds
        };

        if (_root == null)
        {
            _root = leafNode;
            return;
        }

       
        PE_BVHNode sibling = ChooseBestSibling(_root, leafNode);


        PE_BVHNode newParent = new PE_BVHNode
        {
            IsLeaf = false,
            Parent = sibling.Parent,
 
            Bounds = UnionBounds(sibling.Bounds, leafNode.Bounds),
            Child1 = sibling,
            Child2 = leafNode
        };

        sibling.Parent = newParent;
        leafNode.Parent = newParent;

      
        if (newParent.Parent == null)
        {

            _root = newParent;
        }
        else
        {

            if (newParent.Parent.Child1 == sibling)
                newParent.Parent.Child1 = newParent;
            else
                newParent.Parent.Child2 = newParent;


            RefitAncestors(newParent);
        }
    }

    public void Remove(PE_Collider collider)
    {
        
        PE_BVHNode leaf = FindLeaf(_root, collider);
        if (leaf == null) return;
        if (leaf == _root && _root.IsLeaf)
        {
            _root = null;
            return;
        }

        PE_BVHNode parent = leaf.Parent;
        if (parent == null)
        {
            return;
        }


        PE_BVHNode sibling = (parent.Child1 == leaf) ? parent.Child2 : parent.Child1;

        PE_BVHNode grandParent = parent.Parent;

        if (grandParent == null)
        {
            _root = sibling;
            sibling.Parent = null;
        }
        else
        {
            if (grandParent.Child1 == parent)
                grandParent.Child1 = sibling;
            else
                grandParent.Child2 = sibling;

            sibling.Parent = grandParent;


            RefitAncestors(grandParent);
        }

        leaf.Parent = null;
        parent.Child1 = null;
        parent.Child2 = null;
    }

    public void Rebalance(int iterations = 1)
    {
        List<PE_BVHNode> leaves = new List<PE_BVHNode>();
        GetAllLeaves(_root, leaves);

        int count = leaves.Count;
        if (count <= 1) return;

        for (int i = 0; i < iterations; i++)
        {
            int index = UnityEngine.Random.Range(0, count);
            PE_BVHNode leaf = leaves[index];

            if (leaf.Parent != null)
            {
                Remove(leaf.Collider);
                Insert(leaf.Collider);
            }
        }
    }

    private void GetAllLeaves(PE_BVHNode node, List<PE_BVHNode> result)
    {
        if (node == null) return;
        if (node.IsLeaf)
        {
            result.Add(node);
        }
        else
        {
            GetAllLeaves(node.Child1, result);
            GetAllLeaves(node.Child2, result);
        }
    }


    private PE_BVHNode ChooseBestSibling(PE_BVHNode current, PE_BVHNode leaf)
    {


        if (current.IsLeaf)
        {
           
            return current;
        }


        float cost1 = UnionBounds(current.Child1.Bounds, leaf.Bounds).size.sqrMagnitude;
        float cost2 = UnionBounds(current.Child2.Bounds, leaf.Bounds).size.sqrMagnitude;


        if (cost1 < cost2)
            return ChooseBestSibling(current.Child1, leaf);
        else
            return ChooseBestSibling(current.Child2, leaf);
    }


    private void RefitAncestors(PE_BVHNode node)
    {
        PE_BVHNode current = node;
        while (current != null)
        {
            if (!current.IsLeaf)
            {
                current.Bounds = UnionBounds(current.Child1.Bounds, current.Child2.Bounds);
            }
            current = current.Parent;
        }
    }

    private Bounds UnionBounds(Bounds a, Bounds b)
    {

        Bounds c = new Bounds(a.center, a.size);
        c.Encapsulate(b.min);
        c.Encapsulate(b.max);
        return c;
    }


    public List<PE_Collider> Query(Bounds queryBounds)
    {
        List<PE_Collider> results = new List<PE_Collider>();
        QueryNode(_root, queryBounds, results);
        return results;
    }

    private void QueryNode(PE_BVHNode node, Bounds queryBounds, List<PE_Collider> results)
    {
        if (node == null) return;


        if (!node.Bounds.Intersects(queryBounds))
            return; // pas de collision, on arrête là

       
        if (node.IsLeaf)
        {
            results.Add(node.Collider);
        }
        else
        {
            QueryNode(node.Child1, queryBounds, results);
            QueryNode(node.Child2, queryBounds, results);
        }
    }


    public void UpdateLeaf(PE_Collider collider)
    {
      
        PE_BVHNode leaf = FindLeaf(_root, collider);
        if (leaf == null) return; 

        leaf.Bounds = collider.Rrenderer.bounds;

        RefitAncestors(leaf);
    }


    private PE_BVHNode FindLeaf(PE_BVHNode node, PE_Collider collider)
    {
        if (node == null) return null;

        if (node.IsLeaf)
        {
            return (node.Collider == collider) ? node : null;
        }

        PE_BVHNode found = FindLeaf(node.Child1, collider);
        if (found != null) return found;

        return FindLeaf(node.Child2, collider);
    }


  
}
