using System;
using System.Collections.Generic;
using System.Text;


namespace FeeDiscountEngine
{
    public class FeeCalculator
    {
        public decimal CalculateTax(decimal fee) => fee * 0.05m;

        public decimal CalculateTotal(decimal fee) => fee + CalculateTax(fee);

        public decimal ApplyDiscount(decimal fee, decimal discount) => fee - discount;
    }
}

