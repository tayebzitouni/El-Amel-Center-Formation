using Application.Dtos;
using Application.Interface;
using Application.Services;
using Core.Models;
using El_Amel_Center_Formation.Forms;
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

namespace El_Amel_Center_Formation
{
    public partial class Parameters : Form
    {

        public IUserService _UserService;
        public ISchoolInfoService _schoolInfoService;
        public IPaymentInfoService paymentInfo1;
       

        private PaginationHelper<User> pager;

        public Parameters(IUserService userService, ISchoolInfoService schoolInfoService, IPaymentInfoService paymentInfoService)
        {
            InitializeComponent();
            _UserService = userService;
            _schoolInfoService = schoolInfoService;
            paymentInfo1 = paymentInfoService;
        }

        private async void Parameters_Load(object sender, EventArgs e)
        {
            guna2DataGridView2.EnableHeadersVisualStyles = false;
            guna2DataGridView2.AdvancedColumnHeadersBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;
            await LoadUsersAsync();
            var info = await _schoolInfoService.GetInfoAsync();

            if (info != null)
            {
                guna2TextBox1.Text = info.SchoolName;
                guna2TextBox2.Text = info.Telephone;
                guna2TextBox4.Text = info.Address;
                selectedImagePath = info.ImageUrl; 
                LoadSchoolImage(selectedImagePath);
            }
            else
            {
                MessageBox.Show("Informations Vide");
            }

            await LoadPaymentInfoAsync();
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var students = await _UserService.GetAllAsync();

                pager = new PaginationHelper<User>(
                    guna2DataGridView2,
                    flowLayoutPanel1,
                    guna2Button3,
                    guna2Button4,
                    5,
                    (grid, list) =>
                    {
                        grid.Rows.Clear();
                        foreach (var t in list)
                        {
                            grid.Rows.Add(
                                t.id,
                                t.name,
                                t.Adress,
                                t.email,
                                t.phone,
                                _UserService.DecryptPassword(t.Password),
                                t.RegistrationDate,
                                t.role
                            );
                        }
                    });

                pager.LoadData(students.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur est survenue lors du chargement des utilisateurs :\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private async void guna2Button2_Click(object sender, EventArgs e)
        {
            AddUtilisateur frm = new AddUtilisateur(_UserService);
            frm.Owner = this.ParentForm;
            OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

            frm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
            frm.ShowDialog(this.ParentForm);

            await LoadUsersAsync();
        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {
            usefulFunction.filter(guna2DataGridView2, guna2TextBox3);
        }

        private async void guna2DataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                try
                {
                    int uid = Convert.ToInt32(guna2DataGridView2.Rows[e.RowIndex].Cells[0].Value.ToString());
                    if (uid != null)
                    {
                        if (e.ColumnIndex == guna2DataGridView2.Columns["Column10"].Index)
                        {
                            var temp = await _UserService.GetByIdAsync(uid);

                            if (temp != null)
                            {
                                AddUtilisateur frm = new AddUtilisateur(_UserService, temp.id, temp);
                                frm.Owner = this.ParentForm;
                                OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

                                frm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
                                frm.ShowDialog(this.ParentForm);

                                await LoadUsersAsync();

                            }
                            else
                            {
                                MessageBox.Show("User non trouvé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }

                        }

                        else if (e.ColumnIndex == guna2DataGridView2.Columns["Column11"].Index)
                        {
                            var confirm = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cet utilisateur ?",
                                                          "Confirmation de suppression",
                                                          MessageBoxButtons.YesNo,
                                                          MessageBoxIcon.Question);

                            if (confirm == DialogResult.Yes)
                            {
                                try
                                {
                                    await _UserService.DeleteAsync(uid);
                                    MessageBox.Show("🗑️ L'utilisateur a été supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    await LoadUsersAsync();
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show($"Une erreur est survenue lors de la suppression :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }


                        else if (e.ColumnIndex == guna2DataGridView2.Columns["Column8"].Index)
                        {
                            
                            var teacher = await _UserService.GetByIdAsync(uid);

                            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                                       $"CarteEnseignant_{teacher.id}.pdf");

                         
                            byte[] logoBytes;
                            using (var ms = new MemoryStream())
                            {
                                Properties.Resources._1000062973_removebg_preview
                                    .Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                logoBytes = ms.ToArray();
                            }

                            _UserService.GenererCarteUserPdf_OnePage(teacher, path, logoBytes);

                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = path,
                                UseShellExecute = true
                            });
                        }



                    }
                    else
                    {
                        MessageBox.Show("User non trouvé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }

            }
        }


        private void LoadSchoolImage(string imageUrl)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(imageUrl))
                {
                    // Check if it's a local file path
                    if (File.Exists(imageUrl))
                    {
                        guna2CirclePictureBox1.BackgroundImage = Image.FromFile(imageUrl);
                        return;
                    }

                    // Or a valid URL (e.g. https://...)
                    if (Uri.IsWellFormedUriString(imageUrl, UriKind.Absolute))
                    {
                        using (var client = new HttpClient())
                        {
                            var data = client.GetByteArrayAsync(imageUrl).Result;
                            using (var ms = new MemoryStream(data))
                            {
                                guna2CirclePictureBox1.BackgroundImage = Image.FromStream(ms);
                                return;
                            }
                        }
                    }
                }

                guna2CirclePictureBox1.BackgroundImage = Properties.Resources.WhatsApp_Image_2025_10_11_at_15_25_52__1_;
            }
            catch
            {
                // fallback
                guna2CirclePictureBox1.BackgroundImage = Properties.Resources.WhatsApp_Image_2025_10_11_at_15_25_52__1_;
            }
        }


        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        private string selectedImagePath = ""; // declare globally in the form

        private async void guna2Button1_Click(object sender, EventArgs e)
        {

            try
            {
                var dto = new SchoolInfoCreateDto
                {
                    SchoolName = guna2TextBox1.Text.Trim(),
                    Telephone = guna2TextBox2.Text.Trim(),
                    Address = guna2TextBox4.Text.Trim(),
                    ImageUrl = selectedImagePath
                };

                var result = await _schoolInfoService.UpdateInfoAsync(dto);

                if (result.IsSuccess)
                {
                    MessageBox.Show(result.Message, "✅ Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSchoolImage(dto.ImageUrl);
                }
                else
                {
                    MessageBox.Show(result.Message, "❌ Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la sauvegarde : " + ex.Message, "❌ Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadPaymentInfoAsync()
        {
            try
            {
                var paymentInfo = (await paymentInfo1.GetAllAsync()).FirstOrDefault();

                if (paymentInfo != null)
                {
                    guna2NumericUpDown1.Value = paymentInfo.PrixPrimaire;
                    guna2NumericUpDown2.Value = paymentInfo.PrixPreparatoire;
                    guna2NumericUpDown3.Value = paymentInfo.PrixEducative;
                }
                else
                {

                    guna2NumericUpDown1.Value = 18000;
                    guna2NumericUpDown2.Value = 18000;
                    guna2NumericUpDown3.Value = 18000;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des prix : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog open = new OpenFileDialog())
            {
                open.Title = "Sélectionner une image";
                open.Filter = "Fichiers image|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (open.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = open.FileName;
                    guna2CirclePictureBox1.BackgroundImage = Image.FromFile(selectedImagePath);
                }
            }
        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void guna2Button5_Click(object sender, EventArgs e)
        {
            if (guna2NumericUpDown1.Value <= 0 ||
        guna2NumericUpDown2.Value <= 0 ||
        guna2NumericUpDown3.Value <= 0)
            {
                MessageBox.Show("⚠️ Les prix doivent être supérieurs à 0.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            var existing = await paymentInfo1.GetAllAsync();
            var paymentInfo = existing.FirstOrDefault();
            if (paymentInfo == null)
            {
                MessageBox.Show("⚠️ Aucune information de paiement trouvée.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            paymentInfo.PrixPrimaire = guna2NumericUpDown1.Value;
            paymentInfo.PrixPreparatoire = guna2NumericUpDown2.Value;
            paymentInfo.PrixEducative = guna2NumericUpDown3.Value;


            await paymentInfo1.UpdateAsync(paymentInfo.Id, paymentInfo);

            MessageBox.Show("✅ Les prix ont été mis à jour avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }




        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}


