using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using LandscapeStudio.data;

namespace LandscapeStudio
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            Database db = new Database();

            try
            {
                using(SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT password_hash, password_salt, role from AppUsers where login = @login";

                    using(SqlCommand command = new SqlCommand(query, conn))
                    {
                        command.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = login;
                        using(SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Пользователь не найден!");
                                return;
                            }

                            byte[] storedHash = (byte[])reader["password_hash"];
                            byte[] salt = (byte[])reader["password_salt"];
                            string role = reader["role"].ToString();

                            if (VerifyPassword(password, salt, storedHash)){
                                MessageBox.Show("Авторизация успешна!");

                                MainForm mainForm = new MainForm();
                                mainForm.Show();

                                this.Hide();
                            }else
                            {
                                MessageBox.Show("Неверный пароль!");
                            }
                        }
                    }
                }
            } catch (Exception ex) 
            {
                MessageBox.Show("Ошибка авторизации: " + ex.Message);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }

        private bool VerifyPassword(string password, byte[] salt, byte[] storedHash)
        {
            byte[] enteredHash;
            using (var pdkdf2 = new Rfc2898DeriveBytes(password, salt, 100000))
            {
                enteredHash = pdkdf2.GetBytes(32);
            }

            if (enteredHash.Length != storedHash.Length)
            {
                return false;
            }

            for (int i = 0; i < enteredHash.Length; i++)
            {
                if (enteredHash[i] != storedHash[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
