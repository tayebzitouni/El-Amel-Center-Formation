using Application.Dtos;
using Application.Interface;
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
    public partial class documentdeFormation : UserControl
    {
        private ICourService _courService;
        private CourGetDto _course;
        public event EventHandler? DocumentDeleted;

        public documentdeFormation(CourGetDto cour, ICourService courService)
        {
            InitializeComponent();
            guna2HtmlLabel1.Text = cour.Name;
            guna2HtmlLabel2.Text = cour.Description;
            guna2HtmlLabel3.Text = cour.UploadedAt.ToString();
            _courService = courService;
            _course = cour;

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void guna2PictureBox3_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("هل أنت متأكد أنك تريد حذف هذه الوثيقة؟",
                                                          "تأكيد الحذف",
                                                          MessageBoxButtons.YesNo,
                                                          MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    await _courService.DeleteAsync(_course.Id);
                    DocumentDeleted?.Invoke(this, EventArgs.Empty);
                    MessageBox.Show("🗑️ تم حذف الوثيقة بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"حدث خطأ أثناء الحذف:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void guna2Button12_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_course.FileUrl))
                {
                    MessageBox.Show("لا يوجد ملف مرتبط بهذه الوثيقة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string path = _course.FileUrl;

                if (System.IO.File.Exists(path))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path)
                    {
                        UseShellExecute = true
                    });
                }
                else if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path)
                    {
                        UseShellExecute = true
                    });
                }
                else
                {
                    MessageBox.Show("الملف غير موجود في المسار المحدد.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء فتح الملف:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
