using LandscapeStudio.Orders;
using LandscapeStudio.Reports;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LandscapeStudio
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void выходИзПрограммыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "LandscapeStudio\n\n" +
                "Информационная система ландшафтного дизайна. \n" +
                "Версия 1.0\n\n" +
                "Разработано в рамках учебной практики.",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information

                );
        }

        private void клиентыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClientsForm form = new ClientsForm();
            form.ShowDialog();
        }

        private void дизайнерыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DesignersForm form = new DesignersForm();
            form.ShowDialog();
        }

        private void растенияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PlantsForm form = new PlantsForm();
            form.ShowDialog();
        }

        private void стилиЛандшафтаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StylesForm form = new StylesForm();
            form.ShowDialog();
        }

        private void оформлениеЗаказаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OrdersForm form = new OrdersForm();
            form.ShowDialog();
        }

        private void составЗаказаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OrderItems form = new OrderItems();
            form.ShowDialog();
        }

        private void выполненныеЗаказыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CompletedOrdersForm form = new CompletedOrdersForm();
            form.ShowDialog();
        }

        private void заказыВРаботеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OrdersInProgress form = new OrdersInProgress();
            form.ShowDialog();
        }

        private void загрузкаДизайнеровToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DesignerWorkLoadForm form = new DesignerWorkLoadForm();
            form.ShowDialog();
        }

        private void руководствоПользователяToolStripMenuItem_Click(object sender, EventArgs e)
        {

            string helpPath = Path.Combine(Application.StartupPath, "help.chm");

            if (File.Exists(helpPath))
            {
                Process.Start(helpPath);
            }else
            {
                MessageBox.Show("Файл справки не найден!");
            }
        
    }
    }
}
