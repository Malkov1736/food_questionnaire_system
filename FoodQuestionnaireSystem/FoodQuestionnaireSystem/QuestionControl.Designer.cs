namespace FoodQuestionnaireSystem
{
    partial class QuestionControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Panel pnlAnswers;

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
            this.lblQuestion = new System.Windows.Forms.Label();
            this.pnlAnswers = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // lblQuestion
            // 
            this.lblQuestion.AutoSize = true;
            this.lblQuestion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblQuestion.Location = new System.Drawing.Point(9, 9);
            this.lblQuestion.MaximumSize = new System.Drawing.Size(471, 0);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(69, 19);
            this.lblQuestion.TabIndex = 0;
            this.lblQuestion.Text = "Вопрос: ";
            // 
            // pnlAnswers
            // 
            this.pnlAnswers.Location = new System.Drawing.Point(26, 35);
            this.pnlAnswers.Name = "pnlAnswers";
            this.pnlAnswers.Size = new System.Drawing.Size(454, 87);
            this.pnlAnswers.TabIndex = 1;
            // 
            // QuestionControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.pnlAnswers);
            this.Controls.Add(this.lblQuestion);
            this.Name = "QuestionControl";
            this.Size = new System.Drawing.Size(497, 130);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}