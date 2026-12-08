using System;
using System.Collections.Generic;

namespace Project.Sale
{
    class SaleModel
    {
        private int id;
        private int customerId;
        private string customerName;
        private int perfumeId;
        private string perfumeName;
        private string category;
        private int price;
        private int quantity;
        private long totalBill;
        private string date;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        public int CustomerId
        {
            get { return customerId; }
            set { customerId = value; }
        }

        public string CustomerName
        {
            get { return customerName; }
            set { customerName = value; }
        }

        public int PerfumeId
        {
            get { return perfumeId; }
            set { perfumeId = value; }
        }

        public string PerfumeName
        {
            get { return perfumeName; }
            set { perfumeName = value; }
        }

        public string Category
        {
            get { return category; }
            set { category = value; }
        }

        public int Price
        {
            get { return price; }
            set { price = value; }
        }

        public int Quantity
        {
            get { return quantity; }
            set { quantity = value; }
        }

        public long TotalBill
        {
            get { return totalBill; }
            set { totalBill = value; }
        }

        public string Date
        {
            get { return date; }
            set { date = value; }
        }

        public SaleModel(int id, int customerId, string customerName, int perfumeId, string perfumeName, string category, int price, int quantity, long totalBill, string date)
        {
            this.id = id;
            this.customerId = customerId;
            this.customerName = customerName;
            this.perfumeId = perfumeId;
            this.perfumeName = perfumeName;
            this.category = category;
            this.price = price;
            this.quantity = quantity;
            this.totalBill = totalBill;
            this.date = date;
        }
    }


}
