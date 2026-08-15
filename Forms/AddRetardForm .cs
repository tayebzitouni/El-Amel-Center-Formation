using El_Amel_Center_Formation.Helpers;
using Microsoft.Web.WebView2.WinForms;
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
    public partial class AddRetardForm : Form
    {
        public string RetardType { get; private set; } = null;

        public AddRetardForm()
        {
            InitializeComponent();
            InitializeWebView();
        }

        private async void InitializeWebView()
        {
            var webView = new WebView2
            {
                Dock = DockStyle.Fill
            };
            this.Controls.Add(webView);

            await WebView2Initializer.EnsureInitializedAsync(webView);

            string htmlPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Helpers", "RetardModal.html");
            string uri = $"file:///{htmlPath.Replace("\\", "/")}";
            webView.CoreWebView2.Navigate(uri);

            webView.WebMessageReceived += WebView_WebMessageReceived;
        } 
        private void AddRetardForm_Load(object sender, EventArgs e)
        {
            FormHelper.SetupPopup(this);
        }

        private void WebView_WebMessageReceived(object sender, Microsoft.Web.WebView2.Core.CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                var json = e.WebMessageAsJson; 

                var options = new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var data = System.Text.Json.JsonSerializer.Deserialize<RetardMessage>(json, options);

                if (data != null && data.Type == "ADD_RETARD")
                {
                    RetardType = data.RetardType;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur: {ex.Message}", "Erreur WebView", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public class RetardMessage
        {
            public string Type { get; set; }
            public string RetardType { get; set; }
        }
    }
}
