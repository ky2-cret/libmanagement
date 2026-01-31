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
    public partial class UC : UserControl
    {
        public UC()
        {
            InitializeComponent();
        }
        public event EventHandler Cancelled;
        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Added Successfully");
            Cancelled?.Invoke(this, EventArgs.Empty);
            return;

        }
    }
}
