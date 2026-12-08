namespace project_test_1
{
    partial class InventoryControl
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
            this.gridColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gridColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnRestock = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Size = new System.Drawing.Size(900, 50);
            this.lblTitle.Text = "Inventory";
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
            this.gridColumn1.HeaderText = "Product";
            this.gridColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.HeaderText = "Category";
            this.gridColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridColumn3.Name = "gridColumn3";
            this.gridColumn3.HeaderText = "Stock";
            this.gridColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridColumn4.Name = "gridColumn4";
            this.gridColumn4.HeaderText = "Sold";
            this.gridColumn4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.gridColumn0, this.gridColumn1, this.gridColumn2, this.gridColumn3, this.gridColumn4 });
            this.btnRestock.Name = "btnRestock";
            this.btnRestock.Location = new System.Drawing.Point(24, 560);
            this.btnRestock.Size = new System.Drawing.Size(190, 40);
            this.btnRestock.Text = "Edit / Restock";
            this.btnRestock.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnRestock.ForeColor = System.Drawing.Color.White;
            this.btnRestock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestock.UseVisualStyleBackColor = false;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.btnRestock);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Name = "InventoryControl";
            this.Size = new System.Drawing.Size(950, 640);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
        internal System.Windows.Forms.Label lblTitle;
        internal System.Windows.Forms.DataGridView grid;
        internal System.Windows.Forms.DataGridViewTextBoxColumn gridColumn0;
        internal System.Windows.Forms.DataGridViewTextBoxColumn gridColumn1;
        internal System.Windows.Forms.DataGridViewTextBoxColumn gridColumn2;
        internal System.Windows.Forms.DataGridViewTextBoxColumn gridColumn3;
        internal System.Windows.Forms.DataGridViewTextBoxColumn gridColumn4;
        internal System.Windows.Forms.Button btnRestock;
    }
}
