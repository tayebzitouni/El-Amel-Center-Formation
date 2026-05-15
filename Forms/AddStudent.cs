using Application.Dtos;
using Application.Interface;
using Application.Services;
using AutoMapper.Features;
using Core.Models;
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
    public partial class AddStudent : Form
    {
        private System.Windows.Forms.Timer slideTimer;
       
        public IStudentService studentService1;
        private string? _selectedPhotoPath;
        private int? _studentId;



        public AddStudent(IStudentService studentService, int studentId, StudentGetDto studentToEdit)
        {
            InitializeComponent();
            studentService1 = studentService;
            FormHelper.SetupPopup(this);
            _studentId = studentId;

            // Full name
            guna2TextBox1.Text = studentToEdit.FullName;

            // Address
            if (!string.IsNullOrWhiteSpace(studentToEdit.Address))
            {
                var parts = studentToEdit.Address.Split(' ');
                guna2TextBox3.Text = parts.Length > 0 ? parts[0] : string.Empty;
                guna2TextBox4.Text = parts.Length > 1 ? string.Join(" ", parts, 1, parts.Length - 1) : string.Empty;
            }

            // Email, phone
            guna2TextBox5.Text = studentToEdit.Email;
            guna2TextBox2.Text = studentToEdit.Phone;

            // Gender
            guna2ComboBox1.SelectedItem = studentToEdit.Gender;

            // Birthdate
            guna2DateTimePicker1.Value = studentToEdit.BirthDate ?? DateTime.Today;

            // Active status
            guna2ToggleSwitch1.Checked = studentToEdit.IsActive;

            // 🆕 Added (Mother Full Name)
            guna2TextBox7.Text = studentToEdit.MotherFullname;

            // 🆕 Added (Parent Full Name)
            guna2TextBox6.Text = studentToEdit.ParentFullname;

            // 🆕 Added (Zomra)
            guna2ComboBox2.SelectedItem = studentToEdit.Zomra;

            // 🆕 Added (Autre)
            guna2TextBox8.Text = studentToEdit.Autre;

            // Photo
            _selectedPhotoPath = studentToEdit.PhotoPath;

            if (!string.IsNullOrEmpty(_selectedPhotoPath) && System.IO.File.Exists(_selectedPhotoPath))
            {
                guna2CirclePictureBox1.Image = Image.FromFile(_selectedPhotoPath);
                guna2CirclePictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }

            guna2Button1.Text = "Mettre à jour l'enfant";
        }



        public AddStudent(IStudentService studentService)
        {
            InitializeComponent();
            studentService1 = studentService;

         
            FormHelper.SetupPopup(this);
        }


        private void guna2DateTimePicker1_DropDown(object sender, EventArgs e)
        {
            this.TopMost = false; 
        }

        private void guna2DateTimePicker1_CloseUp(object sender, EventArgs e)
        {
            this.TopMost = true; 
        }


        private void AddStudent_Load(object sender, EventArgs e)
        {
            guna2DateTimePicker1.DropDown += guna2DateTimePicker1_DropDown;
            guna2DateTimePicker1.CloseUp += guna2DateTimePicker1_CloseUp;

        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                string uid;
                string barcodePath;
                DateTime registrationDate;
                DateTime birthDate = guna2DateTimePicker1.Value;

                StudentGetDto? existingStudent = null;

                if (_studentId == null) // Nouvel étudiant
                {
                    int lastId = await studentService1.GetLastIdAsync();
                    uid = "S-" + (lastId + 1);

                    // Générer le code-bar
                    var barcodeBitmap = BarcodeHelper.GenerateStudentBarcode(uid);
                    Directory.CreateDirectory("StudentBarcodes");
                    barcodePath = Path.Combine("StudentBarcodes", $"{uid}.png");
                    barcodeBitmap.Save(barcodePath, System.Drawing.Imaging.ImageFormat.Png);

                    registrationDate = DateTime.Now;
                }
                else // Mise à jour d’un étudiant existant
                {
                    existingStudent = await studentService1.GetByIdAsync(_studentId.Value);
                    if (existingStudent == null)
                    {
                        MessageBox.Show("Étudiant introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    uid = existingStudent.UId;                  // garder UID
                    barcodePath = existingStudent.BarcodePath;  // garder le code-bar existant
                    registrationDate = existingStudent.RegistrationDate; // garder la date d'inscription originale
                }

                var dto = new StudentCreateDto
                {
                    FullName = guna2TextBox1.Text.Trim(),
                    Gender = guna2ComboBox1.SelectedItem?.ToString(),
                    UId = uid,
               
                    Autre = guna2TextBox8.Text.Trim(),
                    MotherFullname = guna2TextBox7.Text.Trim(),
                    Zomra = guna2ComboBox2.SelectedItem.ToString(),
                    BirthDate = birthDate,
                    Phone = guna2TextBox2.Text.Trim(),
                    IsActive = guna2ToggleSwitch1.Checked,
                    Email = guna2TextBox5.Text.Trim(),
                    Address = $"{guna2TextBox3.Text.Trim()} {guna2TextBox4.Text.Trim()}".Trim(),
                    ParentFullname = guna2TextBox6.Text.Trim(),
                    PhotoPath = _selectedPhotoPath,
                    BarcodePath = barcodePath,
                    RegistrationDate = registrationDate

                };

                if (_studentId == null) // Ajouter
                {
                    var result = await studentService1.AddAsync(dto);

                    if (!result.IsSuccess)
                    {
                        MessageBox.Show(result.Message, "Erreurs de données", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    MessageBox.Show(result.Message, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else // Mise à jour
                {
                    await studentService1.UpdateAsync(_studentId.Value, dto);
                    MessageBox.Show("✅ Les informations de l’enfant ont été mises à jour avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur s'est produite lors de l'opération :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Choisir l'image de l'enfant";  // anciennement étudiant


                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    _selectedPhotoPath = openFileDialog.FileName;

                    guna2CirclePictureBox1.Image = Image.FromFile(_selectedPhotoPath);
                    guna2CirclePictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (this.Owner is Forms.SutdentForm parentForm)
            {
                //parentForm.Hide();
            }
            this.DialogResult = DialogResult.Cancel;


            this.Close();
        }
    }

}
