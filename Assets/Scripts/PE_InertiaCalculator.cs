using System.Collections.Generic;
using UnityEngine;
using static PE_MathLib;

public static class PE_InertiaCalculator
{
    public static Matrix3x3 ComputeInertiaFromMesh(Mesh mesh, float density, out float totalMass)
    {

        Vector3[] vertices = mesh.vertices;
        int[] triangles = mesh.triangles;

        double mass = 0.0;

        double cmX = 0, cmY = 0, cmZ = 0;

        double Ixx = 0, Iyy = 0, Izz = 0;
        double Ixy = 0, Ixz = 0, Iyz = 0;


        for (int i = 0; i < triangles.Length; i += 3)
        {
            Vector3 v0 = vertices[triangles[i + 0]];
            Vector3 v1 = vertices[triangles[i + 1]];
            Vector3 v2 = vertices[triangles[i + 2]];

            double vol = Vector3.Dot(v0, Vector3.Cross(v1, v2)) / 6.0;

            if (vol == 0.0)
                continue; 

            double dVol = vol;

            double tetraMass = dVol * density;

            mass += tetraMass;


            double cx = (v0.x + v1.x + v2.x) / 4.0;
            double cy = (v0.y + v1.y + v2.y) / 4.0;
            double cz = (v0.z + v1.z + v2.z) / 4.0;

            cmX += tetraMass * cx;
            cmY += tetraMass * cy;
            cmZ += tetraMass * cz;

            double x0 = v0.x, y0 = v0.y, z0 = v0.z;
            double x1 = v1.x, y1 = v1.y, z1 = v1.z;
            double x2 = v2.x, y2 = v2.y, z2 = v2.z;

            double temp0x = x0 + x1 + x2;
            double temp0y = y0 + y1 + y2;
            double temp0z = z0 + z1 + z2;

            double f1x = x0 * x0 + x1 * x1 + x2 * x2 + x0 * x1 + x0 * x2 + x1 * x2;
            double f1y = y0 * y0 + y1 * y1 + y2 * y2 + y0 * y1 + y0 * y2 + y1 * y2;
            double f1z = z0 * z0 + z1 * z1 + z2 * z2 + z0 * z1 + z0 * z2 + z1 * z2;

            double f2xy = x0 * y0 + x1 * y1 + x2 * y2 + x0 * y1 + x0 * y2 + x1 * y0 + x1 * y2 + x2 * y0 + x2 * y1;
            double f2xz = x0 * z0 + x1 * z1 + x2 * z2 + x0 * z1 + x0 * z2 + x1 * z0 + x1 * z2 + x2 * z0 + x2 * z1;
            double f2yz = y0 * z0 + y1 * z1 + y2 * z2 + y0 * z1 + y0 * z2 + y1 * z0 + y1 * z2 + y2 * z0 + y2 * z1;

            double xx = (f1x);
            double yy = (f1y);
            double zz = (f1z);
            double xy = (f2xy);
            double xz = (f2xz);
            double yz = (f2yz);


            double c = dVol / 60.0;

            Ixx += c * (yy + zz);
            Iyy += c * (xx + zz);
            Izz += c * (xx + yy);
            Ixy -= c * (xy);
            Ixz -= c * (xz);
            Iyz -= c * (yz);
        }

       
        totalMass = (float)mass;
        if (Mathf.Abs((float)mass) < 1e-9f)
        {
           
            Matrix3x3 emptyInertia = new Matrix3x3();
            emptyInertia.Identity();
            return emptyInertia;
        }

        double invMass = 1.0 / mass;
        double cX = cmX * invMass; 
        double cY = cmY * invMass; 
        double cZ = cmZ * invMass; 

        Ixx -= mass * (cY * cY + cZ * cZ);
        Iyy -= mass * (cX * cX + cZ * cZ);
        Izz -= mass * (cX * cX + cY * cY);
        Ixy += mass * (cX * cY);
        Ixz += mass * (cX * cZ);
        Iyz += mass * (cY * cZ);


        Matrix3x3 inertia = new Matrix3x3();
        inertia.values = new double[9];
        inertia.values[0] = Ixx;
        inertia.values[1] = Ixy;
        inertia.values[2] = Ixz;
        inertia.values[3] = Ixy;
        inertia.values[4] = Iyy;
        inertia.values[5] = Iyz;
        inertia.values[6] = Ixz;
        inertia.values[7] = Iyz;
        inertia.values[8] = Izz;

        return inertia;
    }
}
