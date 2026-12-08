using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_test_1
{
    public partial class DashboardControl : UserControl
    {
        public DashboardControl()
        {
            InitializeComponent();
        }

        internal void RefreshData(List<Project.Perfume.PerfumeModel> products, List<Project.Sale.SaleModel> sales, string role, string user)
        {
            lblWelcome.Text = "Welcome, " + user + "!";
            lblTotalProducts.Text = products.Count.ToString();
            long stock=0, revenue=0; foreach(var p in products) stock+=p.Stock;
            foreach(var sale in sales) revenue+=sale.TotalBill;
            label1.Text = "Rs. " + revenue;
            label3.Text = sales.Count.ToString(); label5.Text = stock.ToString();
            chartSales.Series[0].Points.Clear();
            var totals = new Dictionary<string,long>();
            foreach(var sale in sales) { string day=sale.Date.Split(' ')[0]; if(!totals.ContainsKey(day))totals[day]=0;totals[day]+=sale.TotalBill; }
            foreach(var day in totals.Keys)chartSales.Series[0].Points.AddXY(day,totals[day]);
        }

        private void DashboardControl_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
