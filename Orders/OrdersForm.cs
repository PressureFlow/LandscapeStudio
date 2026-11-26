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
    public partial class OrdersForm : Form
    {
        Database db = new Database();
        public OrdersForm()
        {
            InitializeComponent();
            LoadClients();
            LoadDesigners();
            LoadStyles();
            LoadStatuses();
            LoadOrders();

        }

        private void LoadClients()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT client_id, last_name + ' ' + first_name as full_name from Clients", conn);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cmbClient.DataSource = dt;
                cmbClient.DisplayMember = "full_name";
                cmbClient.ValueMember = "client_id";
            }
        }
        private void LoadDesigners()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT designer_id, last_name + ' ' + first_name as full_name from Designers", conn);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cmbDesigner.DataSource = dt;
                cmbDesigner.DisplayMember = "full_name";
                cmbDesigner.ValueMember = "designer_id";
            }
        }

        private void LoadStyles()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT style_id, style_name from Landscape_Styles", conn);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cmbStyle.DataSource = dt;
                cmbStyle.DisplayMember = "style_name";
                cmbStyle.ValueMember = "style_id";
            }
        }

        private void LoadStatuses()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT status_id, status_name from Order_Status", conn);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cmbStatus.DataSource = dt;
                cmbStatus.DisplayMember = "status_name";
                cmbStatus.ValueMember = "status_id";
            }
        }

        private void LoadOrders()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
SELECT 
o.order_id, c.last_name + ' ' + c.first_name as client,
d.last_name + ' ' + d.first_name as designer,
ls.style_name as landscape_style, os.status_name as order_status, o.order_date, o.order_cost, o.client_id, o.designer_id, o.style_id, o.status_id
FROM Orders o 
inner join Clients c on o.client_id = c.client_id
inner join Designers d on o.designer_id = d.designer_id
inner join Landscape_Styles ls on o.style_id = ls.style_id
inner join Order_Status os on o.status_id = os.status_id
                ";

                SqlDataAdapter ad = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                ad.Fill(dt);

                dgvOrders.DataSource = dt;

                dgvOrders.Columns["order_id"].Visible = false;
                dgvOrders.Columns["client_id"].Visible = false;
                dgvOrders.Columns["designer_id"].Visible = false;
                dgvOrders.Columns["style_id"].Visible = false;
                dgvOrders.Columns["status_id"].Visible = false;

                dgvOrders.Columns["client"].HeaderText = "Клиент";
                dgvOrders.Columns["designer"].HeaderText = "Дизайнер";
                dgvOrders.Columns["landscape_style"].HeaderText = "Стиль";
                dgvOrders.Columns["order_status"].HeaderText = "Статус";
                dgvOrders.Columns["order_date"].HeaderText = "Дата заказа";
                dgvOrders.Columns["order_cost"].HeaderText = "Стоимость";
                

                dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode
                    .Fill;
                dgvOrders.ReadOnly = true;
                dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvOrders.MultiSelect = false;
                dgvOrders.AllowUserToAddRows = false;

            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbClient.SelectedValue == null || cmbDesigner.SelectedValue == null || cmbStyle.SelectedValue == null || cmbStatus.SelectedValue == null || string.IsNullOrWhiteSpace(txtTotalCost.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            decimal totalCost;

            if(!decimal.TryParse(txtTotalCost.Text, out totalCost) || totalCost < 0)
            {
                MessageBox.Show("Введите корректную стоимость заказа!");
                return;
            }

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"INSERT INTO Orders (client_id, designer_id, style_id, status_id, order_date, order_cost) values (@client_id, @designer_id, @style_id, @status_id, @order_date, @order_cost)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@client_id", cmbClient.SelectedValue);
                cmd.Parameters.AddWithValue("@designer_id", cmbDesigner.SelectedValue);
                cmd.Parameters.AddWithValue("@style_id", cmbStyle.SelectedValue);
                cmd.Parameters.AddWithValue("@status_id", cmbStatus.SelectedValue);
                cmd.Parameters.AddWithValue("@order_date", dtpOrderDate.Value.Date);

                cmd.Parameters.Add("@order_cost", SqlDbType.Decimal).Value = totalCost;
                cmd.Parameters["@order_cost"].Precision = 10;
                cmd.Parameters["@order_cost"].Scale = 2;

                con.Open();
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Заказ успешно добавлен!");

            LoadOrders();
            ClearFields();
                
        }

        private void ClearFields()
        {
            txtTotalCost.Clear();

            if(cmbClient.Items.Count > 0) 
                cmbClient.SelectedIndex = 0;

            if (cmbDesigner.Items.Count > 0)
                cmbDesigner.SelectedIndex = 0;

            if (cmbStyle.Items.Count > 0)
                cmbStyle.SelectedIndex = 0;

            if (cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvOrders.Rows[e.RowIndex];

            cmbClient.SelectedValue = row.Cells["client_id"].Value;
            cmbDesigner.SelectedValue = row.Cells["designer_id"].Value;
            cmbStyle.SelectedValue = row.Cells["style_id"].Value;
            cmbStatus.SelectedValue = row.Cells["status_id"].Value;

            dtpOrderDate.Value = Convert.ToDateTime(
                row.Cells["order_date"].Value);
            txtTotalCost.Text = row.Cells["order_cost"].Value.ToString();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }

            decimal totalCost;

            if (cmbClient.SelectedValue == null || cmbDesigner.SelectedValue == null || cmbStyle.SelectedValue == null || cmbStatus.SelectedValue == null || !decimal.TryParse(txtTotalCost.Text, out totalCost) || totalCost < 0)
            {
                MessageBox.Show("Проверьте корректность всех полей!");
                return;
            }

            int id = Convert.ToInt32(dgvOrders.CurrentRow.Cells["order_id"].Value);

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"UPDATE Orders SET client_id = @client_id, designer_id = @designer_id, style_id = @style_id, status_id = @status_id, order_date = @order_date, order_cost = @order_cost where order_id = @id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@client_id", cmbClient.SelectedValue);
                cmd.Parameters.AddWithValue("@designer_id", cmbDesigner.SelectedValue);
                cmd.Parameters.AddWithValue("@style_id", cmbStyle.SelectedValue);
                cmd.Parameters.AddWithValue("@status_id", cmbStatus.SelectedValue);
                cmd.Parameters.AddWithValue("@order_date", dtpOrderDate.Value.Date);

                cmd.Parameters.Add("@order_cost", SqlDbType.Decimal).Value = totalCost;
                cmd.Parameters["@order_cost"].Precision = 10;
                cmd.Parameters["@order_cost"].Scale = 2;

                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Заказ успешно обновлен!");

            LoadOrders();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ!");
                return;
            }

            int id = Convert.ToInt32(dgvOrders.CurrentRow.Cells["order_id"].Value);

            DialogResult result = MessageBox.Show("Вы действительно хотите удалить этот заказ?",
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


                    string query = @"DELETE FROM Orders where order_id = @id";

                    SqlCommand command = new SqlCommand(query, con);

                    command.Parameters.AddWithValue("@id", id);
                    con.Open();
                    command.ExecuteNonQuery();


                }
                MessageBox.Show("Заказ успешно удален!");
                LoadOrders();
                ClearFields();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("Невозможно удалить заказ, пока у него есть связанные растения, сначала удалите состав заказа!");
                }
                else
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message);
                }

            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"
