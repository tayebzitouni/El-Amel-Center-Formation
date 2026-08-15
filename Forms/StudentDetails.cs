using Application.Dtos;
using Application.Interface;
using Application.Services;
using Core.Models;
using El_Amel_Center_Formation.Helpers;
using El_Amel_Center_Formation.user_controls;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace El_Amel_Center_Formation.Forms
{
    public partial class StudentDetails : Form
    {
        private readonly Core.Models.Student std;
        private string? _selectedPhotoPath;
        private IStudentService studentService1;
        private IStudentPaymentService _studentPaymentService;
        private PaginationHelper<StudentPaymentGetDto> pager;

        private ReportService _reports;


        public StudentDetails(IStudentService studentService, Core.Models.Student student,
            ReportService reports, IStudentPaymentService studentPaymentService)
        {
            InitializeComponent();
            studentService1 = studentService;
            std = student;
            _selectedPhotoPath = student.PhotoPath;
            _studentPaymentService = studentPaymentService;


            Helpers.FormHelper.SetupPopup(this);

            load();
            _reports = reports;
        }

        private void LoadBasicForm()
        {
            guna2HtmlLabel3.Text = std.FullName;
            guna2HtmlLabel7.Text = std.UId;
            guna2HtmlLabel19.Text = std.Email;
            guna2HtmlLabel21.Text = std.Phone;
            guna2ToggleSwitch1.Checked = std.IsActive;
            guna2HtmlLabel12.Text = std.BirthDate?.ToString("yyyy-MM-dd") ?? "—";
            guna2HtmlLabel13.Text = std.RegistrationDate.ToString("yyyy-MM-dd") ?? "—";
            guna2HtmlLabel45.Text = std.Zomra;
            guna2HtmlLabel40.Text = std.ParentFullname;
            guna2HtmlLabel41.Text = std.MotherFullname;
            guna2HtmlLabel44.Text = std.Autre ?? "—";
            if (!string.IsNullOrWhiteSpace(std.address))
            {
                var parts = std.address.Split(' ');
                guna2HtmlLabel15.Text = parts.Length > 0 ? parts[0] : string.Empty;
                guna2HtmlLabel16.Text = parts.Length > 1 ? string.Join(" ", parts, 1, parts.Length - 1) : string.Empty;
            }

            if (std.Gender == "homme")
            {
                guna2CustomRadioButton1.Checked = true;
            }
            else
            {
                guna2CustomRadioButton2.Checked = true;
            }

            if (!string.IsNullOrEmpty(std.PhotoPath) && File.Exists(std.PhotoPath))
            {
                guna2CirclePictureBox1.Image = Image.FromFile(std.PhotoPath);
                guna2CirclePictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
            else
            {
                guna2CirclePictureBox1.Image = Properties.Resources.man_user_circle_icon; // optional default image
            }
        }

        private void loadBoxes()
        {
            int totalFormations = std.Inscriptions?.Count ?? 0;
            guna2HtmlLabel24.Text = totalFormations.ToString();


            decimal totalPayments = std.PaymentsPayee?.Sum(p => p.Payment.Amount) ?? 0;
            guna2HtmlLabel26.Text = totalPayments.ToString("N2") + " DZD";

            // Total debt (sum of formation prices - payments)
            decimal totalFormationCost = std.Inscriptions?.Sum(i => i.Formation.Price) ?? 0;
            decimal totalDebt = totalFormationCost - totalPayments;
            guna2HtmlLabel29.Text = totalDebt.ToString("N2") + " DZD";
        }

        private void loadflowlayoutPanel()
        {
            flowLayoutPanel1.Controls.Clear();

            if (std.Inscriptions != null)
            {
                foreach (var ins in std.Inscriptions)
                {
                    if (ins.Formation != null)
                    {
                        var formationCard = new user_controls.FormtionInStudentDetails(ins.Formation)
                        {
                            Margin = new Padding(5),
                            Width = 350, // optional
                        };

                        flowLayoutPanel1.Controls.Add(formationCard);
                    }
                }
            }
        }

        private async Task load()
        {
            LoadBasicForm();
            loadBoxes();
            loadflowlayoutPanel();
            await LoadStudents();

            guna2HtmlLabel1.Text = " les information Detailes de " + std.FullName;
        }

        private void guna2HtmlLabel9_Click(object sender, EventArgs e)
        {

        }

        private void StudentDetails_Load(object sender, EventArgs e)
        {


        }

        private async void guna2PictureBox5_Click(object sender, EventArgs e)
        {

            var student = await studentService1.GetByIdAsync(std.Id);
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                $"CarteEtudiant_{student.Id}.pdf");

            byte[] logoBytes;
            using (var ms = new MemoryStream())
            {
                Properties.Resources._1000062973_removebg_preview.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                logoBytes = ms.ToArray();
            }


            IdentificationCardPdfGenerator.GenerateStudentCard(student, path, logoBytes);
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            });
        }

        private async Task LoadStudents()
        {
            try
            {
                var students = await _studentPaymentService.GetAllByStudentAsync(std.Id);

                pager = new PaginationHelper<StudentPaymentGetDto>(
                    guna2DataGridView2,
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
                                        t.formationname,
                                        t.Amount,
                                        t.Date.ToString("yyyy-MM-dd"),
                                        t.Method,
                                        t.notes
                                    );
                                }
                            });

                pager.LoadData(students.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur est survenue lors du chargement des étudiants :\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void guna2DataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            usefulFunction.filter(guna2DataGridView2, guna2TextBox1);
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
