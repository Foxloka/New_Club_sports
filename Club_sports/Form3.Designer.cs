namespace Club_sports
{
    partial class kalkul_tarifs_form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.checkBox_group = new System.Windows.Forms.CheckBox();
            this.checkBox_pool = new System.Windows.Forms.CheckBox();
            this.checkBox_Sauna = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.comboBox_tarifs = new System.Windows.Forms.ComboBox();
            this.comboBox_srok = new System.Windows.Forms.ComboBox();
            this.button_baek = new System.Windows.Forms.Button();
            this.button_dop_sravn = new System.Windows.Forms.Button();
            this.button_conect = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(147, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "КАЛЬКУЛЯТОР ТАРИФОВ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Выберите тариф";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(25, 97);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(178, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Базовая стоисость за месяц руб.";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(25, 119);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(145, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Количество посещений шт.";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(25, 173);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(131, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Дополнительные услуги";
            // 
            // checkBox_group
            // 
            this.checkBox_group.AutoSize = true;
            this.checkBox_group.Location = new System.Drawing.Point(28, 200);
            this.checkBox_group.Name = "checkBox_group";
            this.checkBox_group.Size = new System.Drawing.Size(145, 17);
            this.checkBox_group.TabIndex = 5;
            this.checkBox_group.Text = "Гупповые занятия руб. ";
            this.checkBox_group.UseVisualStyleBackColor = true;
            this.checkBox_group.CheckedChanged += new System.EventHandler(this.checkBox_group_CheckedChanged);
            // 
            // checkBox_pool
            // 
            this.checkBox_pool.AutoSize = true;
            this.checkBox_pool.Location = new System.Drawing.Point(28, 223);
            this.checkBox_pool.Name = "checkBox_pool";
            this.checkBox_pool.Size = new System.Drawing.Size(95, 17);
            this.checkBox_pool.TabIndex = 6;
            this.checkBox_pool.Text = "Бассейн руб. ";
            this.checkBox_pool.UseVisualStyleBackColor = true;
            this.checkBox_pool.CheckedChanged += new System.EventHandler(this.checkBox_group_CheckedChanged);
            // 
            // checkBox_Sauna
            // 
            this.checkBox_Sauna.AutoSize = true;
            this.checkBox_Sauna.Location = new System.Drawing.Point(28, 246);
            this.checkBox_Sauna.Name = "checkBox_Sauna";
            this.checkBox_Sauna.Size = new System.Drawing.Size(82, 17);
            this.checkBox_Sauna.TabIndex = 7;
            this.checkBox_Sauna.Text = "Сауна руб. ";
            this.checkBox_Sauna.UseVisualStyleBackColor = true;
            this.checkBox_Sauna.CheckedChanged += new System.EventHandler(this.checkBox_group_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(25, 289);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(157, 13);
            this.label6.TabIndex = 8;
            this.label6.Text = "Укажите продолжительность";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(25, 328);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(135, 13);
            this.label7.TabIndex = 9;
            this.label7.Text = "Итоговая стоимость руб.";
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.Info;
            this.textBox1.Enabled = false;
            this.textBox1.Location = new System.Drawing.Point(224, 94);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 10;
            // 
            // textBox2
            // 
            this.textBox2.BackColor = System.Drawing.SystemColors.Info;
            this.textBox2.Enabled = false;
            this.textBox2.Location = new System.Drawing.Point(224, 116);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 11;
            // 
            // textBox3
            // 
            this.textBox3.BackColor = System.Drawing.SystemColors.Info;
            this.textBox3.Enabled = false;
            this.textBox3.Location = new System.Drawing.Point(224, 198);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 20);
            this.textBox3.TabIndex = 12;
            // 
            // textBox4
            // 
            this.textBox4.BackColor = System.Drawing.SystemColors.Info;
            this.textBox4.Enabled = false;
            this.textBox4.Location = new System.Drawing.Point(224, 221);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(100, 20);
            this.textBox4.TabIndex = 13;
            // 
            // textBox5
            // 
            this.textBox5.BackColor = System.Drawing.SystemColors.Info;
            this.textBox5.Enabled = false;
            this.textBox5.Location = new System.Drawing.Point(224, 244);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(100, 20);
            this.textBox5.TabIndex = 14;
            // 
            // textBox6
            // 
            this.textBox6.BackColor = System.Drawing.SystemColors.Info;
            this.textBox6.Enabled = false;
            this.textBox6.Location = new System.Drawing.Point(224, 325);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(100, 20);
            this.textBox6.TabIndex = 15;
            // 
            // comboBox_tarifs
            // 
            this.comboBox_tarifs.FormattingEnabled = true;
            this.comboBox_tarifs.Items.AddRange(new object[] {
            "Базовый",
            "Стандартный",
            "Премиум"});
            this.comboBox_tarifs.Location = new System.Drawing.Point(224, 60);
            this.comboBox_tarifs.Name = "comboBox_tarifs";
            this.comboBox_tarifs.Size = new System.Drawing.Size(100, 21);
            this.comboBox_tarifs.TabIndex = 16;
            this.comboBox_tarifs.SelectedIndexChanged += new System.EventHandler(this.Selection_tarif);
            // 
            // comboBox_srok
            // 
            this.comboBox_srok.FormattingEnabled = true;
            this.comboBox_srok.Items.AddRange(new object[] {
            "1 месяц",
            "3 месяца",
            "6 месяцов",
            "1 год"});
            this.comboBox_srok.Location = new System.Drawing.Point(224, 286);
            this.comboBox_srok.Name = "comboBox_srok";
            this.comboBox_srok.Size = new System.Drawing.Size(100, 21);
            this.comboBox_srok.TabIndex = 17;
            this.comboBox_srok.Text = "1 месяц";
            this.comboBox_srok.SelectionChangeCommitted += new System.EventHandler(this.Lenght_tarifs);
            // 
            // button_baek
            // 
            this.button_baek.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button_baek.Location = new System.Drawing.Point(303, 20);
            this.button_baek.Name = "button_baek";
            this.button_baek.Size = new System.Drawing.Size(75, 23);
            this.button_baek.TabIndex = 18;
            this.button_baek.Text = "Назад";
            this.button_baek.UseVisualStyleBackColor = false;
            this.button_baek.Click += new System.EventHandler(this.button_baek_Click);
            // 
            // button_dop_sravn
            // 
            this.button_dop_sravn.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button_dop_sravn.Location = new System.Drawing.Point(28, 364);
            this.button_dop_sravn.Name = "button_dop_sravn";
            this.button_dop_sravn.Size = new System.Drawing.Size(154, 23);
            this.button_dop_sravn.TabIndex = 19;
            this.button_dop_sravn.Text = "Добавить в сравнение";
            this.button_dop_sravn.UseVisualStyleBackColor = false;
            this.button_dop_sravn.Click += new System.EventHandler(this.button_dop_sravn_Click);
            // 
            // button_conect
            // 
            this.button_conect.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button_conect.Location = new System.Drawing.Point(224, 364);
            this.button_conect.Name = "button_conect";
            this.button_conect.Size = new System.Drawing.Size(154, 23);
            this.button_conect.TabIndex = 20;
            this.button_conect.Text = "Подключить/Сравнить";
            this.button_conect.UseVisualStyleBackColor = false;
            this.button_conect.Click += new System.EventHandler(this.button_conect_Click);
            // 
            // kalkul_tarifs_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(401, 399);
            this.Controls.Add(this.button_conect);
            this.Controls.Add(this.button_dop_sravn);
            this.Controls.Add(this.button_baek);
            this.Controls.Add(this.comboBox_srok);
            this.Controls.Add(this.comboBox_tarifs);
            this.Controls.Add(this.textBox6);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.checkBox_Sauna);
            this.Controls.Add(this.checkBox_pool);
            this.Controls.Add(this.checkBox_group);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "kalkul_tarifs_form";
            this.Text = "КАЛЬКУЛЯТОР ТАРИФОВ";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox checkBox_group;
        private System.Windows.Forms.CheckBox checkBox_pool;
        private System.Windows.Forms.CheckBox checkBox_Sauna;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.ComboBox comboBox_tarifs;
        private System.Windows.Forms.ComboBox comboBox_srok;
        private System.Windows.Forms.Button button_baek;
        private System.Windows.Forms.Button button_dop_sravn;
        private System.Windows.Forms.Button button_conect;
    }
}