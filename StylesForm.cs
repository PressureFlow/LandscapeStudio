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
    public partial class StylesForm : Form
    {
        Database db = new Database();
        public StylesForm()
        {
            InitializeComponent();
            Complexity();
            LoadStyles();
        }

        private void Complexity()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT complexity_id, complexity_name from Complexity", conn);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cmbStyles.DataSource = dt;
                cmbStyles.DisplayMember = "complexity_name";
                cmbStyles.ValueMember = "complexity_id";
            }
        }

        private void LoadStyles()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"SELECT ls.style_id, ls.style_name, ls.description, ls.complexity_id, c.complexity_name, ls.development_time from Landscape_Styles ls inner join Complexity c on ls.complexity_id = c.complexity_id";

                SqlDataAdapter ad = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                ad.Fill(dt);

                dgvStyles.DataSource = dt;

                dgvStyles.Columns["style_id"].Visible = false;
                dgvStyles.Columns["complexity_id"].Visible = false;

                dgvStyles.Columns["style_name"].HeaderText = "Название";
                dgvStyles.Columns["description"].HeaderText = "Описание";
                dgvStyles.Columns["complexity_name"].HeaderText = "Сложность";
                dgvStyles.Columns["development_time"].HeaderText = "Время разработки";

                dgvStyles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode
                    .Fill;
                dgvStyles.ReadOnly = true;
                dgvStyles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvStyles.MultiSelect = false;
                dgvStyles.AllowUserToAddRows = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtDescr.Text) || cmbStyles.SelectedValue == null || string.IsNullOrWhiteSpace(txtDevelopmentTime.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            int developmentTime;

            if (!int.TryParse(txtDevelopmentTime.Text, out developmentTime) || developmentTime < 0)
            {
                MessageBox.Show("Введите корректное время разработки!");
                return;
            }

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"INSERT INTO Landscape_Styles (style_name, description, complexity_id, development_time) values (@style_name, @description, @complexity_id, @development_time)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@style_name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@description", txtDescr.Text.Trim());
                cmd.Parameters.AddWithValue("@complexity_id", cmbStyles.SelectedValue);
                cmd.Parameters.AddWithValue("@development_time", developmentTime);

                con.Open();
                cmd.ExecuteNonQuery();

            }
            MessageBox.Show("Стиль успешно добавлен!");

            LoadStyles();
            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtDescr.Clear();
            txtDevelopmentTime.Clear();
            if (cmbStyles.Items.Count > 0)
            {
                cmbStyles.SelectedIndex = 0;
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvStyles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvStyles.Rows[e.RowIndex];

            txtName.Text = row.Cells["style_name"].Value.ToString();
            
            txtDescr.Text = row.Cells["description"].Value.ToString();
            cmbStyles.SelectedValue = row.Cells["complexity_id"].Value;
            txtDevelopmentTime.Text = row.Cells["development_time"].Value.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStyles.CurrentRow == null)
            {
                MessageBox.Show("Выберите растение!");
                return;
            }

            int developmentTime;

            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtDescr.Text) || cmbStyles.SelectedValue == null || !int.TryParse(txtDevelopmentTime.Text, out developmentTime) || developmentTime < 0)
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }


            int id = Convert.ToInt32(dgvStyles.CurrentRow.Cells["style_id"].Value);

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"UPDATE Landscape_Styles SET style_name = @style_name, description = @description, complexity_id = @complexity_id, development_time = @development_time where style_id = @id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@style_name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@description", txtDescr.Text.Trim());
                cmd.Parameters.AddWithValue("@complexity_id", cmbStyles.SelectedValue);
                cmd.Parameters.AddWithValue("@development_time", developmentTime);
                cmd.Parameters.AddWithValue("@style_id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Данные стиля обновлены!");

            LoadStyles();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStyles.CurrentRow == null)
            {
                MessageBox.Show("Выберите стиль!");
                return;
            }

            int id = Convert.ToInt32(dgvStyles.CurrentRow.Cells["style_id"].Value);

            DialogResult result = MessageBox.Show("Вы действительно хотите удалить этот стиль?",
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


                    string query = @"DELETE FROM Landscape_Styles where style_id = @id";

                    SqlCommand command = new SqlCommand(query, con);

                    command.Parameters.AddWithValue("@id", id);
                    con.Open();
                    command.ExecuteNonQuery();


                }
                MessageBox.Show("Стиль удален!");
                LoadStyles();
                ClearFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("Невозможно удалить стиль с ним связаны заказы!");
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
                string query = @"SELECT ls.style_id, ls.style_name, ls.description, ls.complexity_id, c.complexity_name, ls.development_time from Landscape_Styles ls inner join Complexity c on ls.complexity_id = c.complexity_id where ls.style_name LIKE @search or ls.description LIKE @search or c.complexity_name LIKE @search";

                SqlDataAdapter ad = new SqlDataAdapter(query, conn);
                ad.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");
                DataTable dt = new DataTable();
                ad.Fill(dt);

                dgvStyles.DataSource = dt;

                dgvStyles.Columns["style_id"].Visible = false;
                dgvStyles.Columns["complexity_id"].Visible = false;

                dgvStyles.Columns["style_name"].HeaderText = "Название";
                dgvStyles.Columns["description"].HeaderText = "Описание";
                dgvStyles.Columns["complexity_name"].HeaderText = "Сложность";
                dgvStyles.Columns["development_time"].HeaderText = "Время разработки"; ;
            }
        }
    }
}
