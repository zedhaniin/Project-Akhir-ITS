using System;
using System.Drawing;
using System.Windows.Forms;

namespace AplikasiKasirKantinSekolah.Theme
{
    public static class StyleManager
    {
        public static readonly Font RegularFont = new Font("Segoe UI", 10, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Segoe UI", 10, FontStyle.Bold);
        public static readonly Font HeaderFont = new Font("Segoe UI", 14, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Segoe UI", 24, FontStyle.Bold);
        public static readonly Font LargeTitleFont = new Font("Segoe UI", 28, FontStyle.Bold);

        public static void ApplyToControl(Control control)
        {
            if (control.HasChildren)
            {
                foreach (Control child in control.Controls)
                {
                    ApplyToControl(child);
                }
            }

            if (control is Button btn)
            {
                ApplyToButton(btn);
            }
            else if (control is Label lbl)
            {
                ApplyToLabel(lbl);
            }
            else if (control is TextBox txt)
            {
                ApplyToTextBox(txt);
            }
            else if (control is ComboBox cmb)
            {
                ApplyToComboBox(cmb);
            }
            else if (control is DataGridView dgv)
            {
                ApplyToDataGridView(dgv);
            }
            else if (control is Panel pnl)
            {
                ApplyToPanel(pnl);
            }
        }

        public static void ApplyToButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = ColorScheme.Primary;
            btn.ForeColor = ColorScheme.Background;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Font = BoldFont;

            string textLower = btn.Text.ToLower();
            if (textLower.Contains("keluar") || textLower.Contains("batal") || textLower.Contains("hapus") || textLower.Contains("delete"))
            {
                btn.BackColor = ColorScheme.Danger;
                btn.ForeColor = Color.White;
            }
            else if (textLower.Contains("simpan") || textLower.Contains("save") || textLower.Contains("tambah") || textLower.Contains("add"))
            {
                btn.BackColor = ColorScheme.Success;
                btn.ForeColor = Color.White;
            }
        }

        public static void ApplyToLabel(Label lbl)
        {
            if (lbl.Font.Size > 18)
            {
                lbl.Font = TitleFont;
                lbl.ForeColor = ColorScheme.Primary;
            }
            else if (lbl.Font.Size > 11)
            {
                lbl.Font = HeaderFont;
                lbl.ForeColor = ColorScheme.TextPrimary;
            }
            else
            {
                lbl.Font = RegularFont;
                lbl.ForeColor = ColorScheme.TextSecondary;
            }
        }

        public static void ApplyToTextBox(TextBox txt)
        {
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor = ColorScheme.Surface;
            txt.ForeColor = ColorScheme.TextPrimary;
            txt.Font = RegularFont;
        }

        public static void ApplyToComboBox(ComboBox cmb)
        {
            cmb.FlatStyle = FlatStyle.Flat;
            cmb.BackColor = ColorScheme.Surface;
            cmb.ForeColor = ColorScheme.TextPrimary;
            cmb.Font = RegularFont;
        }

        public static void ApplyToDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = ColorScheme.Background;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = ColorScheme.Border;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.DefaultCellStyle.BackColor = ColorScheme.Surface;
            dgv.DefaultCellStyle.ForeColor = ColorScheme.TextPrimary;
            dgv.DefaultCellStyle.SelectionBackColor = ColorScheme.GridSelection;
            dgv.DefaultCellStyle.SelectionForeColor = ColorScheme.Background;
            dgv.DefaultCellStyle.Font = RegularFont;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorScheme.GridHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = ColorScheme.Primary;
            dgv.ColumnHeadersDefaultCellStyle.Font = BoldFont;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorScheme.GridAlternate;
        }

        public static void ApplyToPanel(Panel pnl)
        {
            pnl.BackColor = ColorScheme.Surface;
        }
    }
}
