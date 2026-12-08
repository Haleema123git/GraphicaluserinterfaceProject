namespace project_test_1
{
    partial class AddProductform
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.lbltxtName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lbltxtCategory = new System.Windows.Forms.Label();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.lblnumPrice = new System.Windows.Forms.Label();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.lblnumStock = new System.Windows.Forms.Label();
            this.numStock = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).BeginInit();
            this.SuspendLayout();
            this.lbltxtName.Name = "lbltxtName";
            this.lbltxtName.Location = new System.Drawing.Point(20, 28);
            this.lbltxtName.Size = new System.Drawing.Size(120, 28);
            this.lbltxtName.Text = "Name";
            this.txtName.Name = "txtName";
            this.txtName.Location = new System.Drawing.Point(145, 25);
            this.txtName.Size = new System.Drawing.Size(260, 30);
            this.lbltxtCategory.Name = "lbltxtCategory";
            this.lbltxtCategory.Location = new System.Drawing.Point(20, 76);
            this.lbltxtCategory.Size = new System.Drawing.Size(120, 28);
            this.lbltxtCategory.Text = "Category";
            this.txtCategory.Name = "txtCategory";
            this.txtCategory.Location = new System.Drawing.Point(145, 73);
            this.txtCategory.Size = new System.Drawing.Size(260, 30);
            this.lblnumPrice.Name = "lblnumPrice";
            this.lblnumPrice.Location = new System.Drawing.Point(20, 124);
            this.lblnumPrice.Size = new System.Drawing.Size(120, 28);
            this.lblnumPrice.Text = "Price (Rs.)";
            this.numPrice.Name = "numPrice";
            this.numPrice.Location = new System.Drawing.Point(145, 121);
            this.numPrice.Size = new System.Drawing.Size(260, 30);
            this.numPrice.Maximum = 100000000M;
            this.numPrice.Minimum = 1M;
            this.numPrice.Value = 1M;
            this.lblnumStock.Name = "lblnumStock";
            this.lblnumStock.Location = new System.Drawing.Point(20, 172);
            this.lblnumStock.Size = new System.Drawing.Size(120, 28);
            this.lblnumStock.Text = "Stock";
            this.numStock.Name = "numStock";
            this.numStock.Location = new System.Drawing.Point(145, 169);
            this.numStock.Size = new System.Drawing.Size(260, 30);
            this.numStock.Maximum = 1000000M;
            this.btnSave.Name = "btnSave";
            this.btnSave.Location = new System.Drawing.Point(145, 235);
            this.btnSave.Size = new System.Drawing.Size(120, 38);
            this.btnSave.Text = "Save";
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.Controls.Add(this.lbltxtName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lbltxtCategory);
            this.Controls.Add(this.txtCategory);
            this.Controls.Add(this.lblnumPrice);
            this.Controls.Add(this.numPrice);
            this.Controls.Add(this.lblnumStock);
            this.Controls.Add(this.numStock);
            this.Controls.Add(this.btnSave);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.White;
            this.Name = "AddProductform";
            this.ClientSize = new System.Drawing.Size(440, 320);
            this.Text = "Add Product";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.AcceptButton = this.btnSave;
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStock)).EndInit();
            this.ResumeLayout(false);
        }
        internal System.Windows.Forms.Label lbltxtName;
        internal System.Windows.Forms.TextBox txtName;
        internal System.Windows.Forms.Label lbltxtCategory;
        internal System.Windows.Forms.TextBox txtCategory;
        internal System.Windows.Forms.Label lblnumPrice;
        internal System.Windows.Forms.NumericUpDown numPrice;
        internal System.Windows.Forms.Label lblnumStock;
        internal System.Windows.Forms.NumericUpDown numStock;
        internal System.Windows.Forms.Button btnSave;
    }
}
