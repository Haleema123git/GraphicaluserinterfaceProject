using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Drawing.Printing;
using Project.Perfume;
using Project.Customer;
using Project.Sale;
using project.Common;

namespace project_test_1
{
    public partial class Form1 : Form
    {
        PerfumeService perfumes;
        CustomerService customers;
        SaleService sales;
        string role = "Manager", user = "manager";
        int customerId;
        public bool LoggedOut { get; private set; }
        List<BillItem> bill = new List<BillItem>();
        class BillItem { public PerfumeModel Product; public int Quantity; public int Discount; public long Total; }
        public Form1() { InitializeComponent(); }
        public Form1(string role, string user, int customerId) : this()
        {
            this.role=role; this.user=user; this.customerId=customerId;
            perfumes=new PerfumeService(); customers=new CustomerService(); sales=new SaleService(perfumes,customers);
            SetupNavigation();
        }
        void SetupNavigation()
        {
            bool staff = role != "Customer";
            btnInventory.Visible = staff;
            btnCustomers.Visible = staff;
            btnReports.Visible = staff;
            btnSettings.Visible = staff;
            textBox5.ReadOnly = !staff;
            ShowDashboard();
        }
        void ShowPage(Control page)
        {
            if (panelMain.Controls.Contains(page)) return;
            panelMain.AutoScrollPosition = Point.Empty;
            while (panelMain.Controls.Count > 0)
            {
                Control old = panelMain.Controls[0];
                panelMain.Controls.Remove(old);
                if (old != panelCreateInvoice) old.Dispose();
            }
            page.Location = Point.Empty;
            panelMain.Controls.Add(page);
        }
        void ShowDashboard()
        {
            DashboardControl view = new DashboardControl();
            view.RefreshData(perfumes.GetPerfumes(), VisibleSales(), role, user);
            ShowPage(view);
        }
        List<SaleModel> VisibleSales()
        {
            if (role == "Customer") return sales.SearchByCustomerId(customerId);
            return sales.GetSales();
        }
        void ShowProducts()
        {
            ProductControl view = new ProductControl();
            view.Service = perfumes;
            view.CanEdit = role == "Manager";
            view.DisplayProducts(perfumes.GetPerfumes());
            ShowPage(view);
        }
        void ShowInventory()
        {
            InventoryControl view = new InventoryControl();
            foreach (PerfumeModel item in perfumes.GetPerfumes())
                view.grid.Rows.Add(item.Id, item.Name, item.Category, item.Stock, item.Sold);
            view.btnRestock.Visible = role == "Manager";
            view.btnRestock.Click += Restock_Click;
            ShowPage(view);
        }
        private void Restock_Click(object sender, EventArgs e)
        {
            try
            {
                if (role != "Manager") return;
                InventoryControl view = (InventoryControl)panelMain.Controls[0];
                if (view.grid.CurrentRow == null) return;
                using (AddProductform form = new AddProductform(perfumes, view.grid.CurrentRow.Index + 1))
                    if (form.ShowDialog() == DialogResult.OK) ShowInventory();
            }
            catch (Exception ex) { ErrorLogger.Log(ex, "Restock"); MessageBox.Show("Check log.txt"); }
        }
        void ShowCustomers()
        {
            CustomersControl view = new CustomersControl();
            foreach (CustomerModel c in customers.GetCustomers()) view.grid.Rows.Add(c.Id, c.Name);
            view.btnAddCustomer.Click += AddCustomer_Click;
            ShowPage(view);
        }
        private void AddCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                CustomersControl view = (CustomersControl)panelMain.Controls[0];
                string name = view.txtCustomer.Text.Trim();
                if (name.Length == 0 || name.Contains("|")) { MessageBox.Show("Enter a valid name."); return; }
                int id = 1;
                foreach (CustomerModel c in customers.GetCustomers()) if (c.Id >= id) id = c.Id + 1;
                customers.AddCustomer(id, name);
                ShowCustomers();
            }
            catch (Exception ex) { ErrorLogger.Log(ex, "Add customer"); MessageBox.Show("Check log.txt"); }
        }
        void ShowInvoices()
        {
            InvoicesControl view = new InvoicesControl();
            foreach (SaleModel s in VisibleSales()) view.grid.Rows.Add(s.Id, s.CustomerName, s.PerfumeName, s.Price, s.Quantity, s.TotalBill, s.Date);
            view.btnPrint.Click += PrintSale_Click;
            ShowPage(view);
        }
        private void PrintSale_Click(object sender, EventArgs e)
        {
            try
            {
                InvoicesControl view = (InvoicesControl)panelMain.Controls[0];
                if (view.grid.CurrentRow == null) return;
                SaleModel s = VisibleSales()[view.grid.CurrentRow.Index];
                PrintText("PERFUME MANAGEMENT SYSTEM\nSale #" + s.Id + "\n" + s.Date + "\nCustomer: " + s.CustomerName + "\n" + s.PerfumeName + " x " + s.Quantity + "\nTotal: Rs. " + s.TotalBill);
            }
            catch (Exception ex) { ErrorLogger.Log(ex, "Print sale"); MessageBox.Show("Check log.txt"); }
        }
        void ShowReports()
        {
            ReportsControl view = new ReportsControl();
            Dictionary<string, long> revenue = new Dictionary<string, long>();
            Dictionary<string, long> quantity = new Dictionary<string, long>();
            foreach (SaleModel s in sales.GetSales())
            {
                string day = s.Date.Split(' ')[0];
                if (!revenue.ContainsKey(day)) { revenue[day] = 0; quantity[day] = 0; }
                revenue[day] += s.TotalBill; quantity[day] += s.Quantity;
            }
            foreach (string day in revenue.Keys) view.grid.Rows.Add(day, revenue[day], quantity[day]);
            view.lblSummary.Text = "Total revenue: Rs. " + sales.GetTotalRevenue() + " | Items sold: " + sales.GetTotalSold();
            ShowPage(view);
        }
        void ShowSettings()
        {
            SettingsControl view = new SettingsControl();
            view.lblInfo.Text = "Signed in as: " + user + " (" + role + ")\nStorage: SQL Server Express (products, customers, sales)\nAccounts and errors: local text files\nData folder: " + AppDomain.CurrentDomain.BaseDirectory;
            view.btnLog.Click += OpenLog_Click;
            ShowPage(view);
        }
        private void OpenLog_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log.txt");
                if (!File.Exists(path)) File.WriteAllText(path, "");
                System.Diagnostics.Process.Start("notepad.exe", path);
            }
            catch (Exception ex) { ErrorLogger.Log(ex, "Open log"); MessageBox.Show("Check log.txt"); }
        }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            PerfumeModel p = dataGridView1.CurrentRow.Tag as PerfumeModel;
            if (p == null) return;
            productName.Text = p.Name;
            productPrice.Text = p.Price.ToString();
        }
        void ShowInvoice()
        {
            dataGridView1.Rows.Clear();foreach(var p in perfumes.GetPerfumes()){int i=dataGridView1.Rows.Add(p.Id,p.Name,p.Price);dataGridView1.Rows[i].Tag=p;}
            if(dataGridView1.Rows.Count>0){dataGridView1.CurrentCell=dataGridView1.Rows[0].Cells[0];var p=(PerfumeModel)dataGridView1.Rows[0].Tag;productName.Text=p.Name;productPrice.Text=p.Price.ToString();}
            customerBox.Items.Clear();foreach(var c in customers.GetCustomers())if(role!="Customer"||c.Id==customerId)customerBox.Items.Add(new CustomerChoice(c));
            if(customerBox.Items.Count>0)customerBox.SelectedIndex=0;customerBox.Enabled=role!="Customer";ShowPage(panelCreateInvoice);RefreshBill();
        }
        class CustomerChoice { public CustomerModel Customer; public CustomerChoice(CustomerModel c){Customer=c;} public override string ToString(){return Customer.Id+" - "+Customer.Name;} }
        void AddItem()
        {
            if(dataGridView1.CurrentRow==null)return;var p=dataGridView1.CurrentRow.Tag as PerfumeModel;if(p==null)return;
            int q,d;if(!int.TryParse(textBox1.Text,out q)||q<=0||!int.TryParse(textBox5.Text,out d)||d<0||d>100){MessageBox.Show("Enter positive quantity and discount 0-100 percent.");return;}
            int already=0;foreach(var item in bill)if(item.Product.Id==p.Id)already+=item.Quantity;
            if((long)already+q>p.Stock){MessageBox.Show("Insufficient stock.");return;}
            long subtotal=(long)p.Price*q;bill.Add(new BillItem { Product=p,Quantity=q,Discount=d,Total=subtotal-subtotal*d/100 });RefreshBill();
        }
        void RefreshBill()
        {
            dataGridView2.Rows.Clear();long sum=0;foreach(var item in bill){dataGridView2.Rows.Add(item.Product.Name,item.Product.Price,item.Quantity,item.Discount+"%",item.Total);sum+=item.Total;}total.Text="Rs. "+sum;
        }
        void SaveBill()
        {
            if(bill.Count==0||customerBox.SelectedItem==null){MessageBox.Show("Add items and select a customer. Staff can add customers from Customers.");return;}
            var c=((CustomerChoice)customerBox.SelectedItem).Customer;
            var quantities=new Dictionary<int,int>(); foreach(var item in bill){if(!quantities.ContainsKey(item.Product.Id))quantities[item.Product.Id]=0;quantities[item.Product.Id]+=item.Quantity;if(!perfumes.GetPerfumes().Contains(item.Product)||quantities[item.Product.Id]>item.Product.Stock){MessageBox.Show("Stock changed. Remove affected items.");return;}}
            string receipt="PERFUME MANAGEMENT SYSTEM\nCustomer: "+c.Name+"\n"+DateTime.Now+"\n\n";long sum=0;
            while(bill.Count>0){var item=bill[0];if(!sales.BuyPerfume(perfumes.GetPerfumes().IndexOf(item.Product)+1,item.Quantity,c.Id,c.Name,item.Discount))throw new InvalidOperationException("Sale could not be saved.");receipt+=item.Product.Name+" x "+item.Quantity+" = Rs. "+item.Total+"\n";sum+=item.Total;bill.RemoveAt(0);RefreshBill();}
            receipt+="\nTotal: Rs. "+sum;bill.Clear();RefreshBill();ShowInvoice();MessageBox.Show("Sale saved.");PrintText(receipt);
        }
        private string receiptToPrint;
        void PrintText(string text)
        {
            receiptToPrint = text;
            using (PrintDocument doc = new PrintDocument())
            using (PrintPreviewDialog dialog = new PrintPreviewDialog())
            {
                doc.PrintPage += PrintReceipt;
                dialog.Document = doc;
                dialog.ShowDialog();
            }
        }
        private void PrintReceipt(object sender, PrintPageEventArgs e)
        {
            using (Font font = new Font("Segoe UI", 12))
                e.Graphics.DrawString(receiptToPrint, font, Brushes.Black, e.MarginBounds);
        }
        private void Form1_Load(object sender, EventArgs e) { }
        private void pictureBoxLogo_Click(object sender, EventArgs e) { }
        private void panelSidebar_Paint(object sender, PaintEventArgs e) { }
        private void btnLogout_Click(object sender, EventArgs e) { LoggedOut = true; Close(); }
        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView2.CurrentRow != null) { bill.RemoveAt(dataGridView2.CurrentRow.Index); RefreshBill(); }
            }
            catch (Exception ex) { ErrorLogger.Log(ex, "Remove item"); MessageBox.Show("Check log.txt"); }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            try { if (role != "Customer") ShowCustomers(); }
            catch (Exception ex) { ErrorLogger.Log(ex, "ShowCustomers"); MessageBox.Show("Check log.txt"); }
        }
        private void btnProducts_Click(object sender, EventArgs e)
        {
            try { ShowProducts(); }
            catch (Exception ex) { ErrorLogger.Log(ex, "ShowProducts"); MessageBox.Show("Check log.txt"); }
        }
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            try { ShowDashboard(); }
            catch (Exception ex) { ErrorLogger.Log(ex, "ShowDashboard"); MessageBox.Show("Check log.txt"); }
        }
        private void btnCreateinvoice_Click(object sender, EventArgs e)
        {
            try { ShowInvoice(); }
            catch (Exception ex) { ErrorLogger.Log(ex, "ShowInvoice"); MessageBox.Show("Check log.txt"); }
        }
        private void btnInvoices_Click(object sender, EventArgs e)
        {
            try { ShowInvoices(); }
            catch (Exception ex) { ErrorLogger.Log(ex, "ShowInvoices"); MessageBox.Show("Check log.txt"); }
        }
        private void btnInventory_Click(object sender, EventArgs e)
        {
            try { if (role != "Customer") ShowInventory(); }
            catch (Exception ex) { ErrorLogger.Log(ex, "ShowInventory"); MessageBox.Show("Check log.txt"); }
        }
        private void btnReports_Click(object sender, EventArgs e)
        {
            try { if (role != "Customer") ShowReports(); }
            catch (Exception ex) { ErrorLogger.Log(ex, "ShowReports"); MessageBox.Show("Check log.txt"); }
        }
        private void btnSettings_Click(object sender, EventArgs e)
        {
            try { if (role != "Customer") ShowSettings(); }
            catch (Exception ex) { ErrorLogger.Log(ex, "ShowSettings"); MessageBox.Show("Check log.txt"); }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try { AddItem(); }
            catch (Exception ex) { ErrorLogger.Log(ex, "AddItem"); MessageBox.Show("Check log.txt"); }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            try { SaveBill(); }
            catch (Exception ex) { ErrorLogger.Log(ex, "SaveBill"); MessageBox.Show("Check log.txt"); }
        }
    }
}
