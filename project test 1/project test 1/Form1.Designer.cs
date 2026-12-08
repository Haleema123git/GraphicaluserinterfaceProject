
namespace project_test_1
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelCreateInvoice = new System.Windows.Forms.Panel();
            this.customerBox = new System.Windows.Forms.ComboBox();
            this.productName = new System.Windows.Forms.Label();
            this.productPrice = new System.Windows.Forms.Label();
            this.total = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ProductID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.billProductname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.billSalePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.billItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.billDiscount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.billTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.BrandName = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.panelSeperator = new System.Windows.Forms.Panel();
            this.panelMain = new System.Windows.Forms.Panel();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnCreateinvoice = new System.Windows.Forms.Button();
            this.btnInvoices = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnDashboard = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.panelSidebar.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelCreateInvoice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ProductID,
            this.ProductName,
            this.ProductPrice});

            this.dataGridView1.Location = new System.Drawing.Point(24, 65);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);

            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;

            this.dataGridView1.Size = new System.Drawing.Size(315, 460);
            this.dataGridView1.TabIndex = 3;
            // 
            // ProductID
            // 
            this.ProductID.HeaderText = "ID";
            this.ProductID.MinimumWidth = 6;
            this.ProductID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ProductID.Name = "ProductID";
            this.ProductID.Width = 125;
            // 
            // ProductName
            // 
            this.ProductName.HeaderText = "Name";
            this.ProductName.MinimumWidth = 6;
            this.ProductName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ProductName.Name = "ProductName";
            this.ProductName.Width = 125;
            // 
            // ProductPrice
            // 
            this.ProductPrice.HeaderText = "Product price";
            this.ProductPrice.MinimumWidth = 6;
            this.ProductPrice.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ProductPrice.Name = "ProductPrice";
            this.ProductPrice.Width = 125;
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.billProductname,
            this.billSalePrice,
            this.billItems,
            this.billDiscount,
            this.billTotal});

            this.dataGridView2.Location = new System.Drawing.Point(365, 250);
            this.dataGridView2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);

            this.dataGridView2.MultiSelect = false;
            this.dataGridView2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.dataGridView2.ReadOnly = true;
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView2.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersVisible = false;
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;

            this.dataGridView2.Size = new System.Drawing.Size(570, 275);
            this.dataGridView2.TabIndex = 4;
            // 
            // billProductname
            // 
            this.billProductname.HeaderText = "Product name";
            this.billProductname.MinimumWidth = 6;
            this.billProductname.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.billProductname.Name = "billProductname";
            this.billProductname.Width = 125;
            // 
            // billSalePrice
            // 
            this.billSalePrice.HeaderText = "Sale Price";
            this.billSalePrice.MinimumWidth = 6;
            this.billSalePrice.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.billSalePrice.Name = "billSalePrice";
            this.billSalePrice.Width = 125;
            // 
            // billItems
            // 
            this.billItems.HeaderText = "Items";
            this.billItems.MinimumWidth = 6;
            this.billItems.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.billItems.Name = "billItems";
            this.billItems.Width = 125;
            // 
            // billDiscount
            // 
            this.billDiscount.HeaderText = "Discount";
            this.billDiscount.MinimumWidth = 6;
            this.billDiscount.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.billDiscount.Name = "billDiscount";
            this.billDiscount.Width = 125;
            // 
            // billTotal
            // 
            this.billTotal.HeaderText = "Total";
            this.billTotal.MinimumWidth = 6;
            this.billTotal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.billTotal.Name = "billTotal";
            this.billTotal.Width = 125;
            // 
            // textBox5
            // 

            this.textBox5.Location = new System.Drawing.Point(565, 160);
            this.textBox5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBox5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.textBox5.Text = "0";
            this.textBox5.Name = "textBox5";

            this.textBox5.Size = new System.Drawing.Size(155, 30);
            this.textBox5.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

            this.label2.Location = new System.Drawing.Point(365, 20);
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label2.Name = "label2";

            this.label2.Size = new System.Drawing.Size(300, 40);
            this.label2.TabIndex = 10;
            this.label2.Text = "Sales";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

            this.label3.Location = new System.Drawing.Point(365, 65);
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label3.Name = "label3";

            this.label3.Size = new System.Drawing.Size(185, 25);
            this.label3.TabIndex = 11;
            this.label3.Text = "Product";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

            this.label4.Location = new System.Drawing.Point(565, 65);
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label4.Name = "label4";

            this.label4.Size = new System.Drawing.Size(160, 25);
            this.label4.TabIndex = 12;
            this.label4.Text = "Sale Price";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

            this.label5.Location = new System.Drawing.Point(365, 133);
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label5.Name = "label5";

            this.label5.Size = new System.Drawing.Size(155, 25);
            this.label5.TabIndex = 13;
            this.label5.Text = "Items";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

            this.label6.Location = new System.Drawing.Point(565, 133);
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label6.Name = "label6";

            this.label6.Size = new System.Drawing.Size(155, 25);
            this.label6.TabIndex = 14;
            this.label6.Text = "Discount";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

            this.label7.Location = new System.Drawing.Point(755, 133);
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label7.Name = "label7";

            this.label7.Size = new System.Drawing.Size(180, 25);
            this.label7.TabIndex = 15;
            this.label7.Text = "Total";
            // 
            // textBox1
            // 

            this.textBox1.Location = new System.Drawing.Point(365, 160);
            this.textBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.textBox1.Text = "1";
            this.textBox1.Name = "textBox1";

            this.textBox1.Size = new System.Drawing.Size(155, 30);
            this.textBox1.TabIndex = 8;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

            this.label8.Location = new System.Drawing.Point(365, 205);
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label8.Name = "label8";

            this.label8.Size = new System.Drawing.Size(250, 35);
            this.label8.TabIndex = 16;
            this.label8.Text = "Current Bill";
            // 
            // button1
            // 

            this.button1.Location = new System.Drawing.Point(755, 205);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.button1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.button1.Name = "button1";

            this.button1.Size = new System.Drawing.Size(180, 34);
            this.button1.TabIndex = 17;
            this.button1.Text = "Add item";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 

            this.button2.Location = new System.Drawing.Point(755, 550);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.button2.Name = "button2";

            this.button2.Size = new System.Drawing.Size(180, 38);
            this.button2.TabIndex = 18;

            this.button2.Text = "Save / Print";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Controls.Add(this.btnSettings);
            this.panelSidebar.Controls.Add(this.btnCustomers);
            this.panelSidebar.Controls.Add(this.btnReports);
            this.panelSidebar.Controls.Add(this.btnInventory);
            this.panelSidebar.Controls.Add(this.btnCreateinvoice);
            this.panelSidebar.Controls.Add(this.btnInvoices);
            this.panelSidebar.Controls.Add(this.btnProducts);
            this.panelSidebar.Controls.Add(this.btnDashboard);
            this.panelSidebar.Controls.Add(this.panelSeperator);
            this.panelSidebar.Controls.Add(this.label9);
            this.panelSidebar.Controls.Add(this.BrandName);

            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.AutoScroll = true;
            this.panelSidebar.AutoScrollMinSize = new System.Drawing.Size(0, 640);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(210, 1054);
            this.panelSidebar.TabIndex = 19;
            this.panelSidebar.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSidebar_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));

            this.label1.Location = new System.Drawing.Point(24, 20);
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.label1.Name = "label1";

            this.label1.Size = new System.Drawing.Size(300, 40);
            this.label1.TabIndex = 9;
            this.label1.Text = "All Product";
            // 
            // BrandName
            // 
            this.BrandName.BackColor = System.Drawing.Color.Transparent;
            this.BrandName.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BrandName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(126)))));
            this.BrandName.Location = new System.Drawing.Point(2, 120);
            this.BrandName.Name = "BrandName";
            this.BrandName.Size = new System.Drawing.Size(210, 40);
            this.BrandName.TabIndex = 20;
            this.BrandName.Text = "PERFUME";
            this.BrandName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(0, 165);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(210, 30);
            this.label9.TabIndex = 21;
            this.label9.Text = "MANAGEMENT SYSTEM";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelSeperator
            // 
            this.panelSeperator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(183)))), ((int)(((byte)(126)))));
            this.panelSeperator.Location = new System.Drawing.Point(21, 206);
            this.panelSeperator.Name = "panelSeperator";
            this.panelSeperator.Size = new System.Drawing.Size(170, 2);
            this.panelSeperator.TabIndex = 22;
            // 
            // panelMain
            // 
            this.panelMain.AutoScroll = true;
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));

            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(210, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1043, 1054);
            this.panelMain.TabIndex = 20;
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pictureBoxLogo.Image = global::project_test_1.Properties.Resources.perfume_logo1;
            this.pictureBoxLogo.Location = new System.Drawing.Point(56, 21);
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(100, 100);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 0;
            this.pictureBoxLogo.TabStop = false;
            this.pictureBoxLogo.Click += new System.EventHandler(this.pictureBoxLogo_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Image = global::project_test_1.Properties.Resources.logout_icon;
            this.btnLogout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnLogout.Location = new System.Drawing.Point(10, 580);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnLogout.Name = "btnLogout";

            this.btnLogout.Size = new System.Drawing.Size(190, 45);
            this.btnLogout.TabIndex = 30;
            this.btnLogout.Text = "  Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // btnSettings
            // 
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.FlatAppearance.BorderSize = 0;
            this.btnSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Image = global::project_test_1.Properties.Resources.setting_icon;
            this.btnSettings.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnSettings.Location = new System.Drawing.Point(10, 535);
            this.btnSettings.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSettings.Name = "btnSettings";

            this.btnSettings.Size = new System.Drawing.Size(190, 45);
            this.btnSettings.TabIndex = 29;
            this.btnSettings.Text = "  Settings";
            this.btnSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettings.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSettings.UseVisualStyleBackColor = false;
            // 
            // btnCustomers
            // 
            this.btnCustomers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomers.FlatAppearance.BorderSize = 0;
            this.btnCustomers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustomers.ForeColor = System.Drawing.Color.White;
            this.btnCustomers.Image = global::project_test_1.Properties.Resources.customer_icon;
            this.btnCustomers.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnCustomers.Location = new System.Drawing.Point(10, 445);
            this.btnCustomers.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCustomers.Name = "btnCustomers";

            this.btnCustomers.Size = new System.Drawing.Size(190, 45);
            this.btnCustomers.TabIndex = 28;
            this.btnCustomers.Text = " Customers";
            this.btnCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomers.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCustomers.UseVisualStyleBackColor = false;
            this.btnCustomers.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnReports
            // 
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Image = global::project_test_1.Properties.Resources.report_icon;
            this.btnReports.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnReports.Location = new System.Drawing.Point(10, 490);
            this.btnReports.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnReports.Name = "btnReports";

            this.btnReports.Size = new System.Drawing.Size(190, 45);
            this.btnReports.TabIndex = 27;
            this.btnReports.Text = " Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnReports.UseVisualStyleBackColor = false;
            // 
            // btnInventory
            // 
            this.btnInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInventory.FlatAppearance.BorderSize = 0;
            this.btnInventory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventory.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInventory.ForeColor = System.Drawing.Color.White;
            this.btnInventory.Image = global::project_test_1.Properties.Resources.inventory_icon;
            this.btnInventory.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnInventory.Location = new System.Drawing.Point(10, 400);
            this.btnInventory.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnInventory.Name = "btnInventory";

            this.btnInventory.Size = new System.Drawing.Size(190, 45);
            this.btnInventory.TabIndex = 26;
            this.btnInventory.Text = "  Inventory";
            this.btnInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventory.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnInventory.UseVisualStyleBackColor = false;
            // 
            // btnCreateinvoice
            // 
            this.btnCreateinvoice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateinvoice.FlatAppearance.BorderSize = 0;
            this.btnCreateinvoice.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnCreateinvoice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateinvoice.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateinvoice.ForeColor = System.Drawing.Color.White;
            this.btnCreateinvoice.Image = global::project_test_1.Properties.Resources.create_invoice_icon;
            this.btnCreateinvoice.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnCreateinvoice.Location = new System.Drawing.Point(10, 310);
            this.btnCreateinvoice.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnCreateinvoice.Name = "btnCreateinvoice";

            this.btnCreateinvoice.Size = new System.Drawing.Size(190, 45);
            this.btnCreateinvoice.TabIndex = 25;
            this.btnCreateinvoice.Text = "  Create invoice";
            this.btnCreateinvoice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCreateinvoice.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCreateinvoice.UseVisualStyleBackColor = false;
            // 
            // btnInvoices
            // 
            this.btnInvoices.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInvoices.FlatAppearance.BorderSize = 0;
            this.btnInvoices.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnInvoices.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInvoices.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInvoices.ForeColor = System.Drawing.Color.White;
            this.btnInvoices.Image = global::project_test_1.Properties.Resources.invoice_icon;
            this.btnInvoices.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnInvoices.Location = new System.Drawing.Point(10, 355);
            this.btnInvoices.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnInvoices.Name = "btnInvoices";

            this.btnInvoices.Size = new System.Drawing.Size(190, 45);
            this.btnInvoices.TabIndex = 24;
            this.btnInvoices.Text = " Invoices";
            this.btnInvoices.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInvoices.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnInvoices.UseVisualStyleBackColor = false;
            // 
            // btnProducts
            // 
            this.btnProducts.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProducts.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProducts.ForeColor = System.Drawing.Color.White;
            this.btnProducts.Image = global::project_test_1.Properties.Resources.product1;
            this.btnProducts.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnProducts.Location = new System.Drawing.Point(10, 265);
            this.btnProducts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnProducts.Name = "btnProducts";

            this.btnProducts.Size = new System.Drawing.Size(190, 45);
            this.btnProducts.TabIndex = 23;
            this.btnProducts.Text = " Products";
            this.btnProducts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProducts.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnProducts.UseVisualStyleBackColor = false;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // btnDashboard
            // 
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Image = global::project_test_1.Properties.Resources.dashboard1;
            this.btnDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnDashboard.Location = new System.Drawing.Point(10, 220);
            this.btnDashboard.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDashboard.Name = "btnDashboard";

            this.btnDashboard.Size = new System.Drawing.Size(190, 45);
            this.btnDashboard.TabIndex = 20;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1200, 740);
            this.MinimumSize = new System.Drawing.Size(760, 480);
            this.panelCreateInvoice.Name = "panelCreateInvoice";
            this.panelCreateInvoice.Size = new System.Drawing.Size(960, 620);
            this.panelCreateInvoice.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.panelCreateInvoice.Location = new System.Drawing.Point(0, 0);
            this.customerBox.Name = "customerBox";
            this.customerBox.Location = new System.Drawing.Point(24, 560);
            this.customerBox.Size = new System.Drawing.Size(315, 30);
            this.panelCreateInvoice.Controls.Add(this.customerBox);
            this.productName.Name = "productName";
            this.productName.Location = new System.Drawing.Point(365, 95);
            this.productName.Size = new System.Drawing.Size(185, 28);
            this.productName.Text = "-";
            this.productName.AutoEllipsis = true;
            this.panelCreateInvoice.Controls.Add(this.productName);
            this.productPrice.Name = "productPrice";
            this.productPrice.Location = new System.Drawing.Point(565, 95);
            this.productPrice.Size = new System.Drawing.Size(160, 28);
            this.productPrice.Text = "-";
            this.productPrice.AutoEllipsis = true;
            this.panelCreateInvoice.Controls.Add(this.productPrice);
            this.total.Name = "total";
            this.total.Location = new System.Drawing.Point(755, 160);
            this.total.Size = new System.Drawing.Size(180, 30);
            this.total.Text = "Rs. 0";
            this.total.AutoEllipsis = true;
            this.panelCreateInvoice.Controls.Add(this.total);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Location = new System.Drawing.Point(24, 535);
            this.lblCustomer.Size = new System.Drawing.Size(200, 25);
            this.lblCustomer.Text = "Customer";
            this.panelCreateInvoice.Controls.Add(this.lblCustomer);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Location = new System.Drawing.Point(365, 550);
            this.btnRemoveItem.Size = new System.Drawing.Size(180, 38);
            this.btnRemoveItem.Text = "Remove selected";
            this.btnRemoveItem.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnRemoveItem.ForeColor = System.Drawing.Color.White;
            this.btnRemoveItem.UseVisualStyleBackColor = false;
            this.btnRemoveItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.panelCreateInvoice.Controls.Add(this.btnRemoveItem);
            this.customerBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.btnCreateinvoice.Click += new System.EventHandler(this.btnCreateinvoice_Click);
            this.btnInvoices.Click += new System.EventHandler(this.btnInvoices_Click);
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            this.button1.Click += new System.EventHandler(this.button1_Click);
            this.button2.Click += new System.EventHandler(this.button2_Click);
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            this.panelMain.Controls.Add(this.panelCreateInvoice);
            this.Controls.Add(this.panelMain);
            this.panelSidebar.Controls.Add(this.pictureBoxLogo);
            this.panelCreateInvoice.Controls.Add(this.button2);
            this.panelCreateInvoice.Controls.Add(this.button1);
            this.panelCreateInvoice.Controls.Add(this.label8);
            this.panelCreateInvoice.Controls.Add(this.label7);
            this.panelCreateInvoice.Controls.Add(this.label6);
            this.panelCreateInvoice.Controls.Add(this.label5);
            this.panelCreateInvoice.Controls.Add(this.label4);
            this.panelCreateInvoice.Controls.Add(this.label3);
            this.panelCreateInvoice.Controls.Add(this.label2);
            this.panelCreateInvoice.Controls.Add(this.label1);
            this.panelCreateInvoice.Controls.Add(this.textBox1);
            this.panelCreateInvoice.Controls.Add(this.textBox5);
            this.panelCreateInvoice.Controls.Add(this.dataGridView2);
            this.panelCreateInvoice.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panelSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Perfume Management System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.panelSidebar.ResumeLayout(false);
            this.panelCreateInvoice.ResumeLayout(false);
            this.panelCreateInvoice.PerformLayout();
            this.panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn billProductname;
        private System.Windows.Forms.DataGridViewTextBoxColumn billSalePrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn billItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn billDiscount;
        private System.Windows.Forms.DataGridViewTextBoxColumn billTotal;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label BrandName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelSeperator;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnCreateinvoice;
        private System.Windows.Forms.Button btnInvoices;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelCreateInvoice;
        private System.Windows.Forms.ComboBox customerBox;
        private System.Windows.Forms.Label productName;
        private System.Windows.Forms.Label productPrice;
        private System.Windows.Forms.Label total;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Button btnRemoveItem;

    }
}

