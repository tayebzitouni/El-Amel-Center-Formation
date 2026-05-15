using Application.Dtos;
using Application.Interface;
using Application.Services;
using El_Amel_Center_Formation.Helpers;
using Guna.UI2.WinForms;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace El_Amel_Center_Formation.Forms
{
    public partial class AddFormation : Form
    {

        private IFormationService _formationService;
        private ITeacherService _teacherService;
        private int? _FormationId;

        public AddFormation(IFormationService formationService, ITeacherService teacherService,Core.Models.Formation formationToEdit)
        {
            InitializeComponent();
            _formationService = formationService;
            _teacherService = teacherService;
            _FormationId = formationToEdit.Id ;

            FormHelper.SetupPopup(this);
            this.Text = "Mettre à jour les ";
            guna2Button1.Text = "Mettre à jour ";


            guna2TextBox1.Text = formationToEdit.Name;

            guna2ComboBox2.SelectedItem = formationToEdit.TypeClasse;
            guna2NumericUpDown3.Value = formationToEdit.WeeklyHours;
           
            guna2ToggleSwitch1.Checked = formationToEdit.IsAcitve;
            guna2TextBox3.Text = formationToEdit.Description ?? string.Empty;

            this.Load += async (s, e) =>
            {
                await LoadTeachersAsync();

                if (formationToEdit.Teacherid != 0)
                {
                    guna2ComboBox1.SelectedValue = formationToEdit.Teacherid;
                }
            };
        }


        private async Task LoadTeachersAsync()
        {
            try
            {
                guna2ComboBox1.DataSource = null;
                guna2ComboBox1.Items.Clear();

                var teachers = (await _teacherService.GetAllAsyncToComboBox()).ToList();

                if (teachers.Any())
                {
                    guna2ComboBox1.DataSource = teachers;
                    guna2ComboBox1.DisplayMember = "FullName";
                    guna2ComboBox1.ValueMember = "Id";
                    guna2ComboBox1.SelectedIndex = -1; // optional
                }
                else
                {
                    guna2ComboBox1.Items.Add("⚠️ Aucun enseignant trouvé");
                    guna2ComboBox1.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des enseignants:\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        public AddFormation(IFormationService formationService, ITeacherService teacherService)
        {
            InitializeComponent();
            _formationService = formationService;

             FormHelper.SetupPopup(this);
            _teacherService = teacherService;
            this.Load += AddFormation_Load;

        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            
            int id = 0;
            if (guna2ComboBox1.SelectedValue is int teacherId)
            {
                id  = teacherId;
            }
            else
            {
                MessageBox.Show("⚠️ Veuillez sélectionner l'enseignant d'abord", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }


            try
            {

                var dto = new FormationCreateDto()
                {
                    Name = guna2TextBox1.Text.Trim(),
                    CratedDate = DateTime.Now,

               //     Price = Convert.ToInt32(guna2NumericUpDown2.Value),
                    Description = guna2TextBox3.Text.Trim(),
                    TypeClasse = guna2ComboBox2.SelectedItem.ToString(),
                    Teacherid = id,
                    WeeklyHours = Convert.ToInt32(guna2NumericUpDown3.Value),
                    IsAcitve = guna2ToggleSwitch1.Checked,

                };

                if (_FormationId == null)
                {
                    var result = await _formationService.AddAsync(dto);

                    if (!result.IsSuccess)
                    {
                        MessageBox.Show(result.Message, "Erreurs de données", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        return;
                    }

                    MessageBox.Show(result.Message, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    await _formationService.UpdateAsync(_FormationId.Value, dto);
                    MessageBox.Show("✅ Les informations de l'étudiant ont été mises à jour avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur est survenue pendant l'opération :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void guna2NumericUpDown4_ValueChanged(object sender, EventArgs e)
        {

        }

        private void guna2DateTimePicker1_DropDown(object sender, EventArgs e)
        {
            this.TopMost = false; 
        }

        private void guna2DateTimePicker1_CloseUp(object sender, EventArgs e)
        {
            this.TopMost = true; 
        }

        private async void AddFormation_Load(object sender, EventArgs e)
        {
           await LoadTeachersAsync();
            guna2DateTimePicker1.DropDown += guna2DateTimePicker1_DropDown;
            guna2DateTimePicker1.CloseUp += guna2DateTimePicker1_CloseUp;
        }
    }
}
