using Application.Dtos;
using Application.Interface;
using Application.Services;
using Core.Models;
using El_Amel_Center_Formation.Helpers;
using El_Amel_Center_Formation.Properties;
using Guna.UI2.WinForms;
using Infrastructure.Migrations;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static iText.StyledXmlParser.Jsoup.Select.Evaluator;

namespace El_Amel_Center_Formation.Forms
{
    public partial class AddSutdentPaiment : Form
    {



        public AddSutdentPaiment(IStudentPaymentService studentPaymentService, IStudentService studentService, 
            IFormationService formationservice, IPaymentInfoService paymentInfoService)
        {
            InitializeComponent();

            _studentPaymentService = studentPaymentService;
            _studentService = studentService;
            _formationService = formationservice;
            _paymentInfoService = paymentInfoService;
            

            Helpers.FormHelper.SetupPopup(this);
        }
        private IStudentPaymentService _studentPaymentService;
        private IPaymentInfoService _paymentInfoService;
        private IStudentService _studentService;
        private IFormationService _formationService;

        private List<PaymentDocumentDto> paymentDocuments = new List<PaymentDocumentDto>();

        private async void AddSutdentPaiment_Load(object sender, EventArgs e)
        {
            FormHelper.SetupPopup(this);
            await Helpers.FormLoader.LoadStudentsAsync(_studentService, guna2ComboBox1);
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

        private async Task<decimal> CalculatePayment(string typePayment)
        {
            try
            {
                
                var paymentInfo = await _paymentInfoService.GetByIdAsync(1);
                if (paymentInfo == null)
                    return 0;

               
           

                decimal unitairePrice = 18000;

                
             
                decimal finalAmount = typePayment switch
                {
                    "Jour" => unitairePrice / 30,
                    "demi Jour" => unitairePrice / 60,
                    "Semain" => unitairePrice / 4 ,
                    "Mois " => unitairePrice,
                    _ => 0  
                };

                return finalAmount;
            }
            catch
            {
                return 0;
            }
        }



        private async void guna2Button3_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (!(guna2ComboBox1.SelectedValue is int studentId))
            //    {
            //        MessageBox.Show("⚠️ Veuillez sélectionner l'étudiant d'abord", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        return;
            //    }


            //    // Use current date/time as start
            //    DateTime start = DateTime.Now;

            //    switch (dto.PeriodType)
            //    {
            //        case "Day":
            //            payment.ExpirationDate = start.Date.AddDays(1); // Until the end of today
            //            break;

            //        case "HalfDay":
            //            if (start.Hour < 12)
            //                payment.ExpirationDate = start.Date.AddHours(12); // Morning half
            //            else
            //                payment.ExpirationDate = start.Date.AddDays(1); // Afternoon half till midnight
            //            break;

            //        case "Month":
            //            payment.ExpirationDate = start.AddMonths(1); // One month from today
            //            break;

            //        default:
            //            throw new ArgumentException("Invalid period type");
            //    }



            //    var dto = new StudentPaymentCreateDto
            //    {
            //        StudentId = studentId,
            //        PeriodType= guna2ComboBox4.SelectedItem?.ToString(),
            //        Amount = (int)Math.Round(guna2NumericUpDown1.Value),
            //        Method = guna2ComboBox3.SelectedItem?.ToString(),
            //        notes = guna2TextBox3.Text,
            //        Documents = paymentDocuments
            //            .Select(d => new PaymentDocumentDto { FileName = d.FileName, FilePath = d.FilePath })
            //            .ToList()
            //    };

            //    // 🔥 1) Ajouter le paiement + récupérer l'objet créé
            //    var createdPayment = await _studentPaymentService.AddAndReturnPaymentAsync(dto);

            //    if (createdPayment == null)
            //    {
            //        MessageBox.Show("Impossible de récupérer le paiement créé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        return;
            //    }

            //    MessageBox.Show("✅ Le paiement a été ajouté avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //    // 🔥 2) Génération du reçu PDF
            //    string studentName = createdPayment.sutdentname;
            //    string receiptPath = Path.Combine(
            //        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            //        $"Reçu_{studentName}_{DateTime.Now:yyyyMMddHHmmss}.pdf"
            //    );

            //    GeneratePaymentReceiptPdf(createdPayment, receiptPath, studentName);

            //    // 🔥 3) Ajouter le reçu dans le payment (comme document)
            //    var receiptDoc = new PaymentDocumentDto
            //    {
            //        FileName = $"Reçu_{studentName}.pdf",
            //        FilePath = receiptPath
            //    };

            //    await _studentPaymentService.AddDocumentToPaymentAsync(createdPayment.Id, receiptDoc);

            //    // 🔥 4) Ouvrir le reçu
            //    try
            //    {
            //        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            //        {
            //            FileName = receiptPath,
            //            UseShellExecute = true
            //        });
            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show($"Impossible d'ouvrir le PDF : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"Erreur lors de l'opération : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}

            try
            {
                if (!(guna2ComboBox1.SelectedValue is int studentId))
                {
                    MessageBox.Show("⚠️ Veuillez sélectionner l'étudiant d'abord", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 🔹 Determine PeriodType
                string periodType = guna2ComboBox4.SelectedItem?.ToString();
                if (string.IsNullOrEmpty(periodType))
                {
                    MessageBox.Show("⚠️ Veuillez sélectionner la période de paiement", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 🔹 Calculate ExpirationDate based on period
                DateTime start = guna2DateTimePicker1.Value;
                DateTime expirationDate;

                //"Jour" => unitairePrice / 30,
                //    "demi Jour" => unitairePrice / 60,
                //    "Semain" => unitairePrice / 4 ,
                //    "Mois " => unitairePrice,

                switch (periodType)
                {
                    case "Jour":
                        expirationDate = start.Date.AddDays(1); // Until end of today
                        break;

                    case "demi Jour":
                        expirationDate = start.Hour < 12 ? start.Date.AddHours(12) : start.Date.AddDays(1);
                        break;

                    case "Mois":
                        expirationDate = start.AddMonths(1);
                        break;

                    case "Semain":
                        expirationDate = start.AddDays(7);
                        break;


                    default:
                        MessageBox.Show("Type de période invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                }

                var dto = new StudentPaymentCreateDto
                {
                    StudentId = studentId,
                    Date = guna2DateTimePicker1.Value,
                    PeriodType = periodType,
                    ExpirationDate = expirationDate, 
                    Amount = (int)Math.Round(guna2NumericUpDown1.Value),
                    Method = guna2ComboBox3.SelectedItem?.ToString(),
                    notes = guna2TextBox3.Text,
                    Documents = paymentDocuments
                        .Select(d => new PaymentDocumentDto { FileName = d.FileName, FilePath = d.FilePath })
                        .ToList()
                };

                // 🔹 Add payment and get created object
                var createdPayment = await _studentPaymentService.AddAndReturnPaymentAsync(dto);
                if (createdPayment == null)
                {
                    MessageBox.Show("Impossible de récupérer le paiement créé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("✅ Le paiement a été ajouté avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                string studentName = createdPayment.sutdentname;
                string receiptPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    $"Reçu_{studentName}_{DateTime.Now:yyyyMMddHHmmss}.pdf"
                );

                GeneratePaymentReceiptPdf(createdPayment, receiptPath, studentName);

                // 🔹 Add receipt as document
                var receiptDoc = new PaymentDocumentDto
                {
                    FileName = $"Reçu_{studentName}.pdf",
                    FilePath = receiptPath
                };
                await _studentPaymentService.AddDocumentToPaymentAsync(createdPayment.Id, receiptDoc);

                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = receiptPath,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Impossible d'ouvrir le PDF : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'opération : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }






        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select a file";
                ofd.Filter = "All files (*.*)|*.*";
                ofd.Multiselect = false; 

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = ofd.FileName;
                    string fileName = Path.GetFileName(filePath);

                    
                    var docDto = new PaymentDocumentDto
                    {
                        FileName = fileName,
                        FilePath = filePath
                    };



                    paymentDocuments.Add(docDto);

                    AddDocumentToPanel(docDto);
                }
            }
        }
        private void AddDocumentToPanel(PaymentDocumentDto doc)
        {
            Guna.UI2.WinForms.Guna2Panel itemPanel = new Guna.UI2.WinForms.Guna2Panel();
            itemPanel.Height = 40;
            itemPanel.Dock = DockStyle.Top;
            itemPanel.Padding = new Padding(5);
            itemPanel.Tag = doc;

            Label lbl = new Label();
            lbl.Text = doc.FileName;
            lbl.AutoSize = true;
            lbl.Location = new Point(5, 10);

            Guna.UI2.WinForms.Guna2Button btnDelete = new Guna.UI2.WinForms.Guna2Button();
            btnDelete.Text = "X";
            btnDelete.Size = new System.Drawing.Size(30, 30);
            btnDelete.Location = new Point(300, 5);
            btnDelete.Click += (s, e) =>
            {
                if (doc.Id != 0)
                    doc.MarkedForDelete = true;

                paymentDocuments.Remove(doc);
                guna2Panel1.Controls.Remove(itemPanel);
            };

            itemPanel.Controls.Add(lbl);
            itemPanel.Controls.Add(btnDelete);

            guna2Panel1.Controls.Add(itemPanel);
            itemPanel.BringToFront();
        }

        private async void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
        private void GeneratePaymentReceiptPdf(StudentPaymentGetDto payment, string outputPath, string studentName)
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
                                   .Text("Paiment Receipt")
                                   .FontSize(16)
                                   .Bold()
                                   .FontColor(Colors.Blue.Medium)
                                   .AlignCenter();
                            });

                            column.Item().PaddingVertical(5)
                                  .LineHorizontal(1)
                                  .LineColor(Colors.Grey.Lighten2);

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

                                AddInfoRow("Nom étudiant :", studentName);
                                AddInfoRow("ID étudiant :", payment.StudentId.ToString());
                                AddInfoRow("Montant payé :", $"{payment.Amount:N2} DA");
                                AddInfoRow("Mode de paiement :", payment.Method ?? "-");
                                AddInfoRow("Date :", payment.Date.ToString("dd/MM/yyyy"));
                                AddInfoRow("Référence :", payment.Reference?.ToString() ?? "-");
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

     

        private async void guna2ComboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            
                guna2NumericUpDown1.Value = await CalculatePayment(guna2ComboBox4.SelectedItem.ToString());
            
            
        }
    }
}
