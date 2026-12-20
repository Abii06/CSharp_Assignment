using System;
using System.Collections.Generic;
using System.Text;

    public partial class Product
    {
            public string Name { get; set; } = "";
            public decimal Price { get; set; }

            // Partial method declaration (no implementation)
            partial void OnPriceChecked();

    }

