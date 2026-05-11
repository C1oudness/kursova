using System;

namespace kursach.Core
{
    public class Matrix
    {
        public const double EPS = 1e-9;
        private readonly double[,] _data;

        public int Rows { get; }
        public int Cols { get; }
        public int Size => Rows;

        public Matrix(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            _data = new double[rows, cols];
        }

        public Matrix(int size) : this(size, size)
        {
        }

        public double this[int i, int j]
        {
            get => _data[i, j];
            set => _data[i, j] = value;
        }

        public Matrix Clone()
        {
            var clone = new Matrix(Rows, Cols);
            Array.Copy(_data, clone._data, _data.Length);
            return clone;
        }

        public double CalculateDeterminant()
        {
            if (Rows != Cols) throw new InvalidOperationException("Визначник обчислюється лише для квадратної матриці.");

            int n = Rows;
            if (n == 1) return _data[0, 0];
            if (n == 2) return _data[0, 0] * _data[1, 1] - _data[0, 1] * _data[1, 0];

            double det = 1.0;
            Matrix temp = this.Clone();

            for (int i = 0; i < n; i++)
            {
                int pivot = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (Math.Abs(temp[j, i]) > Math.Abs(temp[pivot, i]))
                    {
                        pivot = j;
                    }
                }

                if (Math.Abs(temp[pivot, i]) < EPS) return 0.0;

                if (pivot != i)
                {
                    det *= -1.0;
                    for (int k = 0; k < n; k++)
                    {
                        double t = temp[i, k];
                        temp[i, k] = temp[pivot, k];
                        temp[pivot, k] = t;
                    }
                }

                det *= temp[i, i];
                for (int j = i + 1; j < n; j++)
                {
                    double factor = temp[j, i] / temp[i, i];
                    for (int k = i; k < n; k++)
                    {
                        temp[j, k] -= factor * temp[i, k];
                    }
                }
            }
            return det;
        }

        public Matrix SubMatrix(int rowStart, int colStart, int rowCount, int colCount)
        {
            var result = new Matrix(rowCount, colCount);
            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < colCount; j++)
                {
                    result[i, j] = this[rowStart + i, colStart + j];
                }
            }
            return result;
        }

        public void SetSubMatrix(int rowStart, int colStart, Matrix sub)
        {
            for (int i = 0; i < sub.Rows; i++)
            {
                for (int j = 0; j < sub.Cols; j++)
                {
                    this[rowStart + i, colStart + j] = sub[i, j];
                }
            }
        }

        public Matrix Multiply(Matrix other, ref int operations)
        {
            if (this.Cols != other.Rows) throw new InvalidOperationException("Розмірності матриць не відповідають правилам множення.");

            var result = new Matrix(this.Rows, other.Cols);
            for (int i = 0; i < this.Rows; i++)
            {
                for (int j = 0; j < other.Cols; j++)
                {
                    double sum = 0;
                    for (int k = 0; k < this.Cols; k++)
                    {
                        sum += this[i, k] * other[k, j];
                        operations += 2;
                    }
                    result[i, j] = sum;
                }
            }
            return result;
        }

        public Matrix MultiplyByScalar(double scalar, ref int operations)
        {
            var result = new Matrix(Rows, Cols);
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    result[i, j] = this[i, j] * scalar;
                    operations++;
                }
            }
            return result;
        }

        public Matrix Add(Matrix other, ref int operations)
        {
            var result = new Matrix(Rows, Cols);
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    result[i, j] = this[i, j] + other[i, j];
                    operations++;
                }
            }
            return result;
        }

        public Matrix Subtract(Matrix other, ref int operations)
        {
            var result = new Matrix(Rows, Cols);
            for (int i = 0; i < Rows; i++)
            {
                for (int j = 0; j < Cols; j++)
                {
                    result[i, j] = this[i, j] - other[i, j];
                    operations++;
                }
            }
            return result;
        }
    }
}