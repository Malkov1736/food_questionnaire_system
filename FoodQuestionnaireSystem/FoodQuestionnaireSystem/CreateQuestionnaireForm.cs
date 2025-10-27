using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace FoodQuestionnaireSystem
{
    public partial class CreateQuestionnaireForm : Form
    {
        private int createdByUserId;
        private MySqlConnection connection;

        public CreateQuestionnaireForm(int createdByUserId, MySqlConnection connection)
        {
            InitializeComponent();
            this.createdByUserId = createdByUserId;
            this.connection = connection;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название анкеты!");
                return;
            }

            try
            {
                connection.Open();

                string query = @"
                    INSERT INTO questionnaires (title, description, created_by, is_active) 
                    VALUES (@title, @description, @createdBy, @isActive)";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@description", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@createdBy", createdByUserId);
                cmd.Parameters.AddWithValue("@isActive", chkActive.Checked);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Анкета успешно создана!", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания анкеты: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}