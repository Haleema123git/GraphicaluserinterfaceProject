using System;
using System.Windows.Forms;
using Project.Perfume;
using project.Common;
namespace project_test_1
{
    public partial class AddProductform : Form
    {
        private PerfumeService service;
        private int number;
        public AddProductform() { InitializeComponent(); }
        internal AddProductform(PerfumeService service, int number) : this()
        {
            this.service = service;
            this.number = number;
            Text = number == 0 ? "Add Product" : "Edit Product";
            if (number > 0)
            {
                PerfumeModel product = service.GetPerfumes()[number - 1];
                txtName.Text = product.Name;
                txtCategory.Text = product.Category;
                numPrice.Value = product.Price;
                numStock.Value = product.Stock;
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCategory.Text) || (txtName.Text + txtCategory.Text).Contains("|"))
                { MessageBox.Show("Enter valid name and category."); return; }
                bool ok;
                if (number == 0)
                    ok = service.AddPerfume(txtName.Text.Trim(), (int)numPrice.Value, (int)numStock.Value, txtCategory.Text.Trim());
                else
                    ok = service.UpdatePerfume(number, txtName.Text.Trim(), (int)numPrice.Value, (int)numStock.Value, txtCategory.Text.Trim());
                if (!ok) { MessageBox.Show("Duplicate or invalid product."); return; }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { ErrorLogger.Log(ex, "Save product"); MessageBox.Show("Save failed. Check log.txt."); }
        }
    }
}
