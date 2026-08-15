using Application.Dtos;
using Application.Interface;
using Application.Services;
using Core.Models;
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
    public partial class Status : Form
    {


        private readonly IUnifiedAttendanceService _attendanceService;
        private readonly IStudentService _studentService;
        private readonly ITeacherService _teacherService;
        private readonly IUserService _userService;

        private AttendanceGetDto attendanceInfo; 

        public Status(IUnifiedAttendanceService attendanceService, IStudentService studentService,
              ITeacherService teacherService,IUserService userService)
        {
            InitializeComponent();
            _attendanceService = attendanceService;
            _studentService = studentService;
            _teacherService = teacherService;
            _userService = userService;

        }
        
        //private async Task LoadAttendanceDataAsync()
        //{
        //    guna2DataGridView2.Rows.Clear();



        //    var attendances = await _attendanceService.GetAttendancesByDateAsync(guna2DateTimePicker1.Value, guna2DateTimePicker2.Value);

        //    var todaychekinchekcout = await _attendanceService.GetTodayCountsAsync();


        //    guna2HtmlLabel4.Text = todaychekinchekcout.checkIn.ToString();
        //    guna2HtmlLabel6.Text = todaychekinchekcout.checkOut.ToString();

        //    foreach (var att in attendances)
        //    {
        //        guna2DataGridView2.Rows.Add(
        //            att.uid,
        //            att.StudentName,
        //            att.Date.ToString("yyyy-MM-dd HH:mm"),
        //            att.Type
        //        );
        //    }


        //}

        private async Task LoadAttendanceDataAsync()
        {
            guna2DataGridView2.Rows.Clear();

            var attendances = await _attendanceService.GetUnifiedAttendancesByDateAsync(
                guna2DateTimePicker1.Value,
                guna2DateTimePicker2.Value);

            var todayCounts = await _attendanceService.GetTodayCountsAsync();
            guna2HtmlLabel4.Text = todayCounts.checkIn.ToString();
            guna2HtmlLabel6.Text = todayCounts.checkOut.ToString();

            foreach (var att in attendances)
            {
                guna2DataGridView2.Rows.Add(
                    att.Uid,
                    att.Name,
                    att.Type,
                    att.CheckIn?.ToString("yyyy-MM-dd HH:mm") ?? "null",
                    att.CheckOut?.ToString("yyyy-MM-dd HH:mm") ?? "null"
                );
            }
        }




        private void webView22_Click(object sender, EventArgs e)
        {

        }

       


        private async void Status_Load(object sender, EventArgs e)
        {
            await WebView2Initializer.EnsureInitializedAsync(webView21);
            string htmlPath1 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Helpers", "Attendance.html");
            string uri1 = $"file:///{htmlPath1.Replace("\\", "/")}";
            webView21.CoreWebView2.Navigate(uri1);

            guna2TextBox1.Focus();
            guna2DateTimePicker1.Value = DateTime.Today;        
            guna2DateTimePicker2.Value = DateTime.Now;            
            await LoadAttendanceDataAsync();


         



        }



        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void guna2TextBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;

            string code = guna2TextBox1.Text.Trim();
            guna2TextBox1.Clear();

            if (string.IsNullOrEmpty(code))
            {
                ShowNotification("⚠️ Code vide !", false);
                return;
            }

            try
            {

                if (code.StartsWith("S-"))
                {
                    int studentId = int.Parse(code.Replace("S-", ""));
                    var attendance = await _attendanceService.GetStudentAttendanceByCodeAsync(code); // your helper

                    bool hasCheckedIn = attendance?.CheckInTime != null;
                    bool hasCheckedOut = attendance?.CheckOutTime != null;

                    var canEnter = await _studentService.CanEnterAsync(studentId);

                    // 1️⃣ First time check-in
                    if (!hasCheckedIn)
                    {
                        if (!canEnter)
                        {
                            // Unpaid student → allow entry but show modal for retard
                            ShowNotification("⚠️ Étudiant non payé — accès autorisé temporairement", false);
                            System.Media.SystemSounds.Exclamation.Play();

                            using var addForm = new AddRetardForm();
                            addForm.Owner = this.ParentForm;

                            OverlayHelper.ShowOverlay(this.TopLevelControl as Form);

                            var modalResult = addForm.ShowDialog(addForm.Owner);

                            OverlayHelper.HideOverlay();

                            if (modalResult == DialogResult.OK && !string.IsNullOrEmpty(addForm.RetardType))
                            {
                                await _studentService.AddAsync(new StudentRetardCreateDto
                                {
                                    StudentId = studentId,
                                    Type = addForm.RetardType
                                });

                                ShowNotification($"Retard ajouté: {addForm.RetardType}", true);
                            }
                            else
                            {
                                // Optional: force the user to choose — reopen the form if nothing selected
                                ShowNotification("⚠️ Vous devez choisir le type de retard.", false);
                                // you could loop here or call this block again if needed
                            }
                        }


                        // ✅ Register attendance (check-in) regardless of paid/unpaid
                        var result = await _attendanceService.RegisterAttendanceAsync(code);
                        ShowNotification(result.Message, result.IsSuccess);
                        if (result.IsSuccess)
                            await LoadStudentInfoAsync(code);
                    }
                    // 2️⃣ Already checked in, now check-out
                    else if (!hasCheckedOut)
                    {
                        // Check 10-minute rule
                        if ((DateTime.Now - attendance.CheckInTime.Value).TotalMinutes < 10)
                        {
                            ShowNotification("⚠️ Impossible de se déconnecter moins de 10 minutes après l'arrivée.", false);
                            return;
                        }

                        var result = await _attendanceService.RegisterAttendanceAsync(code);
                        ShowNotification(result.Message, result.IsSuccess);
                        if (result.IsSuccess)
                            await LoadStudentInfoAsync(code);
                    }
                    else
                    {
                        ShowNotification("⚠️ Déjà enregistré comme parti aujourd'hui.", false);
                    }
                }




                else
                {
                    
                    var teacherInfo = await _teacherService.GetTeacherByUidAsync(code);
                    if (teacherInfo != null)
                    {
                        var result = await _attendanceService.RegisterAttendanceAsync(code);
                        ShowNotification(result.Message, result.IsSuccess);

                        if (result.IsSuccess)
                            LoadTeacherInfo(teacherInfo);
                    }
                    else
                    {
                        
                        var userInfo = await _userService.GetByUIdAsync(code);
                        if (userInfo != null)
                        {
                            var result = await _attendanceService.RegisterAttendanceAsync(code);
                            ShowNotification(result.Message, result.IsSuccess);

                            if (result.IsSuccess)
                                await LoadUserInfoAsync(userInfo);
                        }
                        else
                        {
                            ShowNotification("⚠️ Utilisateur introuvable !", false);
                            return;
                        }
                    }
                }

                System.Media.SystemSounds.Beep.Play();
                await LoadAttendanceDataAsync();
            }
            catch (Exception ex)
            {
                ShowNotification($"❌ Erreur: {ex.Message}", false);
            }

        }

        private async Task LoadStudentInfoAsync(string uid)
        {
            var student = await _studentService.GetStudentByUidAsync(uid);
            if (student == null)
            {
                ShowNotification("⚠️ Étudiant introuvable !", false);
                return;
            }
            guna2HtmlLabel9.Text = student.UId;
            guna2HtmlLabel8.Text = student.FullName;
            guna2HtmlLabel19.Text = student.email ?? "-";
            guna2HtmlLabel21.Text = student.Phone ?? "-";
           
            guna2HtmlLabel15.Text = student.FormationsTotal + " DZD";
          
            guna2CirclePictureBox1.BackgroundImage =
                (!string.IsNullOrEmpty(student.PhotoPath) && File.Exists(student.PhotoPath))
                ? Image.FromFile(student.PhotoPath)
                : Properties.Resources.man_user_circle_icon;
        }



        private void LoadTeacherInfo(TeacherInfoDto teacher)
        {
            if (teacher == null) return;

            guna2HtmlLabel9.Text = teacher.Uid ?? "-";
            guna2HtmlLabel8.Text = teacher.FullName ?? "-";
            guna2HtmlLabel19.Text = teacher.Email ?? "-";
            guna2HtmlLabel21.Text = teacher.Phone ?? "-";

            
                
              

            // 🔥 Total payé
            guna2HtmlLabel15.Text =
                teacher.Debit > 0
                ? teacher.Debit.ToString("F2") + " DZD"
                : "0.00 DZD";

            
              

            guna2CirclePictureBox1.BackgroundImage =
                !string.IsNullOrEmpty(teacher.PhotoPath) && File.Exists(teacher.PhotoPath)
                ? Image.FromFile(teacher.PhotoPath)
                : Properties.Resources.man_user_circle_icon;
        }




        private void guna2Panel5_Paint(object sender, PaintEventArgs e)
        {

        }


        private void ShowNotification(string message, bool isSuccess = true)
        {
            var notification = new Guna.UI2.WinForms.Guna2Panel
            {
                Size = new Size(300, 50),
                BorderRadius = 10,
                BackColor = isSuccess ? Color.FromArgb(56, 142, 60) : Color.FromArgb(211, 47, 47), 
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(this.Width - 320, 20),
            };

            var label = new Label
            {
                Text = message, 
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            notification.Controls.Add(label);
            this.Controls.Add(notification);
            notification.BringToFront();

          
            var timer = new System.Windows.Forms.Timer { Interval = 3000 }; 
            timer.Tick += (s, e) =>
            {
                this.Controls.Remove(notification); 
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();

        }





        private void webView21_Click(object sender, EventArgs e)
        {

        }

        private void guna2DataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2DataGridView2_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            usefulFunction.guna2DataGridView11_CellPainting(sender, e, 3);
        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {
            usefulFunction.filter(guna2DataGridView2, guna2TextBox2);
        }

        private async void guna2DateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            await LoadAttendanceDataAsync();
        }

        private async void guna2DateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            await LoadAttendanceDataAsync();
        }

        private void guna2HtmlLabel16_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private async Task LoadUserInfoAsync(Core.Models.User user)
        {
            if (user == null)
            {
                ShowNotification("⚠️ Utilisateur introuvable !", false);
                return;
            }

            // Display basic info
            guna2HtmlLabel9.Text = user.uid ?? "-";           // UID
            guna2HtmlLabel8.Text = user.name ?? "-";      // Full name
            guna2HtmlLabel19.Text = user.email ?? "-";        // Email
            guna2HtmlLabel21.Text = user.phone ?? "-";        // Phone

            // Optional: you can show additional info if exists, like role or status
            guna2HtmlLabel10.Text = "role : ";    // Example: Role/Position
            guna2HtmlLabel15.Text = user.role ?? "-";
            // Display photo
            guna2CirclePictureBox1.BackgroundImage =
                !string.IsNullOrEmpty(user.PhotoPath) && File.Exists(user.PhotoPath)
                ? Image.FromFile(user.PhotoPath)
                : Properties.Resources.man_user_circle_icon;
        }


        public class RetardMessage
        {
            public string Type { get; set; }
            public string RetardType { get; set; }
        }
    }
}
