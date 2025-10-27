using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace FoodQuestionnaireSystem
{
    public class DatabaseHelper
    {
        private MySqlConnection connection;

        public DatabaseHelper(MySqlConnection conn)
        {
            connection = conn;
        }

        public DataTable GetQuestionnaireResults(int questionnaireId)
        {
            DataTable dt = new DataTable();
            try
            {
                connection.Open();
                string query = @"
                    SELECT q.question_text, qo.option_text, COUNT(ua.selected_option_id) as response_count
                    FROM questions q
                    LEFT JOIN answer_options qo ON q.id = qo.question_id
                    LEFT JOIN user_answers ua ON qo.id = ua.selected_option_id
                    WHERE q.questionnaire_id = @questionnaireId AND q.question_type != 'text'
                    GROUP BY q.id, qo.id
                    ORDER BY q.question_order, qo.option_order";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@questionnaireId", questionnaireId);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения результатов: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        public DataTable GetTextAnswers(int questionnaireId)
        {
            DataTable dt = new DataTable();
            try
            {
                connection.Open();
                string query = @"
                    SELECT q.question_text, ua.text_answer
                    FROM user_answers ua
                    JOIN questions q ON ua.question_id = q.id
                    WHERE q.questionnaire_id = @questionnaireId AND ua.text_answer IS NOT NULL";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@questionnaireId", questionnaireId);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка получения текстовых ответов: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
    }
}