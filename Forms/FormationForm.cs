using Application.Dtos;
using Application.Interface;
using Application.Services;
using El_Amel_Center_Formation.Helpers;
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
    public partial class FormationForm : Form
    {

        private readonly IFormationService _formationService;
        private readonly ITeacherService _TeacherService;
        private readonly IStudentService _studentService;
        private readonly ISeanceService _seanceService;
        private readonly EventService _eventService;
        private readonly AttendanceService _attendanceService;
        private readonly ICourService _courService;

        private StudentsWithoutFormation? _studentsWithoutFormationForm;

        private readonly IFormationInscriptionService _formationInscriptionService;
        private IEnumerable<StudentGetDto> Students;
        public FormationForm()
        {
            InitializeComponent();
           


        }

        public FormationForm(IFormationService formationservice, ITeacherService teacherService, IStudentService studentService,
            ISeanceService seanceService, IFormationInscriptionService formationInscriptionService, EventService eventService, ICourService courService, AttendanceService attendanceService)
        {
            InitializeComponent();
           
            _formationService = formationservice;
            _TeacherService = teacherService;
            _studentService = studentService;
            _seanceService = seanceService;
            _eventService = eventService;
            _formationInscriptionService = formationInscriptionService;

            _courService = courService;
            _attendanceService = attendanceService;
        }



        private void guna2Panel1_MouseEnter(object sender, EventArgs e)
        {


        }


        public async Task LoadFormationsAsync()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();

                var formations = await _formationService.GetAllAsync();

                if (formations == null || !formations.Any())
                {
                    Label lblEmpty = new Label
                    {
                        Text = "Aucune Classe trouvée",
                        AutoSize = true,
                        ForeColor = Color.Gray,
                        Font = new Font("Segoe UI", 10, FontStyle.Italic)
                    };




                    flowLayoutPanel1.Controls.Add(lblEmpty);
                    return;
                }


                foreach (var formation in formations)
                {
                    var ctrl = new user_controls.Formation(formation, _formationService, _TeacherService, _studentService, _seanceService,
                        _formationInscriptionService, _eventService,_courService, _attendanceService)
                    {
                        RefreshParentAsync = LoadFormationsAsync
                    };

                    ctrl.StudentEnrolledFromChild += async (studentId, isEnrolled) =>
                    {
                        // incremental update of local Students cache
                        bool changed = false;

                        if (studentId > 0)
                        {
                            var list = Students?.ToList() ?? new List<StudentGetDto>();

                            if (isEnrolled)
                            {
                                // remove student from cache if present
                                var toRemove = list.FirstOrDefault(s => s.Id == studentId);
                                if (toRemove != null)
                                {
                                    list.Remove(toRemove);
                                    Students = list;
                                    changed = true;
                                }
                            }
                            else
                            {
                                // student was removed from formation -> should be added to "without formation"
                                // We can fetch the student DTO from service to add it
                                var dto = await _studentService.GetByIdAsync(studentId); // implement GetByIdAsync returning StudentGetDto
                                if (dto != null)
                                {
                                    // avoid duplicates
                                    if (!list.Any(s => s.Id == dto.Id))
                                    {
                                        list.Add(dto);
                                        Students = list;
                                        changed = true;
                                    }
                                }
                            }
                        }

                        // update counter fast
                        guna2Button2.Text = (Students?.Count() ?? 0) + " Enfants Sans Classe ";

                        // If we couldn't find id (studentId <= 0) or not in cache, fallback to full reload
                        if (!changed && studentId <= 0)
                        {
                            await buttonnoinscritionStudent(); // reload from service
                        }

                        // If StudentsWithoutFormation form is open, update it incrementally
                        if (_studentsWithoutFormationForm != null && !_studentsWithoutFormationForm.IsDisposed)
                        {
                            if (isEnrolled)
                                await _studentsWithoutFormationForm.RemoveStudentByIdAsync(studentId);
                            else
                            {
                                // fetch DTO and add it
                                var dto = await _studentService.GetByIdAsync(studentId);
                                if (dto != null)
                                    await _studentsWithoutFormationForm.AddStudentAsync(dto);
                            }
                        }
                    };


                    ctrl.Margin = new Padding(5);

                    flowLayoutPanel1.Controls.Add(ctrl);
                }

                

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des formations:\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Panel_MouseEnter(object sender, EventArgs e)
        {
            
        }

        private void Panel_MouseLeave(object sender, EventArgs e)
        {
           
        }
        private void AnimationTimer_Tick(object sender, EventArgs e)
        {


        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Form v = new FormationDetails();
            v.ShowDialog(this.ParentForm);
        }

        private async void FormationForm_Load(object sender, EventArgs e)
        {
            await LoadFormationsAsync();
            await buttonnoinscritionStudent();
        }

        private async Task buttonnoinscritionStudent()
        {

            Students = await _studentService.GetStudentsThatDoesntIncritYet();
            guna2Button2.Text = Students.Count() + " Enfant Sans Classe ";
        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            AddFormation frm = new AddFormation(_formationService, _TeacherService);

            OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

            frm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
            frm.ShowDialog(this.ParentForm);

            await LoadFormationsAsync();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            _studentsWithoutFormationForm = new StudentsWithoutFormation(_studentService); // ctor basé sur service

            // Abonnement à l'événement de fermeture du formulaire
            _studentsWithoutFormationForm.FormClosed += (s, ev) =>
            {
                OverlayHelper.HideOverlay();
                _studentsWithoutFormationForm = null;
            };

            // Afficher overlay avant d’ouvrir le form
            OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

            // Afficher le form (bloquant)
            _studentsWithoutFormationForm.ShowDialog(this.ParentForm);
        }
    }

}
