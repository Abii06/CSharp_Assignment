
using System;
using System.Collections.Generic;
using HospitalBillingSystem;

class Program
{
    static void Main(string[] args)
    {
        // Create Patient
        Patient patient = new Patient(1, "Abi", 22, "Coimbatore");

        // Create Doctor
        Doctor doctor = new Doctor(101, "Dr. Kumar", "Cardiology");

        // Create different types of visits
        OutpatientVisit outpatient = OutpatientVisit.Create(
            101, 500, 300, patient, doctor);

        InpatientVisit inpatient = InpatientVisit.Create(
            102, 2000, 3, 1000, patient, doctor);

        EmergencyVisit emergency = EmergencyVisit.Create(
            103, 1500, 2500, patient, doctor);

        // Store all visits using parent class reference
        Visit[] visits = { outpatient, inpatient, emergency };

        // Display all bills using polymorphism
        Console.WriteLine("===== HOSPITAL BILL SUMMARY =====");
        Console.WriteLine($"Hospital: {Visit.HospitalName}");

        foreach (Visit visit in visits)
        {
            visit.PrintInvoice();
        }

        // Demonstrate method overloading
        Console.WriteLine("\n===== DISCOUNTED BILL =====");

        double discountedBill = outpatient.CalculateBill(100);

        Console.WriteLine(
            $"Outpatient bill after discount: Rs.{discountedBill}");

        // Demonstrate interface method
        Console.WriteLine("\n===== PAYMENT =====");

        outpatient.Pay(outpatient.CalculateBill());
    }
}
