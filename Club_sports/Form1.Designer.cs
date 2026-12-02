namespace Club_sports
{
    partial class aftorization
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.Login_box = new System.Windows.Forms.TextBox();
            this.Password_box = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Vhod_button = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(41, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Логин";
            // 
            // Login_box
            // 
            this.Login_box.Location = new System.Drawing.Point(139, 70);
            this.Login_box.Name = "Login_box";
            this.Login_box.Size = new System.Drawing.Size(141, 20);
            this.Login_box.TabIndex = 1;
            // 
            // Password_box
            // 
            this.Password_box.Location = new System.Drawing.Point(139, 109);
            this.Password_box.Name = "Password_box";
            this.Password_box.Size = new System.Drawing.Size(141, 20);
            this.Password_box.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(41, 112);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Пароль";
            // 
            // Vhod_button
            // 
            this.Vhod_button.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Vhod_button.Location = new System.Drawing.Point(44, 156);
            this.Vhod_button.Name = "Vhod_button";
            this.Vhod_button.Size = new System.Drawing.Size(236, 23);
            this.Vhod_button.TabIndex = 4;
            this.Vhod_button.Text = "Войти";
            this.Vhod_button.UseVisualStyleBackColor = false;
            this.Vhod_button.Click += new System.EventHandler(this.Vhod_button_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(71, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(181, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Вход в \"Фитнес Плюс\"";
            // 
            // aftorization
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(325, 216);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.Vhod_button);
            this.Controls.Add(this.Password_box);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Login_box);
            this.Controls.Add(this.label1);
            this.Name = "aftorization";
            this.Text = "Авторизация";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Login_box;
        private System.Windows.Forms.TextBox Password_box;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button Vhod_button;
        private System.Windows.Forms.Label label3;
    }
}

