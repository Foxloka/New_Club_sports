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
    public partial class Tarifs_form : Form
    {
        public Tarifs_form()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Ras_price_button_Click(object sender, EventArgs e)
        {
            kalkul_tarifs_form kalkul_Tarifs_form = new kalkul_tarifs_form();
            kalkul_Tarifs_form.ShowDialog();
        }
    }
}
