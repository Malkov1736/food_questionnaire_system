namespace FoodQuestionnaireSystem
{
    partial class ManageQuestionsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvQuestions;
        private System.Windows.Forms.Button btnAddQuestion;
        private System.Windows.Forms.Button btnEditQuestion;
        private System.Windows.Forms.Button btnDeleteQuestion;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblQuestionnaireTitle;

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
            this.dgvQuestions = new System.Windows.Forms.DataGridView();
            this.btnAddQuestion = new System.Windows.Forms.Button();
            this.btnEditQuestion = new System.Windows.Forms.Button();
            this.btnDeleteQuestion = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblQuestionnaireTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).BeginInit();
            this.SuspendLayout();

            // dgvQuestions
            this.dgvQuestions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQuestions.Location = new System.Drawing.Point(20, 50);
            this.dgvQuestions.Name = "dgvQuestions";
            this.dgvQuestions.RowTemplate.Height = 25;
            this.dgvQuestions.Size = new System.Drawing.Size(500, 300);
            this.dgvQuestions.TabIndex = 0;

            // btnAddQuestion
            this.btnAddQuestion.Location = new System.Drawing.Point(550, 50);
            this.btnAddQuestion.Name = "btnAddQuestion";
            this.btnAddQuestion.Size = new System.Drawing.Size(150, 35);
            this.btnAddQuestion.TabIndex = 1;
            this.btnAddQuestion.Text = "Добавить вопрос";
            this.btnAddQuestion.UseVisualStyleBackColor = true;
            this.btnAddQuestion.Click += new System.EventHandler(this.btnAddQuestion_Click);

            // btnEditQuestion
            this.btnEditQuestion.Location = new System.Drawing.Point(550, 100);
            this.btnEditQuestion.Name = "btnEditQuestion";
            this.btnEditQuestion.Size = new System.Drawing.Size(150, 35);
            this.btnEditQuestion.TabIndex = 2;
            this.btnEditQuestion.Text = "Редактировать";
            this.btnEditQuestion.UseVisualStyleBackColor = true;
            this.btnEditQuestion.Click += new System.EventHandler(this.btnEditQuestion_Click);

            // btnDeleteQuestion
            this.btnDeleteQuestion.Location = new System.Drawing.Point(550, 150);
            this.btnDeleteQuestion.Name = "btnDeleteQuestion";
            this.btnDeleteQuestion.Size = new System.Drawing.Size(150, 35);
            this.btnDeleteQuestion.TabIndex = 3;
            this.btnDeleteQuestion.Text = "Удалить вопрос";
            this.btnDeleteQuestion.UseVisualStyleBackColor = true;
            this.btnDeleteQuestion.Click += new System.EventHandler(this.btnDeleteQuestion_Click);

            // btnClose
            this.btnClose.Location = new System.Drawing.Point(550, 315);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(150, 35);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // lblQuestionnaireTitle
            this.lblQuestionnaireTitle.AutoSize = true;
            this.lblQuestionnaireTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblQuestionnaireTitle.Location = new System.Drawing.Point(20, 15);
            this.lblQuestionnaireTitle.Name = "lblQuestionnaireTitle";
            this.lblQuestionnaireTitle.Size = new System.Drawing.Size(167, 21);
            this.lblQuestionnaireTitle.TabIndex = 5;
            this.lblQuestionnaireTitle.Text = "Название анкеты: ";

            // ManageQuestionsForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 370);
            this.Controls.Add(this.lblQuestionnaireTitle);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnDeleteQuestion);
            this.Controls.Add(this.btnEditQuestion);
            this.Controls.Add(this.btnAddQuestion);
            this.Controls.Add(this.dgvQuestions);
            this.Name = "ManageQuestionsForm";
            this.Text = "Управление вопросами";
            ((System.ComponentModel.ISupportInitialize)(this.dgvQuestions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}