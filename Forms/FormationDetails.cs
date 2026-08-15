using Application.Dtos;
using Application.Interface;
using Application.Services;
using Core.Models;
using El_Amel_Center_Formation.Helpers;
using El_Amel_Center_Formation.Properties;
using El_Amel_Center_Formation.user_controls;
using Guna.UI2.WinForms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace El_Amel_Center_Formation.Forms
{
    public partial class FormationDetails : Form
    {
        private readonly Core.Models.Formation formation;
        private PaginationHelper<EnrolledStudentDto> pager;
        private PaginationHelper<SeanceGetDto> pager2;
        private IFormationService _formationService;
        private EventService _eventService;
        private IStudentService _studentService;
        private ISeanceService _SeanceService;
        private AttendanceService _AttendenceService;
        private IFormationInscriptionService _formationInscriptionService;
        private ICourService _courService;



        private Core.Models.Formation _frm;
        public event Func<int, bool, Task>? StudentEnrollmentChanged;

        public FormationDetails(IFormationService frm, IStudentService std, ISeanceService seanceService,
            Core.Models.Formation formation,
            IFormationInscriptionService formationInscription,
            EventService eventService, ICourService courService, AttendanceService attendenceService)
        {
            InitializeComponent();
            _studentService = std;
            _formationService = frm;
            _frm = formation;
            _eventService = eventService;
            _SeanceService = seanceService;
            _formationInscriptionService = formationInscription;
            _courService = courService;
            _AttendenceService = attendenceService;
            // Helpers.FormHelper.SetupPopup(this);
        }

        public FormationDetails()
        {
            InitializeComponent();

            Helpers.FormHelper.SetupPopup(this);
        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }


        private void generalnformation()
        {
            guna2HtmlLabel2.Text = _frm.Name;
            guna2HtmlLabel3.Text = guna2HtmlLabel3.Text = (_frm.Inscriptions?.Count() ?? 0).ToString() + " Etudiants";
            var teacherName = _frm.teacher?.FullName ?? "-";
            guna2HtmlLabel5.Text = teacherName;

            guna2HtmlLabel6.Text = _frm.TypeClasse;


            guna2HtmlLabel8.Text = _frm.Name;
            guna2HtmlLabel13.Text = _frm.Description;
            guna2HtmlLabel15.Text = _frm.CratedDate.ToString("dd MMMM yyyy", new CultureInfo("fr-FR")).ToLower();
            
            guna2HtmlLabel16.Text = _frm.WeeklyHours.ToString() + " Seances";
            guna2HtmlLabel18.Text = _frm.Price.ToString() + " DZD";
            



        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private async Task LoadSeancesAsync()
        {
            try
            {
                var students = await _SeanceService.GetByFormationIdAsync(_frm.Id);

                pager2 = new PaginationHelper<SeanceGetDto>(
                    guna2DataGridView1,
                    flowLayoutPanel1,
                    guna2Button2,
                    guna2Button3,
                    5,
                    (grid, list) =>
                    {
                        grid.Rows.Clear();
                        foreach (var t in list)
                        {
                            grid.Rows.Add(
                                t.Id,
                                t.Type, t.Date.ToString("yyyy-MM-dd"), t.StartTime,
                                t.EndTime,

                             
                                t.Notes,
                                t.IsCompleted, Resources.icons8_update_24__2_,
                                 Resources.icons8_cancel_24
                            );
                        }
                    });
                pager2.LoadData(students.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur s'est produite lors du chargement des enfants :\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private async Task LoadStudentsAsync()
        {
            try
            {
                var students = await _studentService.GetStudentsByFormationIdAsync(_frm.Id);

                pager = new PaginationHelper<EnrolledStudentDto>(
                    guna2DataGridView2,
                    flowLayoutPanel1,
                    guna2Button2,
                    guna2Button3,
                    5,
                    (grid, list) =>
                    {
                        grid.Rows.Clear();
                        foreach (var t in list)
                        {
                            grid.Rows.Add(
                                t.inscriptionId,
                                t.StudentId,
                                t.FullName,
                                t.Email,
                                t.Phone,
                                t.InscriptionDate,
                               
                                 Resources.icons8_cancel_24
                            );
                        }
                    });

                pager.LoadData(students.ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur s'est produite lors du chargement des enfants :\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private async void guna2DataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    int incId = Convert.ToInt32(guna2DataGridView2.Rows[e.RowIndex].Cells[0].Value);

                    // Assuming "Column6" is the delete icon column
                    if (e.ColumnIndex == guna2DataGridView2.Columns["Column9"].Index)
                    {
                        var confirm = MessageBox.Show(
      "Êtes-vous sûr de vouloir supprimer l'inscription de cet Enfant de la Classe ?",
      "Confirmation de suppression",
      MessageBoxButtons.YesNo,
      MessageBoxIcon.Question
  );


                        if (confirm == DialogResult.Yes)
                        {
                            // get inscription to know student id
                            var inscription = await _formationInscriptionService.GetByIdAsync(incId);
                            int studentId = inscription?.StudentId ?? -1;

                            await _formationInscriptionService.DeleteAsync(incId);
                            guna2HtmlLabel3.Text = guna2HtmlLabel3.Text = (_frm.Inscriptions?.Count() ?? 0).ToString() + " Etudiants";


                            MessageBox.Show("🗑️ L'inscription de l'Enfant a été supprimée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            await LoadStudentsAsync();

                            if (StudentEnrollmentChanged != null)
                                await StudentEnrollmentChanged.Invoke(studentId, false);
                        }

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Une erreur est survenue lors du chargement des Enfants :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }



        private async void FormationDetails_Load(object sender, EventArgs e)
        {
            try
            {
                // -----------------------------
                // 1️⃣ Initialize WebView21 (Calendar)
                // -----------------------------
                await WebView2Initializer.EnsureInitializedAsync(webView21);

                var eventBridge = new EventBridge(_eventService);
                webView21.CoreWebView2.AddHostObjectToScript("eventBridge", eventBridge);

                string htmlPathCalendar = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Helpers", "calendar.html");
                string uriCalendar = $"file:///{htmlPathCalendar.Replace("\\", "/")}";
                webView21.CoreWebView2.Navigate(uriCalendar);

                webView21.CoreWebView2.NavigationCompleted += async (s, eArgs) =>
                {
                    Debug.WriteLine($"[DEBUG] WebView21 NavigationCompleted. Setting formationId: {_frm.Id}");
                    await webView21.CoreWebView2.ExecuteScriptAsync($"window.formationId = {_frm.Id};");
                    await webView21.CoreWebView2.ExecuteScriptAsync("loadEvents();");
                };

                webView21.CoreWebView2.WebMessageReceived += (s, eArgs) =>
                {
                    Debug.WriteLine($"[WebView21 JS → C#] {eArgs.TryGetWebMessageAsString()}");
                };

                // -----------------------------
                // 2️⃣ Initialize WebView22 (Attendance)
                // -----------------------------
                await WebView2Initializer.EnsureInitializedAsync(webView22);

                // Add all host objects BEFORE navigation
                var formationBridge = new FormationBridge(_formationService, _studentService, _SeanceService);
                webView22.CoreWebView2.AddHostObjectToScript("formationBridge", formationBridge);

                var seanceBridge = new SeanceBridge(_SeanceService);
                webView22.CoreWebView2.AddHostObjectToScript("seanceBridge", seanceBridge);

                var attendanceBridge = new AttendanceBridge(_AttendenceService, _SeanceService);
                webView22.CoreWebView2.AddHostObjectToScript("attendanceBridge", attendanceBridge);

                // Navigate after host objects are ready
                string htmlPathAttendance = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Helpers", "footer.html");
                string uriAttendance = $"file:///{htmlPathAttendance.Replace("\\", "/")}";
                webView22.CoreWebView2.Navigate(uriAttendance);

                // NavigationCompleted ensures JS can safely call bridges and formationId is set
                webView22.CoreWebView2.NavigationCompleted += async (s, eArgs) =>
                {
                    Debug.WriteLine("[DEBUG] WebView22 NavigationCompleted");

                    // Set formationId for JS
                    await webView22.CoreWebView2.ExecuteScriptAsync($"window.formationId = {_frm.Id};");
                    Debug.WriteLine($"[DEBUG] window.formationId set to {_frm.Id}");

                    // Call your JS to load seances and attendance
                    await webView22.CoreWebView2.ExecuteScriptAsync("loadSeancesForFormation(window.formationId);");
                    await webView22.CoreWebView2.ExecuteScriptAsync("initAttendance();");
                };

                webView22.CoreWebView2.WebMessageReceived += (s, args) =>
                {
                    Debug.WriteLine($"[WebView22 JS → C#] {args.TryGetWebMessageAsString()}");
                };

                // Redirect console.log/error from JS for debugging
                await webView22.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(@"
            console.log = (msg) => chrome.webview.postMessage(`LOG: ${msg}`);



            console.error = (msg) => chrome.webview.postMessage(`ERROR: ${msg}`);
        ");

                // -----------------------------
                // 3️⃣ Load local form data
                // -----------------------------
                generalnformation();
                await LoadSeancesAsync();
                await LoadStudentsAsync();
                await LoadDocumentsAsync();

                Debug.WriteLine("[DEBUG] FormationDetails_Load completed successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur s'est produite lors du chargement de la page :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Debug.WriteLine($"[ERREUR] FormationDetails_Load: {ex}");

            }

        }





        private async void guna2Button4_Click(object sender, EventArgs e)
        {
            var addForm = new AddSeance(_frm.Id, _SeanceService);


            OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

            addForm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();

            addForm.ShowDialog(this.ParentForm);
            await LoadSeancesAsync();
        }

        private async void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                try
                {
                    int uid = Convert.ToInt32(guna2DataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
                    if (uid != null)
                    {
                        if (e.ColumnIndex == guna2DataGridView1.Columns["Column6"].Index)
                        {
                            var temp = await _SeanceService.GetByIdAsync(uid);

                            if (temp != null)
                            {
                                AddSeance frm = new AddSeance(_frm.Id, _SeanceService, temp);

                                OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

                                frm.FormClosed += (s, ev) => OverlayHelper.HideOverlay();
                                frm.ShowDialog(this.ParentForm);
                                await LoadSeancesAsync();

                            }
                            else
                            {
                                MessageBox.Show("Seance non trouvé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }

                        }

                        else if (e.ColumnIndex == guna2DataGridView1.Columns["CColumn6"].Index)
                        {
                            var confirm = MessageBox.Show(
                                "Êtes-vous sûr de vouloir supprimer cette séance ?",
                                "Confirmation de suppression",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question
                            );

                            if (confirm == DialogResult.Yes)
                            {
                                try
                                {
                                    await _SeanceService.DeleteAsync(uid);
                                    MessageBox.Show("🗑️ La séance a été supprimée avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                    await LoadSeancesAsync();
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show($"Une erreur s'est produite lors de la suppression :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }


                    }
                    else
                    {
                        MessageBox.Show("Seance non trouvé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }

            }
        }

        private async void guna2TabControl1_TabIndexChanged(object sender, EventArgs e)
        {
            if (guna2TabControl1.SelectedIndex == 2)
            {
                await LoadSeancesAsync();
            }
            else if (guna2TabControl1.SelectedIndex == 1)
            {
                await LoadStudentsAsync();
            }
        }

        private async void guna2Button1_Click(object sender, EventArgs e)
        {
            var addForm = new StudentEnrolementInClass(_frm.Id, _studentService, _formationInscriptionService);

            addForm.FormClosed += async (s, ev) =>
            {
                OverlayHelper.HideOverlay();
                await LoadStudentsAsync();
                guna2HtmlLabel3.Text = guna2HtmlLabel3.Text = (_frm.Inscriptions?.Count() ?? 0).ToString() + " Enfants";


                if (addForm is { } && addForm.Tag is int enrolledId) // temporary pattern if you set Tag in that form
                {
                    if (StudentEnrollmentChanged != null)
                        await StudentEnrollmentChanged.Invoke(enrolledId, true);
                }
                else
                {
                    // fallback: no id available, just signal change with -1 (will trigger full reload)
                    if (StudentEnrollmentChanged != null)
                        await StudentEnrollmentChanged.Invoke(-1, true);
                }
            };

            addForm.ShowDialog(this.ParentForm);
        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void webView21_Click(object sender, EventArgs e)
        {

        }

        private void documentdeFormation1_Load(object sender, EventArgs e)
        {

        }

        private async void guna2Button5_Click(object sender, EventArgs e)
        {
            var addForm = new AjouterDocument(_courService, _frm.Id);
            addForm.Owner = this.ParentForm;
            // Show overlay
            OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

            addForm.FormClosed += async (s, ev) =>
            {
                OverlayHelper.HideOverlay();
                await LoadDocumentsAsync();
            };

            addForm.ShowDialog(this.ParentForm);





        }

        private async Task LoadDocumentsAsync()
        {
            try
            {
                flowLayoutPanel2.Controls.Clear();

                var documents = await _courService.GetByFormationIdAsync(_frm.Id);

                if (documents == null || !documents.Any())
                {
                    Label emptyLabel = new Label
                    {
                        Text = "📄 Aucune pièce jointe ajoutée pour cette formation.",

                        AutoSize = true,
                        Font = new Font("Segoe UI", 10, FontStyle.Italic),
                        ForeColor = Color.Gray,
                        Margin = new Padding(10)
                    };
                    flowLayoutPanel2.Controls.Add(emptyLabel);
                    return;
                }

                foreach (var doc in documents)
                {
                    var docControl = new user_controls.documentdeFormation(doc, _courService);

                    // Subscribe to refresh event
                    docControl.DocumentDeleted += async (s, e) =>
                    {
                        await LoadDocumentsAsync(); // Refresh when document is deleted
                    };

                    flowLayoutPanel2.Controls.Add(docControl);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur est survenue lors du chargement des documents :\n{ex.Message}",
     "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }



        private void tabPage5_Click(object sender, EventArgs e)
        {

        }

        private void webView22_Click(object sender, EventArgs e)
        {

        }

        private void guna2TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel19_Click(object sender, EventArgs e)
        {

        }
    }



}

