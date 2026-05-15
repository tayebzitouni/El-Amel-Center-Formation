using Application.Dtos;
using Core.Models;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace El_Amel_Center_Formation.Helpers
{
    public class paymentHelper
    {
    public static void chooseFiles(List<PaymentDocumentDto> paymentDocuments, Guna2Panel guna2panel1)
        {

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Select a file";
                ofd.Filter = "All files (*.*)|*.*";
                ofd.Multiselect = false; // only one file

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = ofd.FileName;
                    string fileName = Path.GetFileName(filePath);

                    // Create DTO
                    var docDto = new PaymentDocumentDto
                    {
                        FileName = fileName,
                        FilePath = filePath
                    };

                    paymentDocuments.Add(docDto);

                    AddDocumentToPanel(docDto,paymentDocuments, guna2panel1);
                }
            }
        }

        private static void AddDocumentToPanel(PaymentDocumentDto doc, List<PaymentDocumentDto> paymentDocuments
            ,Guna2Panel guna2panel1)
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
            btnDelete.Size = new Size(30, 30);
            btnDelete.Location = new Point(300, 5);
            btnDelete.Click += (s, e) =>
            {
                if (doc.Id != 0)
                    doc.MarkedForDelete = true;

                paymentDocuments.Remove(doc);
                guna2panel1.Controls.Remove(itemPanel);
            };

            itemPanel.Controls.Add(lbl);
            itemPanel.Controls.Add(btnDelete);

            guna2panel1.Controls.Add(itemPanel);
            itemPanel.BringToFront();
        }


    }
}
