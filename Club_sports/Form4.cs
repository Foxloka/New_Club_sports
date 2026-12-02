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
    public partial class srav_tarifs_from : Form
    {
        public srav_tarifs_from()
        {
            InitializeComponent();
            tarifs_Box1.Items.AddRange(Repozitories.Faforite_users_tarifs.ToArray());
        }

        private void tarifs_Box1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
