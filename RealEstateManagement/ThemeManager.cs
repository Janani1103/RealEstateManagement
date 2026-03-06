using System.Drawing;
using System.Windows.Forms;

namespace RealEstateManagement
{
    public static class ThemeManager
    {
        // 🎨 Modern Color Palette
        public static readonly Color BackgroundColor = Color.FromArgb(244, 246, 249); // Light Grayish Blue
        public static readonly Color PrimaryColor = Color.FromArgb(41, 128, 185);     // Flat Blue
        public static readonly Color SecondaryColor = Color.FromArgb(52, 73, 94);     // Dark Slate
        public static readonly Color TextColor = Color.FromArgb(33, 37, 41);          // Very Dark Gray
        public static readonly Color GridBackColor = Color.White;
        public static readonly Font ModernFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font HeaderFont = new Font("Segoe UI", 11F, FontStyle.Bold);

        /// <summary>
        /// Call this method inside the Form's Constructor right after InitializeComponent();
        /// Example: ThemeManager.ApplyTheme(this);
        /// </summary>
        public static void ApplyTheme(Form form)
        {
            form.BackColor = BackgroundColor;
            form.Font = ModernFont;
            form.ForeColor = TextColor;
            form.FormBorderStyle = FormBorderStyle.FixedDialog; // Keeps it clean
            form.StartPosition = FormStartPosition.CenterScreen;

            ApplyThemeToControls(form.Controls);
        }

        private static void ApplyThemeToControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                // Recursive call for Panels, GroupBoxes, TabControls, etc.
                if (control.HasChildren)
                {
                    ApplyThemeToControls(control.Controls);
                }

                // 🔘 Stylish Buttons
                if (control is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = PrimaryColor;
                    btn.ForeColor = Color.White;
                    btn.Font = HeaderFont;
                    btn.Cursor = Cursors.Hand;
                    btn.Padding = new Padding(5);

                    // Add slight hover effect manually using events
                    btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(52, 152, 219); // Lighter Blue
                    btn.MouseLeave += (s, e) => btn.BackColor = PrimaryColor;
                }
                
                // 📝 Stylish TextBoxes
                else if (control is TextBox txt)
                {
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.BackColor = Color.White;
                    txt.Font = ModernFont;
                    txt.ForeColor = SecondaryColor;
                }

                // 🧾 Stylish DataGridView
                else if (control is DataGridView grid)
                {
                    grid.BackgroundColor = GridBackColor;
                    grid.BorderStyle = BorderStyle.None;
                    grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    grid.DefaultCellStyle.SelectionBackColor = PrimaryColor;
                    grid.DefaultCellStyle.SelectionForeColor = Color.White;
                    grid.DefaultCellStyle.BackColor = Color.White;
                    grid.DefaultCellStyle.ForeColor = TextColor;
                    grid.DefaultCellStyle.Font = ModernFont;
                    
                    grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = SecondaryColor;
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    grid.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
                    grid.EnableHeadersVisualStyles = false;
                    grid.RowHeadersVisible = false;      // Cleaner look
                    grid.AllowUserToAddRows = false;     // Prevent empty blank row at bottom
                    grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }

                // 🏷️ Labels
                else if (control is Label lbl)
                {
                    lbl.ForeColor = SecondaryColor;
                    if (lbl.Font.Bold)
                    {
                        lbl.Font = HeaderFont;
                    }
                }
            }
        }
    }
}
