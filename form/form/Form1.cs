using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace form
{
    public partial class Form1 : Form
    {
        private int state=0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Click(object sender, EventArgs e)
        {
            if (state == 0)
            {
       
                btn.BackColor = Color.Red;
                btn.Text = "Off";
                state = 1;
            }
            else
            {
                
                btn.BackColor = Color.Green;
                btn.Text = "On";
                state = 0;
            }
            

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtAdd.Text != null)
            {
                drop.Items.Add(txtAdd.Text);
                txtAdd.Text = "";
            }
            
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            cmbADD.Items.Add(cmbHave.SelectedItem);
            cmbHave.Items.Remove(cmbHave.SelectedItem);
        }
    }
}
