using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace El_Amel_Center_Formation.Helpers
{
    public static class OverlayHelper
    {
        private static Form overlayForm;

        /// <summary>
        /// Displays a semi-transparent overlay over the specified parent form.
        /// </summary>
        public static void ShowOverlay(Form parentForm, double opacity = 0.5)
        {
            try
            {
                // Close existing overlay if any
                if (overlayForm != null)
                {
                    overlayForm.Close();
                    overlayForm.Dispose();
                    overlayForm = null;
                }

                overlayForm = new Form
                {
                    FormBorderStyle = FormBorderStyle.None,
                    ShowInTaskbar = false,
                    StartPosition = FormStartPosition.Manual,
                    BackColor = Color.Black,
                    Opacity = opacity,
                    Bounds = parentForm.Bounds,
                    TopMost = true,
                    Owner = parentForm
                };

                // Optional: Close overlay when clicked
                overlayForm.Click += (s, e) =>
                {
                    HideOverlay();
                };

                overlayForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error showing overlay:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Hides the overlay if it exists.
        /// </summary>
        public static void HideOverlay()
        {
            try
            {
                if (overlayForm != null)
                {
                    overlayForm.Close();
                    overlayForm.Dispose();
                    overlayForm = null;
                }
            }
            catch { /* ignored */ }
        }

        public static void HideOverlayTemporarily()
        {
            if (overlayForm != null)
                overlayForm.TopMost = false;
        }

        public static void RestoreOverlay()
        {
            if (overlayForm != null)
                overlayForm.TopMost = true;
        }

    }

    public static class FormHelper
    {
        /// <summary>
        /// Fixes "TopMost" z-order issues when showing forms modally or over a dashboard.
        /// </summary>
        public static void ApplyTopMostFix(Form form)
        {
            form.TopMost = true;
            form.TopMost = false;
        }

        /// <summary>
        /// Makes the form fade in smoothly when shown.
        /// </summary>
        public static void FadeIn(Form form, int durationMs = 300)
        {
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = 20 };
            double step = (1.0 / (durationMs / timer.Interval));
            form.Opacity = 0;
            timer.Tick += (s, e) =>
            {
                form.Opacity += step;
                if (form.Opacity >= 1)
                {
                    form.Opacity = 1;
                    timer.Stop();
                    timer.Dispose();
                }
            };
            timer.Start();
        }

        /// <summary>
        /// Centers the form on screen or relative to its owner.
        /// </summary>
        public static void CenterForm(Form form)
        {
            if (form.Owner != null)
            {
                int x = form.Owner.Left + (form.Owner.Width - form.Width) / 2;
                int y = form.Owner.Top + (form.Owner.Height - form.Height) / 2;
                form.Location = new Point(Math.Max(0, x), Math.Max(0, y));
            }
            else
            {
                form.StartPosition = FormStartPosition.CenterScreen;
            }
        }

        /// <summary>
        /// Automatically attaches ESC key and overlay hiding behavior to any form.
        /// </summary>
        public static void AttachCommonEvents(Form form)
        {
            // ESC key closes the form
            form.KeyPreview = true;
            form.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    form.DialogResult = DialogResult.Cancel;
                    form.Close();
                }
            };

            // Ensure overlay hides when form closes
            form.FormClosed += (s, e) => OverlayHelper.HideOverlay();
        }

        /// <summary>
        /// Applies consistent visual setup for pop-up forms.
        /// </summary>
        public static void SetupPopup(Form form, int left = 450, int top = 130)
        {
            form.SuspendLayout();
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(left, top);
            form.Opacity = 0;
            form.ResumeLayout(false);
            
            ApplyTopMostFix(form);
           form.TopMost = true;
            AttachCommonEvents(form);
            FadeIn(form);
        }
    }
}
