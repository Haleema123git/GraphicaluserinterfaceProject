using System;
using System.Collections.Generic;

namespace Project.Perfume
{
    class PerfumeModel
    {
        private string name;
        private int price;
        private int stock;
        private int sold;
        private string category;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Price
        {
            get { return price; }
            set { price = value; }
        }

        public int Stock
        {
            get { return stock; }
            set { stock = value; }
        }

        public int Sold
        {
            get { return sold; }
            set { sold = value; }
        }

        public string Category
        {
            get { return category; }
            set { category = value; }
        }

        public PerfumeModel(string name, int price, int stock, int sold, string category)
        {
            this.name = name;
            this.price = price;
            this.stock = stock;
            this.sold = sold;
            this.category = category;
        }
        private int id;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

    }

}
