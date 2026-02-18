using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PE_CollisionDetector : MonoBehaviour
{
    public List<PE_Collider> collidingObjects = new List<PE_Collider>();
    private PE_BVH _bvh;
    public PE_BVH Bvh => _bvh;

    private PE_GJKCompiler _gjk;
    private PE_EPACompiler _epa;
    private PE_CollisionSolver _solver;
    List<Vector3> manifoldPoints;

    private float timeSinceLastRebalance = 0f;
    public float rebalanceInterval = 1f; 
    public int rebalanceIterations = 1;

    private List<(PE_Collider, PE_Collider)> pairs = new List<(PE_Collider, PE_Collider)> ();
    private List<List<Vector3>> simplexes;

    void Start()
    {
        _bvh = new PE_BVH();
        _gjk = new PE_GJKCompiler();
        _epa = new PE_EPACompiler();
        _solver = new PE_CollisionSolver();
        manifoldPoints = new List<Vector3> ();
        simplexes = new List<List<Vector3>>();
        PE_Collider[] allColliders = FindObjectsOfType<PE_Collider>();

        foreach (var col in allColliders)
        {
            _bvh.Insert(col);
            collidingObjects.Add(col);
        }
    }

    public void addCollider(PE_Collider collider)
    {
        //Bvh.Insert(collider);
        collidingObjects.Add(collider);
    }

    public void RemoveCollider(PE_Collider collider)
    {
        Bvh.Remove(collider);
        collidingObjects.Remove(collider);
    }

    void FixedUpdate()
    {
        pairs.Clear();
        simplexes.Clear();

        foreach (var comp in collidingObjects)
        {
            if (comp.transform.hasChanged)
            {
                comp.transform.hasChanged = false;
                Bvh.Remove(comp);      
                Bvh.Insert(comp);
                //Bvh.Rebalance(rebalanceIterations);
            }

            List<PE_Collider> candidates = _bvh.Query(comp.Rrenderer.bounds);


            bool collided = false;
            foreach (var candidate in candidates)
            {
                if (candidate == comp)
                    continue;

                if (pairs.Contains((candidate, comp)) || pairs.Contains((comp, candidate)))
                {
                    collided = true;
                }
                else if (AABBtoAABB(comp.Rrenderer.bounds, candidate.Rrenderer.bounds) && _gjk.GJKIntersect(comp, candidate))
                {
                    collided = true;
                    pairs.Add((comp, candidate));
                    simplexes.Add(new List<Vector3>(_gjk.Simplex.ToArray()));
                }
            }

            if (!collided)
            {
                comp.collColor = Color.blue;
            }
            else
            {
                comp.collColor = Color.red;
            }
        }

        for (int i = 0; i < pairs.Count; i++)
        {
            CollisionPoints points = _epa.EPACompile(simplexes[i], pairs[i].Item1, pairs[i].Item2);

            Vector3 collisionNormal = points.Normal;
            ContactManifoldGenerator manifoldGenerator = new ContactManifoldGenerator();
            points.points = manifoldGenerator.GetContactManifold(pairs[i].Item1, pairs[i].Item2, collisionNormal);

            foreach (var contact in points.points)
            {
                Debug.DrawRay(contact, Vector3.up * 2f, Color.black, 0.1f);
            }
            _solver.SolveCollision(pairs[i].Item1, pairs[i].Item2, points);
        }


    }

    public bool AABBtoAABB(Bounds boundsA, Bounds boundsB)
    {
        return boundsA.min.x <= boundsB.max.x && boundsA.max.x >= boundsB.min.x &&
               boundsA.min.y <= boundsB.max.y && boundsA.max.y >= boundsB.min.y &&
               boundsA.min.z <= boundsB.max.z && boundsA.max.z >= boundsB.min.z;
    }
}
