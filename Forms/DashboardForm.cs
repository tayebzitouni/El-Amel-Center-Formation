using Application.Interface;
using Application.Services;
using AutoMapper;
using Guna.UI2.WinForms;
using Infrastructure.Migrations;
using Microsoft.VisualBasic;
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
    public partial class DashboardForm : Form
    {
        private IStudentService _studentService;
        private IFormationService _formationService;
        private ITeacherService _TeacherService;
        private IStudentPaymentService studentPaymentService;
        private IPaymentService _PaymentService;


        public DashboardForm(IStudentService studentService, ITeacherService teacherService,
            IFormationService formationService,
            IStudentPaymentService studentPaymentService, IPaymentService paymentService)
        {
            InitializeComponent();
            _studentService = studentService;
            _formationService = formationService;
            _TeacherService = teacherService;
            this.studentPaymentService = studentPaymentService;
            _PaymentService = paymentService;
        }

        private async void DashboardForm_Load(object sender, EventArgs e)
        {
            guna2DataGridView2.EnableHeadersVisualStyles = false;
            guna2DataGridView2.AdvancedColumnHeadersBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;

            guna2DataGridView4.EnableHeadersVisualStyles = false;
            guna2DataGridView4.AdvancedColumnHeadersBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;
            await load();
            await loadFormations();
            await LoadStudentRetards();
            await loadfinanialSummary();
        }


        private async Task load()
        {

            var stats = await _studentService.GetDashboardStatsAsync();
            label2.Text = stats.StudentsToday.ToString();
            label3.Text = stats.TotalStudents.ToString();
            label5.Text = stats.TotalTeachers.ToString();
            label7.Text = stats.TotalFormations.ToString();
        }


        private async Task loadFormations()
        {

            try
            {
                var stats = await _formationService.GetTop5FormationsByStudentsAsync();
                guna2DataGridView2.Rows.Clear();

                foreach (var stat in stats)
                {
                    guna2DataGridView2.Rows.Add(
                        stat.Name ?? "-",
                        stat.Price.ToString("F2"),   // Format propre
                        stat.teacher?.FullName ?? "Inconnu",
                        stat.WeeklyHours.ToString(),
                        (stat.Inscriptions?.Count() ?? 0).ToString()
                    );
                }

            }
            catch (Exception e)
            {
                MessageBox.Show("error" + e.Message);
                return;
            }

        }


        private async Task loadfinanialSummary()
        {
            var temp = await _PaymentService.GetMonthlyFinancialSummaryAsync();

            label12.Text = temp.Depenses.ToString() + " DZD";
            label13.Text = temp.Revenus.ToString() + " DZD";
            label17.Text = temp.Profit.ToString() + " DZD";

            decimal tauxProfit = 0;

            if (temp.Depenses != 0 && temp.Revenus > 0)
                tauxProfit = (temp.Revenus / temp.Depenses) * 100;
            else
                tauxProfit = 0;

            label15.Text = tauxProfit.ToString("F2") + " %";
            guna2ProgressBar1.Value = (int)Math.Min(tauxProfit, 100);
        }


        private void guna2Panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {


        }

        //private async Task LoadStudentRetards()
        //{
        //    try
        //    {
        //        var students = await studentPaymentService.GetStudentsWithOverdueAsync();
        //        label30.Text = "il ya " + students.Count() + " retardes avec Somme " + students.Sum(f => f.RemainingAmount) + " dzd";
        //        {

        //            guna2DataGridView4.Rows.Clear();
        //            foreach (var t in students)
        //            {
        //                guna2DataGridView4.Rows.Add(

        //                    t.StudentId,
        //                    t.StudentName,
        //                    t.FormationName,
        //                    t.FormationPrice,
        //                    t.TotalPaid,
        //                    t.RemainingAmount

        //                );
        //            }

        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Une erreur est survenue lors du chargement des Enfants :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);


        //    }
        //}

        private async Task LoadStudentRetards()
        {
            try
            {
                var students = await studentPaymentService.GetStudentsWithOverdueAsync();

                // Total missing amount
                decimal totalMissing = students.Sum(s => s.OverdueMonths.Sum(m => m.Missing));

                label30.Text = $"Il y a {students.Count()} retard(es) avec somme {totalMissing} dzd";

                guna2DataGridView4.Rows.Clear();

                foreach (var s in students)
                {
                    foreach (var month in s.OverdueMonths)
                    {
                        guna2DataGridView4.Rows.Add(
                            s.StudentId,
                            s.StudentName,
                            s.FormationName,
                            month.MonthName,
                            month.Required,
                            month.Paid,
                            month.Missing
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Une erreur est survenue lors du chargement :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void guna2Panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
        {

        }
    }
}
