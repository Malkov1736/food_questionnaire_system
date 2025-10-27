using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace FoodQuestionnaireSystem
{
    public partial class Form1 : Form
    {
        private MySqlConnection connection;
        private int currentUserId;
        private string currentUserRole;

        public Form1()
        {
            InitializeComponent();
            InitializeDatabaseConnection();
            AddLogoutButton(); // Добавляем кнопки выхода
        }

        private void InitializeDatabaseConnection()
        {
            string connectionString = "Server=localhost;port=3305;Database=food_questionnaire_system;Uid=root;Pwd=;";
            connection = new MySqlConnection(connectionString);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Показываем только вкладку входа при запуске
            tabControl1.TabPages.Remove(tabUser);
            tabControl1.TabPages.Remove(tabAdmin);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Text;
            string role = cmbRole.Text;

            // Закрываем соединение если оно открыто
            if (connection?.State == ConnectionState.Open)
            {
                connection.Close();
            }

            try
            {
                connection.Open();
                string query = "SELECT id, login, role, full_name FROM users WHERE login = @login AND password = @password AND role = @role";
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.Parameters.AddWithValue("@role", role);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        currentUserId = reader.GetInt32("id");
                        currentUserRole = reader.GetString("role");
                        string fullName = reader.GetString("full_name");

                        // Убираем вкладку входа и показываем нужную вкладку
                        tabControl1.TabPages.Clear();

                        if (currentUserRole == "admin")
                        {
                            tabControl1.TabPages.Add(tabAdmin);
                            LoadAdminData();
                            this.Text = $"Система анкетирования - Администратор: {fullName}";
                        }
                        else
                        {
                            tabControl1.TabPages.Add(tabUser);
                            LoadUserQuestionnaires();
                            this.Text = $"Система анкетирования - Пользователь: {fullName}";
                        }

                        MessageBox.Show($"Добро пожаловать, {fullName}!", "Успешный вход",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Неверные учетные данные!", "Ошибка входа",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Всегда закрываем соединение
                if (connection?.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        // Добавим кнопку "Выйти" в обе вкладки
        private void AddLogoutButton()
        {
            // Для админской вкладки
            Button btnLogoutAdmin = new Button();
            btnLogoutAdmin.Text = "Выйти";
            btnLogoutAdmin.Location = new System.Drawing.Point(550, 350);
            btnLogoutAdmin.Size = new System.Drawing.Size(200, 40);
            btnLogoutAdmin.Click += new EventHandler(btnLogout_Click);
            tabAdmin.Controls.Add(btnLogoutAdmin);

            // Для пользовательской вкладки
            Button btnLogoutUser = new Button();
            btnLogoutUser.Text = "Выйти";
            btnLogoutUser.Location = new System.Drawing.Point(500, 350);
            btnLogoutUser.Size = new System.Drawing.Size(150, 30);
            btnLogoutUser.Click += new EventHandler(btnLogout_Click);
            tabUser.Controls.Add(btnLogoutUser);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Выход в главное меню
            tabControl1.TabPages.Clear();
            tabControl1.TabPages.Add(tabLogin);

            // Очищаем поля
            txtLogin.Text = "";
            txtPassword.Text = "";
            cmbRole.SelectedIndex = 0;

            this.Text = "Система анкетирования по качеству питания";

            MessageBox.Show("Вы вышли из системы", "Выход");
        }

        // Остальные методы остаются без изменений...
        private void LoadUserQuestionnaires()
        {
            // Закрываем соединение если оно открыто
            if (connection?.State == ConnectionState.Open)
            {
                connection.Close();
            }

            try
            {
                connection.Open();
                string query = "SELECT id, title, description FROM questionnaires WHERE is_active = TRUE";
                MySqlCommand cmd = new MySqlCommand(query, connection);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    lstActiveQuestionnaires.Items.Clear();
                    while (reader.Read())
                    {
                        string item = $"{reader.GetString("title")} - {reader.GetString("description")}";
                        lstActiveQuestionnaires.Items.Add(new QuestionnaireItem
                        {
                            Id = reader.GetInt32("id"),
                            DisplayText = item
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки анкет: {ex.Message}");
            }
            finally
            {
                if (connection?.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        private void LoadAdminData()
        {
            // Закрываем соединение если оно открыто
            if (connection?.State == ConnectionState.Open)
            {
                connection.Close();
            }

            try
            {
                connection.Open();
                string query = "SELECT id, title, description, created_at, is_active FROM questionnaires";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvQuestionnaires.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
            finally
            {
                if (connection?.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        private void btnStartQuestionnaire_Click(object sender, EventArgs e)
        {
            if (lstActiveQuestionnaires.SelectedItem == null)
            {
                MessageBox.Show("Выберите анкету для прохождения!");
                return;
            }

            QuestionnaireItem selectedItem = (QuestionnaireItem)lstActiveQuestionnaires.SelectedItem;

            // Закрываем соединение если оно открыто
            if (connection?.State == ConnectionState.Open)
            {
                connection.Close();
            }

            QuestionnaireForm questionnaireForm = new QuestionnaireForm(selectedItem.Id, currentUserId, connection);
            questionnaireForm.ShowDialog();

            // Обновляем список анкет после прохождения
            LoadUserQuestionnaires();
        }

        private void btnCreateQuestionnaire_Click(object sender, EventArgs e)
        {
            // Закрываем соединение если оно открыто
            if (connection?.State == ConnectionState.Open)
            {
                connection.Close();
            }

            CreateQuestionnaireForm createForm = new CreateQuestionnaireForm(currentUserId, connection);
            createForm.ShowDialog();
            LoadAdminData(); // Обновляем список после создания
        }

        private void btnViewResults_Click(object sender, EventArgs e)
        {
            if (dgvQuestionnaires.SelectedRows.Count > 0)
            {
                int questionnaireId = Convert.ToInt32(dgvQuestionnaires.SelectedRows[0].Cells["id"].Value);

                // Закрываем соединение если оно открыто
                if (connection?.State == ConnectionState.Open)
                {
                    connection.Close();
                }

                ResultsForm resultsForm = new ResultsForm(questionnaireId, connection);
                resultsForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите анкету для просмотра результатов!");
            }
        }

        private void btnManageQuestions_Click(object sender, EventArgs e)
        {
            if (dgvQuestionnaires.SelectedRows.Count > 0)
            {
                int questionnaireId = Convert.ToInt32(dgvQuestionnaires.SelectedRows[0].Cells["id"].Value);
                string title = dgvQuestionnaires.SelectedRows[0].Cells["title"].Value.ToString();

                // Закрываем соединение если оно открыто
                if (connection?.State == ConnectionState.Open)
                {
                    connection.Close();
                }

                ManageQuestionsForm manageForm = new ManageQuestionsForm(questionnaireId, title, connection);
                manageForm.ShowDialog();
                LoadAdminData(); // Обновляем данные после управления вопросами
            }
            else
            {
                MessageBox.Show("Выберите анкету для управления вопросами!");
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Закрываем соединение если оно открыто
            if (connection?.State == ConnectionState.Open)
            {
                connection.Close();
            }

            RegisterForm registerForm = new RegisterForm(connection);
            if (registerForm.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Теперь вы можете войти с новыми учетными данными", "Регистрация успешна");
            }
        }
    }

    public class QuestionnaireItem
    {
        public int Id { get; set; }
        public string DisplayText { get; set; }

        public override string ToString()
        {
            return DisplayText;
        }
    }
}