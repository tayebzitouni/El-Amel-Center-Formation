using Application.Dtos;
using Application.Interface;
using Application.Services;
using Core.Models;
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
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;

namespace El_Amel_Center_Formation.Forms
{
    public partial class AddUtilisateur : Form
    {
        private string? _selectedPhotoPath;
        public IUserService _UserService;
        private int? _UserId;

        public AddUtilisateur(IUserService userService)
        {
            InitializeComponent();
            _UserService = userService;
            FormHelper.SetupPopup(this);
        }



        private void AddUtilisateur_Load(object sender, EventArgs e)
        {

        }

        public AddUtilisateur(IUserService userService, int userId, User userToEdit)
        {
            InitializeComponent();
            _UserService = userService;
            FormHelper.SetupPopup(this);
            _UserId = userId;
            guna2TextBox1.Text = userToEdit.name;
            if (!string.IsNullOrWhiteSpace(userToEdit.Adress))
            {
                var parts = userToEdit.Adress.Split(' ');
                guna2TextBox4.Text = parts.Length > 0 ? parts[0] : string.Empty;
                guna2TextBox3.Text = parts.Length > 1 ? string.Join(" ", parts, 1, parts.Length - 1) : string.Empty;

            }
            guna2TextBox5.Text = userToEdit.email;
            guna2TextBox2.Text = userToEdit.phone;
            guna2TextBox6.Text = userToEdit.Password;
            guna2TextBox7.Text = userToEdit.role;

            guna2Button1.Text = "Mettre à jour l'utilisateur";

        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                string uid;
                string barcodePath;
                DateTime registrationDate;

                User? existingUser = null;

                if (_UserId == null)
                {
                    int lastUserId = await _UserService.GetLastIdAsync();
                    uid = "U-" + (lastUserId + 1);

                    // Générer le code-barres
                    var barcodeBitmap = BarcodeHelper.GenerateStudentBarcode(uid);
                    Directory.CreateDirectory("UserBarcodes");
                    barcodePath = Path.Combine("UserBarcodes", $"{uid}.png");
                    barcodeBitmap.Save(barcodePath, System.Drawing.Imaging.ImageFormat.Png);

                    registrationDate = DateTime.Now;
                }
                else // Mise à jour utilisateur existant
                {
                    existingUser = await _UserService.GetByIdAsync(_UserId.Value);
                    if (existingUser == null)
                    {
                        MessageBox.Show("Utilisateur introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    uid = existingUser.uid;
                    barcodePath = existingUser.BarcodePath; // Il faut ajouter BarcodePath dans UserCreateDto
                    registrationDate = existingUser.RegistrationDate;
                }

                var dto = new UserCreateDto
                {
                    name = guna2TextBox1.Text.Trim(),
                    role = guna2TextBox7.Text,
                    Adress = guna2TextBox4.Text + " " + guna2TextBox3.Text,
                    dateRegistration = registrationDate,
                    email = guna2TextBox5.Text.Trim(),
                    Password = guna2TextBox6.Text.Trim(),
                    phone = guna2TextBox2.Text.Trim(),
                    PhotoPath = _selectedPhotoPath,
                    uid = uid,
                    BarcodePath = barcodePath 
                };

                if (_UserId == null) 
                {
                    var result = await _UserService.RegisterAsync(dto);
                    if (!result.IsSuccess)
                    {
                        MessageBox.Show(result.Message, "Erreurs de données", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    MessageBox.Show(result.Message, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else // Mettre à jour
                {
                    await _UserService.UpdateAsync(_UserId.Value, dto);
                    MessageBox.Show("✅ Les données de l’utilisateur ont été mises à jour avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur est survenue lors de l'opération :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (this.Owner is Parameters parentForm)
            {
                parentForm.Hide();
            }
            this.DialogResult = DialogResult.Cancel;
            this.Close();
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
    }
}
