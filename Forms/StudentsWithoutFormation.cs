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
    public partial class StudentsWithoutFormation : Form
    {

        private readonly IStudentService _studentService;

        private PaginationHelper<StudentGetDto> pager;
        private List<StudentGetDto> _students = new();
        public StudentsWithoutFormation(IStudentService studentService)
        {
            InitializeComponent();
            _studentService = studentService;

        }
        private async Task LoadStudentsAsync()
        {
            try
            {
                _students = (await _studentService.GetStudentsThatDoesntIncritYet()).ToList();

                pager = new PaginationHelper<StudentGetDto>(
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
                                t.FullName,
                                t.Gender,
                                t.BirthDate?.ToString("dd/MM/yyyy") ?? "",

                                t.Address,
                                 t.RegistrationDate.ToString("dd/MM/yyyy") ?? "",
                                t.Email,
                                t.Phone,
                                t.IsActive ? "Actif" : "Inactif"
                            );
                        }
                    });

                pager.LoadData(_students.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء تحميل الطلبة:\n{ex.Message}",
                    "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public async Task RemoveStudentByIdAsync(int studentId)
        {
            try
            {
                // 🔹 Retirer de la liste locale
                var removed = _students.FirstOrDefault(s => s.Id == studentId);
                if (removed != null)
                {
                    _students.Remove(removed);
                }

                // 🔹 Recharger les données dans le pager (rafraîchit automatiquement le DataGridView)
                pager.LoadData(_students.ToList());
            }
            catch (Exception)
            {
                // En cas d’erreur, recharger depuis le service
                await LoadStudentsAsync();
            }
        }

        public async Task AddStudentAsync(StudentGetDto dto)
        {
            try
            {
                // 🔹 Ajouter à la liste locale si non présent
                if (!_students.Any(s => s.Id == dto.Id))
                {
                    _students.Add(dto);
                }

                // 🔹 Rafraîchir la pagination
                pager.LoadData(_students.ToList());
            }
            catch (Exception)
            {
                await LoadStudentsAsync();
            }
        }



        private async void StudentsWithoutFormation_Load(object sender, EventArgs e)
        {
            await LoadStudentsAsync();
        }

        private void guna2DataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        
        }
    }
}
