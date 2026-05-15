using Application.Dtos;
using Application.Interface;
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
    public partial class StudentEnrolementInClass : Form
    {
        private IStudentService _studentService;

        private readonly IFormationInscriptionService _inscriptionService;

        private PaginationHelper<StudentBasicDto> pager;
        private int _foramtionId;
        public StudentEnrolementInClass(int fomationid, IStudentService studentService, IFormationInscriptionService inscriptionService)
        {
            InitializeComponent();
            _studentService = studentService;
            _foramtionId = fomationid;
            _inscriptionService = inscriptionService;
            FormHelper.SetupPopup(this);
        }

        private async void StudentEnrolementInClass_Load(object sender, EventArgs e)
        {
            await LoadStudentsAsync();
        }

        private async Task LoadStudentsAsync()
        {
            try
            {
                var students = await _studentService.GetStudentsToInscription(_foramtionId);

                pager = new PaginationHelper<StudentBasicDto>(
                    guna2DataGridView2,
                    flowLayoutPanel1,
                    guna2Button2,
                    guna2Button3,
                    6, // page size
                    (grid, list) =>
                    {
                        grid.Rows.Clear();
                        foreach (var t in list)
                        {
                            grid.Rows.Add(
                                false,
                                t.Id,
                                t.FullName,
                                t.UId
                            );
                        }
                    });

                pager.LoadData(students.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء تحميل الطلبة:\n{ex.Message}",
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2DataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                var cell = guna2DataGridView2.Rows[e.RowIndex].Cells[e.ColumnIndex];
                bool current = Convert.ToBoolean(cell.Value ?? false);
                cell.Value = !current;
            }
        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                var selectedStudentIds = new List<int>();

                foreach (DataGridViewRow row in guna2DataGridView2.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    var checkCell = row.Cells[0].Value;
                    if (checkCell == null)
                        continue;

                    bool isChecked = Convert.ToBoolean(checkCell);

                    if (isChecked)
                    {
                        var idCell = row.Cells[1].Value;
                        if (idCell == null)
                            continue;

                        if (int.TryParse(idCell.ToString(), out int id))
                        {
                            selectedStudentIds.Add(id);
                        }
                    }
                }

                if (selectedStudentIds.Count == 0)
                {
                    MessageBox.Show("Veuillez sélectionner au moins un étudiant pour l'inscription.", "Avertissement",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = await _inscriptionService.EnrollManyAsync(_foramtionId, selectedStudentIds);

                if (result.IsSuccess)
                    MessageBox.Show(result.Message, "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show(result.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur est survenue lors de l'inscription des étudiants :\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void guna2DataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                var cell = guna2DataGridView2.Rows[e.RowIndex].Cells[e.ColumnIndex];
                bool current = Convert.ToBoolean(cell.Value ?? false);
                cell.Value = !current;
            }
        }

        private void guna2DataGridView2_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                var cell = guna2DataGridView2.Rows[e.RowIndex].Cells[e.ColumnIndex];
                bool current = Convert.ToBoolean(cell.Value ?? false);
                cell.Value = !current;
            }
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {

        }
    }
}
