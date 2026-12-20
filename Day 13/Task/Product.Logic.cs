using System;
using System.Collections.Generic;
using System.Text;

    public partial class Product
    {
        public void Show()
        {
            Console.WriteLine("Product Details");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Price: {Price}");

            OnPriceChecked();
        }
    }

