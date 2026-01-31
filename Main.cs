using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace libmanagement
{
    public partial class Main : Form
    {


        public Main()
        {
            InitializeComponent();
        }
         public void main_Load(object sender, EventArgs e)
        {
            pictureBox2.Visible = true;
        }

        public void ShowUserControl(UserControl uc)
        {
            panel3.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel3.Controls.Add(uc);
        }


        private void button3_Click(object sender, EventArgs e)
        {
           
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
            UC uc = new UC();
            panel3.Controls.Add(uc);
            pictureBox2.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
           
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
           pictureBox2.Visible = false;
            UC uc = new UC();   
            panel3.Controls.Add(uc);

           pictureBox2.BringToFront();
        }

        public void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
