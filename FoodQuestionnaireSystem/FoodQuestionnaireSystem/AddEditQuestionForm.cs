using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace FoodQuestionnaireSystem
{
    public partial class AddEditQuestionForm : Form
    {
        private int questionnaireId;
        private MySqlConnection connection;
        private int? questionId;
        private bool isEditMode => questionId.HasValue;

        public AddEditQuestionForm(int questionnaireId, MySqlConnection connection, int? questionId = null)
        {
            InitializeComponent();
            this.questionnaireId = questionnaireId;
            this.connection = connection;
            this.questionId = questionId;

            cmbQuestionType.SelectedIndex = 0;

            if (isEditMode)
            {
                LoadQuestionData();
                this.Text = "Редактирование вопроса";
            }
        }

        private void LoadQuestionData()
        {
            try
            {
                connection.Open();

                string questionQuery = "SELECT question_text, question_type, question_order FROM questions WHERE id = @questionId";
                MySqlCommand questionCmd = new MySqlCommand(questionQuery, connection);
                questionCmd.Parameters.AddWithValue("@questionId", questionId.Value);

                var reader = questionCmd.ExecuteReader();
                if (reader.Read())
                {
                    txtQuestionText.Text = reader.GetString("question_text");
                    cmbQuestionType.SelectedItem = reader.GetString("question_type");
                    numOrder.Value = reader.GetInt32("question_order");
                }
                reader.Close();

                // Загружаем варианты ответов
                if (cmbQuestionType.SelectedItem.ToString() != "text")
                {
                    string optionsQuery = "SELECT option_text FROM answer_options WHERE question_id = @questionId ORDER BY option_order";
                    MySqlCommand optionsCmd = new MySqlCommand(optionsQuery, connection);
                    optionsCmd.Parameters.AddWithValue("@questionId", questionId.Value);

                    var optionsReader = optionsCmd.ExecuteReader();
                    txtOptions.Text = "";
                    while (optionsReader.Read())
                    {
                        txtOptions.Text += optionsReader.GetString("option_text") + "\r\n";
                    }
                    optionsReader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных вопроса: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
        }

        private void cmbQuestionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool showOptions = cmbQuestionType.SelectedItem.ToString() != "text";
            txtOptions.Visible = showOptions;
            label3.Visible = showOptions;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtQuestionText.Text))
            {
                MessageBox.Show("Введите текст вопроса!");
                return;
            }

            try
            {
                connection.Open();

                if (isEditMode)
                {
                    UpdateQuestion();
                }
                else
                {
                    InsertQuestion();
                }

                MessageBox.Show("Вопрос успешно сохранен!", "Успех");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения вопроса: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
        }

        private void InsertQuestion()
        {
            // Вставляем вопрос
            string questionQuery = @"
                INSERT INTO questions (questionnaire_id, question_text, question_type, question_order) 
                VALUES (@questionnaireId, @questionText, @questionType, @questionOrder);
                SELECT LAST_INSERT_ID();";

            MySqlCommand questionCmd = new MySqlCommand(questionQuery, connection);
            questionCmd.Parameters.AddWithValue("@questionnaireId", questionnaireId);
            questionCmd.Parameters.AddWithValue("@questionText", txtQuestionText.Text.Trim());
            questionCmd.Parameters.AddWithValue("@questionType", cmbQuestionType.SelectedItem.ToString());
            questionCmd.Parameters.AddWithValue("@questionOrder", (int)numOrder.Value);

            int newQuestionId = Convert.ToInt32(questionCmd.ExecuteScalar());

            // Вставляем варианты ответов если нужно
            if (cmbQuestionType.SelectedItem.ToString() != "text")
            {
                SaveAnswerOptions(newQuestionId);
            }
        }

        private void UpdateQuestion()
        {
            // Обновляем вопрос
            string questionQuery = @"
                UPDATE questions 
                SET question_text = @questionText, question_type = @questionType, question_order = @questionOrder 
                WHERE id = @questionId";

            MySqlCommand questionCmd = new MySqlCommand(questionQuery, connection);
            questionCmd.Parameters.AddWithValue("@questionText", txtQuestionText.Text.Trim());
            questionCmd.Parameters.AddWithValue("@questionType", cmbQuestionType.SelectedItem.ToString());
            questionCmd.Parameters.AddWithValue("@questionOrder", (int)numOrder.Value);
            questionCmd.Parameters.AddWithValue("@questionId", questionId.Value);
            questionCmd.ExecuteNonQuery();

            // Удаляем старые варианты ответов и добавляем новые
            if (cmbQuestionType.SelectedItem.ToString() != "text")
            {
                string deleteOptionsQuery = "DELETE FROM answer_options WHERE question_id = @questionId";
                MySqlCommand deleteCmd = new MySqlCommand(deleteOptionsQuery, connection);
                deleteCmd.Parameters.AddWithValue("@questionId", questionId.Value);
                deleteCmd.ExecuteNonQuery();

                SaveAnswerOptions(questionId.Value);
            }
        }

        private void SaveAnswerOptions(int questionId)
        {
            string[] options = txtOptions.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < options.Length; i++)
            {
                string optionQuery = @"
                    INSERT INTO answer_options (question_id, option_text, option_order) 
                    VALUES (@questionId, @optionText, @optionOrder)";

                MySqlCommand optionCmd = new MySqlCommand(optionQuery, connection);
                optionCmd.Parameters.AddWithValue("@questionId", questionId);
                optionCmd.Parameters.AddWithValue("@optionText", options[i].Trim());
                optionCmd.Parameters.AddWithValue("@optionOrder", i + 1);
                optionCmd.ExecuteNonQuery();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}