using System;
using System.Collections.Generic;
using System.Text;

namespace InsurancePremiumSystem
{
    public class ApplicantBatch
    {
        public static void ProcessApplicants(string fileName, bool validationMode)
        {
            Applicant[] applicants =
            {
                new Applicant { Name = "Abi", Age = 22, Weight = 60, Height = 1.65, IsSmoker = false, PolicyTerm = 20, PriorClaims = 0 },
                new Applicant { Name = "Ravi", Age = 35, Weight = 85, Height = 1.70, IsSmoker = true, PolicyTerm = 15, PriorClaims = 2 },
                new Applicant { Name = "Priya", Age = 28, Weight = 50, Height = 1.60, IsSmoker = false, PolicyTerm = 10, PriorClaims = null },
                new Applicant { Name = "Arun", Age = 45, Weight = 95, Height = 1.75, IsSmoker = true, PolicyTerm = 20, PriorClaims = 3 },
                new Applicant { Name = "Meena", Age = 32, Weight = 65, Height = 1.68, IsSmoker = false, PolicyTerm = 25, PriorClaims = 1 },
                new Applicant { Name = "Kiran", Age = 50, Weight = 72, Height = 1.72, IsSmoker = true, PolicyTerm = 10, PriorClaims = null },
                new Applicant { Name = "Divya", Age = 25, Weight = 45, Height = 1.62, IsSmoker = false, PolicyTerm = 15, PriorClaims = 0 },
                new Applicant { Name = "Manoj", Age = 40, Weight = 110, Height = 1.80, IsSmoker = true, PolicyTerm = 20, PriorClaims = 4 }
            };

            Console.WriteLine($"Batch File: {fileName}");
            Console.WriteLine($"Validation Mode: {validationMode}");
            Console.WriteLine("------------------------------------");

            int count = 0;

            foreach (Applicant applicant in applicants)
            {
                count++;

                Console.WriteLine($"\nApplicant {count}: {applicant.Name}");

                int claims = applicant.PriorClaims ?? 0;

                Console.WriteLine($"Prior Claims: {claims}");

                if (validationMode)
                {
                    if (applicant.Age < 18 || applicant.Age > 100 ||
                        applicant.PolicyTerm <= 0)
                    {
                        Console.WriteLine("Validation: Failed");
                    }
                    else
                    {
                        Console.WriteLine("Validation: Passed");
                    }
                }
            }

            Console.WriteLine($"\nTotal Applicants Processed: {count}");
        }
    }
}

