using LandscapeStudio.data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LandscapeStudio.Orders
{
    public partial class OrderItems : Form
    {
        Database db = new Database();
        public OrderItems()
        {
            InitializeComponent();
            LoadOrder();
            LoadPlants();
            
        }

        private void LoadOrder()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT order_id, 'Заказ №' + CAST(order_id as NVARCHAR(10)) as order_name from Orders", conn);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cmbOrder.DataSource = dt;
                cmbOrder.DisplayMember = "order_name";
                cmbOrder.ValueMember = "order_id";
            }
        }

        private void LoadPlants()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT plant_id, plant_name from Plants", conn);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                cmbPlant.DataSource = dt;
                cmbPlant.DisplayMember = "plant_name";
                cmbPlant.ValueMember = "plant_id";
            }
        }

        private void LoadOrderItems()
        {
            if(cmbOrder.SelectedValue == null || !(cmbOrder.SelectedValue is int))return;

            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"SELECT oi.order_id, p.plant_id, p.plant_name, oi.quantity, p.price_per_seedling, oi.quantity * p.price_per_seedling as total_price from Order_Items oi inner join Plants p on oi.plant_id = p.plant_id where oi.order_id = @order_id";

                SqlDataAdapter ad = new SqlDataAdapter(query, conn);

                ad.SelectCommand.Parameters.AddWithValue("@order_id", cmbOrder.SelectedValue);

                DataTable dt = new DataTable();
                ad.Fill(dt);

                dgvOrderItems.DataSource = dt;

                dgvOrderItems.Columns["order_id"].Visible = false;
                dgvOrderItems.Columns["plant_id"].Visible = false;

                dgvOrderItems.Columns["plant_name"].HeaderText = "Растение";
                dgvOrderItems.Columns["quantity"].HeaderText = "Количество";
                dgvOrderItems.Columns["price_per_seedling"].HeaderText = "Цена за штуку";
                dgvOrderItems.Columns["total_price"].HeaderText = "Стоиомость";

                dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode
                    .Fill;
                dgvOrderItems.ReadOnly = true;
                dgvOrderItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvOrderItems.MultiSelect = false;
                dgvOrderItems.AllowUserToAddRows = false;

                decimal total = 0;

                foreach (DataRow row in dt.Rows)
                {
                    total += Convert.ToDecimal(row["total_price"]);
                }
                lblTotal.Text = "Общая стоимость растений: " + total.ToString("N2") + " руб.";


            }

            
        }

        private void cmbOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOrderItems();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(cmbOrder.SelectedValue == null || cmbPlant.SelectedValue == null)
            {
                MessageBox.Show("Выберите заказ и растение!");
                return;
            }

            int quantity;

            if(!int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество!");return;
            }

            int orderId = Convert.ToInt32(cmbOrder.SelectedValue);

            using (SqlConnection con = db.GetConnection())
            {
                string query = @"IF EXISTS (SELECT 1 FROM Order_Items where order_id = @order_id and plant_id = @plant_id) BEGIN UPDATE Order_Items SET quantity = quantity + @quantity where order_id = @order_id and plant_id = @plant_id end else begin insert into Order_Items (order_id, plant_id, quantity) values (@order_id, @plant_id, @quantity) end";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@order_id", cmbOrder.SelectedValue);
                cmd.Parameters.AddWithValue("@plant_id", cmbPlant.SelectedValue);
                cmd.Parameters.AddWithValue("@quantity", quantity);

                con.Open();
                cmd.ExecuteNonQuery();
                UpdateOrderTotal(orderId);

            }
            MessageBox.Show("Растение успешно добавлено в заказ!");

            txtQuantity.Clear();
            LoadOrderItems();
            
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(dgvOrderItems.CurrentRow == null)
            {
                MessageBox.Show("Выберите растение в составе заказа!");
                return;
            }

            int orderId = Convert.ToInt32(dgvOrderItems.CurrentRow.Cells["order_id"].Value);
            int plantId = Convert.ToInt32(dgvOrderItems.CurrentRow.Cells["plant_id"].Value);

            DialogResult result = MessageBox.Show("Вы действительно хотите растение из состава заказа?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );
            if (result != DialogResult.Yes)
            {
                return;
            }

            using (SqlConnection con = db.GetConnection())
            {


                string query = @"DELETE FROM Order_Items where order_id = @order_id and plant_id = @plant_id";

                SqlCommand command = new SqlCommand(query, con);

                command.Parameters.AddWithValue("@order_id", orderId);
                command.Parameters.AddWithValue("@plant_id", plantId);
                con.Open();
                command.ExecuteNonQuery();
                UpdateOrderTotal(orderId);


            }
            MessageBox.Show("Растение удалено из заказа!");
            LoadOrderItems();

        }

        private void ClearFields()
        {
            txtQuantity.Clear();

            if(cmbPlant.Items.Count > 0 ) 
                cmbPlant.SelectedIndex = 0;

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void UpdateOrderTotal(int orderId)
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"UPDATE Orders SET order_cost = (SELECT ISNULL(SUM(oi.quantity * p.price_per_seedling), 0
)
from Order_Items oi 
inner join Plants p on p.plant_id = oi.plant_id
where oi.order_id = @order_id
)
where order_id = @order_id
";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@order_id", orderId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
