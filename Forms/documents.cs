using Application.Interface;
using Application.Services;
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
    public partial class documents : Form
    {
        private readonly ReportService _reportService;
        private readonly StudentService _studentService;
        private readonly TeacherService _TeacherService;
        private readonly FormationService _FormationService;

        private readonly PaymentService _paymentService;
        private readonly TeacherPaymentService _TeacherPaymentervice;
        private readonly StudentPaymentService _StudnetPaymentService;



        public documents(ReportService reportService, StudentService studentService,
            TeacherService teacherService,
            FormationService formationService, PaymentService paymentService , 
            TeacherPaymentService teacherPaymentService, StudentPaymentService studentPaymentService)
        {
            InitializeComponent();
            _reportService = reportService;
            _studentService = studentService;
            _TeacherService = teacherService;
            _FormationService = formationService;

            _paymentService = paymentService;
            _TeacherPaymentervice = teacherPaymentService;
            _StudnetPaymentService = studentPaymentService;
        }

        private void documents_Load(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel12_Click(object sender, EventArgs e)
        {

        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {

                string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Reports");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string outputPath = Path.Combine(folderPath, $"StudentsReport_{DateTime.Now:yyyyMMddHHmmss}.pdf");

                var students = await _studentService.GetAllAsync();

                _reportService.GenerateStudentsReportPdf(students, outputPath);

               
                MessageBox.Show($"Le rapport PDF a été généré :\n{outputPath}", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = outputPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la génération du PDF : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void guna2Button5_Click(object sender, EventArgs e)
        {
            try
            {

                string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Reports");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string outputPath = Path.Combine(folderPath, $"StudentsReport_{DateTime.Now:yyyyMMddHHmmss}.pdf");

                var Teachers = await _TeacherService.GetAllAsync();

                _reportService.GenerateTeachersReportPdf(Teachers, outputPath);


                MessageBox.Show($"Le rapport PDF a été généré :\n{outputPath}", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = outputPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la génération du PDF : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private async void guna2Button6_Click(object sender, EventArgs e)
        {
            try
            {
                var formations = await _FormationService.GetAllAsync();

                if (formations == null || !formations.Any())
                {
                    MessageBox.Show("Aucune formation trouvée.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string path = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    $"Rapport_Formations_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
                );

                _reportService.GenerateAllFormationsReport(formations, path);

                MessageBox.Show($"✅ PDF généré avec succès !\n\n{path}", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                {
                    FileName = path,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Erreur lors de la génération du PDF : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private async void guna2Button2_Click(object sender, EventArgs e)
        {
            try
            {
                var startOfYear = new DateTime(DateTime.Now.Year, 1, 1);
                var endOfYear = new DateTime(DateTime.Now.Year, 12, 31);

                var students = await _studentService.GetAllAsync();
                var teachers = await _TeacherService.GetAllAsync();
                var allFormations = await _FormationService.GetAllAsync(); // Liste de toutes les formations


                var summary = await _paymentService.GetFinancialSummaryAsync(startOfYear, endOfYear);
                var studentPayments = await _StudnetPaymentService.GetAllByDateRangeAsync(startOfYear, endOfYear);
                var teacherPayments = await _TeacherPaymentervice.GetAllByDateRangeAsync(startOfYear, endOfYear);
                var overdueStudents = await _StudnetPaymentService.GetStudentsWithOverdueAsync();
                var expenses = await _paymentService.GetAllByDateRangeAsync(startOfYear, endOfYear);

                string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    $"Rapport_Financier_{DateTime.Now:yyyyMMdd_HHmm}.pdf");

                var reportService = new ReportService();
                reportService.GenerateFinancialReport(summary,students,teachers, studentPayments, teacherPayments, expenses, allFormations, path);

                MessageBox.Show($"✅ Rapport PDF généré avec succès !\n\n{path}", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = path, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
