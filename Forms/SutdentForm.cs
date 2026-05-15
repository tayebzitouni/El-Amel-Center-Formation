using Application.Dtos;
using Application.Interface;
using Application.Services;
using Core.Models;
using El_Amel_Center_Formation.Helpers;
using El_Amel_Center_Formation.Properties;
using Guna.UI2.WinForms;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace El_Amel_Center_Formation.Forms
{
    public partial class SutdentForm : Form
    {

        private PaginationHelper<StudentGetDto> pager;


        public SutdentForm()
        {
            InitializeComponent();
        }
        private readonly IStudentService _studentService;
        private readonly ReportService _reports;
        private readonly IStudentPaymentService _studentPaymentService;


        public SutdentForm(IStudentService studentService, ReportService reportService, IStudentPaymentService studentPaymentService)
        {
            InitializeComponent();
            _studentService = studentService;
            _reports = reportService;
            _studentPaymentService = studentPaymentService;
        }
        private void SutdentForm_Load(object sender, EventArgs e)
        {
            guna2DataGridView2.EnableHeadersVisualStyles = false;
            guna2DataGridView2.AdvancedColumnHeadersBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;
            LoadStudentsAsync();
        }

        private async Task LoadStudentsAsync()
        {
            try
            {
                var students = await _studentService.GetAllAsync();

                // 🔹 ORDER ALPHABETICALLY BY FULL NAME
                var orderedStudents = students
                    .OrderBy(s => s.FullName)   // A → Z
                    .ToList();

                pager = new PaginationHelper<StudentGetDto>(
                    guna2DataGridView2,
                    flowLayoutPanel1,
                    guna2Button2,
                    guna2Button3,
                    10, // page size
                    (grid, list) =>
                    {
                        grid.Rows.Clear();
                        foreach (var t in list)
                        {
                            grid.Rows.Add(
                                t.Id,
                                t.FullName,
                                t.UId,
                                t.ParentFullname,
                                t.MotherFullname,
                                t.Gender,
                                t.BirthDate?.ToString("dd/MM/yyyy") ?? "",
                                t.Address,
                                t.RegistrationDate.ToString("dd/MM/yyyy") ?? "",
                                t.Email,
                                t.Phone,
                                t.IsActive ? "Actif" : "Inactif",
                                Resources.icons8_id_card_24__2_,
                                Resources.icons8_update_24__2_,
                                Resources.icons8_cancel_24
                            );
                        }
                    });

                pager.LoadData(orderedStudents);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"حدث خطأ أثناء تحميل الطلبة:\n{ex.Message}",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }



        private async void guna2Button1_Click(object sender, EventArgs e)
        {

            AddStudent frm = new AddStudent(_studentService);
            frm.Owner = this.ParentForm;
            OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

            frm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
            frm.ShowDialog(this.ParentForm);

            await LoadStudentsAsync();

        }






        private void guna2Button3_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            guna2Button2_Click(sender, e);
        }

        private void guna2Button3_Click_1(object sender, EventArgs e)
        {
            guna2Button3_Click(sender, e);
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
                            var temp = await _studentService.GetByIdAsync(uid);

                            if (temp != null)
                            {
                                AddStudent frm = new AddStudent(_studentService, temp.Id, temp);
                                frm.Owner = this.ParentForm;
                                OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

                                frm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
                                frm.ShowDialog(this.ParentForm);

                                await LoadStudentsAsync();

                            }
                            else
                            {
                                MessageBox.Show("Student non trouvé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }

                        }
                        else if (e.ColumnIndex == guna2DataGridView2.Columns["Column9"].Index)

                        {
                            var temp = await _studentService.GetFullStudentByIdAsync(uid);

                            if (temp != null)
                            {
                                StudentDetails frm = new StudentDetails(_studentService, temp, _reports,_studentPaymentService);
                                OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

                                frm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
                                frm.ShowDialog();
                                await LoadStudentsAsync();

                            }
                            else
                            {
                                MessageBox.Show("Student non trouvé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }

                        }
                        else if (e.ColumnIndex == 14)
                        {
                            var confirm = MessageBox.Show(
                                "Êtes-vous sûr de vouloir supprimer cet étudiant ?",
                                "Confirmation de suppression",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question
                            );

                            if (confirm == DialogResult.Yes)
                            {
                                try
                                {
                                    _studentService.DeleteAsync(uid);
                                    MessageBox.Show("🗑️ L'étudiant a été supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    await LoadStudentsAsync();
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show($"Une erreur est survenue lors de la suppression :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }


                    }
                    else
                    {
                        MessageBox.Show("Student non trouvé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }

            }
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
            usefulFunction.filter(guna2DataGridView2, guna2TextBox1);
        }
    }
}

