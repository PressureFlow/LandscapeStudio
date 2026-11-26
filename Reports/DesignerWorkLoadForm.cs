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
    public partial class DesignerWorkLoadForm : Form
    {
        Database db = new Database();
        public DesignerWorkLoadForm()
        {
            InitializeComponent();
        }

        private void LoadDesignerWorkload()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"SELECT d.designer_id, d.last_name + ' ' + d.first_name as designer_name, COUNT(o.order_id) as total_orders, SUM(case when os.status_name = N'Выполнен' then 1 else 0 END) as completed_orders, SUM(CASE WHEN os.status_name <> N'Выполнен' then 1 else 0 END) as active_orders, isnull(sum(o.order_cost), 0) as total_cost from Designers d LEFT JOIN Orders o on d.designer_id = o.designer_id LEFT JOIN Order_Status os on o.status_id = os.status_id group by d.designer_id, d.last_name, d.first_name order by total_orders DESC";

                SqlDataAdapter ad = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                ad.Fill(dt);

                dgvDesignerWorkLoad.DataSource = dt;

                dgvDesignerWorkLoad.Columns["designer_name"].HeaderText = "Дизайнер";
                dgvDesignerWorkLoad.Columns["total_orders"].HeaderText = "Всего заказов";
                dgvDesignerWorkLoad.Columns["completed_orders"].HeaderText = "Выполнено";
                dgvDesignerWorkLoad.Columns["active_orders"].HeaderText = "В работе";
                dgvDesignerWorkLoad.Columns["total_cost"].HeaderText = "Общая стоимость";

                dgvDesignerWorkLoad.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode
                    .Fill;
                dgvDesignerWorkLoad.ReadOnly = true;
                dgvDesignerWorkLoad.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDesignerWorkLoad.MultiSelect = false;
                dgvDesignerWorkLoad.AllowUserToAddRows = false;

                lblCount.Text = "Количество дизайнеров: " + dt.Rows.Count;

            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDesignerWorkload();
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExcelExporter.Export(dgvDesignerWorkLoad, "Дизайнерские заказы");
        }
    }
}
