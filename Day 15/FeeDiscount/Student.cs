using System;
using System.Collections.Generic;
using System.Text;

namespace FeeDiscountEngine
{
    public class Student
    {
        public string Name { get; set; }
        public string ClassName { get; set; }
        public decimal Fee { get; set; }
        public decimal Discount { get; set; }

        public Student(string name, string className, decimal fee, decimal discount)
        {
            Name = name;
            ClassName = className;
            Fee = fee;
            Discount = discount;
        }
    }
}
