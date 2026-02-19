using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SINLGE_PAGE_APP
{
    public partial class Form1 : Form
    {
        Controls.UserControlNavBar1 nav1 = new Controls.UserControlNavBar1();
        Controls.UserControlNavBar2 nav2 = new Controls.UserControlNavBar2();
        Controls.UserControlNavBar3 nav3 = new Controls.UserControlNavBar3();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            nav1.Dock = DockStyle.Fill;
            panelMain.Controls.Add(nav1);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            nav2.Dock = DockStyle.Fill;
            panelMain.Controls.Add(nav2);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            nav3.Dock = DockStyle.Fill;
            panelMain.Controls.Add(nav3);
        }
    }
}
