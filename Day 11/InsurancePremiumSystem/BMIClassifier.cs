using System;
using System.Collections.Generic;
using System.Text;

//Calculate BMI and classify it using a switch expression with property and relational patterns.
namespace InsurancePremiumSystem
{
    public class BMIClassifier
    {
        public static double CalculateBMI(double weight, double height)
        {
            return weight / (height * height);
        }

        public static string ClassifyBMI(double bmi)
        {
            return bmi switch
            {
                < 18.5 => "Underweight",
                >= 18.5 and < 25 => "Normal",
                >= 25 and < 30 => "Overweight",
                >= 30 => "Obese",
                _ => "Invalid BMI"
            };
        }
    }

}
