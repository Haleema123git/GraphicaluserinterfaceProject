using System;
using System.Collections.Generic;

namespace Project.Perfume
{
    class PerfumeService
    {

        private List<PerfumeModel> perfumes;
        private PerfumeRepository repository;
        private int nextId;

        public PerfumeService()
        {
            nextId = 1;
            repository = new PerfumeRepository();
            perfumes = repository.LoadPerfumes();
            for (int i = 0; i < perfumes.Count; i++)
            {
                if (perfumes[i].Id >= nextId)
                    nextId = perfumes[i].Id + 1;
            }
        }

        public void AddDefaultPerfumes()
        {
            perfumes.Add(new PerfumeModel("Jasmine", 1500, 20, 0, "Floral"));
            perfumes.Add(new PerfumeModel("Rose", 1200, 25, 0, "Floral"));
            perfumes.Add(new PerfumeModel("Sugar", 2500, 15, 0, "Sweet"));
            perfumes.Add(new PerfumeModel("Musk", 1800, 15, 0, "Oriental"));
            perfumes.Add(new PerfumeModel("Vanilla", 1300, 30, 0, "Sweet"));
            perfumes.Add(new PerfumeModel("Sandalwood", 2200, 12, 0, "Woody"));
            perfumes.Add(new PerfumeModel("Amber", 2000, 10, 0, "Oriental"));
            perfumes.Add(new PerfumeModel("Lavender", 1600, 22, 0, "Floral"));
            for (int i = 0; i < perfumes.Count; i++)
            {
                perfumes[i].Id = nextId;
                nextId = nextId + 1;
            }
        }

        public List<PerfumeModel> GetPerfumes()
        {
            return perfumes;
        }

        public void SavePerfumes()
        {
            repository.SavePerfumes(perfumes);
        }

        public bool AddPerfume(string name, int price, int stock, string category)
        {
            if (price <= 0 || stock < 0 || IsDuplicate(name, category, -1))
            {
                return false;
            }
            PerfumeModel perfume = new PerfumeModel(name, price, stock, 0, category);
            perfume.Id = nextId;
            nextId = nextId + 1;
            repository.SavePerfume(perfume);
            perfumes.Add(perfume);
            return true;
        }

        public bool IsValidNumber(int number)
        {
            if (number >= 1 && number <= perfumes.Count)
            {
                return true;
            }
            return false;
        }

        public bool DeletePerfume(int number)
        {
            if (IsValidNumber(number) == false)
            {
                return false;
            }
            repository.DeletePerfume(perfumes[number - 1].Id);
            perfumes.RemoveAt(number - 1);
            return true;
        }

        public bool UpdatePerfume(int number, string name, int price, int stock, string category)
        {
            if (IsValidNumber(number) == false || price <= 0 || stock < 0 || IsDuplicate(name, category, number - 1))
            {
                return false;
            }
            PerfumeModel p = perfumes[number - 1];
            PerfumeModel updated = new PerfumeModel(name, price, stock, p.Sold, category);
            updated.Id = p.Id;
            repository.SavePerfume(updated);
            p.Name = name;
            p.Price = price;
            p.Stock = stock;
            p.Category = category;
            return true;
        }

        public List<PerfumeModel> SearchByName(string name)
        {
            List<PerfumeModel> result = new List<PerfumeModel>();
            for (int i = 0; i < perfumes.Count; i++)
            {
                if (perfumes[i].Name.ToLower().Contains(name.ToLower()))
                {
                    result.Add(perfumes[i]);
                }
            }
            return result;
        }

        public List<PerfumeModel> SearchByCategory(string category)
        {
            List<PerfumeModel> result = new List<PerfumeModel>();
            for (int i = 0; i < perfumes.Count; i++)
            {
                if (perfumes[i].Category.ToLower().Contains(category.ToLower()))
                {
                    result.Add(perfumes[i]);
                }
            }
            return result;
        }

        public List<PerfumeModel> SearchByNameAndCategory(string name, string category)
        {
            List<PerfumeModel> result = new List<PerfumeModel>();
            for (int i = 0; i < perfumes.Count; i++)
            {
                if (perfumes[i].Name.ToLower().Contains(name.ToLower()) &&
                    perfumes[i].Category.ToLower().Contains(category.ToLower()))
                {
                    result.Add(perfumes[i]);
                }
            }
            return result;
        }

        public List<PerfumeModel> SearchByNameOrCategory(string name, string category)
        {
            List<PerfumeModel> result = new List<PerfumeModel>();
            for (int i = 0; i < perfumes.Count; i++)
            {
                if (perfumes[i].Name.ToLower().Contains(name.ToLower()) ||
                    perfumes[i].Category.ToLower().Contains(category.ToLower()))
                {
                    result.Add(perfumes[i]);
                }
            }
            return result;
        }

