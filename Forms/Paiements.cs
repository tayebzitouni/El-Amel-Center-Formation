using Application.Dtos;
using Application.Interface;
using Application.Services;
using El_Amel_Center_Formation.Helpers;
using El_Amel_Center_Formation.Properties;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace El_Amel_Center_Formation.Forms
{
    public partial class Paiements : Form
    {
        private readonly IStudentPaymentService _StudentPaymentService;
        private readonly IEventPaymentService _eventPaymentService;
        private readonly IPaymentService _paymentService;
        private readonly ITeacherPaymentService _teacherPaymentService;
        private readonly IStudentService _studentService;
        private readonly IFormationService _formationService;
        private readonly ITeacherService _teacherService;

        private readonly IPaymentInfoService _paymentInfoService;
        private PaginationHelper<StudentPaymentGetDto> pager;
        private PaginationHelper<TeacherPaymentGetDto> pager2;
        private PaginationHelper<PaymentGetDto> pager3;
        public Paiements(IStudentPaymentService studentPaymentService, IPaymentService paymentService,
            ITeacherPaymentService teacherPaymentService, IStudentService studentService, IFormationService formationService,
            ITeacherService teacherService, IPaymentInfoService paymentInfoService, IEventPaymentService eventPaymentService)
        {
            InitializeComponent();
            _StudentPaymentService = studentPaymentService;
            _paymentService = paymentService;
            _teacherPaymentService = teacherPaymentService;
            _studentService = studentService;
            _formationService = formationService;
            _teacherService = teacherService;
            _paymentInfoService = paymentInfoService;
            _eventPaymentService = eventPaymentService;
        }

        public Paiements()
        {
            InitializeComponent();
        }

        private async Task loadeverything()
        {
            await LoadStudentsPaimentsAsync();

            await LoadTeachersPaimentsAsync();

            await LoadDepensesPaimentsAsync();

            await Loadboxes();

            await LoadStudentRetards();

            await LoadTeachersBalanceAsync();

            await LoadEventPaimentsAsync();
        }


        private async Task Loadboxes()
        {
            GetFinancialSummaryAsyncDto summary = await _paymentService.GetFinancialSummaryAsync(guna2DateTimePicker2.Value, guna2DateTimePicker4.Value);
            label2.Text = summary.TotalProfit.ToString() + " DZD";
            label5.Text = summary.TotalExpenses.ToString() + " DZD";
            label7.Text = summary.TotalStudentPayments.ToString() + " DZD";
            label3.Text = summary.TotalTeacherPayments.ToString() + " DZD";
        }



        private async void Paiements_Load(object sender, EventArgs e)
        {
            guna2DateTimePicker2.Value = new DateTime(2025, 1, 1);
            guna2DateTimePicker4.Value = new DateTime(2026, 1, 1);
            await loadeverything();

        }

        private async void guna2DataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                int uid = Convert.ToInt32(guna2DataGridView2.Rows[e.RowIndex].Cells[0].Value);
                if (uid == 0) return;

                if (e.ColumnIndex == 8)
                {
                    var payment = await _StudentPaymentService.GetByIdWithIncludesAsync(uid);
                    if (payment != null && payment.Documents.Any())
                    {
                        foreach (var doc in payment.Documents)
                        {
                            try
                            {

                                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                                {
                                    FileName = doc.FilePath,
                                    UseShellExecute = true
                                });
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Impossible d'ouvrir le fichier {doc.FileName}:\n{ex.Message}",
                                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Aucun document trouvé pour ce paiement.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                else if (e.ColumnIndex == guna2DataGridView2.Columns["Column11"].Index)
                {
                    var confirm = MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce paiement ?",
                                                  "Confirmation de suppression",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        try
                        {
                            await _StudentPaymentService.DeleteAsync(uid);
                            MessageBox.Show("🗑️ Le paiement a été supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            await LoadStudentsPaimentsAsync();
                            await Loadboxes();
                            await LoadStudentRetards();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Une erreur est survenue lors de la suppression :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        private async Task LoadStudentsPaimentsAsync()
        {
            try
            {
                var students = await _StudentPaymentService.GetAllByDateRangeAsync(guna2DateTimePicker2.Value, guna2DateTimePicker4.Value);

                pager = new PaginationHelper<StudentPaymentGetDto>(
                    guna2DataGridView2,
                    flowLayoutPanel1,
                    guna2Button2,
                    guna2Button3,
                    6,
                    (grid, list) =>
                    {
                        grid.Rows.Clear();
                        foreach (var t in list)
                        {
                            grid.Rows.Add(
                                t.Id,
                                t.Reference,
                                t.sutdentname,
                             
                                t.Amount,
                                t.Date.ToString("yyyy-MM-dd"),
                                t.Method,
                                t.notes,

                                Resources.icons8_id_card_24__2_,

                                 Resources.icons8_cancel_24
                            );
                        }
                    });

                pager.LoadData(students.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur est survenue lors du chargement des Enfants :\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }



        private async Task LoadStudentRetards()
        {
            try
            {
                var retards = await _studentService.GetUnpaidAsync();

                if (retards == null || !retards.Any())
                {
                    guna2HtmlLabel4.Text = "Aucun retard trouvé";
                    guna2DataGridView4.Rows.Clear();
                    return;
                }

                // Total amount
                decimal totalAmount = retards.Sum(r => r.Amount);

                guna2HtmlLabel4.Text =
                    $"Il y a {retards.Count} retard(s) avec une somme totale de {totalAmount} DZD";

                guna2DataGridView4.Rows.Clear();

                foreach (var r in retards)
                {
                    guna2DataGridView4.Rows.Add(
                        r.Id,
                        r.StudentName,
                        r.Date.ToString("dd/MM/yyyy"),
                        r.Type.ToString(),
                        r.Amount
                    );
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





        private async Task LoadTeachersBalanceAsync()
        {
            try
            {
                // 1️⃣ Get month-by-month balances
                var teacherMonths = await _teacherService.GetTeacherBalancesMonthlyAsync();

                // 2️⃣ Total missing amount
                decimal totalMissing = teacherMonths.Sum(t => t.Missing);
                guna2HtmlLabel5.Text = $"Il y a {teacherMonths.Count()} retard(es) d'enseignants avec somme totale {totalMissing} DZD";

                // 3️⃣ Clear grid
                guna2DataGridView5.Rows.Clear();

                // 4️⃣ Add one row per month per teacher
                foreach (var t in teacherMonths)
                {
                    guna2DataGridView5.Rows.Add(
                        t.TeacherName,     // Teacher
                        t.MonthName,       // Month (e.g., "09 Oct 2025 → 08 Nov 2025")
                        t.Required,        // Monthly salary required
                        t.Paid,            // Paid amount
                        t.Missing          // Remaining / missing
                    );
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



        private async Task LoadTeachersPaimentsAsync()
        {
            try
            {
                var students = await _teacherPaymentService.GetAllByDateRangeAsync(guna2DateTimePicker2.Value, guna2DateTimePicker4.Value);

                pager2 = new PaginationHelper<TeacherPaymentGetDto>(
                    guna2DataGridView1,
                    flowLayoutPanel3,
                    guna2Button7,
                    guna2Button8,
                    6, // page size
                    (grid, list) =>
                    {
                        grid.Rows.Clear();
                        foreach (var t in list)
                        {
                            grid.Rows.Add(
                                t.Id,
                                t.Reference,
                                t.TeacherName,

                                t.Amount,
                                t.Date.ToString("yyyy-MM-dd"),
                                t.Method,
                                t.note,
                                Resources.icons8_id_card_24__2_,

                                 Resources.icons8_cancel_24
                            );
                        }
                    });

                pager2.LoadData(students.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur est survenue lors du chargement des enseignants :\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }



        private async Task LoadDepensesPaimentsAsync()
        {
            try
            {
                var students = await _paymentService.GetAllByDateRangeAsync(guna2DateTimePicker2.Value, guna2DateTimePicker4.Value);

                pager3 = new PaginationHelper<PaymentGetDto>(
                    guna2DataGridView3,
                    flowLayoutPanel6,
                    guna2Button14,
                    guna2Button15,
                    6, // page size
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
                                t.Note,
                                Resources.icons8_id_card_24__2_,

                                 Resources.icons8_cancel_24
                            );
                        }
                    });
                pager3.LoadData(students.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur est survenue lors du chargement des enseignants :\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private async Task LoadEventPaimentsAsync()
        {
            try
            {
                var students = await _eventPaymentService.GetAllAsync(guna2DateTimePicker2.Value, guna2DateTimePicker4.Value);

                pager3 = new PaginationHelper<PaymentGetDto>(
                    guna2DataGridView6,
                    flowLayoutPanel16,
                    guna2Button35,
                    guna2Button36,
                    6, // page size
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
                                t.Note,
                                Resources.icons8_id_card_24__2_,

                                 Resources.icons8_cancel_24
                            );
                        }
                    });
                pager3.LoadData(students.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur est survenue lors du chargement des enseignants :\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }



        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            AddSutdentPaiment frm = new AddSutdentPaiment(_StudentPaymentService, _studentService, _formationService, _paymentInfoService);

            OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

            frm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
            frm.ShowDialog(this.ParentForm);

            await LoadStudentsPaimentsAsync();
            await Loadboxes();
            await LoadStudentRetards();
        }

        private async void guna2DateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            await loadeverything();

        }

        private async void guna2DateTimePicker4_ValueChanged(object sender, EventArgs e)
        {
            await loadeverything();
        }

        private void guna2Panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void guna2Button6_Click(object sender, EventArgs e)
        {

            TeacherPayment frm = new TeacherPayment(_teacherPaymentService, _teacherService);

            OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

            frm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
            frm.ShowDialog(this.ParentForm);

            await LoadTeachersPaimentsAsync();
            await Loadboxes();
            await LoadTeachersBalanceAsync();
        }

        private async void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                int uid = Convert.ToInt32(guna2DataGridView1.Rows[e.RowIndex].Cells[0].Value);
                if (uid == 0) return;


                if (e.ColumnIndex == 7) // Documents column
                {
                    var payment = await _teacherPaymentService.GetByIdWithIncludesAsync(uid);
                    if (payment != null && payment.Documents.Any())
                    {
                        foreach (var doc in payment.Documents)
                        {
                            try
                            {
                                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                                {
                                    FileName = doc.FilePath,
                                    UseShellExecute = true
                                });
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Impossible d'ouvrir le fichier {doc.FileName}:\n{ex.Message}",
                                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Aucun document trouvé pour ce paiement.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }


                else if (e.ColumnIndex == guna2DataGridView1.Columns["dataGridViewImageColumn2"].Index)
                {
                    var confirm = MessageBox.Show(
    "Êtes-vous sûr de vouloir supprimer cette opération de paiement ?",
    "Confirmation de suppression",
    MessageBoxButtons.YesNo,
    MessageBoxIcon.Question
);


                    if (confirm == DialogResult.Yes)
                    {
                        try
                        {
                            await _teacherPaymentService.DeleteAsync(uid);
                            MessageBox.Show("🗑️ L'opération de paiement a été supprimée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            await LoadTeachersPaimentsAsync();
                            await LoadTeachersBalanceAsync();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Une erreur est survenue lors de la suppression :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void guna2Panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void guna2Button13_Click(object sender, EventArgs e)
        {
            AddDepense frm = new AddDepense(_paymentService);

            OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

            frm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
            frm.ShowDialog(this.ParentForm);

            await LoadDepensesPaimentsAsync();
            await Loadboxes();
        }

        private async void guna2DataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                int uid = Convert.ToInt32(guna2DataGridView3.Rows[e.RowIndex].Cells[0].Value);
                if (uid == 0) return;


                if (e.ColumnIndex == 6)
                {
                    var payment = await _paymentService.GetByIdWithIncludesAsync(uid);
                    if (payment != null && payment.Documents.Any())
                    {
                        foreach (var doc in payment.Documents)
                        {
                            try
                            {
                                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                                {
                                    FileName = doc.FilePath,
                                    UseShellExecute = true
                                });
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Impossible d'ouvrir le fichier {doc.FileName}:\n{ex.Message}",
                                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Aucun document trouvé pour ce paiement.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }


                else if (e.ColumnIndex == guna2DataGridView3.Columns["dataGridViewImageColumn4"].Index)
                {
                    var confirm = MessageBox.Show(
                        "Êtes-vous sûr de vouloir supprimer ce paiement ?",
                        "Confirmation de suppression",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (confirm == DialogResult.Yes)
                    {
                        try
                        {
                            await _paymentService.DeleteAsync(uid);
                            MessageBox.Show("🗑️ Paiement supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await LoadDepensesPaimentsAsync();
                            await Loadboxes();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Une erreur est survenue lors de la suppression :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void guna2Panel8_Paint(object sender, PaintEventArgs e)
        {
          
        }

        private async void guna2DataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // Column 11 (index starts from 0)
            if (e.ColumnIndex == 5)
            {
                int retardId = Convert.ToInt32(
                    guna2DataGridView4.Rows[e.RowIndex].Cells[0].Value);

                var result = MessageBox.Show(
                    "Êtes-vous sûr de vouloir marquer ce retard comme payé ?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        await _studentService.MarkAsPaidAsync(retardId);

                        MessageBox.Show(
                            "Retard marqué comme payé avec succès",
                            "Succès",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        await LoadStudentRetards(); 
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Erreur lors du paiement :\n{ex.Message}",
                            "Erreur",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void flowLayoutPanel13_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button14_Click(object sender, EventArgs e)
        {

        }

        private async void guna2DataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private async void guna2DataGridView6_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                int uid = Convert.ToInt32(guna2DataGridView6.Rows[e.RowIndex].Cells[0].Value);
                if (uid == 0) return;

                if (e.ColumnIndex == guna2DataGridView6.Columns["dataGridViewImageColumn5"].Index)
                {
                    var payment = await _eventPaymentService.GetByIdWithIncludesAsync(uid);
                    if (payment != null && payment.Documents.Any())
                    {
                        foreach (var doc in payment.Documents)
                        {
                            try
                            {

                                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                                {
                                    FileName = doc.FilePath,
                                    UseShellExecute = true
                                });
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Impossible d'ouvrir le fichier {doc.FileName}:\n{ex.Message}",
                                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Aucun document trouvé pour ce paiement.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                else if (e.ColumnIndex == guna2DataGridView6.Columns["dataGridViewImageColumn6"].Index)
                {
                    var confirm = MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce paiement ?",
                                                  "Confirmation de suppression",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        try
                        {
                            await _eventPaymentService.DeleteAsync(uid);
                            MessageBox.Show("🗑️ Le paiement a été supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            await LoadEventPaimentsAsync();
                            await Loadboxes();

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Une erreur est survenue lors de la suppression :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void guna2Button34_Click(object sender, EventArgs e)
        {
            AddpaymentEvnement frm = new AddpaymentEvnement(_eventPaymentService);

            OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

            frm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
            frm.ShowDialog(this.ParentForm);

            await LoadEventPaimentsAsync();
            await Loadboxes();
        }
    }
}
