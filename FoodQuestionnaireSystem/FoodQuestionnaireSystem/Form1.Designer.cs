namespace FoodQuestionnaireSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabLogin;
        private System.Windows.Forms.TabPage tabUser;
        private System.Windows.Forms.TabPage tabAdmin;

        // Элементы формы входа
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelSeparator; // Переименовали label4

        // Элементы пользовательской вкладки
        private System.Windows.Forms.ListBox lstActiveQuestionnaires;
        private System.Windows.Forms.Button btnStartQuestionnaire;
        private System.Windows.Forms.Label label4; // Оставили для пользовательской вкладки

        // Элементы админской вкладки
        private System.Windows.Forms.Button btnCreateQuestionnaire;
        private System.Windows.Forms.DataGridView dgvQuestionnaires;
        private System.Windows.Forms.Button btnViewResults;
        private System.Windows.Forms.Button btnManageQuestions;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabLogin = new System.Windows.Forms.TabPage();
            this.labelSeparator = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabUser = new System.Windows.Forms.TabPage();
            this.label4 = new System.Windows.Forms.Label();
            this.btnStartQuestionnaire = new System.Windows.Forms.Button();
            this.lstActiveQuestionnaires = new System.Windows.Forms.ListBox();
            this.tabAdmin = new System.Windows.Forms.TabPage();
            this.btnManageQuestions = new System.Windows.Forms.Button();
            this.btnViewResults = new System.Windows.Forms.Button();
            this.btnCreateQuestionnaire = new System.Windows.Forms.Button();
            this.dgvQuestionnaires = new System.Windows.Forms.DataGridView();

            // Настройка tabControl1
            this.tabControl1.Controls.Add(this.tabLogin);
            this.tabControl1.Controls.Add(this.tabUser);
            this.tabControl1.Controls.Add(this.tabAdmin);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 450);
            this.tabControl1.TabIndex = 0;

            // Настройка tabLogin
            this.tabLogin.Controls.Add(this.labelSeparator);
            this.tabLogin.Controls.Add(this.btnRegister);
            this.tabLogin.Controls.Add(this.cmbRole);
            this.tabLogin.Controls.Add(this.label3);
            this.tabLogin.Controls.Add(this.btnLogin);
            this.tabLogin.Controls.Add(this.txtPassword);
            this.tabLogin.Controls.Add(this.txtLogin);
            this.tabLogin.Controls.Add(this.label2);
            this.tabLogin.Controls.Add(this.label1);
            this.tabLogin.Location = new System.Drawing.Point(4, 24);
            this.tabLogin.Name = "tabLogin";
            this.tabLogin.Padding = new System.Windows.Forms.Padding(3);
            this.tabLogin.Size = new System.Drawing.Size(792, 422);
            this.tabLogin.TabIndex = 0;
            this.tabLogin.Text = "Вход в систему";
            this.tabLogin.UseVisualStyleBackColor = true;

            // Настройка labelSeparator (разделительная линия)
            this.labelSeparator.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelSeparator.Location = new System.Drawing.Point(200, 250);
            this.labelSeparator.Name = "labelSeparator";
            this.labelSeparator.Size = new System.Drawing.Size(270, 2);
            this.labelSeparator.TabIndex = 8;

            // Настройка btnRegister
            this.btnRegister.Location = new System.Drawing.Point(320, 260);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(100, 30);
            this.btnRegister.TabIndex = 7;
            this.btnRegister.Text = "Регистрация";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            // Элементы формы входа
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(200, 120);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Логин:";

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(200, 160);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Пароль:";

            this.txtLogin.Location = new System.Drawing.Point(270, 117);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(200, 23);
            this.txtLogin.TabIndex = 2;

            this.txtPassword.Location = new System.Drawing.Point(270, 157);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(200, 23);
            this.txtPassword.TabIndex = 3;

            this.btnLogin.Location = new System.Drawing.Point(320, 220);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(100, 30);
            this.btnLogin.TabIndex = 4;
            this.btnLogin.Text = "Войти";
            this.btnLogin.UseVisualStyleBackColor = true;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(200, 200);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 15);
            this.label3.TabIndex = 5;
            this.label3.Text = "Роль:";

            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Items.AddRange(new object[] {
            "user",
            "admin"});
            this.cmbRole.Location = new System.Drawing.Point(270, 197);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(200, 23);
            this.cmbRole.TabIndex = 6;
            this.cmbRole.Text = "user";

            // Настройка tabUser
            this.tabUser.Controls.Add(this.label4);
            this.tabUser.Controls.Add(this.btnStartQuestionnaire);
            this.tabUser.Controls.Add(this.lstActiveQuestionnaires);
            this.tabUser.Location = new System.Drawing.Point(4, 24);
            this.tabUser.Name = "tabUser";
            this.tabUser.Padding = new System.Windows.Forms.Padding(3);
            this.tabUser.Size = new System.Drawing.Size(792, 422);
            this.tabUser.TabIndex = 1;
            this.tabUser.Text = "Пользователь";
            this.tabUser.UseVisualStyleBackColor = true;

            this.lstActiveQuestionnaires.FormattingEnabled = true;
            this.lstActiveQuestionnaires.ItemHeight = 15;
            this.lstActiveQuestionnaires.Location = new System.Drawing.Point(50, 50);
            this.lstActiveQuestionnaires.Name = "lstActiveQuestionnaires";
            this.lstActiveQuestionnaires.Size = new System.Drawing.Size(400, 244);
            this.lstActiveQuestionnaires.TabIndex = 0;

            this.btnStartQuestionnaire.Location = new System.Drawing.Point(500, 50);
            this.btnStartQuestionnaire.Name = "btnStartQuestionnaire";
            this.btnStartQuestionnaire.Size = new System.Drawing.Size(150, 30);
            this.btnStartQuestionnaire.TabIndex = 1;
            this.btnStartQuestionnaire.Text = "Пройти анкету";
            this.btnStartQuestionnaire.UseVisualStyleBackColor = true;
            this.btnStartQuestionnaire.Click += new System.EventHandler(this.btnStartQuestionnaire_Click);

            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(50, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(189, 21);
            this.label4.TabIndex = 2;
            this.label4.Text = "Доступные анкетирования";

            // Настройка tabAdmin
            this.tabAdmin.Controls.Add(this.btnManageQuestions);
            this.tabAdmin.Controls.Add(this.btnViewResults);
            this.tabAdmin.Controls.Add(this.btnCreateQuestionnaire);
            this.tabAdmin.Controls.Add(this.dgvQuestionnaires);
            this.tabAdmin.Location = new System.Drawing.Point(4, 24);
            this.tabAdmin.Name = "tabAdmin";
            this.tabAdmin.Size = new System.Drawing.Size(792, 422);
            this.tabAdmin.TabIndex = 2;
            this.tabAdmin.Text = "Администратор";
            this.tabAdmin.UseVisualStyleBackColor = true;

            this.dgvQuestionnaires.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQuestionnaires.Location = new System.Drawing.Point(20, 60);
            this.dgvQuestionnaires.Name = "dgvQuestionnaires";
            this.dgvQuestionnaires.RowTemplate.Height = 25;
            this.dgvQuestionnaires.Size = new System.Drawing.Size(500, 300);
            this.dgvQuestionnaires.TabIndex = 0;

            this.btnCreateQuestionnaire.Location = new System.Drawing.Point(550, 60);
            this.btnCreateQuestionnaire.Name = "btnCreateQuestionnaire";
            this.btnCreateQuestionnaire.Size = new System.Drawing.Size(200, 40);
            this.btnCreateQuestionnaire.TabIndex = 1;
            this.btnCreateQuestionnaire.Text = "Создать новую анкету";
            this.btnCreateQuestionnaire.UseVisualStyleBackColor = true;
            this.btnCreateQuestionnaire.Click += new System.EventHandler(this.btnCreateQuestionnaire_Click);

            this.btnViewResults.Location = new System.Drawing.Point(550, 110);
            this.btnViewResults.Name = "btnViewResults";
            this.btnViewResults.Size = new System.Drawing.Size(200, 40);
            this.btnViewResults.TabIndex = 2;
            this.btnViewResults.Text = "Просмотр результатов";
            this.btnViewResults.UseVisualStyleBackColor = true;
            this.btnViewResults.Click += new System.EventHandler(this.btnViewResults_Click);

            this.btnManageQuestions.Location = new System.Drawing.Point(550, 160);
            this.btnManageQuestions.Name = "btnManageQuestions";
            this.btnManageQuestions.Size = new System.Drawing.Size(200, 40);
            this.btnManageQuestions.TabIndex = 3;
            this.btnManageQuestions.Text = "Управление вопросами";
            this.btnManageQuestions.UseVisualStyleBackColor = true;
            this.btnManageQuestions.Click += new System.EventHandler(this.btnManageQuestions_Click);

            // Настройка главной формы
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Система анкетирования по качеству питания";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabLogin.ResumeLayout(false);
            this.tabLogin.PerformLayout();
            this.tabUser.ResumeLayout(false);
            this.tabUser.PerformLayout();
            this.tabAdmin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestionnaires)).EndInit();
            this.ResumeLayout(false);
        }
    }
}