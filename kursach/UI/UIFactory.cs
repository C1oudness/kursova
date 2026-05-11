using System.Drawing;
using System.Windows.Forms;

namespace MatrixInversionApp.UI
{
    /// <summary>
    /// Фабричні методи для побудови типових елементів інтерфейсу.
    /// Забезпечує єдиний стиль у всьому застосунку.
    /// </summary>
    internal static class UIFactory
    {
        // ── Шрифти ────────────────────────────────────────────────────────────
        public static readonly Font FontBase    = new Font("Segoe UI",  9.5f);
        public static readonly Font FontBold    = new Font("Segoe UI",  9.5f, FontStyle.Bold);
        public static readonly Font FontSmall   = new Font("Segoe UI",  8.5f);
        public static readonly Font FontLabel   = new Font("Segoe UI",  8.5f, FontStyle.Bold);
        public static readonly Font FontMono    = new Font("Consolas",  9.0f);
        public static readonly Font FontMonoSm  = new Font("Consolas",  8.5f);
        public static readonly Font FontHeader  = new Font("Segoe UI", 13.0f, FontStyle.Bold);
        public static readonly Font FontSubhead = new Font("Segoe UI",  8.5f);

        // ─────────────────────────────────────────────────────────────────────
        //  КНОПКИ
        // ─────────────────────────────────────────────────────────────────────

        /// <summary>Первинна синя кнопка.</summary>
        public static Button PrimaryButton(string text, int width = 160)
        {
            var btn = new Button
            {
                Text      = text,
                Width     = width,
                Height    = 34,
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.Accent,
                ForeColor = AppColors.TextOnAccent,
                Font      = FontBold,
                Cursor    = Cursors.Hand,
                Margin    = new Padding(0, 0, 8, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = AppColors.AccentHover;
            btn.MouseLeave += (s, e) => btn.BackColor = AppColors.Accent;
            return btn;
        }

        /// <summary>Вторинна біла кнопка з рамкою.</summary>
        public static Button SecondaryButton(string text, int width = 130)
        {
            var btn = new Button
            {
                Text      = text,
                Width     = width,
                Height    = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.BgCard,
                ForeColor = AppColors.TextPrimary,
                Font      = FontSmall,
                Cursor    = Cursors.Hand,
                Margin    = new Padding(0, 0, 6, 0)
            };
            btn.FlatAppearance.BorderColor = AppColors.Border;
            btn.FlatAppearance.BorderSize  = 1;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(243, 244, 246);
            btn.MouseLeave += (s, e) => btn.BackColor = AppColors.BgCard;
            return btn;
        }

        /// <summary>Небезпечна червона кнопка (очищення, скидання).</summary>
        public static Button DangerButton(string text, int width = 120)
        {
            var btn = new Button
            {
                Text      = text,
                Width     = width,
                Height    = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = AppColors.BgCard,
                ForeColor = AppColors.Error,
                Font      = FontSmall,
                Cursor    = Cursors.Hand,
                Margin    = new Padding(0, 0, 6, 0)
            };
            btn.FlatAppearance.BorderColor = Color.FromArgb(254, 202, 202);
            btn.FlatAppearance.BorderSize  = 1;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(254, 242, 242);
            btn.MouseLeave += (s, e) => btn.BackColor = AppColors.BgCard;
            return btn;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  СІТКИ (DataGridView)
        // ─────────────────────────────────────────────────────────────────────

        /// <summary>Створює стилізований DataGridView для матриці.</summary>
        public static DataGridView MatrixGrid(bool readOnly = false)
        {
            var dgv = new DataGridView
            {
                Dock                        = DockStyle.Top,
                ReadOnly                    = readOnly,
                RowHeadersVisible           = false,
                AllowUserToAddRows          = false,
                AllowUserToDeleteRows       = false,
                AllowUserToResizeRows       = false,
                AllowUserToResizeColumns    = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight         = 26,
                RowTemplate                 = { Height = 28 },
                AutoSizeColumnsMode         = DataGridViewAutoSizeColumnsMode.Fill,
                GridColor                   = AppColors.Border,
                BackgroundColor             = AppColors.BgCard,
                BorderStyle                 = BorderStyle.None,
                SelectionMode               = DataGridViewSelectionMode.CellSelect,
                CellBorderStyle             = DataGridViewCellBorderStyle.Single,
                Height                      = 140,
                TabStop                     = true
            };

            // Заголовки стовпців
            dgv.ColumnHeadersDefaultCellStyle.BackColor  = AppColors.BgGridHead;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor  = AppColors.TextMuted;
            dgv.ColumnHeadersDefaultCellStyle.Font       = FontLabel;
            dgv.ColumnHeadersDefaultCellStyle.Alignment  = DataGridViewContentAlignment.MiddleCenter;
            dgv.EnableHeadersVisualStyles                 = false;

            // Клітини
            dgv.DefaultCellStyle.Font      = FontMono;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = AppColors.TextPrimary;

            if (readOnly)
                dgv.DefaultCellStyle.BackColor = AppColors.BgResult;

            return dgv;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  МІТКИ
        // ─────────────────────────────────────────────────────────────────────

        /// <summary>Підпис секції (синій жирний).</summary>
        public static Label SectionLabel(string text)
        {
            return new Label
            {
                Text      = text,
                ForeColor = AppColors.Accent,
                Font      = FontLabel,
                AutoSize  = true,
                Dock      = DockStyle.Top,
                Padding   = new Padding(0, 0, 0, 6)
            };
        }

        /// <summary>Рядок статусу (визначник, час тощо).</summary>
        public static Label StatusLabel()
        {
            return new Label
            {
                Dock      = DockStyle.Top,
                Height    = 22,
                ForeColor = AppColors.TextMuted,
                Font      = FontSmall,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(2, 0, 0, 0)
            };
        }

        // ─────────────────────────────────────────────────────────────────────
        //  КАРТКИ
        // ─────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Панель-картка з підписом секції та тонкою рамкою.
        /// Повертає (карту, внутрішній контейнер).
        /// </summary>
        public static (Panel card, Panel inner) Card(string sectionTitle)
        {
            var card = new Panel
            {
                Dock      = DockStyle.Top,
                AutoSize  = true,
                BackColor = AppColors.BgCard,
                Padding   = new Padding(14, 10, 14, 14),
                Margin    = new Padding(0, 0, 0, 10)
            };

            card.Paint += (s, e) =>
            {
                using var pen = new Pen(AppColors.Border);
                e.Graphics.DrawRectangle(pen,
                    new Rectangle(0, 0, card.Width - 1, card.Height - 1));
            };

            var titleLbl = SectionLabel(sectionTitle);
            card.Controls.Add(titleLbl);

            var inner = new Panel
            {
                Dock      = DockStyle.Top,
                AutoSize  = true,
                BackColor = Color.Transparent
            };
            card.Controls.Add(inner);

            return (card, inner);
        }

        // ─────────────────────────────────────────────────────────────────────
        //  РЯДОК КНОПОК
        // ─────────────────────────────────────────────────────────────────────

        /// <summary>FlowLayoutPanel для горизонтального ряду кнопок.</summary>
        public static FlowLayoutPanel ButtonRow(int height = 38)
        {
            return new FlowLayoutPanel
            {
                Dock          = DockStyle.Top,
                Height        = height,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents  = false,
                BackColor     = Color.Transparent,
                Padding       = new Padding(0)
            };
        }
    }
}
