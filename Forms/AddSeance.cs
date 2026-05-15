using Application.Dtos;
using Application.Interface;
using Application.Services;
using El_Amel_Center_Formation.Helpers;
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
    public partial class AddSeance : Form
    {
        private int _formationId = 0;
        private int _seanceid;
        private ISeanceService _seanceService;
        public AddSeance(int formaionid, ISeanceService seanceService)
        {
            InitializeComponent();
            _formationId = formaionid;
            _seanceService = seanceService;
         
            //     FormHelper.SetupPopup(this);
        }



        private void AddSeance_Load(object sender, EventArgs e)
        {
            


            dateTimePicker2.Format = DateTimePickerFormat.Time;   // show time only
            dateTimePicker2.ShowUpDown = true;                    // use up/down control instead of calendar
            dateTimePicker3.Format = DateTimePickerFormat.Time;   // show time only
            dateTimePicker3.ShowUpDown = true;


            //guna2DateTimePicker3.Parent.BringToFront();
            //guna2DateTimePicker3.BringToFront();




         

        }


        public AddSeance(int formationId, ISeanceService seanceService, SeanceGetDto seanceToEdit)
        {
            InitializeComponent();
            _formationId = formationId;
            _seanceService = seanceService;
            _seanceid = seanceToEdit.Id;

            //   FormHelper.SetupPopup(this);
            this.Text = "✏️ Modifier la séance";
            guna2Button1.Text = "Mettre à jour";


            guna2ComboBox3.SelectedItem = seanceToEdit.Type;
            dateTimePicker1.Value = seanceToEdit.Date;
            dateTimePicker2.Value = DateTime.Today.Add(seanceToEdit.StartTime);
            dateTimePicker3.Value = DateTime.Today.Add(seanceToEdit.EndTime);
            guna2TextBox3.Text = seanceToEdit.Notes ?? string.Empty;
            guna2ComboBox1.SelectedItem = seanceToEdit.IsCompleted;
        }



        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                var dto = new SeanceCreateDto
                {
                    FormationId = _formationId,
                    Type = guna2ComboBox1.SelectedItem.ToString(),
                    Date = dateTimePicker1.Value.Date,
                    StartTime = dateTimePicker2.Value.TimeOfDay,
                    EndTime = dateTimePicker3.Value.TimeOfDay,
                  
                    Notes = guna2TextBox3.Text.Trim(),
                    IsCompleted = guna2ComboBox3.SelectedItem.ToString(),
                    

                };

                if (_seanceid == null || _seanceid == 0)
                {
                    var result = await _seanceService.AddAsync(dto);

                    if (!result.IsSuccess)
                    {
                        MessageBox.Show(result.Message, "Erreurs de données", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    MessageBox.Show(result.Message, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);


                }
                else
                {
                    await _seanceService.UpdateAsync(_seanceid, dto);
                    MessageBox.Show("✅ Les données de la séance ont été mises à jour avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'ajout : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2DateTimePicker3_ValueChanged(object sender, EventArgs e)
        {

        }

        private void guna2DateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void guna2DateTimePicker1_DropDown(object sender, EventArgs e)
        {
            this.TopMost = false;
            OverlayHelper.HideOverlayTemporarily();
        }

        private void guna2DateTimePicker1_CloseUp(object sender, EventArgs e)
        {
            this.TopMost = true;

            
            OverlayHelper.RestoreOverlay();
        }
    }
}
    

