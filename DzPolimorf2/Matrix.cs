using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DzPolimorf2
{
    class Matrix
    {
        private int[,] _data;
        private int _rows;
        private int _cols;

        public Matrix(int rows, int cols)
        {
            _rows = rows;
            _cols = cols;
            _data = new int[rows, cols];
        }

        public int this[int i, int j]
        {
            get
            {
                return _data[i, j];
            }
            set
            {
                _data[i, j] = value;
            }
        }

        public static Matrix operator +(Matrix a, Matrix b)
        {
            Matrix res = new Matrix(a._rows, a._cols);

            for (int i = 0; i < a._rows; i++)
            {
                for (int j = 0; j < a._cols; j++)
                {
                    res[i, j] = a[i, j] + b[i, j];
                }
            }

            return res;
        }

        public static Matrix operator -(Matrix a, Matrix b)
        {
            Matrix res = new Matrix(a._rows, a._cols);

            for (int i = 0; i < a._rows; i++)
            {
                for (int j = 0; j < a._cols; j++)
                {
                    res[i, j] = a[i, j] - b[i, j];
                }
            }

            return res;
        }

        public static Matrix operator *(Matrix a, Matrix b)
        {
            Matrix res = new Matrix(a._rows, b._cols);

            for (int i = 0; i < a._rows; i++)
            {
                for (int j = 0; j < b._cols; j++)
                {
                    for (int k = 0; k < a._cols; k++)
                    {
                        res[i, j] = res[i, j] + (a[i, k] * b[k, j]);
                    }
                }
            }

            return res;
        }

        public static Matrix operator *(Matrix a, int n)
        {
            Matrix res = new Matrix(a._rows, a._cols);

            for (int i = 0; i < a._rows; i++)
            {
                for (int j = 0; j < a._cols; j++)
                {
                    res[i, j] = a[i, j] * n;
                }
            }

            return res;
        }

        public static bool operator >(Matrix a, Matrix b)
        {
            int sumA = 0;
            int sumB = 0;

            for (int i = 0; i < a._rows; i++)
            {
                for (int j = 0; j < a._cols; j++)
                {
                    sumA = sumA + a[i, j];
                }
            }

            for (int i = 0; i < b._rows; i++)
            {
                for (int j = 0; j < b._cols; j++)
                {
                    sumB = sumB + b[i, j];
                }
            }

            return sumA > sumB;
        }

        public static bool operator <(Matrix a, Matrix b)
        {
            int sumA = 0;
            int sumB = 0;

            for (int i = 0; i < a._rows; i++)
            {
                for (int j = 0; j < a._cols; j++)
                {
                    sumA = sumA + a[i, j];
                }
            }

            for (int i = 0; i < b._rows; i++)
            {
                for (int j = 0; j < b._cols; j++)
                {
                    sumB = sumB + b[i, j];
                }
            }

            return sumA < sumB;
        }

        public void Print()
        {
            for (int i = 0; i < _rows; i++)
            {
                for (int j = 0; j < _cols; j++)
                {
                    Console.Write(_data[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
