using Application.Dtos;
using Application.Interface;
using Application.Services;
using El_Amel_Center_Formation.Helpers;
using Guna.UI2.WinForms;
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
    public partial class AddTeacher : Form
    {
        private ITeacherService _TeacherService;
        private string? _selectedPhotoPath;
        private int? _TeacherId;
        public AddTeacher(ITeacherService studentService)
        {
            InitializeComponent();
            _TeacherService = studentService;

            FormHelper.SetupPopup(this);
        }


        public AddTeacher(ITeacherService teacherService, int teacherId, TeacherGetDto teacherToEdit)
        {
            InitializeComponent();
            _TeacherService = teacherService;
            FormHelper.SetupPopup(this);
            _TeacherId = teacherId;

            // Fill form fields
            guna2TextBox1.Text = teacherToEdit.FullName;

            guna2TextBox3.Text = teacherToEdit.address;

            guna2TextBox5.Text = teacherToEdit.Email;
            guna2TextBox2.Text = teacherToEdit.Phone;
            guna2ComboBox1.SelectedItem = teacherToEdit.Gender;
            guna2TextBox4.Text = teacherToEdit.type.ToString();

            guna2DateTimePicker1.Value = teacherToEdit.DateOfBirth != default ? teacherToEdit.DateOfBirth : DateTime.Today;
            guna2ToggleSwitch1.Checked = teacherToEdit.IsActive;
            _selectedPhotoPath = teacherToEdit.PhotoPath;

            guna2NumericUpDown1.Value = teacherToEdit.MonthlySalary;





            // Load existing photo
            if (!string.IsNullOrEmpty(_selectedPhotoPath) && System.IO.File.Exists(_selectedPhotoPath))
            {
                guna2CirclePictureBox1.Image = Image.FromFile(_selectedPhotoPath);
                guna2CirclePictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }

            guna2Button1.Text = "Modifier";

        }



        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                string uid;
                string barcodePath;
                DateTime registrationDate;

                TeacherGetDto? existingTeacher = null;

                if (_TeacherId == null) // New teacher
                {
                    int lastTeacherId = await _TeacherService.GetLastIdAsync();
                    uid = "T-" + (lastTeacherId + 1);

                    // Generate barcode
                    var barcodeBitmap = BarcodeHelper.GenerateStudentBarcode(uid);
                    Directory.CreateDirectory("EnseignantBarcodes");
                    barcodePath = Path.Combine("EnseignantBarcodes", $"{uid}.png");
                    barcodeBitmap.Save(barcodePath, System.Drawing.Imaging.ImageFormat.Png);

                    registrationDate = DateTime.Now;
                }
                else // Update existing teacher
                {
                    existingTeacher = await _TeacherService.GetByIdAsync(_TeacherId.Value);
                    if (existingTeacher == null)
                    {
                        MessageBox.Show("Enseignant introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    uid = existingTeacher.Uid;
                    barcodePath = existingTeacher.BarcodePath;
                    registrationDate = existingTeacher.RegistrationDate;
                }

                var dto = new TeacherCreateDto()
                {
                    FullName = guna2TextBox1.Text.Trim(),
                    Gender = guna2ComboBox1.SelectedItem?.ToString(),
                    DateOfBirth = guna2DateTimePicker1.Value,
                    Phone = guna2TextBox2.Text.Trim(),
                    Uid = uid,
                    IsActive = guna2ToggleSwitch1.Checked,
                    RegistrationDate = registrationDate, // Use variable
                    Email = guna2TextBox5.Text.Trim(),
                    Address = guna2TextBox3.Text.Trim(),
                    PhotoPath = _selectedPhotoPath,
                    type = guna2TextBox4.Text.ToString(),
                    MonthlySalary = guna2NumericUpDown1.Value,
                    BarcodePath = barcodePath
                };

                if (_TeacherId == null) // Add
                {
                    var result = await _TeacherService.AddAsync(dto);
                    if (!result.IsSuccess)
                    {
                        MessageBox.Show(result.Message, "Erreurs de données", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    MessageBox.Show(result.Message, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else // Update
                {
                    await _TeacherService.UpdateAsync(_TeacherId.Value, dto);
                    MessageBox.Show("✅ Les informations de l'Enseignant ont été mises à jour avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur s'est produite pendant l'opération :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (this.Owner is Forms.TeacherForm parentForm)
            {
                parentForm.Hide();
            }
            this.DialogResult = DialogResult.Cancel;


            this.Close();
        }

        private void guna2DateTimePicker1_DropDown(object sender, EventArgs e)
        {
            this.TopMost = false; // permet d'afficher le calendrier au-dessus
        }

        private void guna2DateTimePicker1_CloseUp(object sender, EventArgs e)
        {
            this.TopMost = true; // remet la fenêtre en avant après la fermeture du calendrier
        }


        private void AddTeacher_Load(object sender, EventArgs e)
        {
            guna2DateTimePicker1.DropDown += guna2DateTimePicker1_DropDown;
            guna2DateTimePicker1.CloseUp += guna2DateTimePicker1_CloseUp;

        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Choisir l'image de l'étudiant";

                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    _selectedPhotoPath = openFileDialog.FileName;

                    guna2CirclePictureBox1.Image = Image.FromFile(_selectedPhotoPath);
                    guna2CirclePictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void guna2RadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            guna2NumericUpDown1.Visible = true;
        }

        private void guna2RadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            guna2NumericUpDown1.Visible = false;
        }

        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
