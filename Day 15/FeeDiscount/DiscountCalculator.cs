using System;
using System.Collections.Generic;
using System.Text;

using System;
using System.Collections.Generic;
using System.Linq;

namespace FeeDiscountEngine
{
    public class DiscountCalculator
    {
        public static decimal CalculateFee(decimal fee)
        {
            List<Func<decimal, decimal>> discounts = new List<Func<decimal, decimal>>
            {
                amount => amount * 0.90m,  // Early-bird: 10%
                amount => amount * 0.95m,  // Sibling: 5%
                amount => amount * 0.80m   // Scholarship: 20%
            };

            decimal finalFee = discounts.Aggregate(
                fee,
                (currentFee, discount) => discount(currentFee)
            );

            return finalFee;
        }
    }
}

