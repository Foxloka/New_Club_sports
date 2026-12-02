using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Club_sports
{
    public partial class aftorization : Form
    {
        public aftorization()
        {
            InitializeComponent();
        }

        private void Vhod_button_Click(object sender, EventArgs e)
        {
            if (Login_box.Text == "Admin" && Password_box.Text == "1234")
            {
                Tarifs_form tarifs_Form = new Tarifs_form();
                tarifs_Form.ShowDialog();
            }
        }
    }
}
