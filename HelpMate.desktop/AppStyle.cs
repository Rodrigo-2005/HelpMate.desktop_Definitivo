using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace HelpMateApp.UI.Theming
{
    public static class AppStyle
    {
        
        public static ThemePalette Theme = new ThemePalette();

        public static void Apply(Form form)
        {
           
            if (IsDesignMode(form)) return;

            form.BackColor = Theme.BackgroundMain;
            form.ForeColor = Theme.TextPrimary;
            form.Font = new Font(Theme.FontFamily, form.Font.Size, form.Font.Style);

            
            var logo = FindPictureBox(form, "picLogo");
            if (logo != null)
            {
                logo.SizeMode = PictureBoxSizeMode.Zoom;
                logo.Anchor = AnchorStyles.Top;
                logo.BackColor = Color.Transparent;
            }

            foreach (Control c in form.Controls) StyleControl(c);
        }

        

        private static bool IsDesignMode(Control c)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return true;
            Control p = c;
            while (p != null)
            {
                if (p.Site != null && p.Site.DesignMode) return true;
                p = p.Parent;
            }
            return false;
        }

        
        private const string StyledFlag = "__styled__";
        private static bool MarkAsStyled(Control c)
        {
            if (c.AccessibleDescription == StyledFlag) return false;
            c.AccessibleDescription = StyledFlag;
            return true;
        }

        private static string GetKind(object tag)
        {
            var s = tag as string;
            if (string.IsNullOrWhiteSpace(s)) return null;
            return s.Split('|')[0].Trim(); 
        }

        

        private static void StyleControl(Control c)
        {
            switch (c)
            {
                
                case Panel p when p.Tag != null && p.Tag.ToString() == "header":
                    p.BackColor = Theme.HeaderBar;
                    p.Padding = new Padding(12);
                    p.BorderStyle = BorderStyle.None;
                    break;

                case Panel p:
                    p.BackColor = (p.Tag != null && p.Tag.ToString() == "surface") ? Theme.Surface : Theme.SurfaceAlt;
                    p.Padding = new Padding(12);
                    p.BorderStyle = BorderStyle.None;
                    break;

                
                case LinkLabel ll:
                    ll.LinkColor = Theme.Accent;
                    ll.ActiveLinkColor = Theme.AccentHover;
                    ll.VisitedLinkColor = Theme.Accent;
                    ll.BackColor = Color.Transparent;
                    break;

                case Label l:
                    l.ForeColor = (l.Tag != null && l.Tag.ToString() == "muted") ? Theme.TextMuted : Theme.TextPrimary;
                    l.BackColor = Color.Transparent;
                    break;

                case GroupBox g:
                    g.BackColor = Theme.Surface;
                    g.ForeColor = Theme.TextPrimary;
                    g.Font = new Font(Theme.FontFamily, 9.5f, FontStyle.Bold);
                    break;

                case Button b:
                    StylePrimaryButton(b);
                    break;

                case TextBox t:
                    StyleTextBox(t);
                    break;

                case ComboBox cb:
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.BackColor = Theme.InputBackground;   
                    cb.ForeColor = Theme.InputForeground;
                    break;

                case DataGridView gv:
                    StyleGrid(gv);
                    break;

                case TabControl tc:
                    StyleTabs(tc);
                    break;
            }

            
            foreach (Control child in c.Controls) StyleControl(child);
        }

        private static void StylePrimaryButton(Button b)
        {
            
            if (!MarkAsStyled(b)) return;

            string kind = GetKind(b.Tag);
            bool primary = string.Equals(kind, "primary", StringComparison.OrdinalIgnoreCase);
            bool ghost = string.Equals(kind, "ghost", StringComparison.OrdinalIgnoreCase);

            b.FlatStyle = FlatStyle.Flat;
            b.UseVisualStyleBackColor = false;         
            b.UseCompatibleTextRendering = false;      
            b.TextImageRelation = TextImageRelation.Overlay;
            b.Image = null;
            b.TextAlign = ContentAlignment.MiddleCenter;

            b.FlatAppearance.BorderSize = ghost ? 1 : 0;
            b.FlatAppearance.BorderColor = Theme.Border;

            b.BackColor = primary ? Theme.Accent
                                  : (ghost ? Color.Transparent : Theme.SurfaceAlt);

            b.ForeColor = primary ? Theme.ButtonPrimaryText : Theme.ButtonDefaultText;

            
            b.FlatAppearance.MouseOverBackColor = primary ? Theme.AccentHover : ControlPaint.Light(Theme.SurfaceAlt);
            b.FlatAppearance.MouseDownBackColor = primary ? Theme.AccentHover : ControlPaint.Dark(Theme.SurfaceAlt);

            if (b.Height < 36) b.Height = 36;
            b.Padding = new Padding(12, 8, 12, 8);

            
            b.Paint += (object sender, PaintEventArgs e) =>
            {
                Rectangle rect = b.ClientRectangle;
                int radius = 8;
                using (GraphicsPath path = Rounded(rect, radius))
                {
                    b.Region = new Region(path);
                }
            };

            
            EventHandler onEnter = (s, e) =>
            {
                if (primary) b.BackColor = Theme.AccentHover;
                else if (!ghost) b.BackColor = ControlPaint.Light(Theme.SurfaceAlt);
            };
            EventHandler onLeave = (s, e) =>
            {
                if (primary) b.BackColor = Theme.Accent;
                else if (!ghost) b.BackColor = Theme.SurfaceAlt;
            };
            b.MouseEnter += onEnter;
            b.MouseLeave += onLeave;

            
            if (b.Tag is string st && !st.Contains("|styled"))
                b.Tag = st + "|styled";
        }

        private static void StyleTextBox(TextBox t)
        {
            t.BorderStyle = BorderStyle.FixedSingle;
            t.BackColor = Theme.InputBackground;   
            t.ForeColor = Theme.InputForeground;   
            t.Margin = new Padding(0, 0, 0, 8);
        }

        private static void StyleGrid(DataGridView gv)
        {
            gv.BackgroundColor = Theme.Surface;
            gv.BorderStyle = BorderStyle.None;
            gv.EnableHeadersVisualStyles = false;

            gv.ColumnHeadersDefaultCellStyle.BackColor = Theme.GridHeader;
            gv.ColumnHeadersDefaultCellStyle.ForeColor = Theme.TextPrimary;
            gv.ColumnHeadersDefaultCellStyle.Font = new Font(Theme.FontFamily, 9f, FontStyle.Bold);
            gv.ColumnHeadersHeight = 36;

            gv.DefaultCellStyle.BackColor = Theme.Surface;
            gv.DefaultCellStyle.ForeColor = Theme.TextPrimary;
            gv.DefaultCellStyle.SelectionBackColor = ControlPaint.Light(Theme.Accent, 0.6f);
            gv.DefaultCellStyle.SelectionForeColor = Theme.TextPrimary;

            gv.AlternatingRowsDefaultCellStyle.BackColor = Theme.GridAltRow;
            gv.GridColor = Theme.Border;
        }

        private static void StyleTabs(TabControl tc)
        {
            tc.Appearance = TabAppearance.Normal;
            tc.Padding = new Point(16, 6);
            tc.DrawMode = TabDrawMode.OwnerDrawFixed;

            tc.DrawItem += (object sender, DrawItemEventArgs e) =>
            {
                TabControl tcc = (TabControl)sender;
                TabPage tab = tcc.TabPages[e.Index];
                bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

                Color bg = isSelected ? Theme.Surface : Theme.SurfaceAlt;

                using (SolidBrush br = new SolidBrush(bg))
                {
                    e.Graphics.FillRectangle(br, e.Bounds);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    tab.Text,
                    new Font(Theme.FontFamily, 9f, isSelected ? FontStyle.Bold : FontStyle.Regular),
                    e.Bounds,
                    Theme.TextPrimary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
            };
        }

        private static GraphicsPath Rounded(Rectangle r, int radius)
        {
            int d = radius * 2;
            GraphicsPath p = new GraphicsPath();
            p.StartFigure();

            
            p.AddArc(new Rectangle(r.X, r.Y, d, d), 180f, 90f);
            
            p.AddArc(new Rectangle(r.Right - d, r.Y, d, d), 270f, 90f);
            
            p.AddArc(new Rectangle(r.Right - d, r.Bottom - d, d, d), 0f, 90f);
            
            p.AddArc(new Rectangle(r.X, r.Bottom - d, d, d), 90f, 90f);

            p.CloseFigure();
            return p;
        }

        private static PictureBox FindPictureBox(Control root, string name)
        {
            PictureBox pb = root as PictureBox;
            if (pb != null && pb.Name == name) return pb;

            foreach (Control c in root.Controls)
            {
                PictureBox found = FindPictureBox(c, name);
                if (found != null) return found;
            }
            return null;
        }
    }
}