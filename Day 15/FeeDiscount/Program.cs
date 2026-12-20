using System;
using System.Collections.Generic;
using System.Linq;
using FeeDiscountEngine;

namespace FeeDiscountEngine
{
    class Program
    {
        static void Main(string[] args)
        {
            // TASK 1: Func and Aggregate

            Console.WriteLine("===== TASK 1: DISCOUNT ENGINE =====");

            decimal originalFee = 10000;

            decimal finalFee = DiscountCalculator.CalculateFee(originalFee);

            Console.WriteLine("Original Fee: " + originalFee);
            Console.WriteLine("Final Fee: " + finalFee);
            Console.WriteLine("Total Discount: " + (originalFee - finalFee));


            // TASK 2: Expression-bodied Members and Lambdas

            Console.WriteLine("\n===== TASK 2: FEE CALCULATOR =====");

            FeeCalculator calculator = new FeeCalculator();

            Console.WriteLine("Tax: " + calculator.CalculateTax(10000));
            Console.WriteLine("Total Fee: " + calculator.CalculateTotal(10000));
            Console.WriteLine("Discounted Fee: " + calculator.ApplyDiscount(10000, 1000));

            // Lambda with default parameter
            DiscountRule discount = (decimal fee, decimal percentage = 10) =>
                fee - (fee * percentage / 100);

            Console.WriteLine("Default Discount: " + discount(10000));
            Console.WriteLine("Custom Discount: " + discount(10000, 20));

            // REF modifier
            UpdateFee update = (ref decimal fee) =>
            {
                fee = fee - 500;
            };

            decimal amount = 10000;
            update(ref amount);
            Console.WriteLine("REF Result: " + amount);

            // IN modifier
            ReadFee read = (in decimal fee) => fee * 0.05m;

            decimal amountForTax = 10000;
            Console.WriteLine("IN Result: " + read(in amountForTax));

            // OUT modifier
            CalculateDiscount calculate = (decimal fee, out decimal result) =>
            {
                result = fee * 0.10m;
            };

            decimal discountAmount;
            calculate(10000, out discountAmount);
            Console.WriteLine("OUT Result: " + discountAmount);


            // TASK 3: IEnumerable and IQueryable

            Console.WriteLine("\n===== TASK 3: IEnumerable AND IQueryable =====");

            List<Student> studentList = new List<Student>
            {
                new Student("Arun", "10A", 10000, 1000),
                new Student("Priya", "10A", 12000, 2000),
                new Student("Kavin", "10B", 9000, 500)
            };

            IEnumerable<Student> enumerableStudents = studentList;

            var enumerableResult = enumerableStudents
                .Where(s => s.Fee > 9000);

            Console.WriteLine("IEnumerable Result:");

            foreach (var student in enumerableResult)
            {
                Console.WriteLine(student.Name + " - " + student.Fee);
            }

            IQueryable<Student> queryableStudents = studentList.AsQueryable();

            var queryableResult = queryableStudents
                .Where(s => s.Fee > 9000);

            Console.WriteLine("\nIQueryable Result:");

            foreach (var student in queryableResult)
            {
                Console.WriteLine(student.Name + " - " + student.Fee);
            }


            // TASK 4: LINQ Grouping and Aggregation

            Console.WriteLine("\n===== TASK 4: STUDENT FEE REPORT =====");

            List<Student> students = new List<Student>
            {
                new Student("Arun", "10A", 10000, 1000),
                new Student("Priya", "10A", 12000, 2000),
                new Student("Kavin", "10B", 9000, 500),
                new Student("Divya", "10B", 11000, 1500),
                new Student("Ravi", "10A", 8000, 500)
            };

            var report = students
                .GroupBy(s => s.ClassName)
                .Select(g => new
                {
                    ClassName = g.Key,
                    TotalFee = g.Sum(s => s.Fee),
                    AverageDiscount = g.Average(s => s.Discount),
                    HighestDiscount = g.Max(s => s.Discount)
                });

            foreach (var item in report)
            {
                Console.WriteLine("\nClass: " + item.ClassName);
                Console.WriteLine("Total Fee: " + item.TotalFee);
                Console.WriteLine("Average Discount: " + item.AverageDiscount);
                Console.WriteLine("Highest Discount: " + item.HighestDiscount);
            }
        }
    }

    // Custom delegate declarations for Task 2

    delegate decimal DiscountRule(decimal fee, decimal percentage = 10);

    delegate void UpdateFee(ref decimal fee);

    delegate decimal ReadFee(in decimal fee);

    delegate void CalculateDiscount(decimal fee, out decimal result);
}
