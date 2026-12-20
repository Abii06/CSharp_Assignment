using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalBillingSystem
{
    public abstract class Visit : IPayable
    {
        public int VisitId { get; set; }

        public Patient Patient { get; set; }
        public Doctor Doctor { get; set; }
        public static string HospitalName;

        static Visit()
        {
            HospitalName = "ABC Hospital";
            Console.WriteLine("Hospital initialized");
        }
        protected Visit(int visitId, Patient patient, Doctor doctor)
        {
            VisitId = visitId;
            Patient = patient;
            Doctor = doctor;
            Console.WriteLine("Visit object is being created");
        }

        public void Pay(double amount)
        {
            Console.WriteLine($"Payment of Rs.{amount} received.");
        }
        public abstract double CalculateBill();
        public double CalculateBill(double discount)
        {
            return CalculateBill() - discount;
        }

        public void PrintInvoice()
            {
                Console.WriteLine($"Visit ID: {VisitId}");
                Console.WriteLine($"Total Bill: Rs.{CalculateBill()}");
            }
        }
}
