using Application.Dtos;
using Application.Interface;
using Application.Services;
using Core.Models;
using El_Amel_Center_Formation.Helpers;
using El_Amel_Center_Formation.Properties;
using Guna.UI2.WinForms;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace El_Amel_Center_Formation.Forms
{
    public partial class TeacherPayment : Form
    {
        private ITeacherPaymentService _TeacherPaymentservice;
        private ITeacherService _TeacherService;
        private List<PaymentDocumentDto> paymentDocuments = new List<PaymentDocumentDto>();

        public TeacherPayment(ITeacherPaymentService teacherPaymentService, ITeacherService teacherService)
        {
            InitializeComponent();
            _TeacherPaymentservice = teacherPaymentService;
            _TeacherService = teacherService;
            Helpers.FormHelper.SetupPopup(this);
        }

        private void TeacherPayment_Load(object sender, EventArgs e)
        {
            Helpers.FormLoader.LoadTeachersAsync(_TeacherService, guna2ComboBox1);
            guna2DateTimePicker1.DropDown += guna2DateTimePicker1_DropDown;
            guna2DateTimePicker1.CloseUp += guna2DateTimePicker1_CloseUp;
        }

        private void guna2DateTimePicker1_DropDown(object sender, EventArgs e)
        {
            this.TopMost = false;
        }

        private void guna2DateTimePicker1_CloseUp(object sender, EventArgs e)
        {
            this.TopMost = true;
        }

        private async void guna2Button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (!(guna2ComboBox1.SelectedValue is int teacherId))
                {
                    MessageBox.Show("⚠️ Veuillez sélectionner l’enseignant d’abord.", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dto = new TeacherPaymentCreateDto
                {
                    TeacherId = teacherId,
                    Amount = (int)Math.Round(guna2NumericUpDown1.Value),
                    Date = guna2DateTimePicker1.Value,
                    Method = guna2ComboBox3.SelectedItem?.ToString(),
                    note = guna2TextBox3.Text,
                    Documents = paymentDocuments.Select(d => new PaymentDocumentDto
                    {
                        FileName = d.FileName,
                        FilePath = d.FilePath
                    }).ToList()
                };

                var createdPayment = await _TeacherPaymentservice.AddAndReturnPaymentAsync(dto);

                if (createdPayment == null)
                {
                    MessageBox.Show("❌ Impossible de récupérer le paiement créé.", "Erreur",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("✅ Le paiement de l’enseignant a été ajouté avec succès.",
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                string teacherName = createdPayment.TeacherName;
                string receiptPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    $"Reçu_Enseignant_{teacherName}_{DateTime.Now:yyyyMMddHHmmss}.pdf"
                );

                // 1️⃣ Générer le PDF
                GenerateTeacherPaymentReceiptPdf(createdPayment, receiptPath, teacherName);

                // 2️⃣ Enregistrer automatiquement dans Documents
                await _TeacherPaymentservice.AddDocumentToTeacherPaymentAsync(
                    createdPayment.Id,
                    new PaymentDocumentDto
                    {
                        FileName = Path.GetFileName(receiptPath),
                        FilePath = receiptPath
                    }
                );

                // 3️⃣ Ouvrir le PDF
                try
                {
                    var psi = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = receiptPath,
                        UseShellExecute = true
                    };
                    System.Diagnostics.Process.Start(psi);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Impossible d'ouvrir le PDF : {ex.Message}",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'opération : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateTeacherPaymentReceiptPdf(TeacherPaymentGetDto payment, string outputPath, string teacherName)
        {
            try
            {
                QuestPDF.Settings.License = LicenseType.Community;

              
                byte[] logoBytes = null;
                using (var ms = new MemoryStream())
                {
                   
                    Resources._1000062973_removebg_preview.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    logoBytes = ms.ToArray();
                }

                Document.Create(doc =>
                {
                    doc.Page(page =>
                    {
                        page.Size(PageSizes.A6);
                        page.Margin(10);
                        page.Background(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(10).FontColor(Colors.Black));

                        page.Content().Column(column =>
                        {
                            
                            column.Item().Row(row =>
                            {
                                if (logoBytes != null)
                                {
                                    row.ConstantItem(50)
                                       .Height(50)
                                       .Image(logoBytes, ImageScaling.FitHeight);
                                }

                                row.RelativeItem()
                                   .Text("Teacher Payment Receipt")
                                   .FontSize(16)
                                   .Bold()
                                   .FontColor(Colors.Blue.Medium)
                                   .AlignCenter();
                            });

                            column.Item().PaddingVertical(5)
                                  .LineHorizontal(1)
                                  .LineColor(Colors.Grey.Lighten2);

                            // INFO PAIEMENT
                            column.Item().Column(info =>
                            {
                                void AddInfoRow(string label, string value)
                                {
                                    info.Item().Row(row =>
                                    {
                                        row.RelativeItem().Text(label).SemiBold();
                                        row.RelativeItem().Text(value);
                                    });
                                }

                                AddInfoRow("Nom enseignant :", teacherName);
                                AddInfoRow("ID enseignant :", payment.TeacherId.ToString());
                                AddInfoRow("Montant payé :", $"{payment.Amount:N2} DA");

                                AddInfoRow("Mode de paiement :", payment.Method ?? "-");
                                AddInfoRow("Date :", payment.Date.ToString("dd/MM/yyyy"));
                                AddInfoRow("Référence :", payment.Reference?.ToString() ?? "-");

                                if (!string.IsNullOrWhiteSpace(payment.note))
                                    AddInfoRow("Remarque :", payment.note);
                            });

                            // FOOTER
                            column.Item().PaddingTop(10).AlignCenter()
                                  .Text("Disney Kids Creche")
                                  .FontSize(8)
                                  .FontColor(Colors.Grey.Darken1);
                        });
                    });
                })
                .GeneratePdf(outputPath);

                // ✅ Ouvrir automatiquement le PDF
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = outputPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur génération reçu : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            paymentHelper.chooseFiles(paymentDocuments, guna2Panel1);
        }

        //private async Task<decimal> CalculatePayment(string typePayment, int formationId)
        //{
        //    try
        //    {

        //        var paymentInfo = await _paymentInfoService.GetByIdAsync(1);
        //        if (paymentInfo == null)
        //            return 0;


        //        var formation = await _formationService.GetByIdAsync(formationId);
        //        if (formation == null)
        //            return 0;

        //        decimal unitairePrice = 0;


        //        switch (formation.TypeClasse)
        //        {
        //            case "Classe primaire":
        //                unitairePrice = paymentInfo.PrixPrimaire;
        //                break;


        //            case "Classe préparatoire":
        //                unitairePrice = paymentInfo.PrixPreparatoire;
        //                break;


        //            case "Classe éducative":
        //                unitairePrice = paymentInfo.PrixEducative;
        //                break;

        //            default:
        //                return 0;
        //        }

        //        decimal finalAmount = typePayment switch
        //        {
        //            "Jour" => unitairePrice / 30,
        //            "demi Jour" => unitairePrice / 60,
        //            "Semain" => unitairePrice / 4,
        //            "Mois " => unitairePrice,
        //            _ => 0
        //        };

        //        return finalAmount;
        //    }
        //    catch
        //    {
        //        return 0;
        //    }
        //}

        private async Task<decimal> TeacherCalcautePayment(string typePayment, int teacherId)
        {
            try
            {
                var teacher = await _TeacherService.GetByIdAsync(teacherId);
                if (teacher == null)
                    return 0;

                decimal finalAmount = typePayment switch
                {
                    "Jour" => teacher.MonthlySalary / 30m,
                    "demi Jour" => teacher.MonthlySalary / 60m,
                    "Semain" => teacher.MonthlySalary / 4m,
                    "Mois" => teacher.MonthlySalary,
                    _ => 0
                };

                return finalAmount;
            }
            catch (Exception ex)
            {
                // Ici tu peux logger l'erreur si besoin
                return 0;
            }
        }



        private async void guna2ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (guna2ComboBox1.SelectedValue is int enseignantid)

            guna2NumericUpDown1.Value =       await TeacherCalcautePayment(guna2ComboBox2.SelectedItem.ToString(), enseignantid);
        }
    }
}
