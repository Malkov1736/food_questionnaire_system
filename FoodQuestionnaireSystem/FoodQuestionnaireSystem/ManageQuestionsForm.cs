using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;

namespace FoodQuestionnaireSystem
{
    public partial class ManageQuestionsForm : Form
    {
        private int questionnaireId;
        private string questionnaireTitle;
        private MySqlConnection connection;

        public ManageQuestionsForm(int questionnaireId, string questionnaireTitle, MySqlConnection connection)
        {
            InitializeComponent();
            this.questionnaireId = questionnaireId;
            this.questionnaireTitle = questionnaireTitle;
            this.connection = connection;

            lblQuestionnaireTitle.Text = "Анкета: " + questionnaireTitle;
            LoadQuestions();
        }

        private void LoadQuestions()
        {
            try
            {
                connection.Open();
                string query = @"
                    SELECT id, question_text, question_type, question_order 
                    FROM questions 
                    WHERE questionnaire_id = @questionnaireId 
                    ORDER BY question_order";

                MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@questionnaireId", questionnaireId);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvQuestions.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки вопросов: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
        }

        private void btnAddQuestion_Click(object sender, EventArgs e)
        {
            AddEditQuestionForm addForm = new AddEditQuestionForm(questionnaireId, connection);
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadQuestions();
            }
        }

        private void btnEditQuestion_Click(object sender, EventArgs e)
        {
            if (dgvQuestions.SelectedRows.Count > 0)
            {
                int questionId = Convert.ToInt32(dgvQuestions.SelectedRows[0].Cells["id"].Value);
                AddEditQuestionForm editForm = new AddEditQuestionForm(questionnaireId, connection, questionId);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadQuestions();
                }
            }
            else
            {
                MessageBox.Show("Выберите вопрос для редактирования!");
            }
        }

        private void btnDeleteQuestion_Click(object sender, EventArgs e)
        {
            if (dgvQuestions.SelectedRows.Count > 0)
            {
                int questionId = Convert.ToInt32(dgvQuestions.SelectedRows[0].Cells["id"].Value);
                string questionText = dgvQuestions.SelectedRows[0].Cells["question_text"].Value.ToString();

                if (MessageBox.Show($"Вы уверены, что хотите удалить вопрос:\n\"{questionText}\"?",
                    "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        connection.Open();
                        string query = "DELETE FROM questions WHERE id = @questionId";
                        MySqlCommand cmd = new MySqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@questionId", questionId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Вопрос успешно удален!");
                        LoadQuestions();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления вопроса: {ex.Message}");
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите вопрос для удаления!");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}