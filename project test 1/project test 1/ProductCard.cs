using System.Windows.Forms;
using Project.Perfume;
namespace project_test_1
{
    public partial class ProductCard : UserControl
    {
        internal PerfumeModel Product;
        public ProductCard() { InitializeComponent(); }
        internal void SetProduct(PerfumeModel product, bool canEdit)
        {
            Product = product;
            lblName.Text = product.Name;
            lblCategory.Text = product.Category;
            lblPrice.Text = "Rs. " + product.Price;
            lblStock.Text = "Available stock: " + product.Stock;
            btnEdit.Visible = canEdit;
            btnEdit.Tag = product;
        }
    }
}
