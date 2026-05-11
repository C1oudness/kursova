#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;
using kursach.Core;
using kursach.Utils;
using Matrix = kursach.Core.Matrix;

namespace kursach.UI
{
    public class MainForm : Form
    {
        private DataGridView dgvInput;
        private DataGridView dgvOutput;
        private NumericUpDown numSize;
        private Button btnGenerate;
        private Button btnGauss;
        private Button btnBlock;
        private Button btnClear;
        private Button btnLoad;
        private Button btnSave;
        private RichTextBox rtbLogs;

        public MainForm()
        {
            InitializeComponentProgrammatically();
            UpdateGridSize(dgvInput, (int)numSize.Value);
            UpdateGridSize(dgvOutput, (int)numSize.Value);
        }

        private void InitializeComponentProgrammatically()
        {
            this.Text = "Обернення матриці";
            this.Size = new Size(950, 650);
            this.MinimumSize = new Size(800, 500);

            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(10)
            };
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));

            var controlPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true
            };

            controlPanel.Controls.Add(new Label { Text = "Розмірність (n):", AutoSize = true, Margin = new Padding(5, 10, 0, 0) });

            numSize = new NumericUpDown
            {
                Minimum = 2,
                Maximum = 10,
                Value = 3,
                Width = 50,
                Margin = new Padding(5)
            };
            numSize.ValueChanged += (s, e) => {
                UpdateGridSize(dgvInput, (int)numSize.Value);
                UpdateGridSize(dgvOutput, (int)numSize.Value);
            };
            controlPanel.Controls.Add(numSize);

            btnGenerate = new Button { Text = "Згенерувати", Width = 90, Margin = new Padding(5) };
            btnGenerate.Click += BtnGenerate_Click;
            controlPanel.Controls.Add(btnGenerate);

            btnGauss = new Button { Text = "Метод Гауса", Width = 90, Margin = new Padding(5) };
            btnGauss.Click += (s, e) => ExecuteInversion(new GaussInversion());
            controlPanel.Controls.Add(btnGauss);

            btnBlock = new Button { Text = "Метод блоків", Width = 100, Margin = new Padding(5) };
            btnBlock.Click += (s, e) => ExecuteInversion(new BlockInversion());
            controlPanel.Controls.Add(btnBlock);

            btnClear = new Button { Text = "Очистити", Width = 80, Margin = new Padding(5) };
            btnClear.Click += BtnClear_Click;
            controlPanel.Controls.Add(btnClear);

            btnLoad = new Button { Text = "Завантажити", Width = 90, Margin = new Padding(5) };
            btnLoad.Click += BtnLoad_Click;
            controlPanel.Controls.Add(btnLoad);

            btnSave = new Button { Text = "Зберегти", Width = 80, Margin = new Padding(5) };
            btnSave.Click += BtnSave_Click;
            controlPanel.Controls.Add(btnSave);

            mainPanel.Controls.Add(controlPanel, 0, 0);
            mainPanel.SetColumnSpan(controlPanel, 2);

            dgvInput = CreateGrid();
            var panelInput = new GroupBox { Text = "Вхідна матриця", Dock = DockStyle.Fill };
            panelInput.Controls.Add(dgvInput);
            mainPanel.Controls.Add(panelInput, 0, 1);

            dgvOutput = CreateGrid();
            dgvOutput.ReadOnly = true;
            var panelOutput = new GroupBox { Text = "Обернена матриця", Dock = DockStyle.Fill };
            panelOutput.Controls.Add(dgvOutput);
            mainPanel.Controls.Add(panelOutput, 1, 1);

            rtbLogs = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Consolas", 10)
            };
            var panelLogs = new GroupBox { Text = "Логи та аналіз", Dock = DockStyle.Fill };
            panelLogs.Controls.Add(rtbLogs);
            mainPanel.Controls.Add(panelLogs, 0, 2);
            mainPanel.SetColumnSpan(panelLogs, 2);

            this.Controls.Add(mainPanel);
        }

        private DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                ColumnHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };
        }

        private void UpdateGridSize(DataGridView grid, int size)
        {
            grid.Rows.Clear();
            grid.Columns.Clear();
            for (int i = 0; i < size; i++)
            {
                grid.Columns.Add($"col{i}", "");
            }
            for (int i = 0; i < size; i++)
            {
                grid.Rows.Add();
                grid.Rows[i].Height = 30;
            }
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            int size = (int)numSize.Value;
            var matrix = MatrixFactory.GenerateRandom(size, -10, 10);
            DisplayMatrix(dgvInput, matrix);
            rtbLogs.AppendText("Згенеровано випадкову матрицю.\n");
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            int size = (int)numSize.Value;
            UpdateGridSize(dgvInput, size);
            UpdateGridSize(dgvOutput, size);
            rtbLogs.Clear();
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Excel files|*.xlsx|All files|*.*" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var matrix = MatrixFileManager.LoadFromFile(ofd.FileName);
                        if (matrix.Size > numSize.Maximum || matrix.Size < numSize.Minimum)
                        {
                            MessageBox.Show($"Розмірність матриці у файлі не підтримується ({matrix.Size}).", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        numSize.Value = matrix.Size;
                        DisplayMatrix(dgvInput, matrix);
                        rtbLogs.AppendText($"Матрицю успішно завантажено з файлу: {ofd.FileName}\n");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Помилка завантаження", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var matrix = ParseMatrixFromGrid(dgvOutput, (int)numSize.Value);
                using (var sfd = new SaveFileDialog { Filter = "Excel files|*.xlsx", DefaultExt = "xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        MatrixFileManager.SaveToFile(sfd.FileName, matrix);
                        rtbLogs.AppendText($"Результат збережено у файл: {sfd.FileName}\n");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка збереження", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExecuteInversion(IInversionAlgorithm algorithm)
        {
            try
            {
                int size = (int)numSize.Value;
                Matrix input = ParseMatrixFromGrid(dgvInput, size);

                double det = input.CalculateDeterminant();
                if (Math.Abs(det) < Matrix.EPS)
                {
                    MessageBox.Show("Матриця вироджена (визначник дорівнює нулю). Оберненої матриці не існує.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                rtbLogs.AppendText($"\n--- Запуск: {algorithm.Name} ---\n");
                rtbLogs.AppendText($"Визначник вхідної матриці: {det:F4}\n");

                InversionResult result = algorithm.Invert(input);

                if (result.IsSuccessful)
                {
                    DisplayMatrix(dgvOutput, result.ResultMatrix);
                    rtbLogs.AppendText(result.Logs);
                    rtbLogs.AppendText($"Час виконання: {result.ExecutionTimeMs} мс\n");
                    rtbLogs.AppendText($"Кількість елементарних операцій: {result.OperationsCount}\n");
                }
                else
                {
                    rtbLogs.AppendText($"Помилка виконання алгоритму: {result.ErrorMessage}\n");
                    MessageBox.Show(result.ErrorMessage, "Помилка обчислення", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Matrix ParseMatrixFromGrid(DataGridView grid, int size)
        {
            var matrix = new Matrix(size);
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    var cellValue = grid.Rows[i].Cells[j].Value;
                    if (cellValue != null && double.TryParse(cellValue.ToString(), out double val))
                    {
                        matrix[i, j] = val;
                    }
                    else
                    {
                        throw new FormatException($"Некоректне значення у рядку {i + 1}, стовпці {j + 1}. Введіть дійсне число.");
                    }
                }
            }
            return matrix;
        }

        private void DisplayMatrix(DataGridView grid, Matrix matrix)
        {
            if (matrix == null) return;
            for (int i = 0; i < matrix.Size; i++)
            {
                for (int j = 0; j < matrix.Size; j++)
                {
                    grid.Rows[i].Cells[j].Value = matrix[i, j].ToString("F4");
                }
            }
        }
    }
}