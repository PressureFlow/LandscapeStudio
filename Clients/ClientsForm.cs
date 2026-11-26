using LandscapeStudio.data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LandscapeStudio
{
    public partial class ClientsForm : Form
    {
        public ClientsForm()
        {
            InitializeComponent();
            LoadClients();
        }

        
        

        private void LoadClients()
        {
            Database db = new Database();

            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT client_id, last_name, first_name, middle_name, phone, email, site_address FROM Clients";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvClients.DataSource = table;

                    dgvClients.Columns["client_id"].HeaderText = "ID";
                    dgvClients.Columns["last_name"].HeaderText = "Фамилия";
                    dgvClients.Columns["first_name"].HeaderText = "Имя";
                    dgvClients.Columns["middle_name"].HeaderText = "Отчество";
                    dgvClients.Columns["phone"].HeaderText = "Телефон";
                    dgvClients.Columns["email"].HeaderText = "Email";
                    dgvClients.Columns["site_address"].HeaderText = "Адрес участка";


                }
            } catch(Exception ex) {
                MessageBox.Show("Ошибка загрузки клиентов: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Заполните обязательные поля!");
                return;
            }

            Database db = new Database();

            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"INSERT INTO Clients (last_name, first_name, middle_name, phone, email, site_address) values (@last_name, @first_name, @middle_name, @phone, @email, @site_address)";

                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@last_name", txtLastName.Text.Trim());
                        command.Parameters.AddWithValue("@first_name", txtFirstName.Text.Trim());
                        command.Parameters.AddWithValue("@middle_name", txtMiddleName.Text.Trim());
                        command.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                        command.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                        command.Parameters.AddWithValue("@site_address", txtAddress.Text.Trim());

                        command.ExecuteNonQuery();
                    }

                }
                MessageBox.Show("Клиент успешно добавлен!");
                LoadClients();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtLastName.Clear();    
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvClients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvClients.Rows[e.RowIndex];

            txtLastName.Text = row.Cells["last_name"].Value.ToString();
            txtFirstName.Text = row.Cells["first_name"].Value.ToString();
            txtMiddleName.Text = row.Cells["middle_name"].Value.ToString();
            txtPhone.Text = row.Cells["phone"].Value.ToString();
            txtEmail.Text = row.Cells["email"].Value.ToString();
            txtAddress.Text = row.Cells["site_address"].Value.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(dgvClients.CurrentRow == null)
            {
                MessageBox.Show("Выберите клиента из таблицы!");
                return;
            }
            if(string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Заполните обязательные поля!");
                return;
            }

            int clientId = Convert.ToInt32(dgvClients.CurrentRow.Cells["client_id"].Value);

            Database db = new Database();

            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"UPDATE Clients SET last_name = @last_name, first_name = @first_name, middle_name = @middle_name, phone = @phone, email = @email, site_address = @site_address where client_id = @client_id";

                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@last_name", txtLastName.Text.Trim());
                        command.Parameters.AddWithValue("@first_name", txtFirstName.Text.Trim());
                        command.Parameters.AddWithValue("@middle_name", txtMiddleName.Text.Trim());
                        command.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                        command.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                        command.Parameters.AddWithValue("@site_address", txtAddress.Text.Trim());
                        command.Parameters.AddWithValue("@client_id", clientId);

                        command.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Данные клиента обновлены!");
                LoadClients();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения! " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow == null)
            {
                MessageBox.Show("Выберите клиента из таблицы!");
                return;
            }

            int clientId = Convert.ToInt32(dgvClients.CurrentRow.Cells["client_id"].Value);

            DialogResult result = MessageBox.Show("Вы действительно хотите удалить этого клиента?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            if (result != DialogResult.Yes)
            {
                return;
            }

            Database db = new Database();

            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"DELETE FROM Clients where client_id = @client_id";

                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@client_id", clientId);
                        command.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Клиент удален");
                LoadClients();
                ClearFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("Невозможно удалить клиента с ним связаны заказы!");
                } else
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message);
                }
                    
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            Database db = new Database();

            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"
SELECT 
client_id,
last_name,
first_name,
middle_name,
phone, 
email,
site_address 
from Clients where last_name LIKE @search or first_name LIKE @search or phone LIKE @search or site_address LIKE @search

                        ";

                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        command.Parameters.Add("@search", SqlDbType.NVarChar, 500)
                            .Value = "%" + txtSearch.Text.Trim() + "%";
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable table = new DataTable();

                        adapter.Fill(table);
                        dgvClients.DataSource = table;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message);
            }
        }
    }
}
