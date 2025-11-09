using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopManagement_Plotnikova_Anna_ISP_232
{
    class Product
    {
        public int Id;
        public string Name;
        public decimal Price;
        public int Quantity;

        public Product(int id, string name, decimal price, int quantity)
        {
            Id = id;
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }
}

