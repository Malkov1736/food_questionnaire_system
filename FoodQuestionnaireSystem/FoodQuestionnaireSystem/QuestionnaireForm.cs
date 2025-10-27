using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Drawing;

namespace FoodQuestionnaireSystem
{
    public partial class QuestionnaireForm : Form
    {
        private int questionnaireId;
        private int userId;
        private MySqlConnection connection;
        private List<QuestionControl> questionControls = new List<QuestionControl>();

        public QuestionnaireForm(int questionnaireId, int userId, MySqlConnection connection)
        {
            InitializeComponent();
            this.questionnaireId = questionnaireId;
            this.userId = userId;
            this.connection = connection;
            LoadQuestionnaire();
        }

        private void LoadQuestionnaire()
        {
            try
            {
                connection.Open();

                // Загружаем информацию об анкете
                string titleQuery = "SELECT title FROM questionnaires WHERE id = @id";
                MySqlCommand titleCmd = new MySqlCommand(titleQuery, connection);
                titleCmd.Parameters.AddWithValue("@id", questionnaireId);
                lblQuestionnaireTitle.Text = titleCmd.ExecuteScalar()?.ToString();

                // Загружаем вопросы
                string questionsQuery = @"
                    SELECT id, question_text, question_type, question_order 
                    FROM questions 
                    WHERE questionnaire_id = @questionnaireId 
                    ORDER BY question_order";

                MySqlCommand questionsCmd = new MySqlCommand(questionsQuery, connection);
                questionsCmd.Parameters.AddWithValue("@questionnaireId", questionnaireId);
                MySqlDataReader questionsReader = questionsCmd.ExecuteReader();

                int yPos = 10;
                while (questionsReader.Read())
                {
                    int questionId = questionsReader.GetInt32("id");
                    string questionText = questionsReader.GetString("question_text");
                    string questionType = questionsReader.GetString("question_type");

                    QuestionControl questionControl = new QuestionControl(
                        questionId,
                        questionText,
                        questionType,
                        connection
                    );

                    questionControl.Location = new Point(10, yPos);
                    pnlQuestions.Controls.Add(questionControl);
                    questionControls.Add(questionControl);

                    yPos += questionControl.Height + 10;
                }
                questionsReader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки анкеты: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (SaveAnswers())
            {
                MessageBox.Show("Ваши ответы успешно сохранены!", "Спасибо",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private bool SaveAnswers()
        {
            try
            {
                connection.Open();

                foreach (var questionControl in questionControls)
                {
                    var answers = questionControl.GetAnswers();

                    foreach (var answer in answers)
                    {
                        string insertQuery = @"
                            INSERT INTO user_answers (user_id, question_id, selected_option_id, text_answer) 
                            VALUES (@userId, @questionId, @selectedOptionId, @textAnswer)";

                        MySqlCommand cmd = new MySqlCommand(insertQuery, connection);
                        cmd.Parameters.AddWithValue("@userId", userId);
                        cmd.Parameters.AddWithValue("@questionId", questionControl.QuestionId);

                        if (answer.SelectedOptionId.HasValue)
                            cmd.Parameters.AddWithValue("@selectedOptionId", answer.SelectedOptionId.Value);
                        else
                            cmd.Parameters.AddWithValue("@selectedOptionId", DBNull.Value);

                        if (!string.IsNullOrEmpty(answer.TextAnswer))
                            cmd.Parameters.AddWithValue("@textAnswer", answer.TextAnswer);
                        else
                            cmd.Parameters.AddWithValue("@textAnswer", DBNull.Value);

                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения ответов: {ex.Message}");
                return false;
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

    public class AnswerData
    {
        public int? SelectedOptionId { get; set; }
        public string TextAnswer { get; set; }
    }
}