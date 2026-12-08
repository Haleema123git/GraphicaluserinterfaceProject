namespace project_test_1
{
    partial class CustomersControl
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.gridColumn0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCustomer = new System.Windows.Forms.TextBox();
            this.btnAddCustomer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Size = new System.Drawing.Size(900, 50);
            this.lblTitle.Text = "Customers";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.grid.Name = "grid";
            this.grid.Location = new System.Drawing.Point(24, 85);
            this.grid.Size = new System.Drawing.Size(900, 445);
            this.grid.ReadOnly = true;
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.MultiSelect = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.RowHeadersVisible = false;
            this.gridColumn0.Name = "gridColumn0";
            this.gridColumn0.HeaderText = "ID";
            this.gridColumn0.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.HeaderText = "Name";
            this.gridColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.gridColumn0, this.gridColumn1 });
            this.txtCustomer.Name = "txtCustomer";
            this.txtCustomer.Location = new System.Drawing.Point(24, 565);
            this.txtCustomer.Size = new System.Drawing.Size(240, 30);
            this.btnAddCustomer.Name = "btnAddCustomer";
            this.btnAddCustomer.Location = new System.Drawing.Point(280, 560);
            this.btnAddCustomer.Size = new System.Drawing.Size(190, 40);
            this.btnAddCustomer.Text = "Add Customer";
            this.btnAddCustomer.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnAddCustomer.ForeColor = System.Drawing.Color.White;
            this.btnAddCustomer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCustomer.UseVisualStyleBackColor = false;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.txtCustomer);
            this.Controls.Add(this.btnAddCustomer);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Name = "CustomersControl";
            this.Size = new System.Drawing.Size(950, 640);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
        internal System.Windows.Forms.Label lblTitle;
        internal System.Windows.Forms.DataGridView grid;
        internal System.Windows.Forms.DataGridViewTextBoxColumn gridColumn0;
        internal System.Windows.Forms.DataGridViewTextBoxColumn gridColumn1;
        internal System.Windows.Forms.TextBox txtCustomer;
        internal System.Windows.Forms.Button btnAddCustomer;
    }
}
