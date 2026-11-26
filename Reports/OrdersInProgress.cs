using LandscapeStudio.data;
using LandscapeStudio.helpers;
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

namespace LandscapeStudio.Reports
{
    public partial class OrdersInProgress : Form
    {
        Database db = new Database();
        public OrdersInProgress()
        {
            InitializeComponent();
        }
        private void LoadOrdersInProgress()
        {
            using (SqlConnection con = db.GetConnection())
            {
                string query = @"select o.order_id, c.last_name + ' ' + c.first_name as client_name, d.last_name + ' ' + d.first_name as designer_name, ls.style_name as landscape_style, o.order_date, o.order_cost from Orders o inner join Clients c on o.client_id = c.client_id inner join Designers d on o.designer_id = d.designer_id inner join Landscape_Styles ls on o.style_id = ls.style_id inner join Order_Status os on o.status_id = os.status_id where os.status_name <> N'Выполнен' Order by o.order_date DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvOrdersInProgress.DataSource = dt;

                dgvOrdersInProgress.Columns["order_id"].HeaderText = "Номер заказа";
                dgvOrdersInProgress.Columns["client_name"].HeaderText = "Клиент";
                dgvOrdersInProgress.Columns["designer_name"].HeaderText = "Дизайнер";
                dgvOrdersInProgress.Columns["landscape_style"].HeaderText = "Стиль";
                dgvOrdersInProgress.Columns["order_date"].HeaderText = "Дата заказа";
                dgvOrdersInProgress.Columns["order_cost"].HeaderText = "Стоимость";

                dgvOrdersInProgress.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode
                    .Fill;
                dgvOrdersInProgress.ReadOnly = true;
                dgvOrdersInProgress.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvOrdersInProgress.MultiSelect = false;
                dgvOrdersInProgress.AllowUserToAddRows = false;

                lblCount.Text = "Количество заказов: " + dt.Rows.Count;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrdersInProgress();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExcelExporter.Export(dgvOrdersInProgress, "Заказы в процессе");
        }
    }
}
