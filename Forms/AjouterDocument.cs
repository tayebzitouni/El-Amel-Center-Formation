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
    public partial class AjouterDocument : Form
    {
        public ICourService _CourService;
        private string? _savedFilePath; private int _formationId;
        public AjouterDocument(ICourService courService, int formationid )
        {
            InitializeComponent(); _CourService = courService; FormHelper.SetupPopup(this);
            _formationId = formationid;
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "📄 Choisir le fichier du document";

                openFileDialog.Filter = "Documents|*.pdf;*.docx;*.pptx;*.jpg;*.jpeg;*.png";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFile = openFileDialog.FileName;

                   
                    string uploadsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UploadedFiles", "Cours");
                    if (!Directory.Exists(uploadsDir))
                        Directory.CreateDirectory(uploadsDir);

                    string fileName = Path.GetFileName(selectedFile);
                    string destinationPath = Path.Combine(uploadsDir, fileName);

                    if (File.Exists(destinationPath))
                    {
                        string uniqueName = $"{Path.GetFileNameWithoutExtension(fileName)}_{Guid.NewGuid()}{Path.GetExtension(fileName)}";
                        destinationPath = Path.Combine(uploadsDir, uniqueName);
                        fileName = uniqueName;
                    }

                    File.Copy(selectedFile, destinationPath, true);
                    _savedFilePath = destinationPath;

                  
                    guna2Panel1.Text = _savedFilePath;

                    
                    DisplayFileCard(fileName, destinationPath);
                }
            }
        }
        private void AjouterDocument_Load(object sender, EventArgs e)
        {

        }

        private void DisplayFileCard(string fileName, string fullPath)
        {
            guna2Panel1.Controls.Clear();

            var fileInfo = new FileInfo(fullPath);

            var card = new Guna2Panel
            {
                BorderRadius = 10,
                FillColor = Color.WhiteSmoke,
                Size = new Size(320, 100),
                Margin = new Padding(5),
                Padding = new Padding(10)
            };

            var lblName = new Label
            {
                Text = $"📄 {fileName}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(10, 10)
            };

            var lblSize = new Label
            {
                Text = $"Taille : {fileInfo.Length / 1024.0:F1} KB",
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                Location = new Point(10, 35)
            };

            var lblDate = new Label
            {
                Text = $"📅 {fileInfo.CreationTime:dd/MM/yyyy HH:mm}",
                Font = new Font("Segoe UI", 9),
                AutoSize = true,
                Location = new Point(10, 60)
            };

            var btnOpen = new Guna2Button
            {
                Text = "Ouvrir le fichier",
                Size = new Size(100, 30),
                BorderRadius = 8,
                FillColor = Color.MediumSeaGreen,
                ForeColor = Color.White,
                Location = new Point(200, 60)
            };

            btnOpen.Click += (s, e) =>
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(fullPath) { UseShellExecute = true });
                }
                catch
                {
                    MessageBox.Show("Impossible d'ouvrir le fichier.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            card.Controls.Add(lblName);
            card.Controls.Add(lblSize);
            card.Controls.Add(lblDate);
            card.Controls.Add(btnOpen);

            guna2Panel1.Controls.Add(card);
        }


        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(guna2TextBox1.Text))
                {
                    MessageBox.Show("Veuillez saisir le nom du document.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(_savedFilePath))
                {
                    MessageBox.Show("Veuillez choisir un fichier avant de sauvegarder.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dto = new CourCreateDto
                {
                    Name = guna2TextBox1.Text.Trim(),
                    Description = guna2TextBox2.Text.Trim(),
                    FormationId = _formationId,
                    FileUrl = _savedFilePath
                };

                var result = await _CourService.AddAsync(dto);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.Message, "Erreurs dans les données", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(result.Message, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur est survenue lors de l'opération :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
    }

