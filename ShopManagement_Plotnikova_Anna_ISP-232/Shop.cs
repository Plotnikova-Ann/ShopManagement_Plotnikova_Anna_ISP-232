using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopManagement_Plotnikova_Anna_ISP_232
{
    class Shop
    {
        List<Product> products = new List<Product>();
        int nextId = 1;

        public void AddProduct(string name, decimal price, int quantity)
        {
            products.Add(new Product(nextId, name, price, quantity));
            nextId++;
        }

        public void ShowProducts()
        {
            foreach (var p in products)
            {
                Console.WriteLine($"{p.Id}. {p.Name} - {p.Price}р. ({p.Quantity}шт.)");
            }
        }

        public bool Sell(int id, int quantity)
        {
            foreach (var p in products)
            {
                if (p.Id == id && p.Quantity >= quantity)
                {
                    p.Quantity -= quantity;
                    return true;
                }
            }
            return false;
        }
    }

}

