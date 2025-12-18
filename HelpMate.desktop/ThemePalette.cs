using System;
using System.Drawing;

namespace HelpMateApp.UI.Theming
{
    public class ThemePalette
    {
        
        public Color BackgroundMain { get; set; } = FromHex("#0F0A2A"); 
        public Color Surface { get; set; } = FromHex("#161133"); 
        public Color SurfaceAlt { get; set; } = FromHex("#1C1740"); 
        public Color HeaderBar { get; set; } = FromHex("#060013"); 
        
        public Color Accent { get; set; } = FromHex("#7701AD");
        public Color AccentHover { get; set; } = FromHex("#2A015D");

        
        public Color TextPrimary { get; set; } = FromHex("#F3EAFB");
        public Color TextMuted { get; set; } = FromHex("#C8B6DD");

        
        public Color Border { get; set; } = FromHex("#2A2142");

        
        public Color GridHeader { get; set; } = FromHex("#1D1740");
        public Color GridAltRow { get; set; } = FromHex("#171233");

        
        public Color InputBackground { get; set; } = FromHex("#FFFFFF");
        public Color InputForeground { get; set; } = FromHex("#111111");

        
        public Color ButtonPrimaryText { get; set; } = FromHex("#000000"); 
        public Color ButtonDefaultText { get; set; } = FromHex("#F3EAFB"); 

        
        public Color Success { get; set; } = FromHex("#16A34A");
        public Color Warning { get; set; } = FromHex("#D97706");
        public Color Danger { get; set; } = FromHex("#DC2626");

        public string FontFamily { get; set; } = "Segoe UI";

        public static Color FromHex(string hex)
        {
            if (string.IsNullOrEmpty(hex)) throw new ArgumentException("hex inválido");
            string s = hex.Trim().TrimStart('#');
            if (s.Length == 6)
            {
                byte r = Convert.ToByte(s.Substring(0, 2), 16);
                byte g = Convert.ToByte(s.Substring(2, 2), 16);
                byte b = Convert.ToByte(s.Substring(4, 2), 16);
                return Color.FromArgb(255, r, g, b);
            }
            if (s.Length == 8)
            {
                byte a = Convert.ToByte(s.Substring(0, 2), 16);
                byte r = Convert.ToByte(s.Substring(2, 2), 16);
                byte g = Convert.ToByte(s.Substring(4, 2), 16);
                byte b = Convert.ToByte(s.Substring(6, 2), 16);
                return Color.FromArgb(a, r, g, b);
            }
            throw new ArgumentException("Use #RRGGBB ou #AARRGGBB");
        }
    }
}