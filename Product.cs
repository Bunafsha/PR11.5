using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16
{

    class Product
    {
        private decimal price;
        private decimal discount;
        public string Name { get; set; } = "Без названия";

        public decimal Price
        {
            get => price;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Цена не может быть отрицательной!");
                    return;
                }
                price = value;
            }
        }

        public decimal Discount
        {
            get => discount;
            set
            {
                if (value < 0 || value > 100)
                {
                    Console.WriteLine("Скидка должна быть от 0 до 100!");
                    return;
                }
                discount = value;
            }
        }

        public decimal FinalPrice => Price * (1 - Discount / 100);

        public Product(decimal price, decimal discount)
        {
            Price = price;
            Discount = discount;
        }

        public void Show()
        {
            Console.WriteLine($"{Name}: {FinalPrice:F2} (скидка {Discount}%)");
        }
    }
}
