using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Linq;

namespace FoodQuestionnaireSystem
{
    public partial class QuestionControl : UserControl
    {
        private int questionId;
        private string questionType;
        private MySqlConnection connection;
        private List<Control> answerControls = new List<Control>();

        public int QuestionId => questionId;
        public string QuestionType => questionType;
        public string QuestionText => lblQuestion.Text;

        public QuestionControl(int questionId, string questionText, string questionType, MySqlConnection connection)
        {
            InitializeComponent();
            this.questionId = questionId;
            this.questionType = questionType;
            this.connection = connection;

            lblQuestion.Text = questionText;

            // Убедимся, что панель ответов правильно настроена
            pnlAnswers.AutoScroll = false;
            pnlAnswers.Width = this.Width - 60;

            LoadAnswerOptions();
        }

        private void LoadAnswerOptions()
        {
            try
            {
                if (questionType == "text")
                {
                    CreateTextAnswer();
                    this.Height = 140; // Фиксированная высота для текстовых вопросов
                    return;
                }

                // Закрываем соединение если открыто
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();

                connection.Open();
                string query = "SELECT id, option_text FROM answer_options WHERE question_id = @questionId ORDER BY option_order";
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@questionId", questionId);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    int yPos = 0;
                    while (reader.Read())
                    {
                        int optionId = reader.GetInt32("id");
                        string optionText = reader.GetString("option_text");

                        Control answerControl = CreateAnswerControl(questionType, optionId, optionText);
                        answerControl.Location = new Point(0, yPos);
                        pnlAnswers.Controls.Add(answerControl);
                        answerControls.Add(answerControl);

                        yPos += answerControl.Height + 5;
                    }
                }

                // Обновляем высоту контрола
                int questionHeight = lblQuestion.Height + 10;
                int answersHeight = yPos;
                this.Height = questionHeight + answersHeight + 20;
                pnlAnswers.Height = answersHeight;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки вариантов ответа: {ex.Message}");
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }

        private Control CreateAnswerControl(string questionType, int optionId, string optionText)
        {
            switch (questionType)
            {
                case "single_choice":
                    var radio = new RadioButton();
                    radio.Text = optionText;
                    radio.Tag = optionId;
                    radio.AutoSize = true;
                    radio.Width = pnlAnswers.Width - 20;
                    return radio;

                case "multiple_choice":
                    var checkBox = new CheckBox();
                    checkBox.Text = optionText;
                    checkBox.Tag = optionId;
                    checkBox.AutoSize = true;
                    checkBox.Width = pnlAnswers.Width - 20;
                    return checkBox;

                default:
                    return new Label() { Text = "Неизвестный тип вопроса" };
            }
        }

        private void CreateTextAnswer()
        {
            TextBox textBox = new TextBox();
            textBox.Multiline = true;
            textBox.ScrollBars = ScrollBars.Vertical;
            textBox.Size = new Size(pnlAnswers.Width - 10, 80);
            textBox.Location = new Point(0, 0);
            textBox.Name = "txtAnswer";
            pnlAnswers.Controls.Add(textBox);
            answerControls.Add(textBox);
        }

        public List<AnswerData> GetAnswers()
        {
            var answers = new List<AnswerData>();

            try
            {
                if (questionType == "single_choice")
                {
                    foreach (RadioButton radio in answerControls.OfType<RadioButton>())
                    {
                        if (radio.Checked)
                        {
                            answers.Add(new AnswerData
                            {
                                SelectedOptionId = (int)radio.Tag
                            });
                            break;
                        }
                    }
                }
                else if (questionType == "multiple_choice")
                {
                    foreach (CheckBox checkBox in answerControls.OfType<CheckBox>())
                    {
                        if (checkBox.Checked)
                        {
                            answers.Add(new AnswerData
                            {
                                SelectedOptionId = (int)checkBox.Tag
                            });
                        }
                    }
                }
                else if (questionType == "text")
                {
                    TextBox textBox = answerControls.OfType<TextBox>().FirstOrDefault();
                    if (textBox != null && !string.IsNullOrWhiteSpace(textBox.Text))
                    {
                        answers.Add(new AnswerData
                        {
                            TextAnswer = textBox.Text
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения ответов: {ex.Message}");
            }

            return answers;
        }
    }
}