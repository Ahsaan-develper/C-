using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LOGIN_PAGE_WINDOW_FORM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            if (txtName.Text == "")
            {
                label1.Text = "*****";
            }
            else
            {
                label1.Text = txtName.Text;
            }
            label2.Text = txtPassword.Text;
            if (cricket.Checked == true)
            {
                label3.Text = cricket.Text;
            }else if (football.Checked == true)
            {
                label3.Text = football.Text;
            }
            else
            {
                label3.Text = hockey.Text;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You exit the system");
            this.Close();       
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Welcome to our page");
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            HomePagecs home = new HomePagecs();
            home.Show();
            this.Hide();
        }
    }
}
