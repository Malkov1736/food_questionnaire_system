using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Text.RegularExpressions;

namespace FoodQuestionnaireSystem
{
    public partial class RegisterForm : Form
    {
        private MySqlConnection connection;

        public RegisterForm(MySqlConnection connection)
        {
            InitializeComponent();
            this.connection = connection;
            cmbRole.SelectedIndex = 0; // По умолчанию "user"
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            if (RegisterUser())
            {
                MessageBox.Show("Пользователь успешно зарегистрирован!", "Успех",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private bool ValidateInput()
        {
            // Проверка логина
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин!", "Ошибка");
                txtLogin.Focus();
                return false;
            }

            if (txtLogin.Text.Length < 3)
            {
                MessageBox.Show("Логин должен содержать минимум 3 символа!", "Ошибка");
                txtLogin.Focus();
                return false;
            }

            // Проверка пароля
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль!", "Ошибка");
                txtPassword.Focus();
                return false;
            }

            if (txtPassword.Text.Length < 4)
            {
                MessageBox.Show("Пароль должен содержать минимум 4 символа!", "Ошибка");
                txtPassword.Focus();
                return false;
            }

            // Проверка подтверждения пароля
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка");
                txtConfirmPassword.Focus();
                return false;
            }

            // Проверка ФИО
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО!", "Ошибка");
                txtFullName.Focus();
                return false;
            }

            return true;
        }

        private bool RegisterUser()
        {
            try
            {
                connection.Open();

                // Проверяем, не существует ли уже такой логин
                string checkQuery = "SELECT COUNT(*) FROM users WHERE login = @login";
                MySqlCommand checkCmd = new MySqlCommand(checkQuery, connection);
                checkCmd.Parameters.AddWithValue("@login", txtLogin.Text.Trim());

                int userCount = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (userCount > 0)
                {
                    MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка");
                    return false;
                }

                // Регистрируем нового пользователя
                string insertQuery = @"
                    INSERT INTO users (login, password, role, full_name) 
                    VALUES (@login, @password, @role, @fullName)";

                MySqlCommand insertCmd = new MySqlCommand(insertQuery, connection);
                insertCmd.Parameters.AddWithValue("@login", txtLogin.Text.Trim());
                insertCmd.Parameters.AddWithValue("@password", txtPassword.Text); // В реальном приложении нужно хэшировать!
                insertCmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());
                insertCmd.Parameters.AddWithValue("@fullName", txtFullName.Text.Trim());

                int rowsAffected = insertCmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка регистрации: {ex.Message}", "Ошибка");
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
}