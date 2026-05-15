using Application.Dtos;
using Application.Interface;
using Core.Models;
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
    public partial class AddpaymentEvnement : Form
    {
        private List<PaymentDocumentDto> paymentDocuments = new List<PaymentDocumentDto>();
        private IEventPaymentService _PyamentService;
        public AddpaymentEvnement(IEventPaymentService paymentService)
        {
            InitializeComponent();
            _PyamentService = paymentService;
            Helpers.FormHelper.SetupPopup(this);
        }


        //private void guna2DateTimePicker1_DropDown(object sender, EventArgs e)
        //{
        //    this.TopMost = false; // permet d'afficher le calendrier au-dessus
        //}

        //private void guna2DateTimePicker1_CloseUp(object sender, EventArgs e)
        //{
        //    this.TopMost = true; // remet la fenêtre en avant après la fermeture du calendrier
        //}

        private async void guna2Button3_Click(object sender, EventArgs e)
        {
            try
            {





                var dto = new PaymentEventDto
                {

                    Amount = guna2NumericUpDown1.Value,
                    Method = guna2ComboBox3.SelectedItem?.ToString(),
                    Note = guna2TextBox3.Text,
                    Date = guna2DateTimePicker1.Value,
                    Documents = paymentDocuments.Select(d => new PaymentDocumentDto
                    {
                        FileName = d.FileName,
                        FilePath = d.FilePath
                    }).ToList()
                };

                var result = await _PyamentService.CreateEventPaymentAsync(dto);

                if (!result.IsSuccess)
                {
                    MessageBox.Show(result.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(result.Message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'opération : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            paymentHelper.chooseFiles(paymentDocuments, guna2Panel1);
        }

        private void guna2DateTimePicker1_DropDown(object sender, EventArgs e)
        {
            this.TopMost = false;
        }

        private void guna2DateTimePicker1_CloseUp(object sender, EventArgs e)
        {
            this.TopMost = true;
        }

        private void AddpaymentEvnement_Load(object sender, EventArgs e)
        {
            guna2DateTimePicker1.DropDown += guna2DateTimePicker1_DropDown;
            guna2DateTimePicker1.CloseUp += guna2DateTimePicker1_CloseUp;
        }
    }
}
