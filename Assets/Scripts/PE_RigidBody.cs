using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PE_MathLib;


public enum PE_RigidBody_State
{
    MOVABLE = 0,
    STATIC = 1,
}

public class PE_RigidBody_Data
{
    public float invMass;
    public float damping;
    public float restitution;
    public Vector3 velocity;
    public Vector3 angularVelocity;
    public PE_MathLib.Matrix3x3 invWorldTensor;

    public PE_RigidBody_Data()
    {
        invMass = 0f;
        damping = 1f;
        restitution = 1f;
        velocity = Vector3.zero;
        angularVelocity = Vector3.zero;

        PE_MathLib.Matrix3x3 inertiaTensor = new PE_MathLib.Matrix3x3();
        inertiaTensor.Identity();
        Matrix4x4 rotationMatrix = Matrix4x4.Rotate(Quaternion.identity);
        Matrix3x3 rotationMat = new Matrix3x3(rotationMatrix);
        invWorldTensor = rotationMat * inertiaTensor * new Matrix3x3(rotationMatrix.inverse);
    }

    public PE_RigidBody_Data(PE_RigidBody rigidBody)
    {
        invMass = rigidBody.invMass;
        damping = rigidBody.damping;
        restitution = rigidBody.restitution;
        velocity = rigidBody.velocity;
        angularVelocity = rigidBody.angularVelocity;
        invWorldTensor = rigidBody.GetInvWorldTensor();
    }
}

public class PE_RigidBody : MonoBehaviour
{
    public PE_RigidBody_State state = PE_RigidBody_State.MOVABLE;

    public Vector3 velocity = new Vector3();
    public Vector3 angularVelocity = new Vector3();
    public PE_MathLib.Matrix3x3 inertiaTensor = new Matrix3x3();


    public float restitution = 0.6f;

    public float damping = 1.0f;
    public float mass = 1.0f;
    public float density = 1.0f;
    public float magnitude;
    public float ang_magnitude;
    public float invMass
    {
        get
        {
            if (state == PE_RigidBody_State.STATIC) return 0f;

            if (mass > 0f) return 1f / mass;

            return 1f;
        }
    }

    public bool applyGravity = true;
    public float accuracy = 0.01f;
    public float linearDrag = 0.0f;
    public float angularDrag = 0.0f;

    private List<Vector3> forces = new List<Vector3>();
    private List<Vector3> torques = new List<Vector3>();


    private float restThreshold = 0.0005f;

    public Matrix3x3 GetInvWorldTensor()
    {
        if (state == PE_RigidBody_State.STATIC)
        {
            Matrix3x3 InvTensor = new Matrix3x3();
            InvTensor.Identity();
            return InvTensor;
        }

        Matrix4x4 rotationMatrix = Matrix4x4.Rotate(transform.rotation);
        Matrix3x3 rotationMat = new Matrix3x3(rotationMatrix);
        Matrix3x3 invRotationMat = new Matrix3x3(rotationMatrix.inverse);

        Matrix3x3 invLocalInertia = inertiaTensor.Inverse();
        return rotationMat * invLocalInertia * invRotationMat;
    }

    public void AddImpulse(Vector3 force, Vector3 point)
    {
        if (state == PE_RigidBody_State.STATIC) return;

        Vector3 localPoint = point - transform.position;

        forces.Add(force);

        torques.Add(Vector3.Cross(localPoint, force));
    }

    private void Start()
    {

        if (inertiaTensor.values == null || inertiaTensor.values.Length < 9)
        {
            inertiaTensor.values = new double[9];
            inertiaTensor.Identity();
        }


        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf != null && mf.sharedMesh != null)
        {
            float totalMass;

            Matrix3x3 computedInertia = PE_InertiaCalculator.ComputeInertiaFromMesh(mf.sharedMesh, density, out totalMass);


            mass = totalMass;
            inertiaTensor = computedInertia;
        }
    }

    private void FixedUpdate()
    {
        PhysicUpdate(Time.fixedDeltaTime);
        Debug.DrawLine(transform.position, transform.position + velocity, Color.green);
        magnitude = velocity.magnitude;
        ang_magnitude = angularVelocity.magnitude;

    }

    public void PhysicUpdate(float deltaTime)
    {
        if (state == PE_RigidBody_State.STATIC) return;


        if (applyGravity)
        {

            AddImpulse(Vector3.down * 9.81f * mass, transform.position);
        }


        foreach (Vector3 force in forces)
        {
            velocity += force * invMass * deltaTime;
        }
        forces.Clear();


        if (linearDrag > 0f)
        {

            velocity *= 1f / (1f + (deltaTime * linearDrag));
        }


        transform.position += velocity * deltaTime;


        PE_MathLib.Matrix3x3 invTensorWorld = GetInvWorldTensor();
        foreach (Vector3 torque in torques)
        {
            angularVelocity += invTensorWorld * torque * deltaTime;
        }
        torques.Clear();

        if (angularDrag > 0f)
        {
            angularVelocity *= 1f / (1f + (deltaTime * angularDrag));
        }


        float w = angularVelocity.magnitude;
        if (w > 1e-6f)
        {
            float angleDeg = w * Mathf.Rad2Deg * deltaTime;
            Vector3 axis = angularVelocity / w;
            transform.rotation = Quaternion.AngleAxis(angleDeg, axis) * transform.rotation;
        }


         velocity *= 0.99f;
         angularVelocity *= 0.99f;
    }
}
