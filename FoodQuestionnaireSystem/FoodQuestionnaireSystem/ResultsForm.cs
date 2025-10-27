using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace FoodQuestionnaireSystem
{
    public partial class ResultsForm : Form
    {
        private int questionnaireId;
        private MySqlConnection connection;
        private DatabaseHelper dbHelper;

        public ResultsForm(int questionnaireId, MySqlConnection connection)
        {
            InitializeComponent();
            this.questionnaireId = questionnaireId;
            this.connection = connection;
            this.dbHelper = new DatabaseHelper(connection);
            LoadResults();
        }

        private void LoadResults()
        {
            try
            {
                // Загружаем статистику по вариантам ответов
                var results = dbHelper.GetQuestionnaireResults(questionnaireId);
                dgvResults.DataSource = results;

                // Загружаем текстовые ответы
                var textAnswers = dbHelper.GetTextAnswers(questionnaireId);
                dgvTextAnswers.DataSource = textAnswers;

                // Получаем название анкеты
                connection.Open();
                string titleQuery = "SELECT title FROM questionnaires WHERE id = @id";
                MySqlCommand titleCmd = new MySqlCommand(titleQuery, connection);
                titleCmd.Parameters.AddWithValue("@id", questionnaireId);
                lblQuestionnaireTitle.Text = "Результаты анкеты: " + titleCmd.ExecuteScalar()?.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки результатов: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
        }
    }
}