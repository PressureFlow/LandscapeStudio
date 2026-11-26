using LandscapeStudio.data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LandscapeStudio
{
    public partial class PlantsForm : Form
    {
        Database db = new Database();
        public PlantsForm()
        {
            InitializeComponent();
            LoadSeasonality();
            LoadPlants();
        }

        private void LoadSeasonality()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT seasonality_id, seasonality_name from Seasonality", conn);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cmbSeasonality.DataSource = dt;
                cmbSeasonality.DisplayMember = "seasonality_name";
                cmbSeasonality.ValueMember = "seasonality_id";
            }
        }

        private void LoadPlants()
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"SELECT p.plant_id, p.plant_name, s.seasonality_name, p.seasonality_id, p.price_per_seedling, p.stock_quantity FROM Plants p inner join Seasonality s on p.seasonality_id = s.seasonality_id";

                SqlDataAdapter ad = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                ad.Fill(dt);

                dgvPlants.DataSource = dt;

                dgvPlants.Columns["plant_id"].Visible = false;
                dgvPlants.Columns["seasonality_id"].Visible = false;

                dgvPlants.Columns["plant_name"].HeaderText = "Название";
                dgvPlants.Columns["seasonality_name"].HeaderText = "Сезонность";
                dgvPlants.Columns["price_per_seedling"].HeaderText = "Цена";
                dgvPlants.Columns["stock_quantity"].HeaderText = "Количество";

                dgvPlants.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode
                    .Fill;
                dgvPlants.ReadOnly = true;
                dgvPlants.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvPlants.MultiSelect = false;
                dgvPlants.AllowUserToAddRows = false;
            }
        }

        private void dgvPlants_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvPlants.Rows[e.RowIndex];

            txtName.Text = row.Cells["plant_name"].Value.ToString();
            cmbSeasonality.SelectedValue = row.Cells["seasonality_id"].Value;
            txtPrice.Text = row.Cells["price_per_seedling"].Value.ToString();
            txtStockQuantity.Text = row.Cells["stock_quantity"].Value.ToString();     
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(txtName.Text) || cmbSeasonality.SelectedValue == null || string.IsNullOrWhiteSpace(txtPrice.Text) || string.IsNullOrWhiteSpace(txtStockQuantity.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            decimal price;
            int quantity;

            if(!decimal.TryParse(txtPrice.Text, out price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену!");
                return;
            }
            if(!int.TryParse(txtStockQuantity.Text, out quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество!");
                return;
            }

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"INSERT INTO Plants (plant_name, seasonality_id, price_per_seedling, stock_quantity) values (@plant_name, @seasonality_id, @price, @quantity)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@plant_name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@seasonality_id", cmbSeasonality.SelectedValue);
                cmd.Parameters.AddWithValue("@price", SqlDbType.Decimal).Value = price;
                cmd.Parameters["@price"].Precision = 10;
                cmd.Parameters["@price"].Scale = 2;
                cmd.Parameters.AddWithValue("@quantity", quantity);

                con.Open();
                cmd.ExecuteNonQuery();

            }
            MessageBox.Show("Растение успешно добавлено!");

            LoadPlants();
            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtPrice.Clear();
            txtStockQuantity.Clear();
            if (cmbSeasonality.Items.Count > 0)
            {
                cmbSeasonality.SelectedIndex = 0;
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvPlants.CurrentRow == null)
            {
                MessageBox.Show("Выберите растение!");
                return;
            }

            decimal price;
            int quantity;


            if (string.IsNullOrWhiteSpace(txtName.Text) || cmbSeasonality.SelectedValue == null || !decimal.TryParse(txtPrice.Text, out price) || price < 0 || !int.TryParse(txtStockQuantity.Text, out quantity) || quantity < 0)
            {
                MessageBox.Show("Проверьте правильность всех полей!");
                return;
            }

            int id = Convert.ToInt32(dgvPlants.CurrentRow.Cells["plant_id"].Value);

            using (SqlConnection con = db.GetConnection()){
                string query = @"UPDATE Plants SET plant_name = @plant_name, seasonality_id = @seasonality_id, price_per_seedling = @price, stock_quantity = @quantity where plant_id = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@plant_name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@seasonality_id", cmbSeasonality.SelectedValue);
                cmd.Parameters.AddWithValue("@price", SqlDbType.Decimal).Value = price;
                cmd.Parameters["@price"].Precision = 10;
                cmd.Parameters["@price"].Scale = 2;
                cmd.Parameters.AddWithValue("@quantity", quantity);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Данные растения обновлены!");

            LoadPlants();
            ClearFields();

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPlants.CurrentRow == null)
            {
                MessageBox.Show("Выберите растение!");
                return;
            }

            int id = Convert.ToInt32(dgvPlants.CurrentRow.Cells["plant_id"].Value);

            DialogResult result = MessageBox.Show("Вы действительно хотите удалить это растение?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection con = db.GetConnection())
                {
  

                    string query = @"DELETE FROM Plants where plant_id = @id";

                    SqlCommand command = new SqlCommand(query, con);
                    
                    command.Parameters.AddWithValue("@id", id);
                    con.Open();
                    command.ExecuteNonQuery();


                }
                MessageBox.Show("Растение удалено!");
                LoadPlants();
                ClearFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("Невозможно удалить растение с ним связаны заказы!");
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
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();


                string query = @"SELECT p.plant_id, p.plant_name, s.seasonality_name, p.seasonality_id, p.price_per_seedling, p.stock_quantity FROM Plants p inner join Seasonality s on p.seasonality_id = s.seasonality_id where p.plant_name LIKE @search or s.seasonality_name LIKE @search";

                SqlDataAdapter ad = new SqlDataAdapter(query, conn);
                ad.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");
                DataTable dt = new DataTable();
                ad.Fill(dt);

                dgvPlants.DataSource = dt;

                dgvPlants.Columns["plant_id"].Visible = false;
                dgvPlants.Columns["seasonality_id"].Visible = false;

                dgvPlants.Columns["plant_name"].HeaderText = "Название";
                dgvPlants.Columns["seasonality_name"].HeaderText = "Сезонность";
                dgvPlants.Columns["price_per_seedling"].HeaderText = "Цена";
                dgvPlants.Columns["stock_quantity"].HeaderText = "Количество";
            }

               
            
        }
    }
}
