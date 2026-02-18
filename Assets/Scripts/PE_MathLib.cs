using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PE_MathLib : MonoBehaviour
{
    public struct Matrix3x3
    {
        public double[] values;

        public Matrix3x3(double[][] array)
        {
            values = new double[9];
            if (array.Length != 3 || array[0].Length != 3)
                throw new Exception("Non-conformable matrices for 3x3");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    values[i * 3 + j] = array[i][j];
            }
        }

        public Matrix3x3(Matrix4x4 a)
        {
            values = new double[9];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    values[i * 3 + j] = a[i, j];
            }
        }

        public Matrix3x3(double[] array)
        {
            values = new double[9];
            for (int i = 0; i < 9; i++)
            {
                values[i] = array[i];
            }
        }

        public void SetValue(int row, int column, double value)
        {
            values[row * 3 + column] = value;
        }

        public void Identity()
        {
            if (values == null)
                values = new double[9];

            for (int i = 0; i < 3; i++)
            {
                values[i * 3 + i] = 1;
            }
        }
        public double[,] GetDoubleArray()
        {
            double[,] multiArray = new double[3, 3];

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    multiArray[i, j] = values[i * 3 + j];
            }

            return multiArray;
        }

        public double[][] GetMultiArray()
        {
            double[][] multiArray = new double[3][];

            for (int i = 0; i < 3; i++)
            {
                multiArray[i] = new double[3] { 0, 0, 0, };
                for (int j = 0; j < 3; j++)
                {

                    multiArray[i][j] = values[i * 3 + j];
                }
            }

            return multiArray;

        }

        public Matrix3x3 Product(Matrix3x3 b)
        {
            double[][] newMatrix = MatrixOperations.MatrixProduct(GetDoubleArray(), b.GetDoubleArray());

            return new Matrix3x3(newMatrix);
        }

        public static Matrix3x3 operator *(Matrix3x3 a, Matrix3x3 b)
        {
            return a.Product(b);

        }
        public static Matrix3x3 operator *(Matrix3x3 a, float b)
        {
            double[] mat = a.values;
            for (int i = 0; i < mat.Length; i++)
                mat[i] *= b;

            return new Matrix3x3(mat);

        }

        public double GetValue(int rows, int column)
        {
            return values[rows * 3 + column];
        }
        public static Vector3 operator *(Matrix3x3 a, Vector3 b)
        {
            int aRows = 3; int aCols = 3;
            int bRows = 3; int bCols = 1;
            if (aCols != bRows)
                throw new Exception("Non-conformable matrices in MatrixProduct");

            Vector3 result = Vector3.zero;

            for (int i = 0; i < aRows; ++i) // each row of A
                for (int j = 0; j < bCols; ++j) // each col of B
                    for (int k = 0; k < aCols; ++k) // could use k less-than bRows
                        result[i] += (float)a.GetValue(i, k) * b[k];

            return result;
        }

        public Matrix3x3 Inverse()
        {
            double[][] newMatrix = MatrixOperations.MatrixInverse(GetMultiArray());
            return new Matrix3x3(newMatrix);
        }

    }

    public class MatrixOperations
    {

        public static void TestMatrix()
        {

            double[][] m = new double[][] { new double[] { 7, 2, 1 }, new double[] { 0, 3, -1 }, new double[] { -3, 4, 2 } };
            double[][] inv = MatrixInverse(m);

            string data = "";
            //printing the inverse
            for (int i = 0; i < 3; i++)
            {
                data = "";
                for (int j = 0; j < 3; j++)
                    data += (Math.Round(inv[i][j], 1).ToString().PadLeft(5, ' ') + "|");

                Debug.Log(data);
            }


            double[][] m1 = new double[][] { new double[] { 2, 0, 0 }, new double[] { 0, 2, 0 }, new double[] { 0, 0, 2 } };
            double[][] v = MatrixProduct(m1, new Vector3(2, 1, .5f));

            data = "";
            // printing the inverse
            for (int i = 0; i < 3; i++)
            {

                for (int j = 0; j < 1; j++)
                    data += (Math.Round(v[i][j], 1).ToString().PadLeft(5, ' ') + "|");


            }
            Debug.Log(data);
        }

        static double[][] MatrixCreate(int rows, int cols)
        {
            double[][] result = new double[rows][];
            for (int i = 0; i < rows; ++i)
                result[i] = new double[cols];
            return result;
        }

        static double[][] MatrixIdentity(int n)
        {
            // return an n x n Identity matrix
            double[][] result = MatrixCreate(n, n);
            for (int i = 0; i < n; ++i)
                result[i][i] = 1.0;

            return result;
        }

        public static double[][] MatrixProduct(double[][] matrixA, double[][] matrixB)
        {
            int aRows = matrixA.Length; int aCols = matrixA[0].Length;
            int bRows = matrixB.Length; int bCols = matrixB[0].Length;
            if (aCols != bRows)
                throw new Exception("Non-conformable matrices in MatrixProduct");

            double[][] result = MatrixCreate(aRows, bCols);

            for (int i = 0; i < aRows; ++i) // each row of A
                for (int j = 0; j < bCols; ++j) // each col of B
                    for (int k = 0; k < aCols; ++k) // could use k less-than bRows
                        result[i][j] += matrixA[i][k] * matrixB[k][j];

            return result;
        }

        public static double[][] MatrixProduct(double[,] matrixA, double[,] matrixB)
        {
            int aRows = matrixA.GetLength(0); int aCols = matrixA.GetLength(1);
            int bRows = matrixB.GetLength(0); int bCols = matrixB.GetLength(1);
            if (aCols != bRows)
                throw new Exception("Non-conformable matrices in MatrixProduct");

            double[][] result = MatrixCreate(aRows, bCols);

            for (int i = 0; i < aRows; ++i) // each row of A
                for (int j = 0; j < bCols; ++j) // each col of B
                    for (int k = 0; k < aCols; ++k) // could use k less-than bRows
                        result[i][j] += matrixA[i, k] * matrixB[k, j];

            return result;
        }

        public static double[][] MatrixProduct(double[][] matrixA, Vector3 vector)
        {
            int aRows = matrixA.Length; int aCols = matrixA[0].Length;
            int bRows = 3; int bCols = 1;
            if (aCols != bRows)
                throw new Exception("Non-conformable matrices in MatrixProduct");

            double[][] result = MatrixCreate(aRows, bCols);

            for (int i = 0; i < aRows; ++i) // each row of A
                for (int j = 0; j < bCols; ++j) // each col of B
                    for (int k = 0; k < aCols; ++k) // could use k less-than bRows
                        result[i][j] += matrixA[i][k] * vector[k];

            return result;
        }

        public static double[][] MatrixProduct(Vector3 aVec, Vector3 bVec)
        {

            int aRows = 3; int aCols = 1;
            int bRows = 1; int bCols = 3;
            if (aCols != bRows)
                throw new Exception("Non-conformable matrices in MatrixProduct");

            double[][] result = MatrixCreate(aRows, bCols);

            for (int i = 0; i < aRows; ++i) // each row of A
                for (int j = 0; j < bCols; ++j) // each col of B
                    for (int k = 0; k < aCols; ++k) // could use k less-than bRows
                        result[i][j] += aVec[i] * bVec[j];

            return result;
        }

        public static double[][] MatrixInverse(double[][] matrix)
        {
            int n = matrix.Length;
            double[][] result = MatrixDuplicate(matrix);

            int[] perm;
            int toggle;
            double[][] lum = MatrixDecompose(matrix, out perm,
              out toggle);
            if (lum == null)
                throw new Exception("Unable to compute inverse");

            double[] b = new double[n];
            for (int i = 0; i < n; ++i)
            {
                for (int j = 0; j < n; ++j)
                {
                    if (i == perm[j])
                        b[j] = 1.0;
                    else
                        b[j] = 0.0;
                }

                double[] x = HelperSolve(lum, b);

                for (int j = 0; j < n; ++j)
                    result[j][i] = x[j];
            }
            return result;
        }

        static double[][] MatrixDuplicate(double[][] matrix)
        {
            // allocates/creates a duplicate of a matrix.
            double[][] result = MatrixCreate(matrix.Length, matrix[0].Length);
            for (int i = 0; i < matrix.Length; ++i) // copy the values
                for (int j = 0; j < matrix[i].Length; ++j)
                    result[i][j] = matrix[i][j];
            return result;
        }

        static double[] HelperSolve(double[][] luMatrix, double[] b)
        {
            // before calling this helper, permute b using the perm array
            // from MatrixDecompose that generated luMatrix
            int n = luMatrix.Length;
            double[] x = new double[n];
            b.CopyTo(x, 0);

            for (int i = 1; i < n; ++i)
            {
                double sum = x[i];
                for (int j = 0; j < i; ++j)
                    sum -= luMatrix[i][j] * x[j];
                x[i] = sum;
            }

            x[n - 1] /= luMatrix[n - 1][n - 1];
            for (int i = n - 2; i >= 0; --i)
            {
                double sum = x[i];
                for (int j = i + 1; j < n; ++j)
                    sum -= luMatrix[i][j] * x[j];
                x[i] = sum / luMatrix[i][i];
            }

            return x;
        }

        static double[][] MatrixDecompose(double[][] matrix, out int[] perm, out int toggle)
        {
            // Doolittle LUP decomposition with partial pivoting.
            // rerturns: result is L (with 1s on diagonal) and U;
            // perm holds row permutations; toggle is +1 or -1 (even or odd)
            int rows = matrix.Length;
            int cols = matrix[0].Length; // assume square
            if (rows != cols)
                throw new Exception("Attempt to decompose a non-square m");

            int n = rows; // convenience

            double[][] result = MatrixDuplicate(matrix);

            perm = new int[n]; // set up row permutation result
            for (int i = 0; i < n; ++i) { perm[i] = i; }

            toggle = 1; // toggle tracks row swaps.
                        // +1 -greater-than even, -1 -greater-than odd. used by MatrixDeterminant

            for (int j = 0; j < n - 1; ++j) // each column
            {
                double colMax = Math.Abs(result[j][j]); // find largest val in col
                int pRow = j;
                //for (int i = j + 1; i less-than n; ++i)
                //{
                //  if (result[i][j] greater-than colMax)
                //  {
                //    colMax = result[i][j];
                //    pRow = i;
                //  }
                //}

                // reader Matt V needed this:
                for (int i = j + 1; i < n; ++i)
                {
                    if (Math.Abs(result[i][j]) > colMax)
                    {
                        colMax = Math.Abs(result[i][j]);
                        pRow = i;
                    }
                }
                // Not sure if this approach is needed always, or not.

                if (pRow != j) // if largest value not on pivot, swap rows
                {
                    double[] rowPtr = result[pRow];
                    result[pRow] = result[j];
                    result[j] = rowPtr;

                    int tmp = perm[pRow]; // and swap perm info
                    perm[pRow] = perm[j];
                    perm[j] = tmp;

                    toggle = -toggle; // adjust the row-swap toggle
                }

                // --------------------------------------------------
                // This part added later (not in original)
                // and replaces the 'return null' below.
                // if there is a 0 on the diagonal, find a good row
                // from i = j+1 down that doesn't have
                // a 0 in column j, and swap that good row with row j
                // --------------------------------------------------

                if (result[j][j] == 0.0)
                {
                    // find a good row to swap
                    int goodRow = -1;
                    for (int row = j + 1; row < n; ++row)
                    {
                        if (result[row][j] != 0.0)
                            goodRow = row;
                    }

                    if (goodRow == -1)
                        throw new Exception("Cannot use Doolittle's method");

                    // swap rows so 0.0 no longer on diagonal
                    double[] rowPtr = result[goodRow];
                    result[goodRow] = result[j];
                    result[j] = rowPtr;

                    int tmp = perm[goodRow]; // and swap perm info
                    perm[goodRow] = perm[j];
                    perm[j] = tmp;

                    toggle = -toggle; // adjust the row-swap toggle
                }
                // --------------------------------------------------
                // if diagonal after swap is zero . .
                //if (Math.Abs(result[j][j]) less-than 1.0E-20) 
                //  return null; // consider a throw

                for (int i = j + 1; i < n; ++i)
                {
                    result[i][j] /= result[j][j];
                    for (int k = j + 1; k < n; ++k)
                    {
                        result[i][k] -= result[i][j] * result[j][k];
                    }
                }


            } // main j column loop

            return result;
        }
    }
}
