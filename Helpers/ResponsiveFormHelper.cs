using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace El_Amel_Center_Formation.Helpers;

internal static class ResponsiveFormHelper
{
    private const int ScreenMargin = 40;
    private static readonly HashSet<IntPtr> ConfiguredForms = new();

    public static void EnableForApplication()
    {
        System.Windows.Forms.Application.Idle += (_, _) => ApplyToOpenForms();
    }

    private static void ApplyToOpenForms()
    {
        foreach (Form form in System.Windows.Forms.Application.OpenForms)
            ApplyOnce(form);
    }

    private static void ApplyOnce(Form form)
    {
        if (form.IsDisposed || form.Handle == IntPtr.Zero || ConfiguredForms.Contains(form.Handle))
            return;

        ConfiguredForms.Add(form.Handle);

        form.AutoScroll = true;

        var workingArea = Screen.FromControl(form).WorkingArea;
        var maxClientSize = new Size(
            Math.Max(320, workingArea.Width - ScreenMargin),
            Math.Max(240, workingArea.Height - ScreenMargin));

        if (IsMainWindow(form))
        {
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimumSize = new Size(
                Math.Min(900, maxClientSize.Width),
                Math.Min(600, maxClientSize.Height));
            form.WindowState = FormWindowState.Maximized;
            return;
        }

        if (form.ClientSize.Width > maxClientSize.Width || form.ClientSize.Height > maxClientSize.Height)
        {
            form.ClientSize = new Size(
                Math.Min(form.ClientSize.Width, maxClientSize.Width),
                Math.Min(form.ClientSize.Height, maxClientSize.Height));
        }

        if (form.WindowState == FormWindowState.Normal)
            CenterInsideWorkingArea(form, workingArea);
    }

    private static bool IsMainWindow(Form form)
    {
        return form.Name is "Dashboard"
            or "DashboardForm"
            or "SutdentForm"
            or "TeacherForm"
            or "FormationForm"
            or "Paiements"
            or "documents"
            or "Parameters"
            or "Status";
    }

    private static void CenterInsideWorkingArea(Form form, Rectangle workingArea)
    {
        form.Location = new Point(
            workingArea.Left + Math.Max(0, (workingArea.Width - form.Width) / 2),
            workingArea.Top + Math.Max(0, (workingArea.Height - form.Height) / 2));
    }
}
