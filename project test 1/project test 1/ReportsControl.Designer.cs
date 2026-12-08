namespace project_test_1
{
    partial class ReportsControl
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
            this.lblSummary = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Size = new System.Drawing.Size(900, 50);
            this.lblTitle.Text = "Reports";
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
            this.gridColumn0.HeaderText = "Date";
            this.gridColumn0.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridColumn1.Name = "gridColumn1";
            this.gridColumn1.HeaderText = "Revenue (Rs.)";
            this.gridColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.gridColumn2.Name = "gridColumn2";
            this.gridColumn2.HeaderText = "Items sold";
            this.gridColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.gridColumn0, this.gridColumn1, this.gridColumn2 });
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Location = new System.Drawing.Point(24, 565);
            this.lblSummary.Size = new System.Drawing.Size(900, 44);
            this.lblSummary.Text = "Total revenue: Rs. 0 | Items sold: 0";
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grid);
            this.Controls.Add(this.lblSummary);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Name = "ReportsControl";
            this.Size = new System.Drawing.Size(950, 640);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }
        internal System.Windows.Forms.Label lblTitle;
        internal System.Windows.Forms.DataGridView grid;
        internal System.Windows.Forms.DataGridViewTextBoxColumn gridColumn0;
        internal System.Windows.Forms.DataGridViewTextBoxColumn gridColumn1;
        internal System.Windows.Forms.DataGridViewTextBoxColumn gridColumn2;
        internal System.Windows.Forms.Label lblSummary;
    }
}
