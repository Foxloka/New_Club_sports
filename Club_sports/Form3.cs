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
    public partial class kalkul_tarifs_form : Form
    {
        public kalkul_tarifs_form()
        {
            InitializeComponent();
        }

        private void button_baek_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button_conect_Click(object sender, EventArgs e)
        {
            srav_tarifs_from srav_Tarifs_From = new srav_tarifs_from();
            srav_Tarifs_From.ShowDialog();
        }

        private void Selection_tarif(object sender, EventArgs e)
        {
            switch (comboBox_tarifs.SelectedItem.ToString())
            {
                case "Базовый":
                    textBox1.Text = Repozitories.tarifs[0].Price_month.ToString();
                    textBox2.Text = Repozitories.tarifs[0].Count_vissits_month.ToString();
                    textBox3.Text = "";
                    textBox4.Text = "";
                    textBox5.Text = "";
                    textBox6.Text = "";
                    checkBox_group.Checked = false;
                    checkBox_pool.Checked = false;
                    checkBox_Sauna.Checked = false;
                    break;
                case "Стандартный":
                    textBox1.Text = Repozitories.tarifs[1].Price_month.ToString();
                    textBox2.Text = Repozitories.tarifs[1].Count_vissits_month.ToString();
                    textBox3.Text = Repozitories.tarifs[1].Price_group.ToString();
                    textBox4.Text = Repozitories.tarifs[1].Price_pool.ToString();
                    textBox5.Text = Repozitories.tarifs[1].Price_sauna.ToString();
                    textBox6.Text = "";
                    break;
                case "Премиум":
                    textBox1.Text = Repozitories.tarifs[2].Price_month.ToString();
                    textBox2.Text = Repozitories.tarifs[2].Count_vissits_month.ToString();
                    textBox3.Text = Repozitories.tarifs[2].Price_group.ToString();
                    textBox4.Text = Repozitories.tarifs[2].Price_pool.ToString();
                    textBox5.Text = Repozitories.tarifs[2].Price_sauna.ToString();
                    textBox6.Text = "";
                    break;
            }
            refresh_sum();
        }


        private void button_dop_sravn_Click(object sender, EventArgs e)
        {
            var Tarifs = new Tarifs()
            {
                Price_month = Convert.ToInt32(textBox1.Text),
                Count_vissits_month = Convert.ToInt32(textBox2.Text),
                Name = comboBox_tarifs.Text
            };
            if (checkBox_group.Checked)
            {
                Tarifs.Price_group = Convert.ToInt32(textBox3.Text);
            }
            if (checkBox_pool.Checked)
            {
                Tarifs.Price_pool = Convert.ToInt32(textBox4.Text);
            }
            if (checkBox_Sauna.Checked)
            {
                Tarifs.Price_sauna = Convert.ToInt32(textBox5.Text);
            }
            Repozitories.Faforite_users_tarifs.Add(Tarifs);
        }

        private void Lenght_tarifs(object sender, EventArgs e)
        {
            refresh_sum();
        }
        private void refresh_sum()
        {
            double sum = 0;
            sum += checkBox_group.Checked ? Convert.ToInt32(textBox3.Text) : 0;
            sum += checkBox_pool.Checked ? Convert.ToInt32(textBox4.Text) : 0;
            sum += checkBox_Sauna.Checked ? Convert.ToInt32(textBox5.Text) : 0;
            switch (comboBox_srok.SelectedItem.ToString())
            {
                case "1 месяц":
                    sum += Convert.ToInt32(textBox1.Text);
                    break;
                case "3 месяца":
                    sum += Convert.ToInt32(textBox1.Text) * 3;
                    break;
                case "6 месяцов":
                    sum += Convert.ToInt32(textBox1.Text) * 6;
                    break;
                case "1 год":
                    sum += Convert.ToInt32(textBox1.Text) * 12;
                    sum *= 0.9;
                    break;
            }
            textBox6.Text = sum.ToString();
        }

        private void checkBox_group_CheckedChanged(object sender, EventArgs e)
        {
            refresh_sum();
        }
    }
}
