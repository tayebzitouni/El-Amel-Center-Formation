using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace El_Amel_Center_Formation.Helpers
{
    public class usefulFunction
    {
        public static void ApplyTopMostFix(Form form)
        {
            void Fix(Control parent)
            {
                foreach (Control ctrl in parent.Controls)
                {
                    if (ctrl is Guna2DateTimePicker dtp)
                    {
                        dtp.DropDown += (s, e) => form.TopMost = false;
                        dtp.CloseUp += (s, e) => form.TopMost = true;
                    }
                    else
                    {
                        Fix(ctrl); // Recurse
                    }
                }
            }

            Fix(form);
        }

        public static void AttachEvents(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                // Handle all focusable Guna2 controls
                if (ctrl is Guna2TextBox ||
                    ctrl is Guna2ComboBox ||
                    ctrl is Guna2DateTimePicker ||
                    ctrl is Guna2NumericUpDown)
                {
                    ctrl.Enter += Control_GotFocus;
                    ctrl.Leave += Control_LostFocus;
                }

                // Special handling for TabControl
                if (ctrl is Guna2TabControl tabControl)
                {
                    foreach (TabPage tabPage in tabControl.TabPages)
                    {
                        AttachEvents(tabPage);
                    }
                }
                else if (ctrl.HasChildren)
                {
                    AttachEvents(ctrl);
                }
            }
        }
        private static void Control_GotFocus(object sender, EventArgs e)
        {
            if (sender is Guna2TextBox tb)
                tb.BorderThickness = 2;
            else if (sender is Guna2ComboBox cb)
                cb.BorderThickness = 2;
            else if (sender is Guna2DateTimePicker dtp)
                dtp.BorderThickness = 2;
            else if (sender is Guna2NumericUpDown nud)
                nud.BorderThickness = 2;
        }

        private static void Control_LostFocus(object sender, EventArgs e)
        {
            if (sender is Guna2TextBox tb)
                tb.BorderThickness = 1;
            else if (sender is Guna2ComboBox cb)
                cb.BorderThickness = 1;
            else if (sender is Guna2DateTimePicker dtp)
                dtp.BorderThickness = 1;
            else if (sender is Guna2NumericUpDown nud)
                nud.BorderThickness = 1;
        }

        public static void filter(Guna2DataGridView guna2DataGridView11, Guna2TextBox guna2TextBox1)
        {
            string searchText = guna2TextBox1.Text.Trim().ToLower();
            bool isSearchEmpty = string.IsNullOrEmpty(searchText);

            guna2DataGridView11.SuspendLayout();

            foreach (DataGridViewRow row in guna2DataGridView11.Rows)
            {
                if (row.IsNewRow) continue;

                bool matchFound = false;

                if (isSearchEmpty)
                {
                    matchFound = true;
                }
                else
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        string cellValue = cell.Value?.ToString().ToLower() ?? "";
                        if (cellValue.Contains(searchText))
                        {
                            matchFound = true;
                            break;
                        }
                    }
                }

                row.Visible = matchFound;
            }

            guna2DataGridView11.ResumeLayout();
        }
        public static void guna2DataGridView11_CellPainting(object sender, DataGridViewCellPaintingEventArgs e, int i)
        {
            if (e.RowIndex >= 0) // Only handle data rows (not header)
            {
                string value = e.FormattedValue?.ToString();

                // Handle column index 2 (original status values)
             
                 if (e.ColumnIndex == i)
                {
                    e.Handled = true;
                    e.PaintBackground(e.CellBounds, true);

                    Color bgColor = Color.Transparent;
                    Color textColor = Color.Black;
                    Color borderColor = Color.Transparent;
                    bool drawBorder = true; // Always draw border for status cells

                    if (value == "Check-In" || value == "True" || value == "true")
                    {
                        bgColor = Color.FromArgb(230, 245, 230); // Light green
                        textColor = Color.FromArgb(0, 128, 0); // Dark green
                        borderColor = Color.FromArgb(180, 220, 180); // Border color
                    }
                    else if (value == "Check-Out" || value == "false" || value == "False")
                    {
                        bgColor = Color.FromArgb(255, 230, 230); // Light red
                        textColor = Color.FromArgb(200, 0, 0); // Dark red
                        borderColor = Color.FromArgb(220, 180, 180); // Border color
                    }
                    //else if (value == "En retard")
                    //{
                    //    bgColor = Color.FromArgb(255, 243, 205); // Light yellow
                    //    textColor = Color.FromArgb(133, 100, 4); // Dark yellow/brown
                    //    borderColor = Color.FromArgb(220, 200, 150); // Border color
                    //}
                    //else // Default styling if none match
                    //{
                    //    bgColor = Color.FromArgb(255, 243, 205); // Light yellow
                    //    textColor = Color.FromArgb(133, 100, 4); // Dark yellow/brown
                    //    borderColor = Color.FromArgb(220, 200, 150); //
                    //    bgColor = Color.FromArgb(220, 255, 220); // Light green
                    //    textColor = Color.Green;
                    //    bgColor = Color.FromArgb(220, 235, 255); // Light blue
                    //    textColor = Color.RoyalBlue;

                    //    //bgColor = Color.FromArgb(204, 239, 245); // Light blue
                    //    //textColor = Color.FromArgb(0, 57, 72);
                    //    //bgColor = Color.FromArgb(240, 240, 240);
                    //    //textColor = Color.FromArgb(100, 100, 100);
                    //    //borderColor = Color.FromArgb(200, 200, 200);
                    //}

                    DrawStyledCell(e, bgColor, textColor, borderColor, false);
                }

            }

        }

        public static void DrawStyledCell(DataGridViewCellPaintingEventArgs e, Color bgColor, Color textColor, Color borderColor, bool drawBorder)
        {
            string value = e.FormattedValue?.ToString();
            SizeF textSize = e.Graphics.MeasureString(value, e.CellStyle.Font);
            int padding = 8;
            Rectangle rect = new Rectangle(
                e.CellBounds.X + (e.CellBounds.Width - (int)textSize.Width - padding * 2) / 2,
                e.CellBounds.Y + (e.CellBounds.Height - (int)textSize.Height - 4) / 2,
                (int)textSize.Width + padding * 2,
                (int)textSize.Height + 4
            );

            using (SolidBrush brush = new SolidBrush(bgColor))
            {
                GraphicsExtensions.FillRoundedRectangle(e.Graphics, brush, rect, 10);
            }

            if (drawBorder)
            {
                using (Pen pen = new Pen(borderColor, 1.5f)) 
                {
                  GraphicsExtensions.DrawRoundedRectangle(e.Graphics, pen, rect, 10);
                }
            }

            TextRenderer.DrawText(
                e.Graphics,
                value,
                e.CellStyle.Font,
                rect,
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
        }



    }

    public static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(Graphics g, Brush brush, Rectangle bounds, int cornerRadius)
        {
            using (GraphicsPath path = RoundedRect(bounds, cornerRadius))
            {
                g.FillPath(brush, path);
            }
        }


        public static void DrawRoundedRectangle(Graphics g, Pen pen, Rectangle bounds, int cornerRadius)
        {
            using (GraphicsPath path = RoundedRect(bounds, cornerRadius))
            {
                g.DrawPath(pen, path);
            }
        }

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            // top left arc  
            path.AddArc(arc, 180, 90);

            // top right arc  
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);

            // bottom right arc  
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // bottom left arc 
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }
    }
}
