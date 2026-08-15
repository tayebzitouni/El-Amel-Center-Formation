using Guna.UI2.WinForms;
using Microsoft.EntityFrameworkCore.Diagnostics;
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
    public partial class Time_Table : Form
    {





        public Time_Table()
        {
            InitializeComponent();

        }



        private async void Time_Table_Load(object sender, EventArgs e)
        {
            await Helpers.WebView2Initializer.EnsureInitializedAsync(webView21);
            string htmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Helpers", "calendar.html");
            webView21.Source = new Uri(htmlPath);
        }

        private void webView21_Click(object sender, EventArgs e)
        {

        }
    }

}






