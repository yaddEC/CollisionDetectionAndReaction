using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;

public class GameOverZone : MonoBehaviour
{


    private MeshRenderer self;
    public PE_CollisionDetector collisionDetector;
    private List<PE_Collider> toDelete;
    public bool isCylinder;
    // Start is called before the first frame update
    void Start()
    {
        toDelete = new List<PE_Collider>();
        self = GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
      
        foreach (PE_Collider t in collisionDetector.collidingObjects)
        {
            if(collisionDetector.AABBtoAABB(t.Rrenderer.bounds, self.bounds))
            {

                if(isCylinder == t.isCylinder)
                {

                    TextColor.score++;

                    
                }
                else
                {
                    TextColor.score--;
                }
               
                toDelete.Add(t);
            }
        }
        foreach(PE_Collider d in toDelete)
        {
            if (d == null) continue;
            collisionDetector.RemoveCollider(d);
            Destroy(d.gameObject);
        }

    }


}
