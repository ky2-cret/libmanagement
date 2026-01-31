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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Main main = new Main();
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            main.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            main.Show();
            this.Hide();
        }
    }
}
