using System.Drawing;

namespace MatrixInversionApp.UI
{
    /// <summary>
    /// Централізована палітра кольорів застосунку.
    /// Всі елементи GUI посилаються на ці константи.
    /// </summary>
    internal static class AppColors
    {
        // Фони
        public static readonly Color BgPage    = Color.FromArgb(243, 244, 246);
        public static readonly Color BgCard    = Color.White;
        public static readonly Color BgInput   = Color.FromArgb(249, 250, 251);
        public static readonly Color BgResult  = Color.FromArgb(240, 253, 244);
        public static readonly Color BgHeader  = Color.FromArgb(37, 99, 235);
        public static readonly Color BgGridHead = Color.FromArgb(239, 246, 255);

        // Акценти
        public static readonly Color Accent       = Color.FromArgb(37, 99, 235);
        public static readonly Color AccentHover  = Color.FromArgb(29, 78, 216);
        public static readonly Color AccentSecond = Color.FromArgb(16, 185, 129);

        // Текст
        public static readonly Color TextPrimary = Color.FromArgb(17,  24,  39);
        public static readonly Color TextMuted   = Color.FromArgb(107, 114, 128);
        public static readonly Color TextOnAccent = Color.White;

        // Семантичні
        public static readonly Color Success = Color.FromArgb(16, 185, 129);
        public static readonly Color Error   = Color.FromArgb(220, 38,  38);
        public static readonly Color Warning = Color.FromArgb(234, 179,  8);

        // Межі
        public static readonly Color Border       = Color.FromArgb(229, 231, 235);
        public static readonly Color BorderAccent = Color.FromArgb(147, 197, 253);
    }
}
