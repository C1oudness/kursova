using System;
using kursach.Core;

namespace kursach.Utils
{
    public static class MatrixFactory
    {
        private static readonly Random Rnd = new Random();

        public static Matrix GenerateRandom(int size, int min, int max)
        {
            var matrix = new Matrix(size);
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    matrix[i, j] = Rnd.NextDouble() * (max - min) + min;
                }
            }
            return matrix;
        }
    }
}