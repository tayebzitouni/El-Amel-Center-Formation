using Application.Dtos;
using Application.Interface;
using Application.Services;
using Core.Models;
using El_Amel_Center_Formation.Helpers;
using El_Amel_Center_Formation.Properties;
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
    public partial class TeacherForm : Form
    {
        private readonly ITeacherService _teacherService;
        private readonly ITeacherPaymentService _teacherPaymentService;

        public TeacherForm(ITeacherService teacherService, ITeacherPaymentService teacherPaymentService)
        {
            InitializeComponent();
            _teacherService = teacherService;
            _teacherPaymentService = teacherPaymentService;
        }

        private PaginationHelper<TeacherGetDto> pager;

        public TeacherForm()
        {
            InitializeComponent();
        }






        private void TeacherForm_Load(object sender, EventArgs e)
        {
            guna2DataGridView2.EnableHeadersVisualStyles = false;
            guna2DataGridView2.AdvancedColumnHeadersBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.Single;
            LoadTeachersAsync();
        }


        private async Task LoadTeachersAsync()
        {
            try
            {
                var teachers = await _teacherService.GetAllAsync();

                var orderedTeachers = teachers
                    .OrderBy(t => t.FullName, StringComparer.CurrentCultureIgnoreCase)
                    .ToList();

                pager = new PaginationHelper<TeacherGetDto>(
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
                                t.Uid,
                                t.RegistrationDate.ToString("dd/MM/yyyy") ?? "",
                                t.type,
                                t.IsActive ? "Actif" : "Inactif",
                                t.Gender,
                                t.DateOfBirth.ToString("dd/MM/yyyy") ?? "",
                                t.address,
                                t.Email,
                                t.Phone,
                                t.MonthlySalary,
                                Resources.icons8_id_card_24__2_,
                                Resources.icons8_update_24__2_,
                                Resources.icons8_cancel_24
                            );
                        }
                    });

                pager.LoadData(orderedTeachers);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Une erreur s'est produite lors du chargement des enseignants :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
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
                            var temp = await _teacherService.GetByIdAsync(uid);

                            if (temp != null)
                            { 
                                AddTeacher frm = new AddTeacher(_teacherService, temp.Id, temp);

                                OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

                                frm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
                                frm.ShowDialog(this.ParentForm);

                                await LoadTeachersAsync();

                            }
                            else
                            {
                                MessageBox.Show("Enseginant non trouvé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }

                        }
                        else if (e.ColumnIndex == guna2DataGridView2.Columns["Column9"].Index)

                        {
                            var temp = await _teacherService.GetFullTeacherByIdAsync(uid);

                            if (temp != null)
                            {
                                TeacherDetails frm = new TeacherDetails(_teacherService, temp,_teacherPaymentService);
                                OverlayHelper.ShowOverlay(this.TopLevelControl as Form);
                               
                                frm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
                                frm.ShowDialog(this.ParentForm);
                                await LoadTeachersAsync();

                            }
                            else
                            {
                                MessageBox.Show("enseignant non trouvé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }

                        }
                        else if (e.ColumnIndex == guna2DataGridView2.Columns["Column11"].Index)
                        {
                            var confirm = MessageBox.Show(
                                "Êtes-vous sûr de vouloir supprimer cet enseignant ?",
                                "Confirmation de suppression",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question
                            );

                            if (confirm == DialogResult.Yes)
                            {
                                try
                                {
                                    await _teacherService.DeleteAsync(uid);
                                    MessageBox.Show("🗑️ L'enseignant a été supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    await LoadTeachersAsync();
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
                        MessageBox.Show("Enseignant non trouvé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }

            }
        }
        

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            var addForm = new AddTeacher(_teacherService);
            addForm.Owner = this.ParentForm;
            // Show overlay
            OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

            addForm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
           
            addForm.ShowDialog(this.ParentForm);

           await  LoadTeachersAsync();

        }
    }
}
