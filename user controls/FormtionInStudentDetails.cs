using Core.Models;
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
    public partial class FormtionInStudentDetails : UserControl
    {
        private readonly FormationInscription _formation;
        private readonly Core.Models.Formation _formation2;
        private readonly bool IsStudent;
        public FormtionInStudentDetails(FormationInscription formation)
        {
            InitializeComponent();
            _formation = formation;
            IsStudent = true;
            LoadStudent();
        }

        public FormtionInStudentDetails(Core.Models.Formation formation)
        {
            InitializeComponent();
            _formation2 = formation;
            IsStudent = false;
            LoadTeacher();
        }


        public void LoadStudent()
        {
            guna2HtmlLabel35.Text = _formation.Formation.Name;
            guna2HtmlLabel34.Text = _formation.InscriptionDate.ToString("yyyy-MM-dd");
            guna2HtmlLabel1.Text = _formation.Formation.Price.ToString()+ " DZD ";

        }

        public void LoadTeacher()
        {
            guna2HtmlLabel35.Text = _formation2.Name;
            guna2HtmlLabel34.Text = _formation2.CratedDate.ToString("yyyy-MM-dd");
            guna2HtmlLabel1.Text = _formation2.Price.ToString() + " DZD ";
        }

        public FormtionInStudentDetails()
        {
            InitializeComponent();
        }




        private void guna2Panel5_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
