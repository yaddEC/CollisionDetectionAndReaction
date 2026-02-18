using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class PE_CollisionSolver
{
    public float minAngularSpeed = 0.15f;
    public float minLinearSpeed = 0.15f;

    public void SolveCollision(PE_Collider Actor1, PE_Collider Actor2, CollisionPoints collision)
    {
        PE_RigidBody rigidbody1;
        bool hasRigidbody1 = false;
        PE_RigidBody_Data rigidBodyData1;
        if (Actor1.gameObject.TryGetComponent(out rigidbody1) && rigidbody1.isActiveAndEnabled)
        {
            hasRigidbody1 = true;
            rigidBodyData1 = new PE_RigidBody_Data(rigidbody1);
        }
        else
        {
            rigidBodyData1 = new PE_RigidBody_Data();
        }

        PE_RigidBody rigidbody2;
        bool hasRigidbody2 = false;
        PE_RigidBody_Data rigidBodyData2;
        if (Actor2.gameObject.TryGetComponent(out rigidbody2) && rigidbody2.isActiveAndEnabled)
        {
            hasRigidbody2 = true;
            rigidBodyData2 = new PE_RigidBody_Data(rigidbody2);
        }
        else
        {
            rigidBodyData2 = new PE_RigidBody_Data();
        }

        Vector3 normal = collision.Normal;
        float correction = collision.PenetrationDepth / (rigidBodyData1.invMass + rigidBodyData2.invMass);

        List<Vector3> momentumsA = new List<Vector3>(), momentumsB = new List<Vector3>();

        Vector3 vAi = rigidBodyData1.velocity;
        Vector3 vBi = rigidBodyData2.velocity;

        float divider = rigidBodyData1.invMass + rigidBodyData2.invMass;

        for (int i = 0; i < collision.points.Count; i++)
        {
            Vector3 rA = collision.points[i] - Actor1.transform.position;
            Vector3 rB = collision.points[i] - Actor2.transform.position;

            vAi += Vector3.Cross(rigidBodyData1.angularVelocity, rA);
            vBi += Vector3.Cross(rigidBodyData2.angularVelocity, rB);

            momentumsA.Add(rigidBodyData1.invWorldTensor * Vector3.Cross(rA , normal) * Time.deltaTime);
            momentumsB.Add(rigidBodyData2.invWorldTensor * Vector3.Cross(rB, normal) *Time.deltaTime );

            //weights A & B
            divider += Vector3.Dot(Vector3.Cross(momentumsA[i], rA), normal);
            divider += Vector3.Dot(Vector3.Cross(momentumsB[i], rB), normal);


        }

        //For only one collision point
        //Vector3 rA = collision.PointColliderA - Actor1.transform.position;
        //Vector3 rB = collision.PointColliderA - Actor2.transform.position;
        //Vector3 vAi = rigidBodyData1.velocity + Vector3.Cross(rigidBodyData1.angularVelocity, rA);
        //Vector3 vBi = rigidBodyData2.velocity + Vector3.Cross(rigidBodyData2.angularVelocity, rB);
        //Vector3 momentumA = rigidBodyData1.invWorldTensor * Vector3.Cross(rA, normal);
        //Vector3 momentumB = rigidBodyData2.invWorldTensor * Vector3.Cross(rB, normal);
        //float weightRotA = Vector3.Dot(Vector3.Cross(momentumA, rA), normal);
        //float weightRotB = Vector3.Dot(Vector3.Cross(momentumB, rB), normal);


        float vRel = Vector3.Dot(vAi - vBi, normal);
        if (vRel >= 0)
            return;


        float J = -vRel / divider;

        //float J = - vRel / (rigidBodyData1.invMass + rigidBodyData2.invMass + weightRotA. + weightRotB);



        if (hasRigidbody1)
        {
            rigidbody1.transform.position += rigidBodyData1.invMass * rigidBodyData1.damping * correction * normal;

            rigidbody1.velocity += (1 + rigidBodyData1.restitution) * J * rigidBodyData1.invMass * normal;

            Vector3 finalMomentum = new Vector3();
            foreach (Vector3 momentum in momentumsA)
                finalMomentum += momentum;

            rigidbody1.angularVelocity += (1 + rigidBodyData1.restitution) * J * finalMomentum;
            if (rigidbody1.velocity.magnitude < minLinearSpeed && rigidbody1.angularVelocity.magnitude < minAngularSpeed)
            {
                rigidbody1.velocity = Vector3.zero;
                rigidbody1.angularVelocity = Vector3.zero;
            }


            //rigidbody1.angularVelocity += (1 + rigidBodyData2.restitution) * J * momentumA;

            //rigidbody1.AddImpulse((rigidBodyData2.restitution + 1) * J * rigidBodyData1.invMass * normal, collision.PointColliderA);
        }

        if (hasRigidbody2)
        {
            rigidbody2.transform.position -= rigidBodyData2.invMass * rigidBodyData2.damping * correction * normal;

            rigidbody2.velocity -= (1 + rigidBodyData2.restitution) * J * rigidBodyData2.invMass * normal;

            Vector3 finalMomentum = new Vector3();
            foreach (Vector3 momentum in momentumsB)
                finalMomentum += momentum;

            rigidbody2.angularVelocity -= (1 + rigidBodyData2.restitution) * J * finalMomentum;
            if (rigidbody2.velocity.magnitude < minLinearSpeed && rigidbody2.angularVelocity.magnitude < minAngularSpeed)
            {
                rigidbody2.velocity = Vector3.zero;
                rigidbody2.angularVelocity = Vector3.zero;
            }


            //rigidbody2.angularVelocity -= (1 + rigidBodyData1.restitution) * J * momentumB;

            //rigidbody2.AddImpulse(-(rigidBodyData1.restitution + 1) * J * rigidBodyData2.invMass * normal, collision.PointColliderA);
        }

 
    }

   
}
