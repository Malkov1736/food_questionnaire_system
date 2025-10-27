namespace FoodQuestionnaireSystem
{
    partial class QuestionnaireForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlQuestions;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnCancel;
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
            this.pnlQuestions = new System.Windows.Forms.Panel();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblQuestionnaireTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // pnlQuestions
            this.pnlQuestions.AutoScroll = true;
            this.pnlQuestions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQuestions.Location = new System.Drawing.Point(20, 80);
            this.pnlQuestions.Name = "pnlQuestions";
            this.pnlQuestions.Size = new System.Drawing.Size(700, 350);
            this.pnlQuestions.TabIndex = 0;

            // btnSubmit
            this.btnSubmit.Location = new System.Drawing.Point(520, 450);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(150, 35);
            this.btnSubmit.TabIndex = 1;
            this.btnSubmit.Text = "Отправить ответы";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(350, 450);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(150, 35);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // lblQuestionnaireTitle
            this.lblQuestionnaireTitle.AutoSize = false;
            this.lblQuestionnaireTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblQuestionnaireTitle.Location = new System.Drawing.Point(20, 20);
            this.lblQuestionnaireTitle.Name = "lblQuestionnaireTitle";
            this.lblQuestionnaireTitle.Size = new System.Drawing.Size(700, 50);
            this.lblQuestionnaireTitle.TabIndex = 3;
            this.lblQuestionnaireTitle.Text = "Название анкеты";
            this.lblQuestionnaireTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // QuestionnaireForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 500);
            this.Controls.Add(this.lblQuestionnaireTitle);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.pnlQuestions);
            this.Name = "QuestionnaireForm";
            this.Text = "Прохождение анкеты";
            this.ResumeLayout(false);
        }
    }
}