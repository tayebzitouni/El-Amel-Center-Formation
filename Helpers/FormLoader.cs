using Application.Interface;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace El_Amel_Center_Formation.Helpers
{
    public static class FormLoader
    {
        public static void LoadFormInPanel(System.Windows.Forms.Panel panel, System.Windows.Forms.Form form)
        {
            panel.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            form.Dock = System.Windows.Forms.DockStyle.Fill;

            panel.Controls.Add(form);
            form.Show();
            FluidLayoutHelper.Apply(form);
        }

        public static  async Task LoadStudentsAsync(IStudentService studentService, Guna2ComboBox guna2ComboBox1)
        {
            try
            {
                guna2ComboBox1.DataSource = null;
                guna2ComboBox1.Items.Clear();

                var teachers = (await studentService.GetAllAsync()).ToList();

                if (teachers.Any())
                {
                    guna2ComboBox1.DataSource = teachers;
                    guna2ComboBox1.DisplayMember = "FullName";
                    guna2ComboBox1.ValueMember = "Id";
                    guna2ComboBox1.SelectedIndex = -1; // optional
                }
                else
                {
                    guna2ComboBox1.Items.Add("⚠️ Aucun employé trouvé");
                    guna2ComboBox1.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des employés :\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public static async Task LoadForamtionAsync(int studentId , IFormationService formationService, Guna2ComboBox guna2ComboBox1)
        {
            try
            {
                guna2ComboBox1.DataSource = null;
                guna2ComboBox1.Items.Clear();

                var teachers = (await formationService.GetByStudentIdAsync(studentId)).ToList();

                if (teachers.Any())
                {
                    guna2ComboBox1.DataSource = teachers;
                    guna2ComboBox1.DisplayMember = "Name";
                    guna2ComboBox1.ValueMember = "Id";
                    guna2ComboBox1.SelectedIndex = -1; // optional
                }
                else
                {
                    guna2ComboBox1.Items.Add("⚠️ Aucun Formtion trouvé");
                    guna2ComboBox1.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des Formation:\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static async Task LoadTeachersAsync(ITeacherService teacherService, Guna2ComboBox guna2ComboBox1)
        {
            try
            {
                guna2ComboBox1.DataSource = null;
                guna2ComboBox1.Items.Clear();

                var teachers = (await teacherService.GetAllAsync()).ToList();

                if (teachers.Any())
                {
                    guna2ComboBox1.DataSource = teachers;
                    guna2ComboBox1.DisplayMember = "FullName";
                    guna2ComboBox1.ValueMember = "Id";
                    guna2ComboBox1.SelectedIndex = -1; // optional
                }
                else
                {
                    guna2ComboBox1.Items.Add("⚠️ Aucun employé trouvé");
                    guna2ComboBox1.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des employés :\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}
