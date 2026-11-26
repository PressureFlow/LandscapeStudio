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
using LandscapeStudio.helpers;

namespace LandscapeStudio.Reports
{
    public partial class CompletedOrdersForm : Form
    {
        Database db = new Database();
        public CompletedOrdersForm()
        {
            InitializeComponent();
        }

        private void LoadCompletedOrders()
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"select o.order_id, c.last_name + ' ' + c.first_name as client_name, d.last_name + ' ' + d.first_name as designer_name, ls.style_name as landscape_style, o.order_date, o.order_cost from Orders o inner join Clients c on o.client_id = c.client_id inner join Designers d on o.designer_id = d.designer_id inner join Landscape_Styles ls on o.style_id = ls.style_id inner join Order_Status os on o.status_id = os.status_id where os.status_name = N'Выполнен' Order by o.order_date DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvCompletedOrders.DataSource = dt;

                dgvCompletedOrders.Columns["order_id"].HeaderText = "Номер заказа";
                dgvCompletedOrders.Columns["client_name"].HeaderText = "Клиент";
                dgvCompletedOrders.Columns["designer_name"].HeaderText = "Дизайнер";
                dgvCompletedOrders.Columns["landscape_style"].HeaderText = "Стиль";
                dgvCompletedOrders.Columns["order_date"].HeaderText = "Дата заказа";
                dgvCompletedOrders.Columns["order_cost"].HeaderText = "Стоимость";

                dgvCompletedOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode
                    .Fill;
                dgvCompletedOrders.ReadOnly = true;
                dgvCompletedOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvCompletedOrders.MultiSelect = false;
                dgvCompletedOrders.AllowUserToAddRows = false;

                lblCount.Text = "Количество заказов: " + dt.Rows.Count;



            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCompletedOrders();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExcelExporter.Export(dgvCompletedOrders, "Выполненные заказы");
        }
    }
}
