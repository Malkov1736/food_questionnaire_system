namespace FoodQuestionnaireSystem
{
    partial class ResultsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.DataGridView dgvTextAnswers;
        private System.Windows.Forms.TabControl tabResults;
        private System.Windows.Forms.TabPage tabChartResults;
        private System.Windows.Forms.TabPage tabTextAnswers;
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
            this.tabResults = new System.Windows.Forms.TabControl();
            this.tabChartResults = new System.Windows.Forms.TabPage();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.tabTextAnswers = new System.Windows.Forms.TabPage();
            this.dgvTextAnswers = new System.Windows.Forms.DataGridView();
            this.lblQuestionnaireTitle = new System.Windows.Forms.Label();
            this.tabResults.SuspendLayout();
            this.tabChartResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.tabTextAnswers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTextAnswers)).BeginInit();
            this.SuspendLayout();

            // tabResults
            this.tabResults.Controls.Add(this.tabChartResults);
            this.tabResults.Controls.Add(this.tabTextAnswers);
            this.tabResults.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tabResults.Location = new System.Drawing.Point(0, 50);
            this.tabResults.Name = "tabResults";
            this.tabResults.SelectedIndex = 0;
            this.tabResults.Size = new System.Drawing.Size(800, 400);
            this.tabResults.TabIndex = 0;

            // tabChartResults
            this.tabChartResults.Controls.Add(this.dgvResults);
            this.tabChartResults.Location = new System.Drawing.Point(4, 24);
            this.tabChartResults.Name = "tabChartResults";
            this.tabChartResults.Padding = new System.Windows.Forms.Padding(3);
            this.tabChartResults.Size = new System.Drawing.Size(792, 372);
            this.tabChartResults.TabIndex = 0;
            this.tabChartResults.Text = "Результаты (графики)";
            this.tabChartResults.UseVisualStyleBackColor = true;

            // dgvResults
            this.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvResults.Location = new System.Drawing.Point(3, 3);
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.RowTemplate.Height = 25;
            this.dgvResults.Size = new System.Drawing.Size(786, 366);
            this.dgvResults.TabIndex = 0;

            // tabTextAnswers
            this.tabTextAnswers.Controls.Add(this.dgvTextAnswers);
            this.tabTextAnswers.Location = new System.Drawing.Point(4, 24);
            this.tabTextAnswers.Name = "tabTextAnswers";
            this.tabTextAnswers.Padding = new System.Windows.Forms.Padding(3);
            this.tabTextAnswers.Size = new System.Drawing.Size(792, 372);
            this.tabTextAnswers.TabIndex = 1;
            this.tabTextAnswers.Text = "Текстовые ответы";
            this.tabTextAnswers.UseVisualStyleBackColor = true;

            // dgvTextAnswers
            this.dgvTextAnswers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTextAnswers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTextAnswers.Location = new System.Drawing.Point(3, 3);
            this.dgvTextAnswers.Name = "dgvTextAnswers";
            this.dgvTextAnswers.RowTemplate.Height = 25;
            this.dgvTextAnswers.Size = new System.Drawing.Size(786, 366);
            this.dgvTextAnswers.TabIndex = 0;

            // lblQuestionnaireTitle
            this.lblQuestionnaireTitle.AutoSize = true;
            this.lblQuestionnaireTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblQuestionnaireTitle.Location = new System.Drawing.Point(20, 15);
            this.lblQuestionnaireTitle.Name = "lblQuestionnaireTitle";
            this.lblQuestionnaireTitle.Size = new System.Drawing.Size(167, 25);
            this.lblQuestionnaireTitle.TabIndex = 1;
            this.lblQuestionnaireTitle.Text = "Результаты анкеты";

            // ResultsForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblQuestionnaireTitle);
            this.Controls.Add(this.tabResults);
            this.Name = "ResultsForm";
            this.Text = "Просмотр результатов";
            this.tabResults.ResumeLayout(false);
            this.tabChartResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.tabTextAnswers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTextAnswers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}