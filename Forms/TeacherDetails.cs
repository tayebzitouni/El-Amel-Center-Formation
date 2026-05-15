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

namespace El_Amel_Center_Formation.Forms
{
    public partial class TeacherDetails : Form
    {
        private readonly Core.Models.Teacher _teacher;
        private string? _selectedPhotoPath;
        public ITeacherService _teacherService;
        public ITeacherPaymentService _teacherPyamentService;
        private PaginationHelper<TeacherPaymentGetDto> pager;
        public TeacherDetails(ITeacherService teacherService, Core.Models.Teacher teacher, ITeacherPaymentService teacherPyamentService)
        {
            InitializeComponent();
            _teacherService = teacherService;
            _teacher = teacher;


            Helpers.FormHelper.SetupPopup(this);
            _teacherPyamentService = teacherPyamentService;
            load();

        }

        private void loadBoxes()
        {
            int totalFormations = _teacher.formationsTrained?.Count ?? 0;
            guna2HtmlLabel24.Text = totalFormations.ToString();


            decimal totalPayments = _teacher.GetPayments?.Sum(p => p.Payment.Amount) ?? 0;
            guna2HtmlLabel26.Text = totalPayments.ToString("N2") + " DZD";
            decimal totalFormationCost = 0;


           
          

            {
                totalFormationCost = _teacher.MonthlySalary;
            }

            decimal totalDebt = totalFormationCost - totalPayments;
            guna2HtmlLabel29.Text = $"{totalDebt:N2} DZD";

        }

        private void LoadBasicForm()
        {
            guna2HtmlLabel3.Text = _teacher.FullName;

            guna2HtmlLabel19.Text = _teacher.Email;
            guna2HtmlLabel21.Text = _teacher.Phone;
            guna2ToggleSwitch1.Checked = _teacher.IsActive;

            guna2HtmlLabel12.Text = _teacher.DateOfBirth.ToString("yyyy-MM-dd") ?? "—";
            guna2HtmlLabel13.Text = _teacher.RegistrationDate.ToString("yyyy-MM-dd") ?? "—";
            guna2HtmlLabel17.Text = _teacher.address;
            guna2HtmlLabel7.Text = _teacher.Uid;
            guna2HtmlLabel15.Text = _teacher.type;

            if (_teacher.Gender == "homme")
            {
                guna2CustomRadioButton1.Checked = true;
            }
            else
            {
                guna2CustomRadioButton2.Checked = true;
            }

           
            {
                guna2HtmlLabel39.Text = "Salaire mensuel";
                guna2HtmlLabel41.Text = _teacher.MonthlySalary.ToString() + " DZD ";
            }
         

            if (!string.IsNullOrEmpty(_teacher.PhotoPath) && File.Exists(_teacher.PhotoPath))
            {
                guna2CirclePictureBox1.Image = Image.FromFile(_teacher.PhotoPath);
                guna2CirclePictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                guna2CirclePictureBox1.Image = Properties.Resources.man_user_circle_icon; // optional default image
            }



        }

        private void loadflowlayoutPanel()
        {
            flowLayoutPanel1.Controls.Clear();

            if (_teacher.formationsTrained != null)
            {
                foreach (var ins in _teacher.formationsTrained)
                {

                    var formationCard = new user_controls.FormtionInStudentDetails(ins)
                    {
                        Margin = new Padding(5),
                        Width = 350, // optional
                    };

                    flowLayoutPanel1.Controls.Add(formationCard);

                }
            }
        }

        private async Task load()
        {
            LoadBasicForm();
            loadBoxes();
            loadflowlayoutPanel();
            await LoadTeacerhsPayments();
            guna2HtmlLabel1.Text = " les information Detailes de " + _teacher.FullName;

        }

        public TeacherDetails()
        {
            InitializeComponent();
        }

        private void TeacherDetails_Load(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel26_Click(object sender, EventArgs e)
        {

        }


        private async Task LoadTeacerhsPayments()
        {
            try
            {
                // 1️⃣ Vérifie si le service est null
                if (_teacherPyamentService == null)
                {
                    MessageBox.Show("Le service des paiements est null !");
                    return;
                }

                // 2️⃣ Vérifie si l'ID de l'enseignant est valide
                if (_teacher == null || _teacher.Id == 0)
                {
                    MessageBox.Show("L'enseignant n'a pas d'ID valide !");
                    return;
                }

                // 3️⃣ Récupère les paiements depuis le service
                var payments = await _teacherPyamentService.GetAllByTeacherAsync(_teacher.Id);




                // 5️⃣ Vérifie le mapping AutoMapper
                var paymentsList = payments.ToList();
                if (paymentsList.Any(p => p == null))
                {
                    MessageBox.Show("Certains paiements mappés sont null !");
                }

                // 6️⃣ Initialisation du pager
                pager = new PaginationHelper<TeacherPaymentGetDto>(
                    guna2DataGridView1,
                    flowLayoutPanel3,
                    guna2Button7,
                    guna2Button8,
                    5, // page size
                    (grid, list) =>
                    {
                        grid.Rows.Clear();
                        foreach (var t in list)
                        {
                            grid.Rows.Add(
                                t.Id,
                                t.Reference,
                                t.Amount,
                                t.Date.ToString("yyyy-MM-dd"),
                                t.Method,
                                t.note
                            );
                        }
                    });

                pager.LoadData(paymentsList);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء تحميل دفعات الأستاذ:\n{ex.Message}",
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private async void guna2PictureBox5_Click(object sender, EventArgs e)
        {
            var teacher = await _teacherService.GetByIdAsync(_teacher.Id);

          
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                                       $"CarteEnseignant_{teacher.Id}.pdf");

            byte[] logoBytes;
            using (var ms = new MemoryStream())
            {
                Properties.Resources._1000062973_removebg_preview
                    .Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                logoBytes = ms.ToArray();
            }

            _teacherService.GenererCarteEnseignantPdf_Styled(teacher, path, logoBytes);

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
