using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16
{
    class Program
    {
        static void Main()
        {
            var product = new Product(1000, 20);
            product.Name = "Ноутбук";
            product.Show();

            product.Discount = 10;
            product.Show();

            product.Price = -500;

            Console.ReadLine();
        }
    }
}
