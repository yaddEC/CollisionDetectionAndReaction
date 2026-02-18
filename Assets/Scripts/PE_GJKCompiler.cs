using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PE_GJKCompiler
{
    public List<Vector3> Simplex = new List<Vector3>();
    Vector3 Direction = Vector3.zero;

    PE_Collider Shape1 = null;
    PE_Collider Shape2 = null;

    public bool GJKIntersect(PE_Collider shape1, PE_Collider shape2)
    {
        Shape1 = shape1;
        Shape2 = shape2;
        Direction = Vector3.right;
        Simplex.Clear();

        Vector3 FirstPoint = Support(Direction);

        Simplex.Add(FirstPoint);

        Direction = -FirstPoint;
        int i  = 0;
        while (true)
        {
            Vector3 point = Support(Direction);

            if (Vector3.Dot(point, Direction) <= 0) return false; // No intersection

            Simplex.Insert(0, point);

            if (DoSimplex()) return true;
            i++;
            if (i > 100)
                return false;
        }
    }

    Vector3 Support(Vector3 Direction)
    {
        return Shape1.GetFurthestPointInDirection(Direction) - Shape2.GetFurthestPointInDirection(-Direction);
    }

    bool DoSimplex()
    {
        switch (Simplex.Count)
        {
            case 2:
                return DoSimplexLine();
            case 3:
                return DoSimplexTriangle();
            case 4:
                return DoSimplexTetrahedron();
            default:
                Debug.Log("The simplex has less than 2 points.");
                return false;
        }
    }

    bool DoSimplexLine()
    {
        Vector3 pointA = Simplex[0];
        Vector3 pointB = Simplex[1];

        Vector3 vectorAB = pointB - pointA;

        if (Vector3.Dot(vectorAB, -pointA) > 0)
        {
            Direction = Vector3.Cross(Vector3.Cross(vectorAB, -pointA), vectorAB);
        }
        else
        {
            Simplex.Clear();
            Simplex.Add(pointA);

            Direction = -pointA;
        }
        return false;
    }

    bool DoSimplexTriangle()
    {
        Vector3 pointA = Simplex[0];
        Vector3 pointB = Simplex[1];
        Vector3 pointC = Simplex[2];

        Vector3 AO = -pointA;
        Vector3 AB = pointB - pointA;
        Vector3 AC = pointC - pointA;

        Vector3 ABC = Vector3.Cross(AB, AC);

        if (Vector3.Dot(Vector3.Cross(ABC, AC), AO) > 0)
        {
            if (Vector3.Dot(AC, AO) > 0)
            {
                Simplex.Clear();
                Simplex.Add(pointA);
                Simplex.Add(pointC);

                Direction = Vector3.Cross(Vector3.Cross(AC, AO), AC);
            }
            else
            {
                Simplex.Clear();
                Simplex.Add(pointA);
                Simplex.Add(pointB);

                return DoSimplexLine();
            }
        }
        else
        {
            if (Vector3.Dot(Vector3.Cross(AB, ABC), AO) > 0)
            {
                Simplex.Clear();
                Simplex.Add(pointA);
                Simplex.Add(pointB);

                return DoSimplexLine();
            }
            else
            {
                if (Vector3.Dot(ABC, AO) > 0)
                {
                    Direction = ABC;
                }
                else
                {
                    Simplex.Clear();
                    Simplex.Add(pointA);
                    Simplex.Add(pointC);
                    Simplex.Add(pointB);

                    Direction = -ABC;
                }
            }
        }

        return false;
    }

    bool DoSimplexTetrahedron()
    {
        Vector3 pointA = Simplex[0];
        Vector3 pointB = Simplex[1];
        Vector3 pointC = Simplex[2];
        Vector3 pointD = Simplex[3];

        Vector3 AO = -pointA;
        Vector3 AB = pointB - pointA;
        Vector3 AC = pointC - pointA;
        Vector3 AD = pointD - pointA;

        Vector3 ABC = Vector3.Cross(AB, AC);
        Vector3 ACD = Vector3.Cross(AC, AD);
        Vector3 ADB = Vector3.Cross(AD, AB);

        if (Vector3.Dot(ABC, AO) > 0)
        {
            Simplex.Clear();
            Simplex.Add(pointA);
            Simplex.Add(pointB);
            Simplex.Add(pointC);

            return DoSimplexTriangle();
        }

        if (Vector3.Dot(ACD, AO) > 0)
        {
            Simplex.Clear();
            Simplex.Add(pointA);
            Simplex.Add(pointC);
            Simplex.Add(pointD);

            return DoSimplexTriangle();
        }

        if (Vector3.Dot(ADB, AO) > 0)
        {
            Simplex.Clear();
            Simplex.Add(pointA);
            Simplex.Add(pointD);
            Simplex.Add(pointB);

            return DoSimplexTriangle();
        }

        return true;
    }
}
