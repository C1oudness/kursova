using System;
using System.Diagnostics;
using System.Text;

namespace kursach.Core
{
    public class BlockInversion : IInversionAlgorithm
    {
        public string Name => "Метод розбиття на клітки";

        public InversionResult Invert(Matrix input)
        {
            var watch = Stopwatch.StartNew();
            int ops = 0;
            var sb = new StringBuilder();

            try
            {
                Matrix result = PerformBlockInversion(input, ref ops, sb);
                watch.Stop();
                sb.AppendLine("Матрицю успішно обернено методом розбиття на клітки.");
                return new InversionResult(result, true, watch.ElapsedMilliseconds, ops, sb.ToString(), string.Empty);
            }
            catch (Exception ex)
            {
                watch.Stop();
                return new InversionResult(null, false, watch.ElapsedMilliseconds, ops, sb.ToString(), ex.Message);
            }
        }

        private Matrix PerformBlockInversion(Matrix m, ref int ops, StringBuilder sb)
        {
            int n = m.Size;

            if (n == 1)
            {
                if (Math.Abs(m[0, 0]) < Matrix.EPS) throw new InvalidOperationException("Нульовий діагональний елемент під час розбиття.");
                ops++;
                return new Matrix(1) { [0, 0] = 1.0 / m[0, 0] };
            }

            int k = n / 2;
            int l = n - k;

            Matrix a11 = m.SubMatrix(0, 0, k, k);
            Matrix a12 = m.SubMatrix(0, k, k, l);
            Matrix a21 = m.SubMatrix(k, 0, l, k);
            Matrix a22 = m.SubMatrix(k, k, l, l);

            Matrix a11Inv = PerformBlockInversion(a11, ref ops, sb);

            Matrix a21_a11Inv = a21.Multiply(a11Inv, ref ops);
            Matrix a21_a11Inv_a12 = a21_a11Inv.Multiply(a12, ref ops);
            Matrix s = a22.Subtract(a21_a11Inv_a12, ref ops);

            Matrix sInv = PerformBlockInversion(s, ref ops, sb);

            Matrix a11Inv_a12 = a11Inv.Multiply(a12, ref ops);
            Matrix a11Inv_a12_sInv = a11Inv_a12.Multiply(sInv, ref ops);
            Matrix x12 = a11Inv_a12_sInv.MultiplyByScalar(-1.0, ref ops);

            Matrix sInv_a21 = sInv.Multiply(a21, ref ops);
            Matrix x21 = sInv_a21.Multiply(a11Inv, ref ops).MultiplyByScalar(-1.0, ref ops);

            Matrix a11Inv_a12_sInv_a21 = a11Inv_a12_sInv.Multiply(a21, ref ops);
            Matrix a11Inv_a12_sInv_a21_a11Inv = a11Inv_a12_sInv_a21.Multiply(a11Inv, ref ops);
            Matrix x11 = a11Inv.Add(a11Inv_a12_sInv_a21_a11Inv, ref ops);

            Matrix result = new Matrix(n);
            result.SetSubMatrix(0, 0, x11);
            result.SetSubMatrix(0, k, x12);
            result.SetSubMatrix(k, 0, x21);
            result.SetSubMatrix(k, k, sInv);

            return result;
        }
    }
}