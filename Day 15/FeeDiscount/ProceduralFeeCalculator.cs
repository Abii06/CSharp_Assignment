using System;
using System.Collections.Generic;
using System.Text;


namespace FeeDiscountEngine
{
    public class ProceduralFeeCalculator
    {
        public decimal CalculateFinalFee(List<Student> students)
        {
            decimal totalFee = 0;

            foreach (Student student in students)
            {
                decimal fee = student.Fee;

                if (student.Discount > 0)
                {
                    fee = fee - student.Discount;
                }

                if (fee < 0)
                {
                    fee = 0;
                }

                totalFee = totalFee + fee;
            }

            return totalFee;
        }
    }
}
