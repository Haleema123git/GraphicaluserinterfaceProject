namespace project_test_1
{
    partial class ProductCard
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
        private void InitializeComponent()
        {
            this.lblName = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.picture = new System.Windows.Forms.PictureBox();
            this.btnEdit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picture)).BeginInit();
            this.SuspendLayout();
            this.lblName.Name = "lblName";
            this.lblName.Location = new System.Drawing.Point(15, 15);
            this.lblName.Size = new System.Drawing.Size(240, 35);
            this.lblName.Text = "Perfume";
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblName.AutoEllipsis = true;
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Location = new System.Drawing.Point(15, 55);
            this.lblCategory.Size = new System.Drawing.Size(155, 30);
            this.lblCategory.Text = "Category";
            this.lblCategory.AutoEllipsis = true;
            this.lblCategory.ForeColor = System.Drawing.Color.Gray;
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Location = new System.Drawing.Point(15, 95);
            this.lblPrice.Size = new System.Drawing.Size(155, 35);
            this.lblPrice.Text = "Rs. 0";
            this.lblPrice.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblStock.Name = "lblStock";
            this.lblStock.Location = new System.Drawing.Point(15, 145);
            this.lblStock.Size = new System.Drawing.Size(240, 28);
            this.lblStock.Text = "Available stock: 0";
            this.lblStock.ForeColor = System.Drawing.Color.DarkGreen;
            this.picture.Name = "picture";
            this.picture.Location = new System.Drawing.Point(175, 55);
            this.picture.Size = new System.Drawing.Size(80, 85);
            this.picture.Image = global::project_test_1.Properties.Resources.perfume_image;
            this.picture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Location = new System.Drawing.Point(15, 190);
            this.btnEdit.Size = new System.Drawing.Size(100, 36);
            this.btnEdit.Text = "Edit";
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.UseVisualStyleBackColor = false;
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.picture);
            this.Controls.Add(this.btnEdit);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.BackColor = System.Drawing.Color.White;
            this.Margin = new System.Windows.Forms.Padding(12);
            this.Name = "ProductCard";
            this.Size = new System.Drawing.Size(270, 260);
            ((System.ComponentModel.ISupportInitialize)(this.picture)).EndInit();
            this.ResumeLayout(false);
        }
        internal System.Windows.Forms.Label lblName;
        internal System.Windows.Forms.Label lblCategory;
        internal System.Windows.Forms.Label lblPrice;
        internal System.Windows.Forms.Label lblStock;
        internal System.Windows.Forms.PictureBox picture;
        internal System.Windows.Forms.Button btnEdit;
    }
}
