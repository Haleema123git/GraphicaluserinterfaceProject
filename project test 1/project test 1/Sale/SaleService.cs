using System;
using System.Collections.Generic;
using Project.Perfume;
using Project.Customer;

namespace Project.Sale
{
    class SaleService
    {
        private List<SaleModel> sales;
        private SaleRepository repository;
        private PerfumeService perfumeService;
        private CustomerService customerService;
        private int nextId;

        public SaleService(
            PerfumeService perfumeService,
            CustomerService customerService)
        {
            this.perfumeService = perfumeService;
            this.customerService = customerService;

            repository = new SaleRepository();
            sales = repository.LoadSales();

            SetNextSaleId();
            SetNextPerfumeId();
        }


        private void SetNextSaleId()
        {
            nextId = 1;

            for (int i = 0; i < sales.Count; i++)
            {
                if (sales[i].Id >= nextId)
                {
                    nextId = sales[i].Id + 1;
                }
            }
        }

    
        private void SetNextPerfumeId()
        {
            int highestId = 0;

            for (int i = 0; i < sales.Count; i++)
            {
                if (sales[i].PerfumeId > highestId)
                {
                    highestId = sales[i].PerfumeId;
                }
            }

            perfumeService.SetNextIdAfterSales(highestId);
        }

        public bool BuyPerfume(
            int number,
            int quantity,
            int customerId,
            string customerName, int discount = 0)
        {
            bool validNumber = perfumeService.IsValidNumber(number);

            if (validNumber == false)
            {
                return false;
            }

            if (quantity <= 0)
            {
                return false;
            }

            bool validCustomer = customerService.IsValidCustomer(
                customerId,
                customerName
            );

            if (validCustomer == false)
            {
                return false;
            }

            List<PerfumeModel> perfumes = perfumeService.GetPerfumes();

            int index = number - 1;

            PerfumeModel perfume = perfumes[index];

            if (quantity > perfume.Stock)
            {
                return false;
            }

            long bill = CalculateBill(perfume.Price, quantity);
            if (discount < 0 || discount > 100) return false;
            bill -= bill * discount / 100;

            string date = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);

            SaleModel sale = new SaleModel(
                nextId,
                customerId,
                customerName,
                perfume.Id,
                perfume.Name,
                perfume.Category,
                perfume.Price,
                quantity,
                bill,
                date
            );

            if (perfume.Sold > int.MaxValue - quantity)
                return false;

            customerService.AddCustomer(customerId, customerName);
            repository.SaveSale(sale);

      
            perfume.Stock = perfume.Stock - quantity;
            perfume.Sold = perfume.Sold + quantity;
            sales.Add(sale);

            nextId = nextId + 1;

            return true;
        }

        public long CalculateBill(int price, int quantity)
        {
            long bill = price;

            bill = bill * quantity;

            return bill;
        }

        public SaleModel GetLastSale()
        {
            int lastIndex = sales.Count - 1;

            SaleModel lastSale = sales[lastIndex];

            return lastSale;
        }

        public List<SaleModel> GetSales()
        {
            return sales;
        }

        public List<SaleModel> SearchByCustomerId(int id)
        {
            List<SaleModel> result = new List<SaleModel>();

            for (int i = 0; i < sales.Count; i++)
            {
                SaleModel sale = sales[i];

                if (sale.CustomerId == id)
                {
                    result.Add(sale);
                }
            }

            return result;
        }

        public List<SaleModel> SearchByCustomerName(string name)
        {
            List<SaleModel> result = new List<SaleModel>();

            string searchName = name.ToLower();

            for (int i = 0; i < sales.Count; i++)
            {
                SaleModel sale = sales[i];

                string customerName = sale.CustomerName.ToLower();

                bool nameFound = customerName.Contains(searchName);

                if (nameFound == true)
                {
                    result.Add(sale);
                }
            }

            return result;
        }

        public long GetTotalRevenue()
        {
            long total = 0;

            for (int i = 0; i < sales.Count; i++)
            {
                SaleModel sale = sales[i];

                total = total + sale.TotalBill;
            }

            return total;
        }

        public long GetTotalSold()
        {
            long total = 0;

            for (int i = 0; i < sales.Count; i++)
            {
                SaleModel sale = sales[i];

                total = total + sale.Quantity;
            }

            return total;
        }
    }
}