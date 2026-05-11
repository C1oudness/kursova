using System;
using System.IO;
using OfficeOpenXml;
using kursach.Core;

namespace kursach.Utils
{
    public static class MatrixFileManager
    {
        public static void SaveToFile(string path, Matrix matrix)
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Result");
                for (int i = 0; i < matrix.Size; i++)
                {
                    for (int j = 0; j < matrix.Size; j++)
                    {
                        worksheet.Cells[i + 1, j + 1].Value = Math.Round(matrix[i, j], 4);
                    }
                }
                package.SaveAs(new FileInfo(path));
            }
        }

        public static Matrix LoadFromFile(string path)
        {
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var package = new ExcelPackage(new FileInfo(path)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                if (worksheet.Dimension == null) throw new Exception("Файл порожній.");

                int rows = worksheet.Dimension.End.Row;
                int cols = worksheet.Dimension.End.Column;

                if (rows != cols) throw new Exception("Матриця у файлі не є квадратною.");

                var matrix = new Matrix(rows);
                for (int i = 1; i <= rows; i++)
                {
                    for (int j = 1; j <= cols; j++)
                    {
                        var cellValue = worksheet.Cells[i, j].Value;
                        if (cellValue != null && double.TryParse(cellValue.ToString(), out double val))
                        {
                            matrix[i - 1, j - 1] = val;
                        }
                        else
                        {
                            throw new Exception($"Некоректне значення у клітинці [{i}, {j}].");
                        }
                    }
                }
                return matrix;
            }
        }
    }
}