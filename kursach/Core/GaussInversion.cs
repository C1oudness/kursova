using System;
using System.Diagnostics;
using System.Text;

namespace kursach.Core
{
    public class GaussInversion : IInversionAlgorithm
    {
        public string Name => "Метод Гауса";

        public InversionResult Invert(Matrix input)
        {
            var watch = Stopwatch.StartNew();
            int ops = 0;
            var sb = new StringBuilder();
            int n = input.Size;

            double[,] aug = new double[n, 2 * n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++) aug[i, j] = input[i, j];
                aug[i, i + n] = 1.0;
            }

            for (int i = 0; i < n; i++)
            {
                int pivot = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (Math.Abs(aug[j, i]) > Math.Abs(aug[pivot, i])) pivot = j;
                }

                if (Math.Abs(aug[pivot, i]) < Matrix.EPS)
                {
                    return new InversionResult(null, false, watch.ElapsedMilliseconds, ops, sb.ToString(), "Матриця вироджена.");
                }

                if (pivot != i)
                {
                    for (int k = 0; k < 2 * n; k++)
                    {
                        double temp = aug[i, k];
                        aug[i, k] = aug[pivot, k];
                        aug[pivot, k] = temp;
                    }
                    sb.AppendLine($"Перестановка рядків {i + 1} та {pivot + 1}");
                }

                double pivotVal = aug[i, i];
                for (int k = 0; k < 2 * n; k++)
                {
                    aug[i, k] /= pivotVal;
                    ops++;
                }

                for (int j = 0; j < n; j++)
                {
                    if (j != i)
                    {
                        double factor = aug[j, i];
                        for (int k = 0; k < 2 * n; k++)
                        {
                            aug[j, k] -= factor * aug[i, k];
                            ops += 2;
                        }
                    }
                }
            }

            Matrix result = new Matrix(n);
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    result[i, j] = aug[i, j + n];
                }
            }

            watch.Stop();
            sb.AppendLine("Матрицю успішно обернено методом Гауса.");
            return new InversionResult(result, true, watch.ElapsedMilliseconds, ops, sb.ToString(), string.Empty);
        }
    }
}