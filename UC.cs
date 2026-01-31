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



        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Added Successfully");

            Main parentForm = this.ParentForm as Main; if (parentForm != null)
            {
                parentForm.ShowUserControl(new UCHorror());
                UCHorror ucHorror = new UCHorror();
                this.Controls.Add(ucHorror);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }
    }
}
