using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Data.SqlClient;
using LandscapeStudio.data;

namespace LandscapeStudio
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }
            if (password.Length < 8)
            {
                MessageBox.Show("Пароль должен содержать минимум 8 символов!");
                return ;
            }

            byte[] salt = new byte[16];

            using (var generator = RandomNumberGenerator.Create())
            {
                generator.GetBytes(salt);
            }

            byte[] hash;

            using (var pdkf2 = new Rfc2898DeriveBytes(password, salt, 100000))
            {
                hash = pdkf2.GetBytes(32);
            }

            Database db = new Database();

            try
            {
                using (SqlConnection connection = db.GetConnection())
                {
                    connection.Open();

                    string query = @"INSERT INTO AppUsers (login, password_hash, password_salt) values (@login, @hash, @salt)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", login);
                        command.Parameters.Add("@hash", System.Data.SqlDbType.VarBinary, 32).Value = hash;
                        command.Parameters.Add("@salt", System.Data.SqlDbType.VarBinary, 16).Value = salt;

                        command.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Регистрация прошла успешна!");
                this.Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Такой логин уже сущетсвует!");
                }
                else
                {
                    MessageBox.Show("Ошибка базы данных: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            

                
        }
    }
}
