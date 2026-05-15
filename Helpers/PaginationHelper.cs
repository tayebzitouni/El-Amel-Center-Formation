using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace El_Amel_Center_Formation.Helpers
{
    public class PaginationHelper<T>
    {
        private readonly Guna2DataGridView gridView;
        private readonly FlowLayoutPanel panel;
        private readonly Guna2Button btnPrev;
        private readonly Guna2Button btnNext;
        private readonly int pageSize;

        private List<T> allData;
        private int currentPage = 1;
        private readonly Action<Guna2DataGridView, List<T>> displayAction;

        public PaginationHelper(
            Guna2DataGridView gridView,
            FlowLayoutPanel panel,
            Guna2Button btnPrev,
            Guna2Button btnNext,
            int pageSize,
            Action<Guna2DataGridView, List<T>> displayAction)
        {
            this.gridView = gridView;
            this.panel = panel;
            this.btnPrev = btnPrev;
            this.btnNext = btnNext;
            this.pageSize = pageSize;
            this.displayAction = displayAction;

            btnPrev.Click += (s, e) => PrevPage();
            btnNext.Click += (s, e) => NextPage();
        }

        public void LoadData(List<T> data)
        {
            allData = data;
            currentPage = 1;
            DisplayPage();
        }

        private void DisplayPage()
        {
            gridView.Rows.Clear();
            var pageData = allData.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            displayAction(gridView, pageData);

            btnPrev.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage * pageSize < allData.Count;
            GeneratePageNumbers();
        }

        private void GeneratePageNumbers()
        {
            panel.Controls.Clear();
            int totalPages = (int)Math.Ceiling((double)allData.Count / pageSize);

            for (int i = 1; i <= totalPages; i++)
            {
                var btn = new Guna2Button
                {
                    Text = i.ToString(),
                    Size = new Size(40, 35),
                    BorderRadius = 5,
                    FillColor = (i == currentPage) ? Color.FromArgb(94, 148, 255) : Color.White,
                    ForeColor = (i == currentPage) ? Color.White : Color.Black,
                    Font = new Font("Segoe UI", 10)
                };

                btn.Click += (s, e) =>
                {
                    currentPage = int.Parse(btn.Text);
                    DisplayPage();
                };

                panel.Controls.Add(btn);
            }

            panel.Controls.Add(btnPrev);
            panel.Controls.Add(btnNext);
        }

        private void NextPage()
        {
            if (currentPage * pageSize < allData.Count)
            {
                currentPage++;
                DisplayPage();
            }
        }

        private void PrevPage()
        {
            if (currentPage > 1)
            {
                currentPage--;
                DisplayPage();
            }
        }
    }
}
