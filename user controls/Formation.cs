using Application.Interface;
using Application.Services;
using El_Amel_Center_Formation.Forms;
using El_Amel_Center_Formation.Helpers;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace El_Amel_Center_Formation.user_controls
{
    public partial class Formation : UserControl
    {
        private readonly IFormationService _formationService;
        private readonly ITeacherService _TeacherService;
        private readonly IStudentService _studentService;
        private readonly ISeanceService _seanceService;
        private readonly EventService _eventservice;
        private readonly ICourService _courService;
        private readonly AttendanceService _attendanceService;
        private readonly IFormationInscriptionService _formationInscriptionService;
        private readonly Core.Models.Formation formation;
        // event relayed to parent (FormationForm)

        public event Func<int, bool, Task>? StudentEnrolledFromChild;



        public Formation()
        {
            InitializeComponent();
        }
        private Core.Models.Formation _frm;
        public Func<Task>? RefreshParentAsync { get; set; }

        public Formation(Core.Models.Formation frm, IFormationService formationservice, ITeacherService teacherService,
            IStudentService studentService,ISeanceService seanceService,
            IFormationInscriptionService formationInscriptionService, EventService eventService, ICourService courService, AttendanceService attendanceService)
        {
            InitializeComponent();
            _frm = frm;
            if (frm == null)
            {
                guna2HtmlLabel4.Text = "Formation inconnue";
                guna2HtmlLabel2.Text = "Créée le : N/A";
                guna2HtmlLabel1.Text = "Enseignant inconnu";
                guna2HtmlLabel3.Text = "0 Enfants";
                return;
            }

            guna2HtmlLabel4.Text = frm.Name ?? "Classe sans nom";
            guna2HtmlLabel2.Text = $"Créée le : {frm.CratedDate:dd/MM/yyyy}";
            guna2HtmlLabel1.Text = frm.teacher?.FullName ?? "Aucun enseignant assigné";
            guna2HtmlLabel3.Text = $"{(frm.Inscriptions?.Count() ?? 0)} Enfants";


            formation = frm;

            _formationService = formationservice;
            _TeacherService = teacherService;
            _studentService = studentService;
            _seanceService = seanceService;
            _formationInscriptionService = formationInscriptionService;
            _eventservice = eventService;
            _courService = courService;
            _attendanceService = attendanceService;
        }



        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            FormationDetails frm = new FormationDetails(_formationService,_studentService,_seanceService,formation,_formationInscriptionService,_eventservice,_courService,_attendanceService);

         


            OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

            frm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
            frm.ShowDialog(this.ParentForm);


        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            var frm = new AddFormation(_formationService, _TeacherService, _frm);

            OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

           


            frm.FormClosed += async (s, ev) =>
            {
                OverlayHelper.HideOverlay();

                if (RefreshParentAsync != null)
                    await RefreshParentAsync();
            };

            frm.ShowDialog(this.ParentForm);

        }

        private async void guna2Button10_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cette Classe ?",
                              "Confirmation de suppression",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    await _formationService.DeleteAsync(_frm.Id);
                    MessageBox.Show("🗑️ La Classe a été supprimée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (RefreshParentAsync != null)
                        await RefreshParentAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Une erreur s'est produite lors de la suppression :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void guna2Button10_Click_1(object sender, EventArgs e)
        {
            guna2Button10_Click(sender, e);
        }






        private void guna2Button12_Click(object sender, EventArgs e)
        {
            var frm = new FormationDetails(_formationService,_studentService,_seanceService,_frm,_formationInscriptionService,_eventservice,_courService,_attendanceService);


            frm.StudentEnrollmentChanged += async (studentId, isEnrolled) =>
            {
                if (StudentEnrolledFromChild != null)
                    await StudentEnrolledFromChild.Invoke(studentId, isEnrolled);
            };

            //OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

            //frm.FormClosed += async (s, ev) =>
            //{
            //    OverlayHelper.HideOverlay();

            //    if (RefreshParentAsync != null)
            //        await RefreshParentAsync();
            //};

            frm.ShowDialog(this.ParentForm);
        }
    }
}
