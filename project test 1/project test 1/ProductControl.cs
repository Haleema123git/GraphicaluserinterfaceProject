using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Project.Perfume;
using project.Common;


namespace project_test_1
{
    public partial class ProductControl : UserControl
    {
        public ProductControl()
        {
            InitializeComponent();
        }

        internal PerfumeService Service;
        internal bool CanEdit;
        internal void DisplayProducts(List<PerfumeModel> perfumes)
        {
            btnAddProduct.Visible = CanEdit;
            while (flowProducts.Controls.Count > 0)
                flowProducts.Controls[0].Dispose();
            foreach (PerfumeModel perfume in perfumes)
            {
                ProductCard card = new ProductCard();
                card.SetProduct(perfume, CanEdit);
                card.btnEdit.Click += EditProduct_Click;
                flowProducts.Controls.Add(card);
            }
        }
        private void EditProduct_Click(object sender, EventArgs e)
        {
            if (!CanEdit) return;
            try
            {
                Button button = (Button)sender;
                PerfumeModel perfume = (PerfumeModel)button.Tag;
                using (AddProductform form = new AddProductform(Service, Service.GetPerfumes().IndexOf(perfume) + 1))
                    if (form.ShowDialog() == DialogResult.OK) DisplayProducts(Service.GetPerfumes());
            }
            catch (Exception ex) { ErrorLogger.Log(ex, "Edit product"); MessageBox.Show("Check log.txt"); }
        }

        private void lblProductsTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (!CanEdit) return;
            try { using (var form = new AddProductform(Service,0)) if(form.ShowDialog()==DialogResult.OK) DisplayProducts(Service.GetPerfumes()); }
            catch(Exception ex) { ErrorLogger.Log(ex,"Add product"); MessageBox.Show("Check log.txt"); }
        }
    }
}