SELECT 
o.order_id, c.last_name + ' ' + c.first_name as client,
d.last_name + ' ' + d.first_name as designer,
ls.style_name as landscape_style, os.status_name as order_status, o.order_date, o.order_cost, o.client_id, o.designer_id, o.style_id, o.status_id
FROM Orders o 
inner join Clients c on o.client_id = c.client_id
inner join Designers d on o.designer_id = d.designer_id
inner join Landscape_Styles ls on o.style_id = ls.style_id
inner join Order_Status os on o.status_id = os.status_id
where
c.last_name like @search
or c.first_name like @search
or d.last_name like @search
or ls.style_name like @search
or os.status_name like @search
                ";


                SqlDataAdapter ad = new SqlDataAdapter(query, con);

                ad.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text.Trim() + "%");

                DataTable dt = new DataTable();
                ad.Fill(dt);

                dgvOrders.DataSource = dt;

                dgvOrders.Columns["order_id"].Visible = false;
                dgvOrders.Columns["client_id"].Visible = false;
                dgvOrders.Columns["designer_id"].Visible = false;
                dgvOrders.Columns["style_id"].Visible = false;
                dgvOrders.Columns["status_id"].Visible = false;

                dgvOrders.Columns["client"].HeaderText = "Клиент";
                dgvOrders.Columns["designer"].HeaderText = "Дизайнер";
                dgvOrders.Columns["landscape_style"].HeaderText = "Стиль";
                dgvOrders.Columns["order_status"].HeaderText = "Статус";
                dgvOrders.Columns["order_date"].HeaderText = "Дата заказа";
                dgvOrders.Columns["order_cost"].HeaderText = "Стоимость";

            }
        }
    }
}