        public void SortPerfumes(int choice)
        {
            // Bubble sort: compare neighbouring objects and swap them.
            for (int i = 0; i < perfumes.Count - 1; i++)
            {
                for (int j = 0; j < perfumes.Count - i - 1; j++)
                {
                    bool swap = false;
                    PerfumeModel first = perfumes[j];
                    PerfumeModel second = perfumes[j + 1];

                    if (choice == 1 && string.Compare(first.Name, second.Name, true) > 0)
                        swap = true;
                    else if (choice == 2 && string.Compare(first.Name, second.Name, true) < 0)
                        swap = true;
                    else if (choice == 3 && first.Price > second.Price)
                        swap = true;
                    else if (choice == 4 && first.Price < second.Price)
                        swap = true;
                    else if (choice == 5 && first.Stock > second.Stock)
                        swap = true;
                    else if (choice == 6 && first.Stock < second.Stock)
                        swap = true;

                    if (choice == 7 && string.Compare(first.Category, second.Category, true) > 0)
                        swap = true;
                    else if (choice == 8 && string.Compare(first.Category, second.Category, true) < 0)
                        swap = true;
                    else if (choice == 9 && first.Sold > second.Sold)
                        swap = true;
                    else if (choice == 10 && first.Sold < second.Sold)
                        swap = true;

                    if (swap == true)
                    {
                        PerfumeModel temp = perfumes[j];
                        perfumes[j] = perfumes[j + 1];
                        perfumes[j + 1] = temp;
                    }
                }
            }
            SavePerfumes();
        }

        public bool SellPerfume(int number, int quantity)
        {
            if (IsValidNumber(number) == false || quantity <= 0)
                return false;
            PerfumeModel p = perfumes[number - 1];
            if (quantity > p.Stock || p.Sold > int.MaxValue - quantity)
                return false;
            PerfumeModel updated = new PerfumeModel(p.Name, p.Price, p.Stock - quantity, p.Sold + quantity, p.Category);
            updated.Id = p.Id;
            repository.SavePerfume(updated);
            p.Stock = updated.Stock;
            p.Sold = updated.Sold;
            return true;
        }

        public bool IsDuplicate(string name, string category, int skipIndex)
        {
            for (int i = 0; i < perfumes.Count; i++)
            {
                if (i != skipIndex && perfumes[i].Name.ToLower() == name.ToLower() &&
                    perfumes[i].Category.ToLower() == category.ToLower())
                    return true;
            }
            return false;
        }

        public void SetNextIdAfterSales(int highestSoldId)
        {
            // Do not reuse an ID from a deleted perfume that has sales.
            if (highestSoldId >= nextId)
                nextId = highestSoldId + 1;
        }

        public List<PerfumeModel> SearchAll(string keyword)
        {
            List<PerfumeModel> result = new List<PerfumeModel>();
            for (int i = 0; i < perfumes.Count; i++)
            {
                if (perfumes[i].Name.ToLower().Contains(keyword.ToLower()) ||
                    perfumes[i].Category.ToLower().Contains(keyword.ToLower()))
                    result.Add(perfumes[i]);
            }
            return result;
        }

        public List<PerfumeModel> SearchById(int id)
        {
            List<PerfumeModel> result = new List<PerfumeModel>();
            for (int i = 0; i < perfumes.Count; i++)
            {
                if (perfumes[i].Id == id)
                    result.Add(perfumes[i]);
            }
            return result;
        }

        public List<PerfumeModel> SearchByPriceRange(int minimum, int maximum)
        {
            List<PerfumeModel> result = new List<PerfumeModel>();
            for (int i = 0; i < perfumes.Count; i++)
            {
                if (perfumes[i].Price >= minimum && perfumes[i].Price <= maximum)
                    result.Add(perfumes[i]);
            }
            return result;
        }

        public List<PerfumeModel> GetLowStock(int limit)
        {
            List<PerfumeModel> result = new List<PerfumeModel>();
            for (int i = 0; i < perfumes.Count; i++)
            {
                if (perfumes[i].Stock <= limit)
                    result.Add(perfumes[i]);
            }
            return result;
        }

        public List<PerfumeModel> GetInStock()
        {
            List<PerfumeModel> result = new List<PerfumeModel>();
            for (int i = 0; i < perfumes.Count; i++)
            {
                if (perfumes[i].Stock > 0)
                    result.Add(perfumes[i]);
            }
            return result;
        }

        public List<PerfumeModel> GetOutOfStock()
        {
            return GetLowStock(0);
        }

        public bool RestockPerfume(int number, int quantity)
        {
            if (IsValidNumber(number) == false || quantity <= 0)
                return false;
            PerfumeModel p = perfumes[number - 1];
            if (p.Stock > int.MaxValue - quantity)
                return false;
            PerfumeModel updated = new PerfumeModel(p.Name, p.Price, p.Stock + quantity, p.Sold, p.Category);
            updated.Id = p.Id;
            repository.SavePerfume(updated);
            p.Stock = updated.Stock;
            return true;
        }

        public long GetInventoryValue()
        {
            long total = 0;
            for (int i = 0; i < perfumes.Count; i++)
                total = total + (long)perfumes[i].Price * perfumes[i].Stock;
            return total;
        }

    }

}
