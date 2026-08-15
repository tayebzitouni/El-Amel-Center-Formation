using Guna.UI2.WinForms;
using System.Windows.Forms;

namespace El_Amel_Center_Formation.Helpers;

internal static class FluidLayoutHelper
{
    public static void Apply(Form form)
    {
        ConfigureControls(form, form.Controls);
        ResizeContent(form);
        form.Resize += (_, _) => ResizeContent(form);
    }

    private static void ConfigureControls(Form form, Control.ControlCollection controls)
    {
        foreach (Control control in controls)
        {
            ConfigureControl(form, control);

            if (control.HasChildren)
                ConfigureControls(form, control.Controls);
        }
    }

    private static void ConfigureControl(Form form, Control control)
    {
        if (control is DataGridView)
        {
            control.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            return;
        }

        if (control is FlowLayoutPanel flowLayoutPanel)
        {
            if (IsPaginationPanel(flowLayoutPanel))
            {
                flowLayoutPanel.Anchor = AnchorStyles.Bottom;
                return;
            }

            flowLayoutPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            return;
        }

        if (control is Guna2Button or Guna2TextBox or Guna2ComboBox)
        {
            if (control.Left > form.ClientSize.Width / 2)
                control.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }
    }

    private static void ResizeContent(Form form)
    {
        foreach (Control control in form.Controls)
            ResizeControl(form, control);

        CenterPaginationPanels(form);
    }

    private static void ResizeControl(Form form, Control control)
    {
        const int rightMargin = 28;
        const int bottomMargin = 76;

        if (control is DataGridView)
        {
            control.Width = Math.Max(320, form.ClientSize.Width - control.Left - rightMargin);
            control.Height = Math.Max(160, form.ClientSize.Height - control.Top - bottomMargin);
            return;
        }

        if (control is FlowLayoutPanel flowLayoutPanel && !IsPaginationPanel(flowLayoutPanel))
        {
            control.Width = Math.Max(320, form.ClientSize.Width - control.Left - rightMargin);
            control.Height = Math.Max(160, form.ClientSize.Height - control.Top - rightMargin);
            return;
        }

        if (control is Guna2Button or Guna2TextBox or Guna2ComboBox)
        {
            if (control.Anchor.HasFlag(AnchorStyles.Right))
                control.Left = Math.Max(0, form.ClientSize.Width - control.Width - rightMargin);
        }
    }

    private static void CenterPaginationPanels(Form form)
    {
        foreach (Control control in form.Controls)
        {
            if (control is FlowLayoutPanel flowLayoutPanel && IsPaginationPanel(flowLayoutPanel))
            {
                flowLayoutPanel.Left = Math.Max(0, (form.ClientSize.Width - flowLayoutPanel.Width) / 2);
                flowLayoutPanel.Top = Math.Max(0, form.ClientSize.Height - flowLayoutPanel.Height - 22);
            }
        }
    }

    private static bool IsPaginationPanel(FlowLayoutPanel panel)
    {
        return panel.Controls.Cast<Control>().Any(control =>
            control.Text.Contains("Precedent", StringComparison.OrdinalIgnoreCase)
            || control.Text.Contains("Précédent", StringComparison.OrdinalIgnoreCase)
            || control.Text.Contains("Suivant", StringComparison.OrdinalIgnoreCase));
    }
}
