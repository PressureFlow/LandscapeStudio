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
    public partial class DesignersForm : Form
    {
        public DesignersForm()
        {
            InitializeComponent();
            LoadDesigners();
        }

        private void LoadDesigners()
        {
            Database db = new Database();

            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"SELECT designer_id, last_name, first_name, middle_name, phone, work_cost FROM Designers";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvDesigners.DataSource = table;

                    dgvDesigners.Columns["designer_id"].HeaderText = "ID";
                    dgvDesigners.Columns["last_name"].HeaderText = "Фамилия";
                    dgvDesigners.Columns["first_name"].HeaderText = "Имя";
                    dgvDesigners.Columns["middle_name"].HeaderText = "Отчество";
                    dgvDesigners.Columns["phone"].HeaderText = "Телефон";
                    dgvDesigners.Columns["work_cost"].HeaderText = "Стоимость работы";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки дизайнеров: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrWhiteSpace(txtWorkCost.Text))
            {
                MessageBox.Show("Заполните обязательные поля!");
                return;
            }

            decimal workCost;

            if (!decimal.TryParse(txtWorkCost.Text, out workCost) || workCost < 0)
            {
                MessageBox.Show("Введите корректную стоиомсть работы!");
                return;
            }

            Database db = new Database();

            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"INSERT INTO Designers (last_name, first_name, middle_name, phone, work_cost) values (@last_name, @first_name, @middle_name, @phone, @work_cost)";

                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@last_name", txtLastName.Text.Trim());
                        command.Parameters.AddWithValue("@first_name", txtFirstName.Text.Trim());
                        command.Parameters.AddWithValue("@middle_name", txtMiddleName.Text.Trim());
                        command.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                        command.Parameters.Add("@work_cost", SqlDbType.Decimal).Value = workCost;
                        command.Parameters["@work_cost"].Precision = 10;
                        command.Parameters["@work_cost"].Scale = 2;


                        command.ExecuteNonQuery();
                    }

                }
                MessageBox.Show("Дизайнер успешно добавлен!");
                LoadDesigners();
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
            txtWorkCost.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvDesigners_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvDesigners.Rows[e.RowIndex];

            txtLastName.Text = row.Cells["last_name"].Value.ToString();
            txtFirstName.Text = row.Cells["first_name"].Value.ToString();
            txtMiddleName.Text = row.Cells["middle_name"].Value.ToString();
            txtPhone.Text = row.Cells["phone"].Value.ToString();
            txtWorkCost.Text = row.Cells["work_cost"].Value.ToString();
           
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvDesigners.CurrentRow == null)
            {
                MessageBox.Show("Выберите дизайнера из таблицы!");
                return;
            }

            decimal workCost;

            if (!decimal.TryParse(txtWorkCost.Text, out workCost) || workCost < 0)
            {
                MessageBox.Show("Введите корректную стоиомсть работы!");
                return;
            }
            

            int designerId = Convert.ToInt32(dgvDesigners.CurrentRow.Cells["designer_id"].Value);

            Database db = new Database();

            try
            {
                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    string query = @"UPDATE Designers SET last_name = @last_name, first_name = @first_name, middle_name = @middle_name, phone = @phone, work_cost = @work_cost where designer_id = @designer_id";

                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@last_name", txtLastName.Text.Trim());
                        command.Parameters.AddWithValue("@first_name", txtFirstName.Text.Trim());
                        command.Parameters.AddWithValue("@middle_name", txtMiddleName.Text.Trim());
                        command.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                        command.Parameters.Add("@work_cost", SqlDbType.Decimal).Value = workCost;
                        command.Parameters["@work_cost"].Precision = 10;
                        command.Parameters["@work_cost"].Scale = 2;
                        
                        command.Parameters.AddWithValue("@designer_id", designerId);

                        command.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Данные дизайнера обновлены!");
                LoadDesigners();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения! " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDesigners.CurrentRow == null)
            {
                MessageBox.Show("Выберите дизайнера из таблицы!");
                return;
            }

            int designerId = Convert.ToInt32(dgvDesigners.CurrentRow.Cells["designer_id"].Value);

            DialogResult result = MessageBox.Show("Вы действительно хотите удалить этого дизайнера?",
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

                    string query = @"DELETE FROM Designers where designer_id = @designer_id";

                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@designer_id", designerId);
                        command.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Клиент удален");
                LoadDesigners();
                ClearFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("Невозможно удалить дизайнера с ним связаны заказы!");
                }
                else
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
designer_id,
last_name,
first_name,
middle_name,
phone, 
work_cost
from Designers where last_name LIKE @search or first_name LIKE @search or phone LIKE @search or work_cost LIKE @search

                        ";

                    using (SqlCommand command = new SqlCommand(query, conn))
                    {
                        command.Parameters.Add("@search", SqlDbType.NVarChar, 500)
                            .Value = "%" + txtSearch.Text.Trim() + "%";
                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable table = new DataTable();

                        adapter.Fill(table);
                        dgvDesigners.DataSource = table;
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
